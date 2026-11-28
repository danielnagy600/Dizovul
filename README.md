# Dizovul

Harmadik személyű, 3D akció-kalandjáték Unityben, diplomamunka keretében készült. A játékos Dizovult irányítja, aki csapdákkal és démonokkal teli világon halad át.

## A játék célja és története

A játék kezdetén megjelenő üzenet szerint a feladat:

> Küzdj meg a démonokkal és juss át Xibalba elátkozott földjén, hogy megtaláld a tudás gyümölcsét.

Útközben a játékosnak csapdákat kell elkerülnie, rejtvényeket kell megfejtenie, és meg kell küzdenie a démonokkal: Zorwival, Gazorral, végül a főellenséggel, Muccerrel. A tudás gyümölcsét csak Muccer legyőzése után szerezheti meg. Az első csapdánál az igazság, a hazugság és a bölcsesség istenei három kaput őriznek, és ellentmondásos tanácsokat adnak. Csak az juthat tovább, aki kitalálja, melyik út a helyes. A második csapda rejtvénye egy prímszámra épülő titkosítás.

## Funkciók

### Játékmenet

- **Mozgás a kamerához képest:** Dizovul mindig a kamera vízszintes iránya szerint halad, és a haladás irányába fordul. A levegőben is irányítható, csak kisebb mértékben.
- **Ugrás:** a karakter csak a talajon állva tud ugrani, a gravitáció szkriptből van számolva.
- **Két támadás:** két különböző ütés van, mindkettő külön animációval. Az ütés a karakter előtti szűk szögben, rövid távolságon belül talál, a két ütés között pedig rövid várakozási idő van.
- **Életerő:** Dizovul a nehézségtől függően 6, 4 vagy 3 életponttal indul (Közepes szinten 4), legfeljebb 8 lehet neki. Az életerőt egy csúszka mutatja a képernyőn.
- **Gyógyító virágok:** a hóvirág (Snowdrop) 3, az ibolya (Violet) 4 életpontot ad, és felvétel után eltűnik.
- **Teleport:** egy teleportkapu a pálya következő részére viszi a játékost, és közben rövid ideig egy szintváltó kép látszik.
- **Információs panelek:** a csapdák előtt egy-egy panel írja ki a rejtvényt, amikor a játékos odaér, és eltűnik, amikor továbbmegy.

### Csapdák

- **Kőomlás (a Hazugság Ura):** az egyik kapu mögött a belépő játékosra egy szikla zuhan rá, és meghal.
- **Tűz (az Igazság Ura):** egy másik kapu mögött VFX Graph-fal készült tűz csap fel. A láng előre szimulálva, azonnal teljes méretben jelenik meg, és pár másodperc múlva a játékos meghal.
- **Leeső kövek:** amikor a játékos egy adott területre lép, a kövek lezuhannak, és Dizovul elesés animációt játszik le.
- **Szakadék:** aki leesik, azonnal meghal.

### Ellenség: Zorwi

- Amíg nem látja Dizovult, egy helyben áll. Akkor veszi észre, ha a játékos 12 méteren belül van, a 140°-os látómezejébe kerül, és nincs köztük akadály.
- Ha észrevette, a játékos felé sétál, közelről pedig két támadás között váltogatva sebez (Könnyű és Közepes szinten 1, Nehéz szinten 2 életpontot ütésenként).
- Ha a játékos 20 méternél messzebbre jut, feladja az üldözést.
- **Közepes szinten Dizovul 3 ütésével meghal** (Könnyűn 2, Nehézen 4 ütéssel): lejátssza a halál animációt, kikapcsolnak az ütközői, és 6 másodperc múlva eltűnik.

### Ellenség: Gazor

- Alszik, amíg Dizovul 7 méternél közelebb nem ér hozzá, vagy meg nem üti. Ekkor felébred és üldözni kezdi.
- Messziről (6 méter felett) fut, közelebbről sétál. 3–5,5 méterről időnként ráugrik a játékosra (ugró támadás), közelről két ütés között váltogatva sebez (Könnyű és Közepes szinten 1, Nehéz szinten 2 életpontot találatonként).
- Ébren 14 méterről, 160°-os látómezőben veszi észre a játékost; ha az 25 méternél messzebbre jut, megáll.
- Erősebb Zorwinál: **Közepes szinten 4 ütéssel hal meg** (Könnyűn 3, Nehézen 5 ütéssel), utána 6 másodperc múlva eltűnik.

### Főellenség: Muccer

- Egy helyben áll, amíg meg nem látja Dizovult (16 méterről, 160°-os látómezőben). Ekkor felordít, és üldözni kezdi: messziről fut, közelről sétál.
- Közelről két ütés között váltogat (Könnyű szinten 1, Közepes és Nehéz szinten 2 életpontot sebez). 5–13 méterről időnként varázslövedéket lő, amely oldalra lépéssel kikerülhető (Könnyű és Közepes szinten 1, Nehéz szinten 2 életpontot sebez).
- Ha megütik, legfeljebb 5 másodpercenként megtántorodik, így nem lehet folyamatosan sakkban tartani.
- Fél életnél újra felordít és feldühödik: gyorsabban mozog és sűrűbben támad.
- **Közepes szinten 8 ütéssel hal meg** (Könnyűn 6, Nehézen 10 ütéssel). A teste a pályán marad.

### A tudás gyümölcse (a játék vége)

Az almákat csak Muccer legyőzése után lehet felvenni. Ha Dizovul előbb odaér, megjelenik az „Előbb győzd le Muccert!” felirat. Muccer halála után az almát felvéve megjelenik a győzelmi kép, a karakter megáll, és az egérkurzor újra látszik.

### Halál és újraindulás

Ha Dizovul életereje 0-ra csökken, vagy csapdába esik, lejátszódik a halál animáció, és megjelenik a halálkép (akár egy ellenfél ölte meg, akár csapda vagy szakadék). 3 másodperc múlva a jelenet elölről indul. Halál után a karakter már nem irányítható, és az ellenfelek sem támadnak tovább.

### Menü

- **Főmenü** (Menu jelenet): Játék, Beállítások és Kilépés gomb.
- **Játék közbeni menü:** az **Esc** gombbal nyitható meg és zárható be. Ebből lehet folytatni a játékot, megnyitni a beállításokat, visszamenni a főmenübe vagy kilépni. Egyszerre csak egy példánya lehet nyitva.
- **Győzelmi panel** (`Win` prefab): „A csatát megnyerted!” felirattal, Újra és Menü gombbal.
- A gombokra kattintáskor DOTween-nel készült „rázkódó” animáció fut le, a gomb funkciója csak ennek a végén hajtódik végre.
- A háttérzene, a navigáció, a beállítások és a lokalizáció kezelője jelenetváltáskor is megmarad (`DontDestroyOnLoad`), és nem jön létre belőlük második példány.

### Beállítások

A Settings jelenetben három fül található:

- **Grafika:** a grafikai minőség szintje (`QualitySettings`).
- **Játékmenet:** a nehézség (Könnyű, Közepes, Nehéz) és a nyelv.
- **Hang:** a hangerő csúszkával (0–10) és a némítás.

A beállítások a **Mentés** gombbal kerülnek tárolásra JSON formában a `PlayerPrefs`-ben (Newtonsoft Json segítségével), és a következő indításkor is érvényesek. A Beállítások a főmenüből és játék közben is megnyithatók. Játék közben a jelenet a futó játékra töltődik be (additívan), és a kettőzött AudioListener és EventSystem automatikusan kikapcsol.

#### Nehézségi szintek

A nehézség a játék (újra)indulásakor lép életbe (`DifficultySettings.cs`). Alapértelmezés: Közepes.

| | Könnyű | Közepes | Nehéz |
|---|---|---|---|
| Dizovul kezdő élete | 6 | 4 | 3 |
| Zorwi sebzése ütésenként | 1 | 1 | 2 |
| Ennyi ütéssel hal meg Zorwi | 2 | 3 | 4 |
| Gazor sebzése találatonként | 1 | 1 | 2 |
| Ennyi ütéssel hal meg Gazor | 3 | 4 | 5 |
| Muccer ütése | 1 | 2 | 2 |
| Muccer varázslövedéke | 1 | 1 | 2 |
| Ennyi ütéssel hal meg Muccer | 6 | 8 | 10 |
| Lándzsacsapda sebzése találatonként | 1 | 1 | 2 |

### Lokalizáció

A játék három nyelven érhető el: **angolul, németül és magyarul**. A szövegek kulcs–érték párokként a `Assets/StreamingAssets/localizedText_en.json`, `localizedText_de.json` és `localizedText_hun.json` fájlokban vannak. A `LocalizedTMP` komponens a TextMeshPro szövegeket nyelvváltáskor azonnal frissíti. Ha egy jelenetet nem a főmenüből indítanak (például szerkesztőből tesztelve), a lokalizációs kezelő automatikusan létrejön, és betölti a mentett nyelvet.

### Irányítás

| Művelet | Billentyűzet / egér | Kontroller |
|---|---|---|
| Mozgás | W A S D / nyilak | bal kar |
| Ugrás | Szóköz | gomb 3 |
| 1. támadás | Bal egérgomb / Bal Ctrl | gomb 0 |
| 2. támadás | Jobb egérgomb / Bal Alt | gomb 1 |
| Menü megnyitása és bezárása | Esc | – |

A kamera Cinemachine FreeLook kamera, amely a karakter körül forog. Játék közben az egérkurzor el van rejtve.

## Technikai paraméterek

| | |
|---|---|
| Unity verzió | **6000.6.11f1** (Unity 6) |
| Render pipeline | **Universal Render Pipeline (URP)** 17.6.0 |
| Bemenetkezelés | Régi Input Manager (`Input.GetAxis` / `GetButtonDown`) |
| Nyelv | C# |

### Felhasznált csomagok és kiegészítők

- **Universal RP** (`com.unity.render-pipelines.universal` 17.6.0): renderelés, post-processing Volume
- **Visual Effect Graph** (`com.unity.visualeffectgraph` 17.6.0): a tűz effekt
- **Cinemachine** (`com.unity.cinemachine` 6.6.0): FreeLook kamera
- **uGUI** (`com.unity.ugui` 2.6.0) és **TextMesh Pro**: felhasználói felület és szövegek
- **DOTween** (Demigiant, `Assets/Demigiant`): a gombok animációja
- **Json.NET** (`Assets/JsonDotNet`): a beállítások és a nyelvi fájlok beolvasása
- **Test Framework**, **Visual Studio Editor**
- Külső grafikai csomagok az `Assets` mappában: Rocks and Boulders 2, Free SpeedTrees, Toby Fredson, Ground textures pack, Grass, Fog, Fire, Wispy Sky, UniversalOceanShaderGraph

### Jelenetek (Build Settings sorrendben)

| # | Jelenet | Szerepe |
|---|---|---|
| 0 | `Menu` | Főmenü, a tartós kezelők (zene, navigáció, beállítások, lokalizáció) létrehozása |
| 1 | `Loading1` | Töltőképernyő |
| 2 | `Game` | Maga a játék: terep, karakterek, csapdák, HUD |
| 3 | `Settings` | Beállítások |

### Szkriptek felépítése (`Assets/Scripts`)

```
Scripts/
├── Game/          Játéklogika
│   ├── DizovulMovement.cs     Mozgás, ugrás, támadás, életerő, halál, halálkép és újraindulás
│   ├── ZorwiAI.cs             Zorwi észlelése, üldözése és támadása
│   ├── EnemyHealth.cs         Közös ellenség-élet (ütések, halál)
│   ├── ZorwiHealth.cs         Zorwi élete (nehézségtől függően 2–4 ütés)
│   ├── GazorAI.cs             Gazor alvása, üldözése, ütése és ugró támadása
│   ├── GazorHealth.cs         Gazor élete (nehézségtől függően 3–5 ütés)
│   ├── MuccerAI.cs            A főellenség: üldözés, ütés, varázslat, ordítás, düh
│   ├── MuccerHealth.cs        Muccer élete (6–10 ütés), legyőzöttség ellenőrzése
│   ├── MuccerMagicBolt.cs     Muccer varázslövedéke
│   ├── FruitOfKnowledge.cs    Az alma: csak Muccer halála után vehető fel, győzelem
│   ├── LordOfLie.cs           Kőomlás csapda
│   ├── LordOfTruth.cs         Tűz csapda (VFX Graph)
│   ├── FallStones.cs          Leeső kövek
│   ├── Fall.cs                Szakadék (azonnali halál)
│   ├── PickUpSnowdrop.cs      Hóvirág: +3 élet
│   ├── PickUpViolet.cs        Ibolya: +4 élet
│   ├── Teleporter.cs          Teleportálás a következő pályarészre
│   ├── DifficultySettings.cs  A nehézségi szintek értékei
│   └── FightCombination1/2.cs, Fight1End.cs, Jump.cs
│                              Animator StateMachineBehaviour-ök
├── HUD/
│   ├── CanvasController.cs    Kezdő üzenet (5 másodpercig látszik)
│   └── InfoTest1/2.cs         A csapdák rejtvénypaneljei
├── Localization/
│   ├── LocalizationManager.cs   Nyelvi JSON betöltése, LanguageChanged esemény
│   ├── LocalizationBootstrap.cs A kezelő automatikus létrehozása
│   └── LocalizedTMP.cs          Fordított TextMeshPro szöveg
└── UI/
    ├── NavigationController.cs  Jelenetváltások (játék, beállítások, menü, kilépés)
    ├── MyButton.cs              Gomb ősosztály DOTween animációval
    ├── StartButton, ContinueButton, SettingsButton, GotoMenulButton,
    │   ExitButton, SaveButton, CancelButton, Settings*Button
    │                            Az egyes gombok
    ├── ShowMenu.cs              Játék közbeni menü (Esc)
    ├── SettingsController.cs    Beállítások mentése és betöltése (PlayerPrefs + JSON)
    ├── SettingsData.cs          A beállítások adatmodellje
    ├── SetDifficultyToggles, SetVolumeSlider, SetMuteToggle,
    │   SetTextureQualityDropdown, LanguageChangeDropdown
    │                            A beállítások vezérlői
    ├── SwitchPanelActivator.cs  Váltás a beállítások fülei között
    └── DontDestroy.cs           A tartós objektumok megtartása jelenetváltáskor
```

További szkriptek:

- `Assets/HideCursor.cs`: elrejti az egérkurzort a játékban.
- `Assets/Editor/ZorwiAnimatorSetup.cs`: szerkesztőbővítmény (**Tools › Dizovul › Zorwi Animator beállítása**), amely létrehozza Zorwi Animator Controllerének paramétereit és átmeneteit.
- `Assets/Editor/GazorSetup.cs`: szerkesztőbővítmény (**Tools › Dizovul › Gazor beállítása**), amely felépíti Gazor Animator Controllerét, ismétlődőre állítja a mozgásklipjeit, és a Gazor prefabra teszi a GazorAI és GazorHealth komponenst. A projekt megnyitásakor magától lefut, ha még nincs beállítva.
- `Assets/Editor/MuccerSetup.cs`: szerkesztőbővítmény (**Tools › Dizovul › Muccer és a tudás gyümölcse beállítása**), amely felépíti Muccer Animator Controllerét, a Muccer prefabra teszi a MuccerAI és MuccerHealth, az Apple prefabra a FruitOfKnowledge komponenst. A projekt megnyitásakor magától lefut, ha még nincs beállítva.

## Megnyitás és futtatás

1. Telepítsd a **Unity 6000.6.11f1** verziót a Unity Hubbal.
2. Klónozd a repót:
   ```
   git clone https://github.com/danielnagy600/Dizovul.git
   ```
3. A Unity Hubban válaszd az **Add › Add project from disk** lehetőséget, és add hozzá a `Dizovul` mappát. Az első megnyitáskor a Unity letölti a csomagokat és újraimportálja az asseteket, ez eltarthat egy ideig.
4. Nyisd meg az `Assets/Scenes/Menu.unity` jelenetet, és nyomd meg a **Play** gombot. A teljes folyamat, a beállításokkal és a mentett nyelvvel együtt, a főmenüből indulva működik.
5. Önálló build készítéséhez: **File › Build Profiles**, a négy jelenet már szerepel a listán a fenti sorrendben.
