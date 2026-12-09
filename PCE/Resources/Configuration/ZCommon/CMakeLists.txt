# Copyright (c) 2023 Intel Corporation.
# SPDX-License-Identifier: Apache-2.0

cmake_minimum_required(VERSION 3.20.0)


add_compile_definitions(FW_VERSION="${PRJCT_VER}")
add_compile_definitions(FW_NAME="${PRJCT_NAME}")

set(CMAKE_CXX_STANDARD 14)
set(CMAKE_CXX_STANDARD_REQUIRED ON)   # Ensure at least this version
set(CMAKE_CXX_EXTENSIONS OFF)         # Use standard compliance, no compiler extensions

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_C_EXTENSIONS OFF)

set(ZEPHYR_BASE $ENV{ZEPHYR_BASE})

set(ZEPHYR_VERSION_FILE "${ZEPHYR_BASE}/VERSION")
file(STRINGS "${ZEPHYR_VERSION_FILE}" ZEPHYR_VERSION_CONTENTS)
foreach(line IN LISTS ZEPHYR_VERSION_CONTENTS)
    if(line MATCHES "^VERSION_MAJOR[ \t]*=[ \t]*([0-9]+)")
        set(ZEPHYR_VERSION_MAJOR "${CMAKE_MATCH_1}")
    elseif(line MATCHES "^VERSION_MINOR[ \t]*=[ \t]*([0-9]+)")
        set(ZEPHYR_VERSION_MINOR "${CMAKE_MATCH_1}")
    elseif(line MATCHES "^PATCHLEVEL[ \t]*=[ \t]*([0-9]+)")
        set(ZEPHYR_VERSION_PATCH "${CMAKE_MATCH_1}")
    elseif(line MATCHES "^VERSION_TWEAK[ \t]*=[ \t]*([0-9]+)")
        set(ZEPHYR_VERSION_TWEAK "${CMAKE_MATCH_1}")
    endif()
endforeach()

# Construct a full version string
set(ZEPHYR_VERSION_STRING
    "${ZEPHYR_VERSION_MAJOR}.${ZEPHYR_VERSION_MINOR}.${ZEPHYR_VERSION_PATCH}")
message(WARNING ">>>Detected Zephyr version:<< ${ZEPHYR_VERSION_STRING} and board: ${BOARD} >>>")


if(ZEPHYR_VERSION_STRING VERSION_GREATER_EQUAL "4.2.0")
  if(${BOARD} STREQUAL "lpc300")
    set(DTC_OVERLAY_FILE ${CMAKE_CURRENT_SOURCE_DIR}/boards/farineh/lpc300/eth_zephyr4_2.overlay)
  elseif(${BOARD} STREQUAL "lpc400")
    set(DTC_OVERLAY_FILE ${CMAKE_CURRENT_SOURCE_DIR}/boards/farineh/lpc400/eth_zephyr4_2.overlay)
  endif()
elseif(ZEPHYR_VERSION_STRING VERSION_GREATER_EQUAL "4.1.0")
  if(${BOARD} STREQUAL "lpc300")
    set(DTC_OVERLAY_FILE ${CMAKE_CURRENT_SOURCE_DIR}/boards/farineh/lpc300/eth_zephyr4_1.overlay)
  elseif(${BOARD} STREQUAL "lpc400")
    set(DTC_OVERLAY_FILE ${CMAKE_CURRENT_SOURCE_DIR}/boards/farineh/lpc400/eth_zephyr4_1.overlay)
  endif()
elseif(ZEPHYR_VERSION_STRING VERSION_LESS "4.1.0")
  if(${BOARD} STREQUAL "lpc300")
    set(DTC_OVERLAY_FILE ${CMAKE_CURRENT_SOURCE_DIR}/boards/farineh/lpc300/eth_zephyr4_1.overlay)
  elseif(${BOARD} STREQUAL "lpc400")
    set(DTC_OVERLAY_FILE ${CMAKE_CURRENT_SOURCE_DIR}/boards/farineh/lpc400/eth_zephyr4_1.overlay)
  endif()
endif()


message(WARNING ">>>>>Using overlay files =${DTC_OVERLAY_FILE} for board ${BOARD}<<<<")

find_package(Zephyr REQUIRED HINTS $ENV{ZEPHYR_BASE})

execute_process(COMMAND ${CMAKE_COMMAND} -E sleep 2)

project(LLExtension)


target_sources(app PRIVATE src/main.cpp)


# target_include_directories(app PRIVATE
# ${ZEPHYR_BASE}/include
# ${ZEPHYR_BASE}/kernel/include
# ${ZEPHYR_BASE}/arch/${ARCH}/include
# ${PROJECT_SOURCE_DIR}/include
# ${PROJECT_SOURCE_DIR}/src/SFC/common
# )

zephyr_include_directories(
${ZEPHYR_BASE}/include
${ZEPHYR_BASE}/kernel/include
${ZEPHYR_BASE}/arch/${ARCH}/include
${PROJECT_SOURCE_DIR}/include
${PROJECT_SOURCE_DIR}/src/SFC/common
)
# zephyr_include_directories(${ZEPHYR_BASE}/include) 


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
