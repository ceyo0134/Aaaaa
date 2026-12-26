read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
tap() { adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
swipe() { adb shell input swipe $(($1*W/1000)) $(($2*H/1000)) $(($3*W/1000)) $(($4*H/1000)) $5; }
key() { adb shell input keyevent $1; }
F5=135; F6=136; F7=137
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }
tap 500 500; sleep 20; shot 02-menu
tap $(( 1000 - 128*1000/W48 )) 950; sleep 4; shot 03-menumenu
tap 500 567; sleep 4; shot 04-credits
tap 40 960; sleep 3; tap 500 367; sleep 4; shot 05-ayarlar
tap 500 960; sleep 3; tap 500 960; sleep 3
tap 500 950; sleep 5; shot 06-bolumler
tap $(cx -246) 390; sleep 60; shot 07-oyun
swipe 130 780 130 550 3000 & sleep 2; shot 08-yurume; wait
key $F6; sleep 1; shot 09-esya-var
tap 900 495; sleep 1; shot 10-esya-kullanildi
key $F6; key $F6; sleep 1; tap 975 44; sleep 1; key $F7; shot 11-yuva5
key $F5; sleep 2; shot 12-defter-onu
tap 900 800; sleep 1; shot 13-defter1
key $F5; sleep 2; tap 900 800; sleep 1; shot 14-spoop; sleep 5; key $F7; for t in 1 2 3 4; do shot 15-salla$t; done
swipe 590 800 591 800 2000 & sleep 1; shot 16-ayna; wait
sleep 25; shot 17-oldu
tap 500 950; sleep 5; tap $(cx -246) 390; sleep 30
for n in 1 2 3 4 5 6 7; do
  key 138; sleep 30; shot 2$n-a
  key $F5; sleep 2; tap 900 800; sleep 1; key $F5; sleep 2; tap 900 800; sleep 1; shot 2$n-b
done
key 139; sleep 2; shot 30-final; sleep 6; key $F7; shot 31-final2
tap 696 270; sleep 3; shot 32-durdur; tap 395 700; sleep 8; shot 33-cikis
