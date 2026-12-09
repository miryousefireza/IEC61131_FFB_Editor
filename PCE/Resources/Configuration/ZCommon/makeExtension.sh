#!/bin/bash

source $HOME/workspace/zephyrproject/.venv/bin/activate
west build $HOME/workspace/zephyrproject/$1 --build-dir $HOME/workspace/zephyrproject/$1/build/lpc300
deactivate


