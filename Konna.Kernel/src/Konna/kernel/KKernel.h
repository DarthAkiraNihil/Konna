//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KKERNEL_H
#define KONNA_KERNEL_KKERNEL_H
#include <Konna/KonnaExport.h>
#include <Konna/frametask/KFrameTaskSystem.h>

namespace Konna::Kernel {

    struct KKernel final {
        FrameTask::KFrameTaskSystem frameTaskSystem;
        /*
         * appContainer.getInstanceInferred(KObjectRegistry.class),
            appContainer.getInstanceInferred(KEventSystem.class),
            appContainer.getInstanceInferred(KMessageSystem.class),
            appContainer.getInstanceInferred(KResourceLoader.class),
            appContainer.getInstanceInferred(KAssetLoader.class),
            appContainer.getInstanceInferred(KFrameTaskScheduler.class)
        */
    };

    KONNA_KERNEL_API KKernel getKernel();
}



#endif //KONNA_KERNEL_KKERNEL_H
