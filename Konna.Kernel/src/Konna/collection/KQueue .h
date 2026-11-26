//
// Created by EgrZver on 22.11.2026.
//

#ifndef KONNA_KERNEL_KQUEUE_H
#define KONNA_KERNEL_KQUEUE_H

#include <queue> // TODO: replace with EASTL-like implementation
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel {

    template <typename T>
    class KQueue {

        private:
            std::queue<T> items;

        public:
            static constexpr ksize DEFAULT_CAPACITY = 16;

            explicit KQueue(): KQueue(KQueue::DEFAULT_CAPACITY) { }

            explicit KQueue(const ksize capacity) : items() {}; // NOLINT todo: capacity will be considered later

            T dequeue() {
                // todo: copying, replace with EASTL-like implementation
                T item = this->items.front();
                this->items.pop();
                return item;
            }

            void enqueue(const T& item) {
                this->items.push(item);
            }

            void enqueue(T&& item) {
                this->items.push(std::move(item));
            }

            T& head() {
                return this->items.front();
            }

            const T& head() const {
                return this->items.front();
            }

            ksize size() const {
                return this->items.size();
            }

            bool isEmpty() const {
                return this->items.empty();
            }

    };

}

#endif //KONNA_KERNEL_KQUEUE_H
