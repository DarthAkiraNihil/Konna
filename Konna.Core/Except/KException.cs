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

using System.Runtime.Serialization;

namespace Konna.Core.Except;

public class KException: Exception {

    public virtual KExceptionSeverity Severity => KExceptionSeverity.FATAL;

    public KException() { }
    public KException(string? message): base(message) { }
    public KException(Exception? cause): this(null, cause) { }
    public KException(string? message, Exception? cause): base(message, cause) { }

}
