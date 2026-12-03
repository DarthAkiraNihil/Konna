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

public interface KMutableList<T>: KMutableCollection<T>, KList<T> {

    new T this[int idx] { get; set; }
    
    void Add(T item);
    void Clear();
    void Insert(int index, T item);
    void Remove(T item);
    void RemoveAt(int index);

    internal class KRealMutableList: KMutableList<T> {

        private readonly IList<T> _list = new List<T>();

        IEnumerator IEnumerable.GetEnumerator() {
            return this.GetEnumerator();
        }
        public IEnumerator<T> GetEnumerator() {
            return this._list.GetEnumerator();
        }
        public int Count => this._list.Count;

        public T this[int idx] {
            get => this._list[idx];
            set => this._list[idx] = value;
        }

        public bool Contains(T obj) {
            return this._list.Contains(obj);
        }
        public int IndexOf(T obj) {
            return this._list.IndexOf(obj);
        }
        public void Add(T item) {
            this._list.Add(item);
        }
        public void Clear() {
            this._list.Clear();
        }
        public void Insert(int index, T item) {
            this._list.Insert(index, item);
        }
        public void Remove(T item) {
            this._list.Remove(item);
        }
        public void RemoveAt(int index) {
            this._list.RemoveAt(index);
        }

    }

}

