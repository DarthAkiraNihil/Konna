//
// Created by EgrZver on 26.11.2026.
//

#ifndef KONNA_KERNEL_KRESULT_H
#define KONNA_KERNEL_KRESULT_H

namespace Konna {

    template<typename T>
    struct KResult {
        T value;
        bool ok;

        static KResult allIsOk(const T& value) {
            return {.value = value, .ok = true};
        }

        static KResult allIsOk(T&& value) {
            return {.value = value, .ok = true};
        }

        static KResult notOk() {
            return {.ok = false};
        }
    };

}

#endif //KONNA_KERNEL_KRESULT_H
