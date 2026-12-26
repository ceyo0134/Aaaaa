read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
tap() { adb shell input tap $(($1*W/1000)) $(($2*H/1000)); }
swipe() { adb shell input swipe $(($1*W/1000)) $(($2*H/1000)) $(($3*W/1000)) $(($4*H/1000)) $5; }
key() { adb shell input keyevent $1; }
F5=135; F6=136; F7=137; F8=138; F9=139; F10=140; F11=141; F12=142
U=$((W*480/H))
# sagdan/soldan birim, alttan birim (480 yukseklik)
R() { echo "$((1000-$1*1000/U)) $((1000-$2*1000/480))"; }
L() { echo "$(($1*1000/U)) $((1000-$2*1000/480))"; }
# kontrol paketi 640 genislikte
G() { python3 -c "print(round(1000-$1*1000/640), round(1000-$2*1000/(640*$H/$W)))"; }
slot() { python3 -c "
U=$U; s=max(1,min(1.42,(U-260)/334)); print(round(500+(279+36.7*$1-426)*s*1000/U), round(1000-(10+20*s)*1000/480))"; }
P=com.ceyo.gamerfguy
tap $(R 128 24); sleep 4; shot 02-menumenu
tap 500 567; sleep 4; shot 03-credits
tap $(L 43 22); sleep 3; tap 500 367; sleep 4; shot 04-ayarlar
tap 270 367; sleep 4; shot 05-kontroller
adb shell am force-stop $P; sleep 2
adb shell am start -n $P/com.unity3d.player.UnityPlayerActivity --ez ceyotest true; sleep 45
tap 500 950; sleep 4; shot 06-bolumler
tap 200 225; sleep 50; shot 07-oyun; key $F7; sleep 1
swipe $(G 540 90) $(G 540 150) 3000; sleep 1; key $F7; sleep 1; shot 08-ileri
swipe 600 400 780 400 1500; sleep 1; key $F7; sleep 1; shot 09-sag
swipe 780 300 420 300 1500; sleep 1; key $F7; sleep 1; shot 10-sol
swipe 600 300 600 450 1200; sleep 1; key $F7; sleep 1; shot 11-asagi
swipe 600 450 600 300 1200; sleep 1; key $F7; sleep 1
for k in 1 2 3 4 5 6 7 8 9; do key $F6; sleep 0.5; done; shot 12-dolu
for k in 0 4 8 2; do tap $(slot $k); sleep 1; key $F7; sleep 1; shot 13-yuva$k; done
tap $(slot 0); sleep 1; tap $(G 58 158); sleep 1; shot 14-kola; key $F7
tap $(slot 3); sleep 1; tap $(G 58 158); sleep 2; shot 15-kalkan; key $F7
key 132; sleep 2; shot 15b-selam1; sleep 0.4; shot 15c-selam2; key 132; sleep 2; shot 15d-kapi
key $F5; sleep 2; shot 16-defter; tap 500 500; sleep 2; key $F7; shot 17-dokunarak
key $F5; sleep 2; tap $(G 58 70); sleep 2; shot 18-kovalamaca; key $F7; sleep 4; shot 19-kovalamaca2
key $F10; sleep 2; shot 20-balderson; key $F7; tap 500 500; sleep 2; key $F7; shot 21-kurtuldu
key $F12; sleep 1; for k in 1 2 3 4; do tap 500 400; sleep 1; done; shot 22-ip; for k in 1 2 3 4 5 6 7 8; do tap 500 400; sleep 1; done
python3 -c "print()"; tap $(python3 -c "print(round(1000-112*1000/640), round(34*1000/(640*$H/$W)))"); sleep 3; shot 23-durdur; tap 670 600; sleep 3; shot 24-devam
key $F8; sleep 5; shot 25-atari; tap 556 215; sleep 2; shot 26-gorev; tap 500 900; sleep 2; shot 27-kapandi
tap 960 60; sleep 4; shot 28-atari-cikis; key $F7
sleep 40; shot 29-son
# patron
key 133; sleep 55; shot 30-tnacav; key $F7
key $F9; sleep 25; shot 31-patron; key $F11; sleep 25; key $F7; shot 32-patron2
key 134; sleep 2; key 134; shot 33-elde; tap 500 400; sleep 2; key 134; shot 34-firlat
for k in 1 2 3; do key $F11; sleep 5; done; shot 35-patron3; key $F7
sleep 20; shot 36-son
