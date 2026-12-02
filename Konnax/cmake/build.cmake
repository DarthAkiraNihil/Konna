add_executable(
    Konnax
    src/Konnax/Konnax.cpp
    ${KONNEX_SOURCES}
)

target_include_directories(Konnax PRIVATE "${CMAKE_SOURCE_DIR}/src")

target_link_libraries(Konnax PRIVATE Konna.Kernel.shared)
target_link_options(Konnax PRIVATE -static-libgcc -static-libstdc++)
