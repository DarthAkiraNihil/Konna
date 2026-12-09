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
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using Konna.Core.Collection;
using Konna.Core.Data.Json.Except;

namespace Konna.Core.Data;

// I fucking hate this
[StructLayout(LayoutKind.Explicit)]
public struct KValue: IEnumerable<KValue>, IEquatable<KValue> {

    [FieldOffset(0)] private readonly KValueType _type;

    [FieldOffset(sizeof(KValueType))] private readonly long _longValue;
    [FieldOffset(sizeof(KValueType))] private readonly ulong _ulongValue;

    [FieldOffset(sizeof(KValueType))] private readonly int _intValue;
    [FieldOffset(sizeof(KValueType))] private readonly uint _uintValue;

    [FieldOffset(sizeof(KValueType))] private readonly short _shortValue;
    [FieldOffset(sizeof(KValueType))] private readonly ushort _ushortValue;

    [FieldOffset(sizeof(KValueType))] private readonly double _doubleValue;
    [FieldOffset(sizeof(KValueType))] private readonly float _floatValue;

    [FieldOffset(sizeof(KValueType))] private readonly bool _boolValue;
    [FieldOffset(sizeof(KValueType))] private readonly byte _byteValue;

    [FieldOffset(sizeof(KValueType) + sizeof(double))]
    private readonly object? _objectValue;

    public bool IsPrimitive => this._type is
        KValueType.NUMBER_FLOAT
    or  KValueType.NUMBER_DOUBLE
    or  KValueType.NUMBER_INT
    or  KValueType.NUMBER_UINT
    or  KValueType.NUMBER_LONG
    or  KValueType.NUMBER_ULONG
    or  KValueType.NUMBER_SHORT
    or  KValueType.NUMBER_USHORT
    or  KValueType.NUMBER_BYTE
    or  KValueType.BOOLEAN
    or  KValueType.STRING
    or  KValueType.NULL;

    public bool IsArray => this._type  == KValueType.ARRAY;
    public bool IsObject => this._type == KValueType.OBJECT;

    public KValue(bool boolValue) {
        this._boolValue = boolValue;
        this._type = KValueType.BOOLEAN;
    }

    public KValue(byte byteValue) {
        this._byteValue = byteValue;
        this._type =  KValueType.NUMBER_BYTE;
    }

    public KValue(int intValue) {
        this._intValue =  intValue;
        this._type = KValueType.NUMBER_INT;
    }

    public KValue(uint uintValue) {
        this._uintValue = uintValue;
        this.type = KValueType.NUMBER_UINT;
    }

    public KValue(long longValue) {
        this._longValue = longValue;
        this._type = KValueType.NUMBER_LONG;
    }

    public KValue(ulong ulongValue) {
        this._ulongValue = ulongValue;
        this._type = KValueType.NUMBER_ULONG;
    }

    public KValue(short shortValue) {
        this._shortValue = shortValue;
        this._type = KValueType.NUMBER_SHORT;
    }

    public KValue(ushort ushortValue) {
        this._ushortValue = ushortValue;
        this._type = KValueType.NUMBER_USHORT;
    }

    public KValue(float floatValue) {
        this._floatValue = floatValue;
        this._type = KValueType.NUMBER_FLOAT;
    }

    public KValue(double doubleValue) {
        this._doubleValue = doubleValue;
        this._type = KValueType.NUMBER_DOUBLE;
    }

    public KValue(string? stringValue) {
        this._objectValue = stringValue;
        this._type = KValueType.STRING;
    }

    public KValue(KMap<string, KValue> objectProperties) {
        this._objectValue = objectProperties;
        this._type = KValueType.OBJECT;
    }
        

    private T GetValidated<T, TS>(ref TS src, KValueType requiredType)
        where TS : allows ref struct where T : allows ref struct {
        return this._type == requiredType
            ? Unsafe.As<TS, T>(ref src)
            : throw new KJsonValueException(requested, this._type);
    }

    private T GetValidatedObject<T>(KValueType requiredType) {
        return this._type == requiredType
            ? (T?) this._objectValue
            : throw new KJsonValueException(requested, this._type);
    }

    public T Get<T>() {
        switch (typeof(T)) {
            case var t when t == typeof(bool): {
                bool v = this._boolValue;

                return this.GetValidated<T, bool>(ref v, KValueType.BOOLEAN);
            }
            case var t when t == typeof(byte): {
                byte v = this._byteValue;

                return this.GetValidated<T, byte>(ref v, KValueType.NUMBER_BYTE);
            }

            case var t when t == typeof(int): {
                int v = this._intValue;

                return this.GetValidated<T, int>(ref v, KValueType.NUMBER_INT);
            }
            case var t when t == typeof(uint): {
                uint v = this._uintValue;

                return his.GetValidated<T, uint>(ref v, KValueType.NUMBER_UINT);
            }
            case var t when t == typeof(long): {
                long v = this._longValue;

                return this.GetValidated<T, long>(ref v, KValueType.NUMBER_LONG);
            }
            case var t when t == typeof(ulong): {
                ulong v = this._ulongValue;

                return this.GetValidated<T, ulong>(ref v, KValueType.NUMBER_ULONG);
            }
            case var t when t == typeof(short): {
                short v = this._shortValue;

                return this.GetValidated<T, short>(ref v, KValueType.NUMBER_SHORT);
            }
            case var t when t == typeof(ushort): {
                ushort v = this._ushortValue;

                return this.GetValidated<T, ushort>(ref v, KValueType.NUMBER_USHORT);
            }

            case var t when t == typeof(float): {
                float v = this._floatValue;

                return this.GetValidated<T, float>(ref v, KValueType.NUMBER_FLOAT);
            }
            case var t when t == typeof(double): {
                double v = this._doubleValue;

                return this.GetValidated<T, double>(ref v, KValueType.NUMBER_DOUBLE);
            }

            case var t when t == typeof(string): {
                return this.GetValidatedObject<T>(KValueType.STRING);
            }
            case var t when t == typeof(IList<KValue>): { // todo: interfaces for our lists
                return this.GetValidatedObject<T>(KValueType.ARRAY);
            }

            default: {
                throw new InvalidCastException($"Unsupported type: {typeof(T)}"); // todo: custom exception
            }
        }
    }

    public KValue GetProperty(string key) {
        return !this.IsObject ? throw new KJsonValueException(requested, this._type) : ((KMap<string, KValue>) this._objectValue!)[key];
    }

    public bool HasProperty(string key) {
        return !this.IsObject ? throw new KJsonValueException(requested, this._type) : ((KMap<string, KValue>) this._objectValue!).ContainsKey(key);
    }

    public KCollection<KValue> Properties => !this.IsObject ? throw new KJsonValueException(requested, this._type) : ((KMap<string, KValue>) this._objectValue!).Values;

    public KValue this[string key] => this.GetProperty(key);

    IEnumerator IEnumerable.GetEnumerator() {
        return this.GetEnumerator();
    }
    public IEnumerator<KValue> GetEnumerator() {
        return !this.IsArray ? throw new KJsonValueException(requested, this._type) : ((KList<KValue>) this._objectValue!).GetEnumerator();
    }
    
    public bool Equals(KValue other) {
        // todo
        throw new NotImplementedException();
    }
    
    public override bool Equals(object? obj) {
        return obj is KJsonValue2 other && this.Equals(other);
    }

    public override int GetHashCode() {
        return HashCode.Combine((int) this._type, this._containedValue);
    }
    
    public override string ToString() {
        return $"KJsonValue2[{this._type}][{this._containedValue?.GetType()}]";
    }

}
