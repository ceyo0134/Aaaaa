read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
tap() { adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
swipe() { adb shell input swipe $(($1*W/1000)) $(($2*H/1000)) $(($3*W/1000)) $(($4*H/1000)) $5; }
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }
tap 500 500; sleep 20; shot 02-menu
tap 867 950; sleep 4; shot 03-menumenu
tap 500 567; sleep 4; shot 04-credits
tap 50 960; sleep 3; tap 500 960; sleep 3
tap 500 950; sleep 5; shot 05-sayfa1
tap 175 545; sleep 100; shot 09-oyun
swipe 130 780 130 550 3000 & sleep 2; shot 10-yurume; wait
adb shell input keyevent 136; sleep 1; shot 11-esya-var
tap 900 495; sleep 2; shot 12-esya-kullanildi
adb shell input keyevent 135; sleep 3; shot 13-defter-onu
tap 900 800; sleep 8; shot 14-matematik
for q in 1 2 3; do tap 729 398; sleep 1; [ $q = 1 ] && shot 15-cevap; tap 729 738; sleep 6; done
sleep 10; shot 16-ders-bitti
adb shell input keyevent 135; sleep 3; tap 900 800; sleep 8
for q in 1 2 3; do tap 729 398; sleep 1; tap 729 738; sleep 6; done
sleep 10; shot 17-kovalamaca
swipe 590 800 591 800 2000 & sleep 1; shot 18-ayna; wait
sleep 20; shot 19-sonra
