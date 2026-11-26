//
// Created by EgrZver on 25.11.2026.
//

#ifndef KONNA_KERNEL_KFRAMETASKSYSTEMCREATEINFO_H
#define KONNA_KERNEL_KFRAMETASKSYSTEMCREATEINFO_H

#include <thread>

#include <Konna/memory/KonnaMemoryUtils.h>
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::FrameTask {

    struct KFrameTaskSystemCreateInfo final {

        ksize frameBudget = Memory::MemUtils::megabytes(16);
        ku16 workers = std::thread::hardware_concurrency();

    };

}

#endif //KONNA_KERNEL_KFRAMETASKSYSTEMCREATEINFO_H
