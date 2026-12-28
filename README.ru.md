<h1 align="center"><sub><sup><sub>&emsp;&emsp;&emsp;&emsp;</sub></sup></sub>AUTOCAT <sub><sup><sub>by <a href="https://pixelincorp.com/">PIXEL</a></sub></sup></sub></h1>

<p align="center">Мод и инструкция по автоматизации <b>Bongo Cat</b>.</p>
<p align="center"><a href="README.md">English</a> | <a href="README.uk.md">Українська</a> | <b>Русский</b></p>

<h2>🎮 Что умеет мод?</h2>

- 🛡️ **Антислежка**: глушит штатный опрос клавиш и мыши игрой. Вместо ~62.5 проверок в секунду (каждые 16 мс) выходит 0 системных вызовов. Это не только прячет реальный ввод от игры, но и снижает фоновую нагрузку на CPU и количество пробуждений системы.
- 👆 **Автоклик** (два режима):
  - *Обычный (1 клавиша)*: диапазон `30-3600` кл/мин, отключаемая симуляция живого набора (паузы на пробелы и "раздумья" с добором скорости).
  - *Усиленный (мульти-клик)*: прямой поток без пауз, `1000-800 000` кл/мин.
  - Двойной ползунок для настройки диапазона (если свести бегунки в одну точку, скорость зафиксируется без рандома).
- 🎁 **Автосундук**: отдельные переключатели на косметику и эмодзи.
- 💬 **Автоэмодзи**: расходники и снежки пропускаются сами.
- 📦 **Автокрафт**: фильтр по качеству, фоновый крафт без открытия меню.
- ⚙️ **Встроенное меню (`Insert`)**: открывается только когда окно игры в фокусе (клавишу можно перебиндить в `AUTOCAT.cfg`).

<p align="center"><img src="png/RU.png" width="380" alt="AUTOCAT Menu (RU)" /></p>

> [!TIP]
> Мод удобнее ручной правки **`Assembly-CSharp.dll`**: файлы игры остаются нетронутыми, и обновления Steam ничего не стирают. К тому же каждый модуль изолирован. Если свежий патч сломает одну функцию, игра не вылетит, а все остальное продолжит работать.

<br>

<h2>🚀 Способ 1 - установка мода AUTOCAT</h2>

Готовых `.zip` архивов и чужих библиотек в репозитории нет. Загрузчик модов берется напрямую с официального GitHub UnityDoorstop, а **`AUTOCAT.dll`** в **Releases** собирается автоматически через **GitHub Actions** из открытого кода этого репозитория. Если хотите проверить все сами, файл можно собрать в пару кликов через форк.

Чтобы быстро открыть папку игры в Steam: ПКМ по **Bongo Cat** в библиотеке -> **Управление** -> **Посмотреть локальные файлы**.

1. **Поставьте загрузчик UnityDoorstop**:
   - Откройте https://github.com/NeighTools/UnityDoorstop/releases
   - В последнем релизе раскройте **Assets** и скачайте архив для Windows: **`doorstop_win_release_X.X.X.zip`** (например, `doorstop_win_release_4.6.0.zip`).
   - Откройте архив, зайдите в папку **`x64`** (не `x86`!) и извлеките **только `winhttp.dll`** в корень папки игры (рядом с `BongoCat.exe`).
   - Файлы `doorstop_config.ini` и `.doorstop_version` из этого архива не нужны (если случайно извлекли, просто замените `doorstop_config.ini` на следующем шаге).
2. **Скачайте файлы мода из Releases AUTOCAT**:
   - Откройте https://github.com/pixelincorp/AUTOCAT/releases и скачайте оба файла из последнего релиза: **`doorstop_config.ini`** и **`AUTOCAT.dll`** (`AUTOCAT.dll` в релизах собран автоматически через GitHub Actions; при желании его можно собрать самому через форк, см. блок ниже).
   - Положите **`doorstop_config.ini`** в корень папки игры (рядом с `BongoCat.exe` и `winhttp.dll`).
   - Создайте в корне игры папку **`AUTOCAT`** и положите туда **`AUTOCAT.dll`**.

В итоге папка игры должна выглядеть так:

```text
BongoCat/
├── BongoCat.exe
├── winhttp.dll              (из архива UnityDoorstop, папка x64)
├── doorstop_config.ini      (из Releases AUTOCAT)
└── AUTOCAT/
    └── AUTOCAT.dll          (из Releases AUTOCAT)
```

3. **Запустите BongoCat**, кликните по окну или коту (чтобы игра получила фокус) и нажмите **Insert**.

### 🔨 Сборка AUTOCAT.dll самому через GitHub
1. Нажмите **Fork** в правом верхнем углу репозитория, чтобы создать копию у себя на аккаунте.
2. В своем форке откройте вкладку **Actions** (если GitHub попросит включить Workflows, нажмите зеленую кнопку).
3. Выберите **Build AUTOCAT** -> **Run workflow** и дождитесь окончания сборки (~30 секунд).
4. Откройте завершенный запуск и скачайте **`AUTOCAT.dll`** из блока **Artifacts** (устанавливать Visual Studio или .NET на ПК не нужно).

### 🔄 Как обновить
Мод сам проверяет обновления при запуске и каждые 5 минут. Когда выходит новая версия, внизу меню появляется кнопка **`Update vX.Y.Z`**, клик по ней открывает страницу свежего релиза на GitHub.

1. Закройте **BongoCat**.
2. Скачайте свежий **`AUTOCAT.dll`** из **Releases** и замените файл в `.../BongoCat/AUTOCAT/AUTOCAT.dll`. (Если собираете через свой форк, сначала нажмите **Sync fork** -> **Update branch** на главной странице форка, чтобы подтянуть свежий код, и заново запустите **Build AUTOCAT**.)
3. `winhttp.dll`, `doorstop_config.ini` и ваши настройки в `AUTOCAT.cfg` трогать не нужно, все сохранится.

### 🗑️ Как удалить
Просто уберите из корня игры **`winhttp.dll`**, **`doorstop_config.ini`** и папку **`AUTOCAT/`**. Сама BongoCat при этом не меняется.

### 📁 Конфиг и лог
После запуска в `.../BongoCat/AUTOCAT/` сами создадутся два файла:
- **`AUTOCAT.cfg`** (все настройки меню и модулей). Тут же можно сменить клавишу открытия меню: в секции `[General]` найдите строку `MenuKey = Insert`, впишите любую клавишу Unity `KeyCode` (например, `Home`, `End`, `F9`, `F10`) и перезапустите игру.
- **`autocat.log`** (лог запуска и ошибок модулей, если после патча что-то отвалится).

<br>

<h2>Способ 2 - ручная правка через dnSpy</h2>

Вариант для тех, кто хочет обойтись без мода и загрузчика. Функционал тут жестко задан (меню и фонового крафта нет), а править файл придется заново после каждого патча, если Steam заменит **`Assembly-CSharp.dll`**.

1. Скачайте и распакуйте dnSpy: https://github.com/dnSpyEx/dnSpy/releases/download/v6.5.1/dnSpy-net-win64.zip
2. Запустите **`dnSpy.exe`**.

> [!CAUTION]
> **Шаги ниже придется повторять каждый раз, когда Steam обновляет игру (конкретно файл Assembly-CSharp.dll).**

3. Откройте файл **`Assembly-CSharp.dll`** из `.../BongoCat/BongoCat_Data/Managed/`.
4. Слева раскройте дерево `Assembly-CSharp -> Assembly-CSharp.dll` и выберите нужный класс (какой вам нужен смотрите ниже в разделах).
5. Кликните по нему правой кнопкой мыши -> **"Edit Method (C#)..."**.
6. Внесите правки и нажмите **"Compile"**.
7. Обязательно сохраните сам файл: верхнее меню **File -> Save Module...**, затем **OK**.
8. Закройте dnSpy и запустите игру.

<br><br><br>
<h1 align="center">АВТОСУНДУК</h1>

<p>Добавить строку в BongoCat > Shop > TimerUpdate:</p>

```
this._shopItem.Buy();
```
<p>В коде:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/4d036fe1-48b0-49a0-97d2-d4dc461f8dca" />
<br><br><br>
			
<h1 align="center">АВТОКЛИК</h1>

>По нажатию **Numpad 5** переключается режим клика: "одна рандомная клавиша" (225.000 клик/ч) или "220 клавиш" (все, которые знает игра, 49.500.000 клик/ч). Интервал настраивается ниже, в блоке "ТАЙМИНГ АВТОКЛИКА".
<p>Добавить строки в GlobalKeyHook > WinKeyHook > ProcessInput:</p>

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
<p>В коде:</p>
<img width="1300" height="811" alt="1" src="https://github.com/user-attachments/assets/ecef8508-f833-4232-91b3-67d09f0d4f74" />
<p align="center">╚═══ ТАЙМИНГ АВТОКЛИКА ═══╝</p>

>Необязательный шаг. По умолчанию игра проверяет клики каждые 16 мс. Если вам нужны подарки, а не фарм ачивок, лучше растянуть интервал и добавить рандом (симуляция ввода). В примере ниже через ```System.Random().Next(110, 1100)``` стоит разброс 110-1100 мс: этого хватает, чтобы забирать по два подарка каждые полчаса в режиме "одна рандомная клавиша".
<p>Добавить строки в BongoCat.OSSpecific > GlobalKeyHook > Process:</p>

```
int randomInterval = new System.Random().Next(110, 1100);
this._timer?.Change(randomInterval, randomInterval);
```
<p>В коде:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/a5af2acd-517f-4294-9cdc-405d208a1be0" />
<br><br><br>

<h1 align="center">ЭМОДЗИ</h1>

>По умолчанию ```UnityEngine.Random.Range(30, 300)``` задает случайный интервал от 30 до 300, выходит около 1309 эмодзи/ч (симуляция ввода). Проверка крутится каждый кадр, так что реальная частота зависит от FPS в игре.
Формула простая: число из интервала / ваш FPS = задержка в секундах.

>Пример для ```UnityEngine.Random.Range(1, 250)``` при 60 FPS:  
      Минимум (1): $1 / 60 = ~0.016$ сек.  
      Максимум (250): $250 / 60 = ~4.16$ сек.  
>То есть эмодзи полетят случайно каждые 0.016-4.16 сек (~1724 эмодзи/ч). Упадет FPS ниже 60, время тоже сдвинется. Цифры и лимит FPS в самой игре можно поменять под себя.
<p>Добавить строки в начало -> EmoteDonut > Update:</p>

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
<p>В коде:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/689e943c-23dd-4e2a-811f-4616065f9e9d" />
<br><br><br>

<h1 align="center">АВТОКРАФТ</h1>

>Крафт стартует сам, как только вы открываете вкладку "Обмен", и работает по текущей выбранной категории (косметика или эмодзи). Дополнительно ничего нажимать не нужно.
<p>Добавить строки в BongoCat > ItemExchange > OpenExchange:</p>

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
<p>В коде:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/693938b6-bd15-4753-bb4e-6aa1b0949cbd" />

