Include(FetchContent)

FetchContent_Declare(
    Catch2
    GIT_REPOSITORY https://github.com/catchorg/Catch2.git
    GIT_TAG        v3.16.0
)

FetchContent_MakeAvailable(Catch2)

add_subdirectory("../Konna.Kernel" "${CMAKE_CURRENT_BINARY_DIR}/Konna.Kernel")
