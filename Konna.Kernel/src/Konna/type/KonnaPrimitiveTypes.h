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

#ifndef KONNA_KERNEL_PRIMITIVETYPES_H
#define KONNA_KERNEL_PRIMITIVETYPES_H
#include <cmath>
#include <cstdint>
#include <string>

namespace Konna {

    using ksize = std::size_t;

    using ku8 = std::uint8_t;
    using ku16 = std::uint16_t;
    using ku32 = std::uint32_t;
    using ku64 = std::uint64_t;

    using ki8 = std::int8_t;
    using ki16 = std::int16_t;
    using ki32 = std::int32_t;
    using ki64 = std::int64_t;

    using kf32 = std::float_t;
    using kf64 = std::double_t;

    using kcharptr = const char*;
    using KString = std::string;
    using KWideString = std::wstring;

    static_assert(sizeof(ki32) == 4, "ki32 must be 4 bytes!");
    static_assert(sizeof(kf32) == 4, "kf32 must be 4 bytes!");

} // namespace Konna::Kernel

#endif // KONNA_KERNEL_PRIMITIVETYPES_H
