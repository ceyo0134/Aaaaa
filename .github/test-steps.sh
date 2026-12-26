read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
tap() { adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
swipe() { adb shell input swipe $(($1*W/1000)) $(($2*H/1000)) $(($3*W/1000)) $(($4*H/1000)) $5; }
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }
tap 500 500; sleep 20; shot 02-menu
tap 500 950; sleep 5; tap 175 545; sleep 100; shot 09-oyun
tap 920 44; sleep 2; shot 10-yuva2
tap 970 44; sleep 2; shot 11-yuva3
tap 870 44; sleep 2; adb shell input keyevent 136; sleep 1; shot 12-yuva1-esya
tap 920 44; sleep 2; shot 13-yuva2-secili
tap 870 44; sleep 2; shot 14-yuva1-secili
tap 900 495; sleep 2; shot 15-kullanildi
