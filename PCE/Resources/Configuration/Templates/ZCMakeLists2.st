
target_sources(app PRIVATE src/main.cpp)

set(CMAKE_CXX_STANDARD 14)
set(CMAKE_CXX_STANDARD_REQUIRED ON)   # Ensure at least this version
set(CMAKE_CXX_EXTENSIONS OFF)         # Use standard compliance, no compiler extensions

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_C_EXTENSIONS OFF)


target_include_directories(app PRIVATE
  ${ZEPHYR_BASE}/include
  ${ZEPHYR_BASE}/kernel/include
  ${ZEPHYR_BASE}/arch/${ARCH}/include
)

zephyr_include_directories(${PROJECT_SOURCE_DIR}/include
  C:/Resources/Configuration/ZInclude
  C:/Resources/Configuration/ZInclude/CommonFiles
  C:/Resources/Configuration/ZInclude/CommonFiles/Blocks
  C:/Resources/Configuration/ZInclude/CommonFiles/Blocks/Parameters
)

set(ext_src ${PROJECT_SOURCE_DIR}/src/mainExt.cpp)
set(ext_bin ${ZEPHYR_BINARY_DIR}/${PROJECT_NAME}.llext)
set(ext_inc ${ZEPHYR_BINARY_DIR}/include/generated/${PROJECT_NAME}.inc)

add_llext_target(${PROJECT_NAME}
  SOURCES ${ext_src}
  OUTPUT  ${ext_bin}
  # CFLAGS -I${PROJECT_SOURCE_DIR}/include
)


generate_inc_file_for_target(app ${ext_bin} ${ext_inc})

message(STATUS "PROJECT_SOURCE_DIR = ${PROJECT_SOURCE_DIR}")
