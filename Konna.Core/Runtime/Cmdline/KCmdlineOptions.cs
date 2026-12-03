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

namespace Konna.Core.Runtime.Cmdline;

public readonly struct KCmdlineOptions {

    private readonly KMap<Type, object> _valuesByTypes;

    internal KCmdlineOptions(KMap<string, object> allOptions) {
        KMutableMap<Type, object> raw = KCollections.NewMutableMap<Type, object>();
        
        var newMutableMapMethod = typeof(KCollections).GetMethod("NewMutableMap")!;
        foreach (var option in allOptions) {
            object value = option.Value;
            var valueType = value.GetType();
            if (!raw.ContainsKey(valueType)) {
                var map = newMutableMapMethod.MakeGenericMethod(typeof(string), valueType).Invoke(null, null)!;
                raw[valueType] = map;
            }
            
            ((KMutableMap<string, object>) raw[valueType])[option.Key] = option.Value;
        }
        
        this._valuesByTypes = raw;
    }

    public T? Get<T>(string key) {
        var valueType = typeof(T);
        if (!this._valuesByTypes.ContainsKey(valueType)) {
            return default;
        }

        KMap<string, T> values = (KMap<string, T>) this._valuesByTypes[valueType];
        if (!values.TryGetValue(key, out T? value)) {
            return default;
        }
        
        return value;
    }

}
