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
using Konna.Core.Data.Except;

namespace Konna.Core.Data;

// I fucking hate this
[StructLayout(LayoutKind.Explicit)]
public readonly struct KValue: IEnumerable<KValue>, IEquatable<KValue> {

    private const float FLOAT_COMPARISON_EPS = 0.00001f;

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
    or KValueType.NUMBER_DOUBLE
    or KValueType.NUMBER_INT
    or KValueType.NUMBER_UINT
    or KValueType.NUMBER_LONG
    or KValueType.NUMBER_ULONG
    or KValueType.NUMBER_SHORT
    or KValueType.NUMBER_USHORT
    or KValueType.NUMBER_BYTE
    or KValueType.BOOLEAN
    or KValueType.STRING
    or KValueType.NULL;

    public bool IsArray => this._type == KValueType.ARRAY;
    public bool IsObject => this._type == KValueType.OBJECT;


    public KValue() {
        this._objectValue = null;
        this._type = KValueType.NULL;
    }
    public KValue(bool boolValue) {
        this._boolValue = boolValue;
        this._type = KValueType.BOOLEAN;
    }

    public KValue(byte byteValue) {
        this._byteValue = byteValue;
        this._type = KValueType.NUMBER_BYTE;
    }

    public KValue(int intValue) {
        this._intValue = intValue;
        this._type = KValueType.NUMBER_INT;
    }

    public KValue(uint uintValue) {
        this._uintValue = uintValue;
        this._type = KValueType.NUMBER_UINT;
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

    public KValue(IEnumerable<KValue> list) {
        this._objectValue = list;
        this._type = KValueType.ARRAY;
    }

    private T GetValidated<T, TS>(ref TS src, KValueType requiredType)
        where TS : allows ref struct where T : allows ref struct {
        return this._type == requiredType
            ? Unsafe.As<TS, T>(ref src)
            : throw new KValueException(requiredType, this._type);
    }

    private T? GetValidatedObject<T>(KValueType requiredType) {
        return this._type == requiredType
            ? (T?) this._objectValue
            : throw new KValueException(requiredType, this._type);
    }

    public T? Get<T>() {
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

                    return this.GetValidated<T, uint>(ref v, KValueType.NUMBER_UINT);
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
                    return this.GetValidatedObject<T?>(KValueType.STRING);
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
        return !this.IsObject ? throw new KValueException(KValueType.OBJECT, this._type) : ((KMap<string, KValue>) this._objectValue!)[key];
    }

    public bool HasProperty(string key) {
        return !this.IsObject ? throw new KValueException(KValueType.OBJECT, this._type) : ((KMap<string, KValue>) this._objectValue!).ContainsKey(key);
    }

    public KCollection<KValue> Properties => !this.IsObject ? throw new KValueException(KValueType.OBJECT, this._type) : ((KMap<string, KValue>) this._objectValue!).Values;

    public KValue this[string key] => this.GetProperty(key);

    IEnumerator IEnumerable.GetEnumerator() {
        return this.GetEnumerator();
    }
    public IEnumerator<KValue> GetEnumerator() {
        return !this.IsArray ? throw new KValueException(KValueType.ARRAY, this._type) : ((KList<KValue>) this._objectValue!).GetEnumerator();
    }

    public static bool operator ==(KValue lhs, KValue rhs) {
        return lhs.Equals(rhs);
    }

    public static bool operator !=(KValue lhs, KValue rhs) {
        return !(lhs == rhs);
    }

    public bool Equals(KValue other) {
        if (this._type != other._type) {
            return false;
        }

        return this._type switch {
            KValueType.OBJECT => this._objectValue?.Equals(other._objectValue) ?? false,
            KValueType.ARRAY => this._objectValue?.Equals(other._objectValue) ?? false,
            KValueType.NUMBER_INT => this._intValue == other._intValue,
            KValueType.NUMBER_UINT => this._uintValue == other._uintValue,
            KValueType.NUMBER_LONG => this._longValue == other._longValue,
            KValueType.NUMBER_ULONG => this._ulongValue == other._ulongValue,
            KValueType.NUMBER_SHORT => this._shortValue == other._shortValue,
            KValueType.NUMBER_USHORT => this._ushortValue == other._ushortValue,
            KValueType.NUMBER_BYTE => this._byteValue == other._byteValue,
            KValueType.NUMBER_FLOAT => Math.Abs(this._floatValue - other._floatValue) < KValue.FLOAT_COMPARISON_EPS,
            KValueType.NUMBER_DOUBLE => Math.Abs(this._doubleValue - other._doubleValue) < KValue.FLOAT_COMPARISON_EPS,
            KValueType.STRING => (string?) this._objectValue == (string?) other._objectValue,
            KValueType.BOOLEAN => this._boolValue == other._boolValue,
            KValueType.NULL => this._objectValue is null && other._objectValue is null,
            var _ => false, // must not come here
        };
    }

    public override bool Equals(object? obj) {
        return obj is KValue other && this.Equals(other);
    }

    public override int GetHashCode() {
        return this._type switch {
            KValueType.OBJECT => HashCode.Combine((int) this._type, this._objectValue),
            KValueType.ARRAY => HashCode.Combine((int) this._type, this._objectValue),
            KValueType.NUMBER_INT => HashCode.Combine((int) this._type, this._intValue),
            KValueType.NUMBER_UINT => HashCode.Combine((int) this._type, this._uintValue),
            KValueType.NUMBER_LONG => HashCode.Combine((int) this._type, this._longValue),
            KValueType.NUMBER_ULONG => HashCode.Combine((int) this._type, this._ulongValue),
            KValueType.NUMBER_SHORT => HashCode.Combine((int) this._type, this._shortValue),
            KValueType.NUMBER_USHORT => HashCode.Combine((int) this._type, this._ushortValue),
            KValueType.NUMBER_BYTE => HashCode.Combine((int) this._type, this._byteValue),
            KValueType.NUMBER_FLOAT => HashCode.Combine((int) this._type, this._floatValue),
            KValueType.NUMBER_DOUBLE => HashCode.Combine((int) this._type, this._doubleValue),
            KValueType.STRING => HashCode.Combine((int) this._type, this._objectValue),
            KValueType.BOOLEAN => HashCode.Combine((int) this._type, this._boolValue),
            KValueType.NULL => HashCode.Combine((int) this._type, (object?) null),
            var _ => 0xDEAD, // must not come to here
        };
    }

    // todo: maybe we need to cache string representation but I'm not sure
    public override string ToString() {
        return this._type switch {
            KValueType.OBJECT => $"KValue[{this._type}][{this._objectValue?.GetType().Name}]",
            KValueType.ARRAY => $"KValue[{this._type}][{this._objectValue?.GetType().Name}]",
            KValueType.NUMBER_INT => $"KValue[{this._type}][{this._intValue}]",
            KValueType.NUMBER_UINT => $"KValue[{this._type}][{this._uintValue}]",
            KValueType.NUMBER_LONG => $"KValue[{this._type}][{this._longValue}]",
            KValueType.NUMBER_ULONG => $"KValue[{this._type}][{this._ulongValue}]",
            KValueType.NUMBER_SHORT => $"KValue[{this._type}][{this._shortValue}]",
            KValueType.NUMBER_USHORT => $"KValue[{this._type}][{this._ushortValue}]",
            KValueType.NUMBER_BYTE => $"KValue[{this._type}][{this._byteValue}]",
            KValueType.NUMBER_FLOAT => $"KValue[{this._type}][{this._floatValue}]",
            KValueType.NUMBER_DOUBLE => $"KValue[{this._type}][{this._doubleValue}]",
            KValueType.STRING => $"KValue[{this._type}][{(string?) this._objectValue}]",
            KValueType.BOOLEAN => $"KValue[{this._type}][{this._boolValue}]",
            KValueType.NULL => $"KValue[{this._type}][null]",
            var _ => $"KValue[{this._type}][unknown]", // must not come to here
        };


    }

}
