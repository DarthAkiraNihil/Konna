set_target_properties(Konna.Kernel.static PROPERTIES POSITION_INDEPENDENT_CODE ON)

target_include_directories(Konna.Kernel.static SYSTEM PUBLIC "${DOTNET_NETHOST_INCLUDE}")
target_include_directories(Konna.Kernel.static SYSTEM PUBLIC "${CMAKE_CURRENT_SOURCE_DIR}/extern/rpmalloc/rpmalloc")
target_include_directories(Konna.Kernel.static PUBLIC "${CMAKE_CURRENT_SOURCE_DIR}/src")

target_compile_definitions(Konna.Kernel.static PUBLIC KONNA_KERNEL_EXPORTS)
target_compile_options(Konna.Kernel.static PUBLIC -O2)

target_link_options(Konna.Kernel.static PUBLIC -static-libgcc -static-libstdc++)

target_link_libraries(Konna.Kernel.static PUBLIC "${DOTNET_NETHOST_LIB}")


set_target_properties(Konna.Kernel.shared PROPERTIES POSITION_INDEPENDENT_CODE ON)

target_include_directories(Konna.Kernel.shared SYSTEM PUBLIC "${DOTNET_NETHOST_INCLUDE}")
target_include_directories(Konna.Kernel.shared SYSTEM PUBLIC "${CMAKE_CURRENT_SOURCE_DIR}/extern/rpmalloc/rpmalloc")
target_include_directories(Konna.Kernel.shared PUBLIC "${CMAKE_CURRENT_SOURCE_DIR}/src")

target_compile_definitions(Konna.Kernel.shared PUBLIC KONNA_KERNEL_EXPORTS)
target_compile_options(Konna.Kernel.shared PUBLIC -O2)
target_link_options(Konna.Kernel.shared PUBLIC -static-libgcc -static-libstdc++)

target_link_libraries(Konna.Kernel.shared PUBLIC "${DOTNET_NETHOST_LIB}")

message(STATUS "NETHOST configuration finished. Version: ${DOTNET_VERSION}")

add_executable(
    Tests
    test/main.cpp
    test/Konna/memory/KAllocator_tests.cpp
    ${SOURCE_FILES}
)

#add_compile_definitions(RPMALLOC_FIRST_CLASS_THREAD=1)


target_include_directories(Tests PRIVATE "${DOTNET_NETHOST_INCLUDE}")
target_include_directories(Tests PRIVATE "${CMAKE_CURRENT_SOURCE_DIR}/extern/rpmalloc/rpmalloc")
target_include_directories(Tests PRIVATE "${CMAKE_CURRENT_SOURCE_DIR}/src")

target_compile_definitions(Tests PRIVATE KONNA_KERNEL_EXPORTS)
target_link_libraries(Tests PRIVATE -Wl,-Bdynamic Konna.Kernel.static -Wl,-Bstatic Catch2::Catch2WithMain)

#if(WIN32)
#    # Ensure we use standard dynamic runtime libraries
#    set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreadedDLL")
#endif()

target_compile_options(Tests PRIVATE -fprofile-instr-generate -fcoverage-mapping -O0 -g -static)
target_link_options(Tests PRIVATE -fprofile-instr-generate -fcoverage-mapping -static)

#add_executable(
#    Konnex
#    src/Konnex/Konnex.cpp
#    ${KONNEX_SOURCES}
#)
#
#target_include_directories(Konnex PRIVATE "${DOTNET_NETHOST_INCLUDE}")
#target_include_directories(Konnex PRIVATE "${CMAKE_CURRENT_SOURCE_DIR}/extern/rpmalloc/rpmalloc")
#target_include_directories(Konnex PRIVATE "${CMAKE_CURRENT_SOURCE_DIR}/src")
#
#target_link_libraries(Konnex PRIVATE Konna.Kernel.shared)
#target_link_options(Konnex PRIVATE -static-libgcc -static-libstdc++)