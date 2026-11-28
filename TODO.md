# Elvégzendő feladatok

A 2026-11-28-i kódátnézés alapján. A pontok hatás szerint vannak rendezve: az 1–5. a legfontosabb.

## Játékmenet és jelenetkezelés

- [ ] **1. A játék közben megnyitott Beállításokból a „Vissza” / „Mentés” újraindítja a pályát**
  - Hol: `Assets/Scripts/UI/NavigationController.cs:44–49` (`Back`), `Assets/Scripts/UI/SaveButton.cs` (`Manager.Back()`)
  - Mit tapasztal a játékos: játék közben a Beállításokból visszalépve a pálya elölről indul, elvész az előrehaladás.
  - Javítás: ha a Game be van töltve, csak a Settings jelenetet kell bezárni (`SceneManager.UnloadSceneAsync("Settings")`).

- [ ] **2. Az Esc-menü és a Beállítások nem állítják meg a játékot**
  - Hol: `Assets/Scripts/UI/ShowMenu.cs:14–18`, `NavigationController.ShowSettings`; a projektben sehol nincs `Time.timeScale`.
  - Mit tapasztal a játékos: menü vagy beállítások közben az ellenségek tovább ütnek, a lövedékek repülnek, a csapdák működnek; meg is halhat.
  - Javítás: megnyitáskor `Time.timeScale = 0`, bezáráskor (`ContinurPlay` / `Back`) `1`.

- [ ] **3. A mentett hangerő, némítás és grafikai minőség induláskor nem érvényesül**
  - Hol: `Assets/Scripts/UI/SettingsController.cs:35–38` csak betölti az adatokat; alkalmazni csak a `SetVolumeSlider.cs:34`, `SetMuteToggle.cs:33`, `SetTextureQualityDropdown.cs:26` alkalmazza, változtatáskor. A `SettingsData.Volume` alapértéke 0.
  - Mit tapasztal a játékos: újraindítás után a játék alapértéken szól és fut, a mentett beállítás csak a Settings megnyitása és módosítása után hat.
  - Javítás: induláskor (SettingsController Awake vagy RuntimeInitialize bootstrap) alkalmazni a `Volume`, `Mute` és `GraphicalQualityLevel` értékét; az alap hangerő legyen 10.

- [ ] **4. A hangerő és a némítás egy véletlenszerű AudioSource-ra hat**
  - Hol: `Assets/Scripts/UI/SetVolumeSlider.cs:17`, `Assets/Scripts/UI/SetMuteToggle.cs:16` (`FindAnyObjectByType<AudioSource>()`)
  - Mit tapasztal a játékos: a Game fölött megnyitott Beállításokban a csúszka egy csapda- vagy ellenséghangot állíthat a zene helyett.
  - Javítás: `AudioListener.volume` / `AudioListener.pause`, vagy a „BackgroundMusic” címkéjű objektum AudioSource-a.

- [ ] **5. A teleporter bármilyen colliderre elsül**
  - Hol: `Assets/Scripts/Game/Teleporter.cs:13`
  - Mit tapasztal a játékos: ha egy ellenség (Zorwi, Gazor) vagy egy leeső kő belép, Dizovul átteleportál, és megjelenik a 2. pálya képe, akár többször is.
  - Javítás: `if (!otherObject.CompareTag("Player")) return;`, egyszeri elsülés, és a stringes `StartCoroutine("ShowPicture")` helyett `StartCoroutine(ShowPicture())`.

- [ ] **6. Halálkor az egész pálya elölről indul (nincs mentési pont)**
  - Hol: `Assets/Scripts/Game/DizovulMovement.cs:548` (`RestartAfterDelay`: `LoadScene(buildIndex)`)
  - Mit tapasztal a játékos: a 2. pályán vagy Muccer előtt meghalva a legelejéről kell kezdenie.
  - Javítás: egyszerű checkpoint (statikus utolsó pozíció, amelyet a teleport és néhány trigger-pont állít be; újraindításkor oda kerül Dizovul).

- [ ] **7. A töltőképernyő gyakorlatilag nem látszik**
  - Hol: `Assets/Scripts/UI/NavigationController.cs:8–9` (`StartGame`)
  - Mit tapasztal a játékos: a Loading1 csak felvillan vagy meg sem jelenik, mert a Game azonnal felülírja.
  - Javítás: előbb a Loading1, onnan aszinkron a Game (`allowSceneActivation`), vagy a Loading1 egy scriptje indítsa a Game-et.

- [ ] **8. A FallStones csapda nem sebez, és null-ellenőrzés nélküli**
  - Hol: `Assets/Scripts/Game/FallStones.cs:8–12`
  - Mit tapasztal a játékos: a kő leesik, de ha eltalálja, nem történik semmi. NullReference-t dob, ha a Player-collider egy gyerekobjektumon van.
  - Javítás: `GetComponentInParent<DizovulMovement>()`, null-ellenőrzés, ütközés-alapú sebzés a kőre.

- [ ] **9. A CanvasController null-ellenőrzés nélkül keresi a kezdő üzenetet**
  - Hol: `Assets/Scripts/HUD/CanvasController.cs:9–14` (`GameObject.Find("StartInfoCanvasDialog")`)
  - Mit tapasztal a játékos: ha az objektumot átnevezik vagy inaktív, 5 másodperc múlva hiba, és a kezdő üzenet nem tűnik el.
  - Javítás: Inspectorban beállított hivatkozás vagy null-ellenőrzés.

- [ ] **10. Az Esc-menü bárhol megnyitható**
  - Hol: `Assets/Scripts/UI/ShowMenu.cs:14`
  - Mit tapasztal a játékos: a Settings fölött, illetve a halál- vagy győzelmi kép alatt is megnyílik, egymásra rakódó menük és „Continue” gomb jelennek meg ott, ahol a játék már véget ért.
  - Javítás: ne nyíljon meg, ha a Settings be van töltve, vagy ha Dizovul `IsDead` / `HasWon`.

## Kisebbek

- [ ] `Assets/Scripts/Game/DifficultySettings.cs:22–26`: a `Current` minden lekérdezéskor újraolvassa a PlayerPrefs JSON-t; elég induláskor egyszer.
- [ ] `Assets/HideCursor.cs` a `CursorVisibility` mellett felesleges (nem ütközik vele, törölhető).
- [ ] Győzelem után ellenőrizni, hogy a Win képen van-e működő „Menü” / „Kilépés” gomb.

## Teendők a Unity Editorban és a projektben

- [ ] `Assets/Wispy Sky/Materials/WispySkyboxMobileMat` kijelölése, majd **Tools › Dizovul › Kijelölt assetek újramentése** (Material version 5 → aktuális).
- [ ] Dizovul `DizovulMovement` komponensén a **Life Slider** mezőbe a „Life” objektumot húzni (enélkül is megtalálja név alapján).
- [ ] Újrabuildelni, és ellenőrizni, hogy eltűntek-e a shader-, Read/Write- és „Pre-baked collision” figyelmeztetések; ha néhány meshre maradt, azokat is beállítani.
- [ ] Kipróbálni: Gazor és Muccer ütése sebez-e; a kurzor látszik-e a Menu-ben, a Settingsben és az Esc-menüben, játék közben pedig nem.
- [ ] Poligonszám csökkentése: `Models/Haz.fbx` (≈289 ezer háromszög, a 825 MB-ból ≈800 MB beágyazott textúra → újraexportálás „Embed Media” nélkül, decimálás), `Environment/Bridge/Bridge_02.FBX` (≈198 ezer), Dizovul (`Dizovul_Blender.fbx`, ≈76 ezer).
- [ ] LOD Group-ok a nagy modellekre (a Game jelenetben jelenleg egy sincs).
- [ ] A maradék nem használt assetek (≈4,75 GB: a csomagok nem használt textúrái, a mintajelenetek, a saját mappák nem használt prefabjai és képei) áthelyezése a mentésmappába.
- [ ] Külön mentés készítése a git által kizárt mappákról (`Assets/Characters`, `Assets/Models`, `Assets/Environment`, `Wispy Sky`, `Rocks and Boulders 2`, `Toby Fredson`, `Free_SpeedTrees`, `Ground textures pack`). Ezek nincsenek a GitHubon, így pl. a `DizovulAC.controller` és a modellek import-beállításai sem.

## Ma kijavítva (2026-11-28)

- [x] Build-hiba: TMP shader include (`TMP_SDF-Mobile-2-Pass.shader` és az SSD shaderek → `../Resources/Shaders/...`), a `TextMesh Pro/Examples & Extras` mentésbe helyezve.
- [x] Gazor és Muccer ütése sebez (a függő sebzés nem törlődik a támadás elindulása előtt).
- [x] Életcsík: saját `lifeSlider` mező, a „Life” Slider név szerinti keresése.
- [x] Győzelem után már nem halhat meg Dizovul (`Kill`).
- [x] Muccer varázslövedékének anyagpéldánya felszabadul (nincs memóriaszivárgás).
- [x] `FruitOfKnowledge` OnGUI: a GUIStyle egyszer jön létre.
- [x] `SetMuteToggle` / `SetVolumeSlider`: null-ellenőrzés és helyes listener-leiratkozás.
- [x] A Q-s gurulás kivéve a játékból.
- [x] Kurzor: új `CursorVisibility` (látszik a Menu-ben, a Settingsben, az Esc-menüben, a halál- és győzelmi képnél).
- [x] Figyelmeztetések: elavult shader pragma, a fű textúra Read/Write, pre-baked collision 34 modellen, új menüpont a régi assetek újramentéséhez.
