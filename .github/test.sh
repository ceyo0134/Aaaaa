#!/bin/bash
# APK'yi emulatorde acar, ekran goruntusu ve kayit toplar.
mkdir -p shots
adb shell wm size 1080x2400; adb shell wm density 420; sleep 5
mkdir -p /tmp/apk && unzip -qo app.apk 'res/*' -d /tmp/apk; n=0; find /tmp/apk -path '*xxxhdpi*' -name '*.png' | while read f; do cp "$f" shots/ikon-$(basename "$f"); done
adb install -r app.apk || exit 1
adb logcat -c
adb shell monkey -p com.ceyo.lankelevurmayin -c android.intent.category.LAUNCHER 1
shot() { adb exec-out screencap -p > "shots/$1.png"; }
sleep 60; shot 01
source .github/test-steps.sh
adb logcat -d > shots/logcat.txt
