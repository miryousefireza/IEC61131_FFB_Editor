#!/bin/sh
ftp -n 192.168.100.57 <<END_SCRIPT
user b Aa@123456
binary
put /home/mostafa/workspace/MakeExtension/build/$1/zephyr/LLExtension.llext farineh/DPU-010201-202605051520/ext/SFCTest.llext
quit
END_SCRIPT
 
