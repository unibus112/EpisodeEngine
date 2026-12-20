add_executable(sandbox main.cpp)
target_link_libraries(sandbox PRIVATE EpisodeRuntime EpisodeImGui SDL3::SDL3)

if(EMSCRIPTEN)
  set_target_properties(sandbox PROPERTIES SUFFIX ".html")
  target_link_options(sandbox PRIVATE -sMIN_WEBGL_VERSION=2 -sMAX_WEBGL_VERSION=2)
else()
  find_package(OpenGL REQUIRED)
  target_link_libraries(sandbox PRIVATE OpenGL::GL)
endif()

if(WIN32)
  # Managed core and editor are staged next to the executable: <exe dir>/managed
  add_custom_command(TARGET sandbox POST_BUILD
    COMMAND dotnet build "${CMAKE_SOURCE_DIR}/src/EpisodeEngine.Core/EpisodeEngine.Core.csproj"
            -c Release -o "$<TARGET_FILE_DIR:sandbox>/managed"
    COMMAND dotnet build "${CMAKE_SOURCE_DIR}/src/EpisodeEngine.Editor/EpisodeEngine.Editor.csproj"
            -c Release -o "$<TARGET_FILE_DIR:sandbox>/managed"
    VERBATIM)
endif()
