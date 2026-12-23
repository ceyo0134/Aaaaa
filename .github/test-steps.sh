# Koordinatlar 2400x1080 ekrana gore.
adb shell input tap 1200 540; sleep 15; shot 02-menu
adb shell input tap 1200 1040; sleep 6; shot 03-modlar
adb shell input tap 300 400; sleep 40; shot 04-oyun
adb shell input swipe 350 800 350 550 4000 & sleep 3; shot 05-yurume; wait
sleep 1; shot 06-yurudu
adb shell input swipe 1300 600 1700 600 600; sleep 2; shot 07-dondu
