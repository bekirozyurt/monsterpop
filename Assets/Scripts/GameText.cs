using UnityEngine;

// Each Android package has its own PlayerPrefs store. Keep language separate
// from the board so changing it never writes or replaces a saved game.
public static class GameText
{
    const string Key="ui.language";
    public static bool English { get; private set; }

    public static void LoadPreference()
    {
        English=PlayerPrefs.GetString(Key,"tr")=="en";
    }

    public static void Select(bool english)
    {
        English=english;
        PlayerPrefs.SetString(Key,english?"en":"tr");
        PlayerPrefs.Save();
    }

    static string Pick(string tr,string en)=>English?en:tr;

    public static string Settings=>Pick("Ayarlar", "Settings");
    public static string Language=>Pick("Dil", "Language");
    public static string Level=>Pick("BÖLÜM ", "LEVEL ");
    public static string LevelName=>Pick("Bölüm ", "Level ");
    public static string Moves=>Pick("HAMLE", "MOVES");
    public static string Sunny=>Pick("Güneşli Kıyı", "Sunny Shore");
    public static string Flower=>Pick("Çiçek Vadisi", "Flower Valley");
    public static string Star=>Pick("Yıldız Zirvesi", "Star Peak");
    public static string IceHint=>Pick("Buzun yanında eşleştir", "Match next to the ice");
    public static string EmberHint=>Pick("Ember 50 puan kazandırır!", "Ember is worth 50 points!");
    public static string MatchHint=>Pick("Üç aynı canavarı yan yana getir", "Line up three matching monsters");
    public static string Hint=>Pick("İpucu", "Hint");
    public static string Ice=>Pick("Buz  ", "Ice  ");
    public static string PointsHeading=>Pick("CANAVAR PUANLARI", "MONSTER POINTS");
    public static string FirstHint=>Pick("Mavi Frost’u bir kutu aşağı kaydır", "Slide blue Frost down one space");
    public static string SwapHint=>Pick("Sarı kutuları birbiriyle değiştir", "Swap the two yellow tiles");
    public static string OneSpace=>Pick("Yalnızca bir kutu kaydır", "Move one space at a time");
    public static string Direction=>Pick("Yatay veya dikey kaydır", "Swipe horizontally or vertically");
    public static string Deselected=>Pick("Seçim kaldırıldı", "Selection cleared");
    public static string NoMatch=>Pick("Eşleşme yok, hamle korundu", "No match. You kept your move.");
    public static string Chain=>Pick("    Zincir ×", "    Combo ×");
    public static string Shuffled=>Pick("Yeni hamle için karıştırıldı", "Board shuffled for new moves");
    public static string Pops=>Pick(" patlama", " pops");
    public static string Points=>Pick(" puan", " points");
    public static string Resume=>Pick("Devam et", "Resume");
    public static string Levels=>Pick("Bölümler", "Levels");
    public static string Restart=>Pick("Yeniden başlat", "Restart");
    public static string SoundOn=>Pick("Ses açık", "Sound on");
    public static string SoundOff=>Pick("Ses kapalı", "Sound off");
    public static string VoicesOn=>Pick("Canavar sesi açık", "Voices on");
    public static string VoicesOff=>Pick("Canavar sesi kapalı", "Voices off");
    public static string How=>Pick("Nasıl oynanır?", "How to play");
    public static string Back=>Pick("Geri", "Back");
    public static string SwapHelp=>Pick("Bir canavarı komşu kutuya kaydır veya\niki komşu kutuya sırayla dokun.", "Slide a monster to the next tile or\ntap two adjacent tiles in turn.");
    public static string MatchHelp=>Pick("Yatay ya da dikey üçlüler patlar. Beşli\ntüm sırayı temizler. Zincirler ×2 ve ×3\npuan verir. Buzun üstünde veya\nhemen yanında eşleştirerek buzu kır.", "Match three across or down to pop them.\nFive clears the whole line. Combos score\n×2 or ×3. Match on or next to ice\nto break it.");
    public static string Credits=>Pick("Monster Pop   ·   Model künyesi", "Monster Pop   ·   Model credits");
    public static string Attribution=>Pick("Ultimate Monsters Pack  •  Quaternius\nCC BY 4.0  ·  İskelet, renk, animasyon ve\nportreler uyarlanmıştır.", "Ultimate Monsters Pack  •  Quaternius\nCC BY 4.0  ·  Adapted rigs, colors,\nanimations and portraits.");
    public static string Source=>Pick("Model kaynağı", "Model source");
    public static string License=>Pick("Lisans", "License");
    public static string Complete=>Pick("Tüm bölümler bitti!", "All levels complete!");
    public static string Won=>Pick("Bölüm tamamlandı!", "Level complete!");
    public static string Lost=>Pick("Hamleler bitti", "Out of moves");
    public static string Best=>Pick("En iyi puan   ", "Best score   ");
    public static string Missing=>Pick("{0} eksik   {1}", "{0} left to collect   {1}");
    public static string IceLeft=>Pick("Kalan buz   ", "Ice left   ");
    public static string PointsLeft=>Pick("Kalan puan   ", "Points needed   ");
    public static string Next=>Pick("Sonraki bölüm", "Next level");
    public static string Replay=>Pick("Tekrar oyna", "Play again");
    public static string RestartPrompt=>Pick("Yeniden başlatılsın mı?", "Restart this level?");
    public static string SwitchPrompt=>Pick("{0}. bölüme geçilsin mi?", "Switch to level {0}?");
    public static string ResetWarning=>Pick("Bu turdaki ilerlemen sıfırlanacak.", "You’ll lose progress in this round.");
    public static string Yes=>Pick("Evet", "Yes");
    public static string Cancel=>Pick("Vazgeç", "Cancel");
}
