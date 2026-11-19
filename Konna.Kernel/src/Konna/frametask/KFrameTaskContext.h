//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KFRAMETASKCONTEXT_H
#define KONNA_KERNEL_KFRAMETASKCONTEXT_H
#include <Konna/memory/KBumpAllocator.h>
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::FrameTask {

    struct KFrameTaskContext {
        ku64 tick;
        KBumpAllocator* allocator;
    };

}

#endif //KONNA_KERNEL_KFRAMETASKCONTEXT_H
