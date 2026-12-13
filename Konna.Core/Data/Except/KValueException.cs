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

namespace Konna.Core.Data.Except;

public class KValueException: Exception {
    
    private const string
        TYPE_MISMATCH_MESSAGE_TEMPLATE =
                "Cannot get object from the json value: type mismatch."
            +   "Requested: %s, actual type: %s";

    public KValueException(
        KValueType requestedType,
        KValueType actualType
    ): base() {// todo: base string
    }

}
