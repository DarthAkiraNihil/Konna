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

namespace Konna.Core.Runtime.Except;

public class KArgumentParseException: Exception {
    
    public static KArgumentParseException ConversionFailed(string arg) {
        return new KArgumentParseException($"Argument parsing failed for {arg}: argument is not valid");
    }
    
    public static KArgumentParseException FieldIsRequired(string arg) {
        return new KArgumentParseException($"Argument parsing failed for {arg}: argument is required");
    }

    public static KArgumentParseException ArgumentAlreadyParsed(string arg) {
        return new KArgumentParseException($"Argument parsing failed for {arg}: argument has been already parsed");
    }

    public static KArgumentParseException UnknownArgumentType(string arg, Type type) {
        return new KArgumentParseException(
            $"Argument parsing failed for {arg}: could not convert it to type {type}. Make sure its converter is registered"
        );
    }
    
    private KArgumentParseException(string? message): base(message) { }

}
