//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KFRAMETASKSYSTEM_H
#define KONNA_KERNEL_KFRAMETASKSYSTEM_H
#include <Konna/type/KonnaPrimitiveTypes.h>

#include "KFrameTaskDescription.h"
#include "KFrameTaskSystemCreateInfo.h"

namespace Konna::Kernel::FrameTask {

    using KFrameTaskHandle = ku32;

    struct KFrameTaskSystem final {

        using RegisterFunction = KFrameTaskHandle(*)(const KFrameTaskDescription& description);
        using ScheduleFunction = void (*)(KFrameTaskHandle task, void* arg);
        using ShutdownFunction = void (*)();

        using MoveDelayedQueueFunction = void (*)();

        static KFrameTaskSystem get(const KFrameTaskSystemCreateInfo& createInfo);

        RegisterFunction registerTask = nullptr;
        ScheduleFunction scheduleTask = nullptr;
        ShutdownFunction shutdown = nullptr;
        MoveDelayedQueueFunction moveDelayedQueue = nullptr;

    };

}

#endif //KONNA_KERNEL_KFRAMETASKSYSTEM_H
