# Monster Pop · Android test sürümü

Unity 6000.6.7f1 · Android 8.0 ve üzeri · ARM64 · OpenGL ES 3 · Türkçe ve İngilizce

## 0.1.4 · Türkçe ve İngilizce

Sağ üstteki duraklatma düğmesiyle Ayarlar menüsünü aç. Dil satırında Türkçe veya English seç. Altın renkli düğme etkin dili gösterir. Bölüm sonucu açıkken alttaki dil satırını da kullanabilirsin. İlk dil Türkçedir. Oyun tercihi kendi kayıtlarında saklar ve dil değişikliğini mevcut bölümü yeniden başlatmadan uygular.

Open Settings with the pause button in the top right. Select English or Türkçe under Language. The gold button shows the current language. You can also switch languages on the results screen. Each game remembers its own preference.

Oyun metinleri `Assets/Scripts/GameText.cs` içinde iki dilde birlikte tutulur.

## 0.1.3 güncellemesi

Android ana ekranındaki simge Frost oldu. Kaynak çizim ve Android katmanları `Assets/Branding` içinde, üretim bilgileri `Tools/Icon.md` dosyasında.

Altı canavarın her biri sırayla iki kısa tepki verir. Puan satırında aynı canavara iki kez dokunarak ikisini de dinleyebilirsin. Sesler daha alçak ve yumuşak olacak şekilde yeniden üretildi. Zincirlerin ve bölüm sonu efektinin tizleri de azaltıldı. `python3 Tools/sounds.py Patlamalar.wav Sesler.wav` komutu efektleri ve iki dinleme örneğini oluşturur.

## 0.1.2 güncellemesi

Pip, Miso, Sprout, Frost, Ember ve Boo için altı ayrı kısa karakter sesi eklendi. Puan satırındaki canavara dokunarak sesini dinleyebilirsin. Duraklatma menüsündeki “Canavar sesi” seçeneği sadece bu sesleri kapatır. Genel ses seçeneği tüm sesleri yönetir.

Her patlamada aynı tür bir kez ses verir. Aynı anda birkaç tür eşleşirse en fazla iki ses, kısa bir arayla çalınır. Beşli etkisiyle temizlenen ve kendi üçlüsü olmayan türler ek ses çıkarmaz. Özel sesler ve efektler cihazda saklanan özgün, sentetik kayıtlardır.

## 0.1.1 güncellemesi

Sürükleme, parmak kutu genişliğinin %22’sini geçtiğinde ve yatay veya dikey yön belirginleştiğinde başlar. Uzak bir kutuya kadar çekmek yine tek komşuyla takas yapar. Tam çapraz sürükleme ve tahta dışına doğru yapılan hamleler geçersizdir.

Patlamalardaki yeşil artı sayısı, o anda kazanılan toplam puanı gösterir. Zincirlerde ses adım adım yükselir. `Tools/sounds.py` oyundaki 13 özgün ses efektini ve 6 canavar sesini yeniden üretir. Proje kökünden `python3 Tools/sounds.py` komutuyla çalıştırılabilir.

## Oyuna başlarken

İlk tahtada ikinci satırdaki mavi Frost’u bir kutu aşağı sürükle. İki komşuya sırayla dokunarak da oynayabilirsin. Aynı türden en az üç canavar yatay veya dikey dizildiğinde patlar. Beşli eşleşme tüm satırı veya sütunu temizler. Tek takastan doğan zincirler fazladan hamle harcamaz.

Sol üstteki ızgara bölüm seçimini açar. Sağ üstten oyunu duraklatabilir, sesi kapatabilir ve oyun kurallarını görebilirsin. Açılan bölümler, en yüksek puanlar ve mevcut oyun telefonda saklanır. Uygulama verilerini temizlemek bu ilerlemeyi siler.

## Unity projesi

Unity Hub’da bu klasörü aç. Android Build Support, SDK, NDK ve OpenJDK gereklidir. `Assets/Scenes/MonsterPop.unity` sahnesinde Play'e bas. Sahne başlangıçta boştur. `MonsterPop.Launch` çalışma anında arayüzü, kameraları ve karakterleri kurar. Dikey Game görünümü kullan. Kural denetimleri için **Monster Pop → Check rules** menüsünü çalıştır.

- `Assets/Scripts/PopBoard.cs` takas, zincir, puan, ipucu ve karıştırmayı yönetir.
- `Assets/Resources/Seviyeler.csv` 30 bölümün oyunda kullanılan verisidir. Kadro sırası Pip, Miso, Sprout, Frost, Ember ve Boo olmalıdır. A1 sol üst kutudur.
- `Assets/Resources/Models` ve `Assets/Art` altı karakterin modellerini, materyalini ve animasyonlarını içerir. Tek bir kamera bunları ortak bir dokuya çizer. Kutular kendi karakterlerinin canlı görüntüsünü bu dokudan alır.
- `Assets/Editor/PopBuild.cs` Android ayarlarını yapar ve Gradle projesini üst klasördeki `Builds/Android` dizinine aktarır.

## Tekrar derleme

Proje kökünde macOS terminalinden çalıştır. Gradle 9.4.1 ile test edildi. Unity editöründe doğrudan APK üretmek için Android Build Profiles içindeki Export Project seçimini kaldır.

```sh
UNITY_HOME=/Applications/Unity/Hub/Editor/6000.6.7f1
"$UNITY_HOME/Unity.app/Contents/MacOS/Unity" -batchmode -nographics -quit -buildTarget Android -projectPath "$PWD" -executeMethod PopBuild.Export -logFile "$PWD/Export.log"
cd ../Builds/Android
JAVA_HOME="$UNITY_HOME/PlaybackEngines/AndroidPlayer/OpenJDK" gradle :launcher:assembleDebug
```

Çıktı `launcher/build/outputs/apk/debug/launcher-debug.apk`. Bu sürüm yerel Android test anahtarıyla imzalanır. Mağaza yayını için ayrı bir sürüm anahtarı gerekir.

## Künye

[Ultimate Monsters Pack](https://sketchfab.com/3d-models/ultimate-monsters-pack-fd72e114d119488da71fe3a16f216c4f) · [Quaternius](https://sketchfab.com/quaternius) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Monster Drop projesindeki iskelet, animasyon döngüsü, renk, göz geometrisi ve portre uyarlamaları kullanıldı. Monster Pop için karakterler yeniden ölçeklendi ve ortak kamera ile tahtaya yerleştirildi. Ada görselleri, simgeler ve materyaller aynı yerel projeden alındı. Liberation Sans yazı tipinin lisansı `Assets/Resources/LiberationSans - OFL.txt` dosyasındadır.
