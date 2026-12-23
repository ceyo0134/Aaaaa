# Dokunuslar ekran oranina gore (0-1000), cozunurluk fark etmez.
read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
x() { echo $(( $1 * W / 1000 )); }
y() { echo $(( $1 * H / 1000 )); }
tap() { adb shell input tap $(x $1) $(y $2); }
swipe() { adb shell input swipe $(x $1) $(y $2) $(x $3) $(y $4) $5; }
tap 500 500; sleep 20; shot 02-menu
tap 930 955; sleep 4; shot 03-menumenu
tap 500 556; sleep 4; shot 04-credits
tap 40 955; sleep 3
tap 500 955; sleep 3
tap 500 955; sleep 5; shot 05-sayfa1
tap 954 806; sleep 4; shot 06-sayfa2
tap 954 806; sleep 4; shot 07-sayfa3
tap 45 806; sleep 3; tap 45 806; sleep 3
tap 318 500; sleep 45; shot 08-oyun
swipe 130 780 130 550 4000 & sleep 3; shot 09-yurume; wait
swipe 550 600 700 600 600; sleep 2; shot 10-dondu
tap 900 495; sleep 1; tap 840 60; sleep 1; tap 900 495; sleep 1; shot 11-esya
swipe 590 800 591 800 2500 & sleep 1; shot 12-ayna; wait
tap 745 800; sleep 1
swipe 130 780 130 550 4000 & sleep 3; shot 13-kosma; wait
tap 700 270; sleep 3; shot 14-duraklat
tap 335 630; sleep 25; shot 15-cikis
