read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
tap() { adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
swipe() { adb shell input swipe $(($1*W/1000)) $(($2*H/1000)) $(($3*W/1000)) $(($4*H/1000)) $5; }
key() { adb shell input keyevent $1; }
F5=135; F6=136; F7=137
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }
tap 500 500; sleep 20; shot 02-menu
tap $(( 1000 - 150*1000/W48 )) 850; sleep 4; shot 03-menumenu
tap 500 567; sleep 4; shot 04-credits
tap $(( 54*1000/W48 )) 690; sleep 3; tap 500 960; sleep 3; shot 05-menu
tap $(cx 238) 685; sleep 5; shot 06-bolumler; tap $(cx 380) 890; sleep 3; shot 06b-sayfa2; tap $(cx 380) 890; sleep 3; shot 06c-sayfa3; tap $(cx -375) 890; sleep 2; tap $(cx -375) 890; sleep 3
tap $(( 115*1000/W48 )) 365; sleep 60; shot 07-oyun
key $F7; sleep 1
swipe 155 684 155 480 3000; sleep 1; key $F7; sleep 1; shot 08a-ileri
swipe 155 684 190 640 3000; sleep 1; key $F7; sleep 1; shot 08d-capraz
swipe 600 400 850 400 1500; sleep 1; key $F7; sleep 1; shot 08b-sag
swipe 780 300 420 300 1500; sleep 1; key $F7; sleep 1; shot 08c-sol
swipe 780 300 560 300 1200; sleep 1; key $F7; sleep 1
( adb shell input swipe $((745*W/1000)) $((800*H/1000)) $((746*W/1000)) $((800*H/1000)) 1500 ) & sleep 0.7; shot 08e-kosma; wait
key $F6; sleep 1; shot 09-esya-var
tap 900 495; sleep 1; shot 10-esya-kullanildi
key $F6; key $F6; sleep 1; tap 975 44; sleep 1; key $F7; shot 11-yuva3
key $F5; sleep 2; shot 12-defter-onu
tap 900 800; sleep 1; shot 13-defter1
key $F5; sleep 2; tap 900 800; sleep 1; key $F5; sleep 2; tap 900 800; sleep 1; shot 14-spoop; sleep 5; key $F7; for t in 1 2 3 4; do shot 15-salla$t; done
swipe 590 800 591 800 2000 & sleep 1; shot 16-ayna; wait

tap $(( 1000 - 290*1000/W48 )) 71; sleep 3; shot 17-durdur; tap 670 700; sleep 4; key $F7
swipe 155 684 155 480 2000; sleep 1; key $F7; sleep 1; shot 18-devam

for b in easy jan kolayjan oglum teori; do key 138; sleep 30; shot 20-$b; key $F7; swipe 155 684 155 480 2000; sleep 1; shot 21-$b-yuru; done
