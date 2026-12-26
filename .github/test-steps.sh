read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
tap() { adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
swipe() { adb shell input swipe $(($1*W/1000)) $(($2*H/1000)) $(($3*W/1000)) $(($4*H/1000)) $5; }
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }
tap 500 500; sleep 20; shot 02-menu
tap 500 920; sleep 6; shot 03-sayfa1
tap $(cx -310) 398; sleep 45; shot 09-oyun
swipe 130 780 130 550 3000 & sleep 2; shot 10-yurume; wait
adb shell input keyevent 136; sleep 1; shot 11-esya-var
tap 900 495; sleep 1; shot 12-esya-kullanildi
adb shell input keyevent 135; sleep 2; shot 13-defter-onu
tap 900 800; sleep 6; shot 14-matematik
