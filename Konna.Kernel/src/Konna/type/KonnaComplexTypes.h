//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KONNACOMPLEXTYPES_H
#define KONNA_KERNEL_KONNACOMPLEXTYPES_H
#include <thread>

namespace Konna::Kernel {

    using KThread = std::thread;
    using KMutex = std::mutex;
    using KCondition = std::condition_variable;

    template<typename T>
    using KUniqueLock = std::unique_lock<T>;

    template<typename T>
    using KLockGuard = std::lock_guard<T>;

    template<typename T>
    using KAtomic = std::atomic<T>;

}

#endif //KONNA_KERNEL_KONNACOMPLEXTYPES_H
