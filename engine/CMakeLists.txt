add_library(EpisodeRuntime STATIC src/DotNetHost.cpp src/NativeScene.cpp)
target_include_directories(EpisodeRuntime PUBLIC include)
target_compile_features(EpisodeRuntime PUBLIC cxx_std_20)
