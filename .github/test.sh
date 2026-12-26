#!/bin/bash
# APK'yi emulatorde acar, ekran goruntusu ve kayit toplar.
mkdir -p shots
adb shell wm size 1080x2400; adb shell wm density 420; sleep 5
mkdir -p /tmp/apk && unzip -qo app.apk 'res/*' -d /tmp/apk
find /tmp/apk -type f -size +8k \( -name '*.png' -o -name '*.webp' \) | head -8 | while read f; do cp "$f" "shots/ikon-$(basename "$f")"; done
adb install -r app.apk || exit 1
adb logcat -c
adb shell am start -n com.ceyo.kolacikolata/com.unity3d.player.UnityPlayerActivity --ez ceyotest true
shot() { adb exec-out screencap -p > "shots/$1.png"; }
sleep 60; shot 01
P=com.ceyo.kolacikolata
dondu() { ! adb logcat -d | grep -q "Unity   : MemoryManager"; }
if dondu; then
  echo "ILK ACILIS DONDU"; adb root; sleep 5
  adb shell "debuggerd -b \$(pidof $P)" > shots/yigin1.txt 2>&1
  adb logcat -d > shots/logcat-ilk.txt
  adb shell am force-stop $P; sleep 3; adb logcat -c
  adb shell am start -n com.ceyo.kolacikolata/com.unity3d.player.UnityPlayerActivity --ez ceyotest true; sleep 75; shot 01
  if dondu; then echo "IKINCI ACILIS DA DONDU"; adb shell "debuggerd -b \$(pidof $P)" > shots/yigin2.txt 2>&1; adb logcat -d > shots/logcat.txt; exit 0; fi
fi
source .github/test-steps.sh
adb logcat -d > shots/logcat.txt; exit 0
adb logcat -d > shots/logcat.txt
