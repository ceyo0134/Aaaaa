# Dokunuslar ekran oranina gore (0-1000), cozunurluk fark etmez.
read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
x() { echo $(( $1 * W / 1000 )); }
y() { echo $(( $1 * H / 1000 )); }
tap() { adb shell input tap $(x $1) $(y $2); }
swipe() { adb shell input swipe $(x $1) $(y $2) $(x $3) $(y $4) $5; }
key() { adb shell input keyevent $1; }
F5=135; F6=136
key() { adb shell input keyevent $1; }
F5=135; F6=136
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }
tap 500 500; sleep 20; shot 02-menu
tap 930 950; sleep 4; shot 03-menumenu
tap 500 567; sleep 4; shot 04-credits
tap 950 904; sleep 4; shot 05-credits2
tap 500 470; sleep 12; shot 06-link; key 4; sleep 2
adb shell am start -n com.ceyo.needion/com.unity3d.player.UnityPlayerActivity --ez ceyotest true; sleep 5; shot 07-geri-dondu
tap 40 87; sleep 4
tap 500 950; sleep 4
tap 500 950; sleep 4; shot 08-sayfa1
tap 960 835; sleep 4; shot 09-sayfa2
tap $(cx 381) 835; sleep 4; shot 10-sayfa3
tap 50 960; sleep 3; tap 500 950; sleep 4
tap $(cx -190) 640; sleep 40; shot 11-oyun
swipe 130 780 130 550 3000 & sleep 2; shot 12-yurume; wait
key $F6; sleep 1; shot 13-esya-var
tap 900 495; sleep 1; shot 14-esya-kullanildi
key $F6; key $F6; sleep 1; tap 978 40; sleep 1; key 137; shot 15-yuva5
key $F5; sleep 2; shot 16-defter-onu
tap 900 800; sleep 2; shot 17-defter1
for q in 2 3; do key $F5; sleep 2; tap 900 800; sleep 2; done
sleep 6; key 137; sleep 2; key 137; shot 18-kovalamaca
swipe 590 800 591 800 2000 & sleep 1; shot 19-ayna; wait
for k in 1 2 3 4 5 6; do key 137; sleep 5; done; shot 20-sonra
sleep 30; key 137; shot 21-sonra2
