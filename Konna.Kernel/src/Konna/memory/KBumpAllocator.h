//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KBUMPALLOCATOR_H
#define KONNA_KERNEL_KBUMPALLOCATOR_H
#include "KonnaMemoryUtils.h"

namespace Konna::Kernel::Memory {

    struct KBumpAllocator final {
        void* start;
        void* end;
        void* marker;

        template<typename T>
        T* allocate() {
            if (MemUtils::ptradd(this->marker, sizeof(T)) > this->end) {
                return nullptr;
            }

            T* ptr = static_cast<T*>(this->marker);
            this->marker = MemUtils::ptradd(this->marker, sizeof(T));
            return ptr;
        }

        void reset() {
            this->marker = this->start;
        }
    };

}

#endif //KONNA_KERNEL_KBUMPALLOCATOR_H
