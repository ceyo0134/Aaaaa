# Dokunuslar ekran oranina gore (0-1000), cozunurluk fark etmez.
read W H < <(python3 -c "import struct;d=open('shots/01.png','rb').read(24);print(*struct.unpack('>II',d[16:24]))")
echo "ekran $W x $H"
x() { echo $(( $1 * W / 1000 )); }
y() { echo $(( $1 * H / 1000 )); }
tap() { adb shell input tap $(x $1) $(y $2); }
swipe() { adb shell input swipe $(x $1) $(y $2) $(x $3) $(y $4) $5; }
key() { adb shell input keyevent $1; }
F5=135; F6=136
tap 500 500; sleep 20; shot 02-menu
W48=$((W*480/H)); cx() { echo $(( 500 + $1 * 1000 / W48 )); }   # 480 yukseklikte merkeze gore x
tap 188 848; sleep 4; shot 03-menumenu
tap 500 567; sleep 4; shot 04-credits
tap 50 960; sleep 3; shot 04b-credits-geri; tap 500 960; sleep 3
tap $(cx -250) 400; sleep 5; shot 05-sayfa1
tap $(cx 340) 802; sleep 4; shot 06-sayfa2
tap $(cx 340) 802; sleep 4; shot 07-sayfa3
tap 60 960; sleep 3; shot 08-geri
tap $(cx -250) 400; sleep 4
tap $(cx -190) 445; sleep 45; shot 09-oyun
swipe 130 780 130 550 3000 & sleep 2; shot 10-yurume; wait
key $F6; sleep 1; shot 11-esya-var
tap 900 495; sleep 1; shot 12-esya-kullanildi
key $F5; sleep 2; shot 13-defter-onu
tap 900 800; sleep 6; shot 14-matematik
for q in 1 2 3; do tap 729 398; sleep 1; [ $q = 1 ] && shot 15-cevap; tap 729 738; sleep 5; done
sleep 8; shot 16-ders-bitti
key $F5; sleep 2; tap 900 800; sleep 6
for q in 1 2 3; do tap 729 398; sleep 1; tap 729 738; sleep 5; done
sleep 8; shot 17-kovalamaca
swipe 590 800 591 800 2000 & sleep 1; shot 18-ayna; wait
sleep 20; shot 19-sonra
