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

using Konna.Core.Collection;
using Konna.Core.Runtime.Except;

namespace Konna.Core.Runtime.Cmdline;

public sealed class KArgumentParser {
    
    private readonly KMutableMap<Type, KArgumentConverter> _converters;

    public void AddConverter<T>(KArgumentConverter converter) {
        this._converters[typeof(T)] = converter;
    }

    internal KArgumentParser() {
        this._converters = KCollections.NewMutableMap<Type, KArgumentConverter>();
    }

    internal KCmdlineOptions Parse(string[] args, KList<KArgumentInformation> argsInfo) {
        KMutableMap<string, object> options = KCollections.NewMutableMap<string, object>();

        foreach (var argInfo in argsInfo) {
            string? value = null;
            string optionName = argInfo.LongKey;
            string shortQualifier = $"-{(argInfo.QualifiedWithK ? "K" : "")}{argInfo.ShortKey}";
            string longQualifier = $"--{(argInfo.QualifiedWithK ? "K" : "")}{optionName}";
            
            foreach (string arg in args) {

                if (arg.StartsWith(shortQualifier)) {
                    value = arg.Substring(shortQualifier.Length);
                } else if (arg.StartsWith(longQualifier)) {
                    var qualifierLength = longQualifier.Length;
                    if (arg.Length < qualifierLength + 1) {
                        value = arg.Substring(longQualifier.Length);
                    } else {
                        value = arg.Substring(longQualifier.Length + 1);
                    }
                } else {
                    continue;
                }

                break;
                
            }
            
            if (string.IsNullOrEmpty(value)) {
                value = argInfo.DefaultValue ?? throw KArgumentParseException.FieldIsRequired(optionName);
            }

            if (options.ContainsKey(optionName)) {
                throw KArgumentParseException.ArgumentAlreadyParsed(optionName);
            }

            if (!this._converters.TryGetValue(argInfo.Type, out KArgumentConverter? converter)) {
                throw KArgumentParseException.UnknownArgumentType(optionName, argInfo.Type);
            }

            if (!converter!.Convert(value, out object convertedValue)) {
                throw KArgumentParseException.ConversionFailed(optionName); 
            }
            
            options[optionName] = convertedValue;
            
        }

        return new KCmdlineOptions(options);
    }

}
