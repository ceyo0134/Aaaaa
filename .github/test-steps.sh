tap() { read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))"); adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
tap 500 500; sleep 20; shot 02-menu
