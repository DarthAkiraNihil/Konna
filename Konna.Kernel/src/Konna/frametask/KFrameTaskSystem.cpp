//
// Created by EgrZver on 19.11.2026.
//

#include "KFrameTaskSystem.h"

#include <thread>
#include <Konna/collection/KList.h>
#include <Konna/collection/KQueue .h>
#include <Konna/type/KonnaComplexTypes.h>

namespace Konna::Kernel::FrameTask {

    namespace {

        class KWorkers final {
            public:
                static constexpr ksize DEFAULT_INITIAL_TASK_QUEUE_CAPACITY = 64;

                explicit KWorkers(const KFrameTaskSystemCreateInfo& createInfo):
                    workers(createInfo.workers),
                    workerFrameAllocators(createInfo.workers),
                    taskQueue(KWorkers::DEFAULT_INITIAL_TASK_QUEUE_CAPACITY),
                    isRunning(true) {

                    for (ku16 workerIdx = 0; workerIdx < workers; ++workerIdx) {
                        this->workers.emplace([this, workerIndex = workerIdx]() {
                            this->workerThread(workerIndex);
                        });
                    };

                }

                KFrameTaskHandle registerTask(const KFrameTaskDescription& description) {
                    this->taskRegistry.add(description);
                    return this->taskRegistry.size() - 1;
                }

                void scheduleTask(const KFrameTaskHandle handle, void* arg) {

                    {
                        KLockGuard lock(queueMutex);
                        this->taskQueue.enqueue({.handle = handle, .arg = arg});
                    }

                    condition.notify_one();

                }

                void shutdown() {
                    this->isRunning = false;
                    this->condition.notify_all();

                    for (auto& worker: this->workers) {
                        if (worker.joinable()) {
                            worker.join();
                        }
                    }

                    this->workers.clear();
                }

                void moveDelayedQueue() {
                    KLockGuard lock(queueMutex);
                    const ksize delayedTasksCount = this->waitingRoom.size();

                    for (ksize _ = 0; _ < delayedTasksCount; ++_) {
                        QueuedTask task = this->waitingRoom.dequeue();
                        --task.delay;

                        if (task.delay == 0) {
                            this->taskQueue.enqueue(task);
                        } else {
                            this->waitingRoom.enqueue(task);
                        }
                    }
                }

            private:
                struct QueuedTask {
                    KFrameTaskHandle handle;
                    ku16 delay;
                    void* arg;
                };

                KList<Memory::KBumpAllocator> workerFrameAllocators;
                KList<KThread> workers;
                KList<KFrameTaskDescription> taskRegistry;

                KQueue<QueuedTask> waitingRoom;
                KQueue<QueuedTask> taskQueue;

                KMutex queueMutex;
                KCondition condition;
                KAtomic<bool> isRunning;

                void workerThread(const ku16 workerIndex) {
                    KFrameTaskContext ctx{};
                    // ctx.threadAllocator = &g_ThreadAllocators[workerIndex];

                    while (this->isRunning) {

                        KUniqueLock lock(queueMutex);
                        this->condition.wait(lock, [this]() {
                            return !this->taskQueue.isEmpty() || !this->isRunning;
                        });

                        if (!this->isRunning && this->taskQueue.isEmpty()) {
                            return;
                        }

                        const QueuedTask task = this->taskQueue.dequeue();
                        const KFrameTaskDescription desc = this->taskRegistry[task.handle];
                        desc.entrypoint(ctx, task.arg);
                    }
                }

};

    }

    KFrameTaskSystem KFrameTaskSystem::get(const KFrameTaskSystemCreateInfo& createInfo) {
        static KWorkers internal{createInfo};
        static KFrameTaskSystem frameTaskSystem = []() {
            KFrameTaskSystem fts;

            fts.registerTask = [](const KFrameTaskDescription& description) {
                return internal.registerTask(description);
            };
            fts.scheduleTask = [](const KFrameTaskHandle handle, void* arg) {
                internal.scheduleTask(handle, arg);
            };
            fts.shutdown = []() {
                internal.shutdown();
            };

            fts.moveDelayedQueue = []() {
                internal.moveDelayedQueue();
            };

            return fts;
        }();

        return frameTaskSystem;
    }

}
