//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KFRAMETASKDESCRIPTION_H
#define KONNA_KERNEL_KFRAMETASKDESCRIPTION_H
#include <Konna/type/KonnaPrimitiveTypes.h>

#include "KFrameTaskContext.h"

namespace Konna::Kernel::FrameTask {

    constexpr ku16 KONNA_FRAME_TASK_TEMPORAL = 0x0001;
    constexpr ku16 KONNA_FRAME_TASK_MAY_BE_REPEATED = 0x0002;
    constexpr ku16 KONNA_FRAME_TASK_DEBUG = 0x0004;

    enum class KFrameTaskDomain: ku8 {
        Frame,
        Async
    };

    struct KFrameTaskDescription final {

        using KEntrypoint = void(*)(KFrameTaskContext, void*);

        kcharptr taskId;
        ku16 delay;
        KFrameTaskDomain domain;
        ku8 flags;
        KEntrypoint entrypoint;

        bool isTemporal() const {
            return this->flags & KONNA_FRAME_TASK_TEMPORAL;
        }

        bool mayBeRepeated() const {
            return this->flags & KONNA_FRAME_TASK_MAY_BE_REPEATED;
        }

        bool isDebug() const {
            return this->flags & KONNA_FRAME_TASK_DEBUG;
        }

    };

}

#endif //KONNA_KERNEL_KFRAMETASKDESCRIPTION_H
