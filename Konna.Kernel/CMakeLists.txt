cmake_minimum_required(VERSION 3.20)
project(Konna.Kernel LANGUAGES C CXX)

# This file is ugly, but I won't prettify it soon

set(CMAKE_EXPORT_COMPILE_COMMANDS ON)

include("./CMakeDeps.cmake")

cmake_path(GET CMAKE_CURRENT_SOURCE_DIR PARENT_PATH KONNA_ROOT_DIR)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

file(
    GLOB_RECURSE
    KONNA_SOURCE_FILES CONFIGURE_DEPENDS
    "${CMAKE_CURRENT_SOURCE_DIR}/src/Konna/*.cpp" "${CMAKE_CURRENT_SOURCE_DIR}/src/Konna/*.h"
)

file(
    GLOB_RECURSE
    RPMALLOC_FILES CONFIGURE_DEPENDS
    "${CMAKE_CURRENT_SOURCE_DIR}/extern/rpmalloc/rpmalloc/*.h" "${CMAKE_CURRENT_SOURCE_DIR}/extern/rpmalloc/rpmalloc/*.c"
)

file(
    GLOB_RECURSE
    KONNEX_SOURCE_FILES CONFIGURE_DEPENDS
    "${CMAKE_CURRENT_SOURCE_DIR}/src/Konnex/*.cpp" "${CMAKE_CURRENT_SOURCE_DIR}/src/Konnex/*.h"
)

set(
    KONNA_SOURCES
    ${KONNA_SOURCE_FILES} ${RPMALLOC_FILES}
)

set(
    KONNEX_SOURCES
    ${KONNEX_SOURCE_FILES}
)

# .NET Variables

set(DOTNET_INSTALL_DIR "${KONNA_ROOT_DIR}/setup/dotnet")
set(DOTNET_VERSION "10.0.401")
set(DOTNET_VERSION_PARENT "10.0.12")

add_library(
    Konna.Kernel.static STATIC
    ${KONNA_SOURCES}
)

add_library(
    Konna.Kernel.shared SHARED
    ${KONNA_SOURCES}
)

if(WIN32)
    set(EXE_SUFFIX ".exe")
else()
    set(EXE_SUFFIX "")
endif()

if(CMAKE_HOST_SYSTEM_NAME STREQUAL "Windows")
    set(IS_WIN TRUE)
    set(EXE_SUFFIX ".exe")
else()
    set(EXE_SUFFIX "")
endif()

# =============================================================================
# 2. БАЗОВЫЕ ПУТИ К ВАШЕМУ LLVM (в third_party/llvm23)
# =============================================================================
set(LLVM_ROOT "${KONNA_ROOT_DIR}/setup/llvm")

# Передаем пути к компиляторам
set(CMAKE_C_COMPILER   "${LLVM_ROOT}/bin/clang${EXE_SUFFIX}")
set(CMAKE_CXX_COMPILER "${LLVM_ROOT}/bin/clang++${EXE_SUFFIX}")

# =============================================================================
# 3. НАСТРОЙКИ СИСТЕМЫ И ЛИНКЕРА
# =============================================================================

if(IS_WIN)

    set(CMAKE_SYSTEM_NAME Windows)

    set(CMAKE_C_COMPILER   "${LLVM_ROOT}/bin/x86_64-w64-mingw32-clang.exe")
    set(CMAKE_CXX_COMPILER "${LLVM_ROOT}/bin/x86_64-w64-mingw32-clang++.exe")
    set(CMAKE_LINKER       "${LLVM_ROOT}/bin/x86_64-w64-mingw32-ld.lld.exe")

    set(CMAKE_EXE_LINKER_FLAGS      "${CMAKE_EXE_LINKER_FLAGS} -Wl,-rpath,'$ORIGIN'")
    set(CMAKE_SHARED_LINKER_FLAGS   "${CMAKE_SHARED_LINKER_FLAGS} -Wl,-rpath,'$ORIGIN'")

    include("cmake/win.cmake")

elseif(APPLE)
    message(STATUS "Platform: MacOS")

    set(CMAKE_SYSTEM_NAME Darwin)

    set(CMAKE_C_COMPILER   "clang")
    set(CMAKE_CXX_COMPILER "clang++")
    set(CMAKE_LINKER       "ld.lld")

    include("cmake/unix.cmake")
    set(DOTNET_PLATFORM_SUFFIX "osx-arm64")

else()
    message(STATUS "Platform: Linux")

    set(CMAKE_SYSTEM_NAME Linux)

    set(CMAKE_C_COMPILER   "clang-20")
    set(CMAKE_CXX_COMPILER "clang++-20")
    set(CMAKE_LINKER       "ld.lld-20")

    include("cmake/unix.cmake")
    set(DOTNET_PLATFORM_SUFFIX "linux-x64")

endif()

set(DOTNET_NETHOST_PATH "${DOTNET_INSTALL_DIR}/packs/Microsoft.NETCore.App.Host.${DOTNET_PLATFORM_SUFFIX}")
set(DOTNET_NETHOST_INCLUDE "${DOTNET_NETHOST_PATH}/${DOTNET_VERSION_PARENT}/runtimes/${DOTNET_PLATFORM_SUFFIX}/native")
set(DOTNET_NETHOST_LIB "${DOTNET_NETHOST_INCLUDE}/${DOTNET_HOST_LIB_NAME}")

message(STATUS "${DOTNET_NETHOST_PATH}")
message(STATUS "${DOTNET_NETHOST_INCLUDE}")
message(STATUS "${DOTNET_NETHOST_LIB}")

if (NOT EXISTS "${DOTNET_NETHOST_PATH}")
    message(FATAL_ERROR "Could not find NETHOST at ${DOTNET_NETHOST_PATH}")
    return()
endif()

include("cmake/build.cmake")
include("cmake/postbuild.cmake")
