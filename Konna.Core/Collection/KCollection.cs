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

public interface KCollection<out T>: IEnumerable<T> {

    int Count { get; }

    public static KCollection<T> Wrap(ICollection<T> collection) {
        return new KCollectionWrapper<T>(collection);
    }
    
    public static readonly KCollection<T> EMPTY = new KEmptyCollection<T>();

}

internal sealed class KCollectionWrapper<T>: KCollection<T> {

    private readonly ICollection<T> _collection;

    internal KCollectionWrapper(ICollection<T> collection) {
        this._collection = collection;
    }

    public override bool Equals(object? obj) {
        return this._collection.Equals(obj);
    }
    public override int GetHashCode() {
        return this._collection.GetHashCode();
    }
    public override string? ToString() {
        return this._collection.ToString();
    }
    
    public int Count => this._collection.Count;

    public IEnumerator<T> GetEnumerator() {
        return this._collection.GetEnumerator();
    }
    
    IEnumerator IEnumerable.GetEnumerator() {
        return this.GetEnumerator();
    }

}

file sealed class KEmptyCollection<T>: KCollection<T> {

    private readonly IEnumerator<T> _enumerator = Enumerable.Empty<T>().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() {
        return this.GetEnumerator();
    }
    public IEnumerator<T> GetEnumerator() {
        return this._enumerator;
    }

    public int Count => 0;

}
