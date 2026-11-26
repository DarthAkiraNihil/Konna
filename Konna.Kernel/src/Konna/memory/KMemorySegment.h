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

#ifndef KONNA_KERNEL_KMEMORYSEGMENT_H
#define KONNA_KERNEL_KMEMORYSEGMENT_H
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::Memory {

    /**
     * Simple wrapper over a raw memory segment that stores end address in addition with
     * start address. However, use @link KMemorySegment::end \endlink member since it points
     * to the next address after last address reserved for this segment;
     *
     * @version 0.7.0
     * @author Darth Akira Nihil
     */
    struct KMemorySegment {

        /**
         * Start of this memory segment.
         */
        void* start;
        /**
         * Address of memory located right after the last address really reserved for this segment.
         */
        void* end;

        /**
         * @return Size of this segment in bytes
         */
        [[nodiscard]] ksize size() const {
            return reinterpret_cast<ksize>(this->end) - reinterpret_cast<ksize>(this->start);
        }

        /**
         * Casts this segment to a void pointer. It returns @link KMemorySegment::end \endlink.
         */
        explicit operator void*() const {
            return this->start;
        }

    };

}


#endif //KONNA_KERNEL_KMEMORYSEGMENT_H
