/*
 * Copyright 2025-present the original author or authors.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *      https://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

using Konna.Core.Collection;
using Konna.Core.Data.Json.Except;

namespace Konna.Core.Data.Json;

internal enum KJsonToken {

    OPEN_BRACE,
    CLOSE_BRACE,
    OPEN_SQUARE_BRACKET,
    CLOSE_SQUARE_BRACKET,
    STRING,
    NUMBER_INT,
    NUMBER_FLOAT,
    COMMA,
    SEMICOLON,
    TRUE,
    FALSE,
    NULL,
    EOF,

}

internal readonly struct KJsonTokenPair {

    public readonly KJsonToken token;
    public readonly object? value;

    private KJsonTokenPair(KJsonToken token, object? value) {
        this.token = token;
        this.value = value;
    }

    public static readonly KJsonTokenPair
        OPEN_BRACE = new(KJsonToken.OPEN_BRACE, '{');
        
    public static readonly KJsonTokenPair
        CLOSE_BRACE = new(KJsonToken.CLOSE_BRACE, '}');
        
    public static readonly KJsonTokenPair
        OPEN_SQUARE_BRACKET = new(KJsonToken.OPEN_SQUARE_BRACKET, '[');
        
    public static readonly KJsonTokenPair
        CLOSE_SQUARE_BRACKET = new(KJsonToken.CLOSE_SQUARE_BRACKET, ']');
        
    public static readonly KJsonTokenPair
        COMMA = new(KJsonToken.COMMA, ',');
        
    public static readonly KJsonTokenPair
        SEMICOLON = new(KJsonToken.SEMICOLON, ':');
        
    public static readonly KJsonTokenPair
        TRUE = new(KJsonToken.TRUE, true);
        
    public static readonly KJsonTokenPair
        FALSE = new(KJsonToken.FALSE, false);
        
    public static readonly KJsonTokenPair
        NULL = new(KJsonToken.NULL, null);
        
    public static readonly KJsonTokenPair
        EOF = new(KJsonToken.EOF, '\0');
        
    public static KJsonTokenPair FromString(string value) {
        return new KJsonTokenPair(KJsonToken.STRING, value);
    }
    
    public static KJsonTokenPair FromInteger(int value) {
        return new KJsonTokenPair(KJsonToken.NUMBER_INT, value);
    }
    
    public static KJsonTokenPair FromFloat(float value) {
        return new KJsonTokenPair(KJsonToken.NUMBER_FLOAT, value);
    }

}

internal sealed class KJsonTokenizer {

    private const int UNICODE_DIGITS_COUNT = 4;

    private sealed class KTokenizerState {

        public int line;
        public int column;

        public bool rolledBack;
        public int rolledBackChar;

        public readonly TextReader source;

        public KTokenizerState(TextReader source) {
            this.source = source;
            this.line = 1;
            this.column = 0;
        }

        public void Rollback(int lastReadChar) {
            this.rolledBack = true;
            this.rolledBackChar = lastReadChar;
        }

        public void BackOnTrack() {
            this.rolledBack = false;
        }

        public void NextLine() {
            this.line++;
            this.column = 0;
        }

        public void Next() {
            this.column++;
        }

    }
    
    private static int _addedSequences;
    private readonly KMutableMap<int, KTokenizerState> _states = KCollections.NewMutableMap<int, KTokenizerState>();

    public KJsonTokenPair GetNextToken(int sequenceToken) {
        if (!this._states.ContainsKey(sequenceToken)) {
            return KJsonTokenPair.EOF;
        }

        KTokenizerState recovered = this._states[sequenceToken];
        KJsonTokenPair token = this.Scan(recovered);
        if (token.token == KJsonToken.EOF && (char) token.value! == '\0') {
            this._states.Remove(sequenceToken);
        }

        return token;
    }
    
    //int addSource(InputStream source);
    //int addSource(String source);
    [MethodImpl(MethodImplOptions.Synchronized)]
    public int AddSource(TextReader source) {
        
        int key = KJsonTokenizer._addedSequences;
        this._states[key] = new KTokenizerState(source);
        KJsonTokenizer._addedSequences++;
        return key;

    }

    private static bool IsNotSpace(char ch) {
        return ch != ' ' && ch != '\n' && ch != '\t';
    }

    private int Next(KTokenizerState state) {
        state.Next();
        return this.Read(state.source);
    }

    private int Next(KTokenizerState state, StringBuilder builder, char ch) {
        builder.Append(ch);
        return this.Next(state);
    }
    
    private int Read(TextReader reader) {
        try {
            return reader.Read();
        } catch (IOException) {
            return -1;
        }
    }

    private KJsonTokenPair Scan(KTokenizerState state) {
        
        int readData;
        if (state.rolledBack) {
            state.BackOnTrack();
            readData = state.rolledBackChar;
        } else {
            readData = this.Next(state);
        }

        if (readData == -1) {
            return KJsonTokenPair.EOF;
        }

        while (true) {
            char current = (char) readData;
            switch (current) {
                case '\n': {
                    state.NextLine();

                    break;
                }
                case '\t':
                case '\r':
                case ' ': {
                    readData = this.Next(state);
                    break;
                }

                default: {
                    return this.ProcessLiter(state, current);
                }
            }
        }
        
    }

    private KJsonTokenPair ProcessLiter(KTokenizerState state, char current) {

        switch (current) {
            // single char tokens
            case '{': {
                return KJsonTokenPair.OPEN_BRACE;
            }
            case '}': {
                return KJsonTokenPair.CLOSE_BRACE;
            }
            case '[': {
                return KJsonTokenPair.OPEN_SQUARE_BRACKET;
            }
            case ']': {
                return KJsonTokenPair.CLOSE_SQUARE_BRACKET;
            }
            case ',': {
                return KJsonTokenPair.COMMA;
            }
            case ':': {
                return KJsonTokenPair.SEMICOLON;
            }
            case '\"': {
                int currentColumn = state.column;

                var str = new StringBuilder();

                while (true) {

                    int readData = this.Next(state);

                    if (readData == -1) {
                        throw new KJsonTokenException(state.line, currentColumn);
                    }

                    char next = (char) readData;

                    if (next == '\\') {
                        readData = this.Next(state, str, next);

                        if (readData == -1) {
                            throw new KJsonTokenException(state.line, currentColumn);
                        }

                        char afterNext = (char) readData;
                        str.Append(afterNext);

                        if (afterNext == 'u') {

                            for (
                                int i = 0;
                                i < KJsonTokenizer.UNICODE_DIGITS_COUNT;
                                i++
                            ) {
                                int readUnicodePart = this.Next(state);
                                if (readUnicodePart == -1) {
                                    throw new KJsonTokenException(state.line, currentColumn);
                                }

                                char u = (char) readUnicodePart;
                                if (!char.IsAsciiHexDigit(u)) {
                                    throw new KJsonTokenException(state.line, currentColumn);
                                }

                                str.Append(u);
                            }

                        }

                        continue;
                    }

                    if (next == '\"') {
                        state.Rollback(this.Next(state));

                        break;
                    }

                    if (next == '\n') {
                        throw new KJsonTokenException(state.line, currentColumn);
                    }

                    str.Append(next);

                }

                return KJsonTokenPair.FromString(str.ToString());

            }

            case '+':
            case '-':
            case '0':
            case '1':
            case '2':
            case '3':
            case '4':
            case '5':
            case '6':
            case '7':
            case '8':
            case '9': {

                return this.ParseNumber(state, current);

            }

            // literal tokens
            default: {
                int currentColumn = state.column;

                var literal = new StringBuilder(Convert.ToString(current));

                int data = this.Next(state);
                while (data != -1) {
                    char next = (char) data;

                    if (!char.IsLetter(next) || !KJsonTokenizer.IsNotSpace(next)) {
                        state.Rollback(data);

                        break;
                    }

                    data = this.Next(state, literal, next);

                }

                var result = literal.ToString();

                return result switch {
                    "true"  => KJsonTokenPair.TRUE,
                    "false" => KJsonTokenPair.FALSE,
                    "null"  => KJsonTokenPair.NULL,
                    var _   => throw new KJsonTokenException(state.line, currentColumn),
                };

            }
        }

    }

    private KJsonTokenPair ParseNumber(KTokenizerState state, char current) {
            
        int currentColumn = state.column;
        var numberCandidate = new StringBuilder(Convert.ToString(current));

        int data = this.Next(state);
        while (data != -1) {

            char next = (char) data;

            if (char.IsDigit(next)) {
                data = this.Next(state, numberCandidate, next);

                if (data == -1) {
                    return KJsonTokenPair.FromInteger(int.Parse(numberCandidate.ToString()));
                }

            } else if (next == 'e' || next == 'E') {
                return this.ParseExponential(state, next, numberCandidate, currentColumn);
            } else if (next == '.') {
                int nextData = this.Next(state, numberCandidate, next);

                if (nextData == -1) {
                    throw new KJsonTokenException(state.line, currentColumn);
                }

                next = (char) nextData;
                if (!char.IsDigit(next)) {
                    throw new KJsonTokenException(state.line, currentColumn);
                }

                nextData = this.Next(state, numberCandidate, next);
                while (nextData != -1) {
                    next = (char) nextData;

                    if (char.IsDigit(next)) {
                        nextData = this.Next(state, numberCandidate, next);
                    } else if (next == 'e' || next == 'E') {
                        return this.ParseExponential(
                            state, next, numberCandidate, currentColumn
                        );
                    } else {
                        state.Rollback(nextData);
                        return KJsonTokenPair.FromFloat(
                            float.Parse(numberCandidate.ToString(), CultureInfo.InvariantCulture)
                        );
                    }
                }

                return KJsonTokenPair.FromFloat(float.Parse(numberCandidate.ToString(), CultureInfo.InvariantCulture));

            } else {
                state.Rollback(data);
                return KJsonTokenPair.FromInteger(int.Parse(numberCandidate.ToString()));
            }
        }

        throw new KJsonTokenException(state.line, currentColumn);
    }
   
    private KJsonTokenPair ParseExponential(
        KTokenizerState state,
        char next,
        StringBuilder numberCandidate,
        int currentColumn
    ) {
        int data = this.Next(state, numberCandidate, next);

        if (data == -1) {
            throw new KJsonTokenException(state.line, currentColumn);
        }

        next = (char) data;
        if (next != '-' && next != '+') {
            throw new KJsonTokenException(state.line, currentColumn);
        }

        data = this.Next(state, numberCandidate, next);

        if (data == -1) {
            throw new KJsonTokenException(state.line, currentColumn);
        }

        next = (char) data;
        if (!char.IsDigit(next)) {
            throw new KJsonTokenException(state.line, currentColumn);
        }

        data = this.Next(state, numberCandidate, next);
        while (data != -1) {

            next = (char) data;
            if (char.IsDigit(next)) {
                data = this.Next(state, numberCandidate, next);
            } else {
                state.Rollback(data);
                return KJsonTokenPair.FromFloat(float.Parse(numberCandidate.ToString(), CultureInfo.InvariantCulture));
            }
        }

        return KJsonTokenPair.FromFloat(float.Parse(numberCandidate.ToString(), CultureInfo.InvariantCulture));
    }

}

public sealed class KJsonParser: KValueParser {
    
    private readonly KJsonTokenizer _tokenizer = new();

    public KValue Parse(string stringSource) {
        throw new NotImplementedException();
    }
    public KValue Parse(ReadOnlySpan<char> span) {
        throw new NotImplementedException();
    }
    public KValue Parse(TextReader reader) {
        int sequenceToken = this._tokenizer.AddSource(reader);

        KValue result = this.Value(sequenceToken);

        KJsonTokenPair last = this.GetTokenOrFail(sequenceToken);
        return last.token != KJsonToken.EOF ? throw new KJsonParseException(last.token) : result;
        
    }
    
    public KValue Parse(Stream stream) {
        throw new NotImplementedException();
    }
    public KValue Parse(char[] chars) {
        throw new NotImplementedException();
    }

    private KValue Value(int sequenceToken) {
        KJsonTokenPair token = this.GetTokenOrFail(sequenceToken);

        return token.token switch {
            KJsonToken.STRING              => new KValue((string?) token.value),
            KJsonToken.NUMBER_INT          => new KValue((int) token.value!),
            KJsonToken.NUMBER_FLOAT        => new KValue((float) token.value!),
            KJsonToken.TRUE                => new KValue(true),
            KJsonToken.FALSE               => new KValue(false),
            KJsonToken.NULL                => new KValue(),
            KJsonToken.OPEN_BRACE          => this.Object(sequenceToken),
            KJsonToken.OPEN_SQUARE_BRACKET => this.Array(sequenceToken),
            _                              => throw new KJsonParseException(token.token)
        };

    }
    
    private KValue Value(KJsonTokenPair token, int sequenceToken) {
        return token.token switch {
            KJsonToken.STRING              => new KValue((string?) token.value),
            KJsonToken.NUMBER_INT          => new KValue((int) token.value!),
            KJsonToken.NUMBER_FLOAT        => new KValue((float) token.value!),
            KJsonToken.TRUE                => new KValue(true),
            KJsonToken.FALSE               => new KValue(false),
            KJsonToken.NULL                => new KValue(),
            KJsonToken.OPEN_BRACE          => this.Object(sequenceToken),
            KJsonToken.OPEN_SQUARE_BRACKET => this.Array(sequenceToken),
            _                              => throw new KJsonParseException(token.token)
        };

    }

    private KValue Object(int sequenceToken) {
        
        KJsonTokenPair token = this.GetTokenOrFail(sequenceToken);

        if (token.token == KJsonToken.CLOSE_BRACE) {
            return new KValue(KCollections.NewMutableMap<string, KValue>()); // todo: immutable empty map
        }

        KMutableMap<string, KValue> result = KCollections.NewMutableMap<string, KValue>();

        do {

            if (token.token != KJsonToken.STRING) {
                throw new KJsonParseException(token.token);
            }

            string key = (string) token.value!;

            token = this.GetTokenOrFail(sequenceToken);
            if (token.token != KJsonToken.SEMICOLON) {
                throw new KJsonParseException(token.token);
            }

            result[key] = this.Value(sequenceToken);

            token = this.GetTokenOrFail(sequenceToken);
            if (token.token == KJsonToken.COMMA) {
                token = this.GetTokenOrFail(sequenceToken);
            }

        } while (token.token != KJsonToken.CLOSE_BRACE);

        return new KValue(result);

    }

    private KValue Array(int sequenceToken) {
        
        KJsonTokenPair token = this.GetTokenOrFail(sequenceToken);

        if (token.token == KJsonToken.CLOSE_SQUARE_BRACKET) {
            return new KValue(KCollections.NewMutableList<KValue>());
        }
        
        KMutableList<KValue> result = KCollections.NewMutableList<KValue>();

        do {
            result.Add(this.Value(token, sequenceToken));

            token = this.GetTokenOrFail(sequenceToken);
            if (token.token == KJsonToken.COMMA) {
                token = this.GetTokenOrFail(sequenceToken);
            }

        } while (token.token != KJsonToken.CLOSE_SQUARE_BRACKET);
        
        return new KValue(result);
    }
    
    private KJsonTokenPair GetTokenOrFail(int sequenceToken) {
        try {
            return this._tokenizer.GetNextToken(sequenceToken);
        } catch (KJsonTokenException e) {
            throw new KJsonParseException(null, e);
        }
    }
}
