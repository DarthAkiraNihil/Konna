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

using System.Collections;

namespace Konna.Core.Collection;

public interface KMutableMap<TK, TV>: KMutableCollection<KKeyValuePair<TK, TV>>, KMap<TK, TV> where TK : notnull {

    new TV this[TK key] { get; set; }
    public void Remove(TK key);

    internal class KRealMutableMap: KMutableMap<TK, TV> {

        private readonly IDictionary<TK, TV> _map;

        public KRealMutableMap() {
            this._map = new Dictionary<TK, TV>();
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return this.GetEnumerator();
        }
        public IEnumerator<KKeyValuePair<TK, TV>> GetEnumerator() {
            // todo: ugly code, will remove on custom collections implementation
            return this._map.Select((p) => new KKeyValuePair<TK, TV>(p.Key, p.Value)).GetEnumerator();
        }
        public int Count => this._map.Count;

        public TV this[TK key] {
            get => this._map[key];
            set => this._map[key] = value;
        }

        public KCollection<TK> Keys => KCollection<TK>.Wrap(this._map.Keys);

        public KCollection<TV> Values => KCollection<TV>.Wrap(this._map.Values);

        public bool TryGetValue(TK key, out TV? value) {
            return this._map.TryGetValue(key, out value);
        }

        public bool ContainsKey(TK key) {
            return this._map.ContainsKey(key);
        }

        public void Remove(TK key) {
            this._map.Remove(key);
        }

    }

}
