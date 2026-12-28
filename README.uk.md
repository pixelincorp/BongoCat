<h1 align="center"><sub><sup><sub>&emsp;&emsp;&emsp;&emsp;</sub></sup></sub>AUTOCAT <sub><sup><sub>by <a href="https://pixelincorp.com/">PIXEL</a></sub></sup></sub></h1>

<p align="center">Мод та інструкція з автоматизації <b>Bongo Cat</b>.</p>
<p align="center"><a href="README.md">English</a> | <b>Українська</b> | <a href="README.ru.md">Русский</a></p>

<h2>🎮 Що вміє мод?</h2>

- 🛡️ **Антистеження**: глушить штатне опитування клавіш і миші грою. Замість ~62.5 перевірок на секунду (кожні 16 мс) виходить 0 системних викликів. Це не лише ховає реальне введення від гри, а й знижує фонове навантаження на CPU та кількість пробуджень системи.
- 👆 **Автоклік** (два режими):
  - *Звичайний (1 клавіша)*: діапазон `30-3600` кл/хв, симуляція живого набору, яку можна вимкнути (паузи на пробіли та "роздуми" з добором швидкості).
  - *Посилений (мульти-клік)*: прямий потік без пауз, `1000-800 000` кл/хв.
  - Подвійний повзунок для налаштування діапазону (якщо звести бігунки в одну точку, швидкість зафіксується без рандому).
- 🎁 **Автоскриня**: окремі перемикачі на косметику та емодзі.
- 💬 **Автоемодзі**: розхідники та сніжки пропускаються самі.
- 📦 **Автокрафт**: фільтр за якістю, фоновий крафт без відкриття меню.
- ⚙️ **Вбудоване меню (`Insert`)**: відкривається лише коли вікно гри у фокусі (клавішу можна перебіндити в `AUTOCAT.cfg`).

<p align="center"><img src="png/UA.png" width="380" alt="AUTOCAT Menu (UA)" /></p>

> [!TIP]
> Мод зручніший за ручне редагування **`Assembly-CSharp.dll`**: файли гри залишаються недоторканими, і оновлення Steam нічого не стирають. До того ж кожен модуль ізольований. Якщо свіжий патч зламає одну функцію, гра не вилетить, а все інше продовжить працювати.

<br>

<h2>🚀 Спосіб 1 - встановлення мода AUTOCAT</h2>

Готових `.zip` архівів і сторонніх бібліотек у репозиторії немає. Завантажувач модів береться напряму з офіційного GitHub UnityDoorstop, а **`AUTOCAT.dll`** у **Releases** збирається автоматично через **GitHub Actions** із відкритого коду цього репозиторію. Якщо хочете все перевірити самі, файл можна зібрати в пару кліків через форк.

Щоб швидко відкрити папку гри в Steam: ПКМ по **Bongo Cat** у бібліотеці -> **Управління** -> **Переглянути локальні файли**.

1. **Поставте завантажувач UnityDoorstop**:
   - Відкрийте https://github.com/NeighTools/UnityDoorstop/releases
   - В останньому релізі розгорніть **Assets** і завантажте архів для Windows: **`doorstop_win_release_X.X.X.zip`** (наприклад, `doorstop_win_release_4.6.0.zip`).
   - Відкрийте архів, зайдіть у папку **`x64`** (не `x86`!) і витягніть **тільки `winhttp.dll`** у корінь папки гри (поруч із `BongoCat.exe`).
   - Файли `doorstop_config.ini` і `.doorstop_version` із цього архіву не потрібні (якщо випадково витягли, просто замініть `doorstop_config.ini` на наступному кроці).
2. **Завантажте файли мода з Releases AUTOCAT**:
   - Відкрийте https://github.com/pixelincorp/AUTOCAT/releases і завантажте обидва файли з останнього релізу: **`doorstop_config.ini`** і **`AUTOCAT.dll`** (`AUTOCAT.dll` у релізах зібраний автоматично через GitHub Actions; за бажання його можна зібрати самому через форк, див. блок нижче).
   - Покладіть **`doorstop_config.ini`** у корінь папки гри (поруч із `BongoCat.exe` і `winhttp.dll`).
   - Створіть у корені гри папку **`AUTOCAT`** і покладіть туди **`AUTOCAT.dll`**.

У підсумку папка гри має виглядати так:

```text
BongoCat/
├── BongoCat.exe
├── winhttp.dll              (з архіву UnityDoorstop, папка x64)
├── doorstop_config.ini      (з Releases AUTOCAT)
└── AUTOCAT/
    └── AUTOCAT.dll          (з Releases AUTOCAT)
```

3. **Запустіть BongoCat**, клікніть по вікну або коту (щоб гра отримала фокус) і натисніть **Insert**.

### 🔨 Збірка AUTOCAT.dll самостійно через GitHub
1. Натисніть **Fork** у правому верхньому кутку репозиторію, щоб створити копію на своєму акаунті.
2. У своєму форку відкрийте вкладку **Actions** (якщо GitHub попросить увімкнути Workflows, натисніть зелену кнопку).
3. Виберіть **Build AUTOCAT** -> **Run workflow** і дочекайтеся завершення збірки (~30 секунд).
4. Відкрийте завершений запуск і завантажте **`AUTOCAT.dll`** із блоку **Artifacts** (встановлювати Visual Studio або .NET на ПК не потрібно).

### 🔄 Як оновити
Мод сам перевіряє оновлення під час запуску та кожні 5 хвилин. Коли виходить нова версія, внизу меню з'являється кнопка **`Update vX.Y.Z`**, клік по ній відкриває сторінку свіжого релізу на GitHub.

1. Закрийте **BongoCat**.
2. Завантажте свіжий **`AUTOCAT.dll`** із **Releases** і замініть файл у `.../BongoCat/AUTOCAT/AUTOCAT.dll`. (Якщо збираєте через свій форк, спочатку натисніть **Sync fork** -> **Update branch** на головній сторінці форку, щоб підтягнути свіжий код, і заново запустіть **Build AUTOCAT**.)
3. `winhttp.dll`, `doorstop_config.ini` і ваші налаштування в `AUTOCAT.cfg` чіпати не потрібно, усе збережеться.

### 🗑️ Як видалити
Просто приберіть із кореня гри **`winhttp.dll`**, **`doorstop_config.ini`** і папку **`AUTOCAT/`**. Сама BongoCat при цьому не змінюється.

### 📁 Конфіг і лог
Після запуску в `.../BongoCat/AUTOCAT/` самі створяться два файли:
- **`AUTOCAT.cfg`** (усі налаштування меню і модулів). Тут же можна змінити клавішу відкриття меню: у секції `[General]` знайдіть рядок `MenuKey = Insert`, впишіть будь-яку клавішу Unity `KeyCode` (наприклад, `Home`, `End`, `F9`, `F10`) і перезапустіть гру.
- **`autocat.log`** (лог запуску і помилок модулів, якщо після патчу щось відвалиться).

<br>

<h2>Спосіб 2 - ручне редагування через dnSpy</h2>

Варіант для тих, хто хоче обійтися без мода та завантажувача. Функціонал тут жорстко заданий (меню і фонового крафту немає), а правити файл доведеться заново після кожного патчу, якщо Steam замінить **`Assembly-CSharp.dll`**.

1. Завантажте й розпакуйте dnSpy: https://github.com/dnSpyEx/dnSpy/releases/download/v6.5.1/dnSpy-net-win64.zip
2. Запустіть **`dnSpy.exe`**.

> [!CAUTION]
> **Кроки нижче доведеться повторювати щоразу, коли Steam оновлює гру (конкретно файл Assembly-CSharp.dll).**

3. Відкрийте файл **`Assembly-CSharp.dll`** із `.../BongoCat/BongoCat_Data/Managed/`.
4. Зліва розгорніть дерево `Assembly-CSharp -> Assembly-CSharp.dll` і виберіть потрібний клас (який саме потрібен, дивіться нижче в розділах).
5. Клікніть по ньому правою кнопкою миші -> **"Edit Method (C#)..."**.
6. Внесіть правки й натисніть **"Compile"**.
7. Обов'язково збережіть сам файл: верхнє меню **File -> Save Module...**, потім **OK**.
8. Закрийте dnSpy і запустіть гру.

<br><br><br>
<h1 align="center">АВТОСКРИНЯ</h1>

<p>Додати рядок у BongoCat > Shop > TimerUpdate:</p>

```
this._shopItem.Buy();
```
<p>У коді:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/4d036fe1-48b0-49a0-97d2-d4dc461f8dca" />
<br><br><br>
			
<h1 align="center">АВТОКЛІК</h1>

>Після натискання **Numpad 5** перемикається режим кліку: "одна випадкова клавіша" (225.000 клік/год) або "220 клавіш" (усі, які знає гра, 49.500.000 клік/год). Інтервал налаштовується нижче, у блоці "ТАЙМІНГ АВТОКЛІКУ".
<p>Додати рядки в GlobalKeyHook > WinKeyHook > ProcessInput:</p>

```
public static bool ActivateAllMode = false;
```
```
if (GetAsyncKeyState(0x65) != 0)
{
	System.Threading.Thread.Sleep(150);
	ActivateAllMode = !ActivateAllMode;
}
```
```
if (ActivateAllMode)
{
	pressedCount = WinKeyHook.BUTTONS.Length;
}
else
{
	pressedCount = 1;
}
```
<p>У коді:</p>
<img width="1300" height="811" alt="1" src="https://github.com/user-attachments/assets/ecef8508-f833-4232-91b3-67d09f0d4f74" />
<p align="center">╚═══ ТАЙМІНГ АВТОКЛІКУ ═══╝</p>

>Необов'язковий крок. За замовчуванням гра перевіряє кліки кожні 16 мс. Якщо вам потрібні подарунки, а не фарм досягнень, краще розтягнути інтервал і додати рандом (симуляція введення). У прикладі нижче через ```System.Random().Next(110, 1100)``` стоїть розкид 110-1100 мс: цього вистачає, щоб забирати по два подарунки щопівгодини в режимі "одна випадкова клавіша".
<p>Додати рядки в BongoCat.OSSpecific > GlobalKeyHook > Process:</p>

```
int randomInterval = new System.Random().Next(110, 1100);
this._timer?.Change(randomInterval, randomInterval);
```
<p>У коді:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/a5af2acd-517f-4294-9cdc-405d208a1be0" />
<br><br><br>

<h1 align="center">ЕМОДЗІ</h1>

>За замовчуванням ```UnityEngine.Random.Range(30, 300)``` задає випадковий інтервал від 30 до 300, виходить близько 1309 емодзі/год (симуляція введення). Перевірка крутиться кожен кадр, тож реальна частота залежить від FPS у грі.
Формула проста: число з інтервалу / ваш FPS = затримка в секундах.

>Приклад для ```UnityEngine.Random.Range(1, 250)``` при 60 FPS:  
      Мінімум (1): $1 / 60 = ~0.016$ сек.  
      Максимум (250): $250 / 60 = ~4.16$ сек.  
>Тобто емодзі летітимуть випадково кожні 0.016-4.16 сек (~1724 емодзі/год). Впаде FPS нижче 60, час теж зміститься. Цифри і ліміт FPS у самій грі можна поміняти під себе.
<p>Додати рядки на початок -> EmoteDonut > Update:</p>

```
if (this._entries.Count > 0)
{
    int counter = PlayerPrefs.GetInt("AutoClickCounter", -1);
    if (counter < 0)
    {
        counter = UnityEngine.Random.Range(30, 300);
    }
    counter--;
    PlayerPrefs.SetInt("AutoClickCounter", counter);

    if (counter < 0)
    {
        var entries = new System.Collections.Generic.List<EmoteDonutEntry>();
        foreach (EmoteDonutEntry e in this._entries)
        {
            if (e.SteamItem != null && !e.SteamItem.IsConsumable && this.emoteSpawner.GetBehaviorOverride(e.SteamItem.Id) != BongoCat.Emotes.EmoteBehaviorOverride.Snowball)
            {
                entries.Add(e);
            }
        }
        if (entries.Count > 0)
        {
            var randomEmote = entries[UnityEngine.Random.Range(0, entries.Count)];
            randomEmote.SpawnEmoteParticle();
        }
    }
}
```
<p>У коді:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/689e943c-23dd-4e2a-811f-4616065f9e9d" />
<br><br><br>

<h1 align="center">АВТОКРАФТ</h1>

>Крафт стартує сам, щойно ви відкриваєте вкладку "Обмін", і працює за поточною вибраною категорією (косметика або емодзі). Додатково нічого натискати не потрібно.
<p>Додати рядки в BongoCat > ItemExchange > OpenExchange:</p>

```
base.StartCoroutine(((Func<IEnumerator>)(() => {
    IEnumerator routine() {
        yield return new WaitForSeconds(0.5f);
        QualityCategory quality;
        while (this.IsVisible && this.TryGetFillableQuality(this.CurrentTabGroup, out quality)) {
            if (this._isExchanging) {
                yield return new WaitUntil(() => !this._isExchanging);
                continue;
            }
            this.SlotDuplicates();
            this.UpdateInteractable();
            if (!this._exchangeButton.interactable) break;
            this.TryExchange();
            yield return new WaitUntil(() => !this._isExchanging);
            yield return new WaitForSeconds(0.5f);
        }
    }
    return routine();
}))());
```
<p>У коді:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/693938b6-bd15-4753-bb4e-6aa1b0949cbd" />

