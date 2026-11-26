//
// Created by EgrZver on 19.11.2026.
//

#ifndef KONNA_KERNEL_KLIST_H
#define KONNA_KERNEL_KLIST_H

#include <vector> // todo: replace to EASTL-based solution
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel {

    template <typename T>
    class KList {
        private:
            std::vector<T> items;

        public:
            static constexpr ksize DEFAULT_CAPACITY = 16;

            class Iterator {
                private:
                    T* ptr;

                public:
                    explicit Iterator(T* ptr) noexcept {
                        this->ptr = ptr;
                    }

                T& operator*() const { return *(this->ptr); }
                Iterator& operator++() {
                    ++(this->ptr);
                    return *this;
                }

                bool operator!=(const Iterator& other) const {
                    return this->ptr != other.ptr;
                }
            };

            class ConstIterator {
                private:
                    const T* ptr;

                public:
                    explicit ConstIterator(const T* ptr) noexcept {
                        this->ptr = ptr;
                    }

                    const T& operator*() const { return *(this->ptr); }
                    ConstIterator& operator++() {
                        ++(this->ptr);
                        return *this;
                    }

                    bool operator!=(const ConstIterator& other) const {
                        return this->ptr != other.ptr;
                    }
            };

            explicit KList(): KList(KList::DEFAULT_CAPACITY) { }

            explicit KList(const ksize capacity): items(capacity) {}

            KList(const KList& other) {
                this->items = other.items;
            }

            KList(KList&& other) noexcept: items(std::move(other.items)) {

            }

            KList& operator=(const KList& other) {
                KList tmp(other);
                this->swap(tmp);
                return *this;
            }

            KList& operator=(KList&& other) noexcept {
                if (this == &other) {
                    return *this;
                }

                this->items = std::move(other.items);
                return *this;
            }

            void swap(KList& other) noexcept {
                this->items.swap(other.items);
            }

            void add(const T& item) {
                this->items.push_back(item);
            }

            void add(T&& item) {
                this->items.emplace_back(item);
            }

            const T& operator[](int index) const {
                return this->items[index];
            }

            T& operator[](int index) {
                return this->items[index];
            }

            template <typename... Args>
            void emplace(Args&&... args) {
                this->items.emplace_back(std::forward<Args>(args)...);
            }

            ksize size() const {
                return this->items.size();
            }

            void clear() {
                this->items.clear();
            }

            Iterator begin() {
                return Iterator(this->items.data());
            }

            Iterator end() {
                return Iterator(this->items.data() + this->items.size());
            }

            ConstIterator cbegin() const {
                return ConstIterator(this->items.data());
            }

            ConstIterator cend() const {
                return ConstIterator(this->items.data() + this->items.size());
            }


    };

}

#endif //KONNA_KERNEL_KLIST_H
