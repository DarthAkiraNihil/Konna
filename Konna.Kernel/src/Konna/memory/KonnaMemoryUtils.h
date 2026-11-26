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

#ifndef KONNA_KERNEL_KONNAMEMORYUTILS_H
#define KONNA_KERNEL_KONNAMEMORYUTILS_H
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::Memory::MemUtils {

    /*inline void* align(const void* ptr, const ksize alignment) noexcept {
        return (void*) ((reinterpret_cast<ksize>(ptr) + (alignment - 1)) & (~(alignment - 1))); // NOLINT
    }*/ // todo: bring it to life when needed

    /**
     * Convenience inline function to calculate a new address after specific offset.
     * @param ptr Start pointer
     * @param offset Offset of the address
     * @return New address with offset
     *
     * @version 0.7.0
     * @author Darth Akira Nihil
     */
    inline void* ptradd(const void* ptr, const ksize offset) noexcept {
        return (void*) ((reinterpret_cast<ksize>(ptr) + offset)); // NOLINT
    }

}



#endif //KONNA_KERNEL_KONNAMEMORYUTILS_H
