# Dokunuslar ekran oranina gore (0-1000), cozunurluk fark etmez.
read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
x() { echo $(( $1 * W / 1000 )); }
y() { echo $(( $1 * H / 1000 )); }
tap() { adb shell input tap $(x $1) $(y $2); }
swipe() { adb shell input swipe $(x $1) $(y $2) $(x $3) $(y $4) $5; }
tap 500 500; sleep 15; shot 02-menu
tap 500 960; sleep 6; shot 03-modlar
tap 120 400; sleep 40; shot 04-oyun
swipe 130 780 130 550 4000 & sleep 3; shot 05-yurume; wait
sleep 1; shot 06-yurudu
swipe 550 600 700 600 600; sleep 2; shot 07-dondu
