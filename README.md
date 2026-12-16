# ARK Portable

[Download ZIP / Скачать ZIP](https://github.com/Hotab4ik/ARK-Portable/releases/latest/download/ARK-Portable.zip) · [Releases / Версии](https://github.com/Hotab4ik/ARK-Portable/releases)

Unofficial Windows launcher for ASADedicatedManager **3.8.2.5**. Checks the ARK Survival Ascended public server build via SteamCMD.

## Русский

1. Полностью закройте менеджер. Распакуйте **ARK-Portable.zip** из Releases в отдельную папку с правом записи. Сохраните оба файла рядом, включая ARK-Core.pkg.
2. Запустите **ARK-Portable.exe**. Если путь не найден автоматически, один раз выберите ASADedicatedManager.exe. При первом запуске SteamCMD может загружаться несколько минут.
3. В дальнейшем открывайте менеджер через этот же ярлык. Пользователям старой Easy нужно один раз скачать новый ZIP.

Утилита временно меняет адрес проверки обновлений в EXE менеджера на локальный порт 48261. Только две проверенные по SHA-256 копии версии 3.8.2.5 поддерживаются (исходная и с исправлением api.steamcmd.net). Нужны Windows, .NET Framework 4.7.2+, интернет и право записи в обе папки. SteamCMD копируется из папки менеджера или скачивается с сервера Valve. Проверка анонимная. Автообновления самих карт по-прежнему контролирует менеджер.

После полного закрытия подождите до 30 секунд для отката EXE. Не обновляйте менеджер во время сеанса. Для восстановления без запуска удерживайте Shift при старте до сообщения. Сохраните файл .ark-portable.bak. Для повторного выбора папки переименуйте ManagerPath.txt.

### Обновления утилиты

При запуске загрузчик запрашивает ARK-Core.pkg из последнего выпуска этого репозитория. Он проверяет подпись RSA/SHA-256 и номер версии, тестирует запуск и сохраняет предыдущий пакет в ARK-Core.pkg.bak. Если GitHub недоступен, используется локальный пакет. При повреждении пакета восстанавливается проверенная копия, если она есть. Для отключения проверки создайте рядом пустой файл offline.txt. Для ручного отката закройте утилиту, создайте offline.txt и замените ARK-Core.pkg его резервной копией. Загрузчик обновляется вручную. Подпись пакета не является подписью Windows Authenticode. Журнал находится в SteamCheck.log.

## English

Close the manager completely. Extract the release ZIP into a writable folder and keep ARK-Core.pkg beside **ARK-Portable.exe**. Run the launcher and select the manager executable if prompted. Older Easy users need to download this ZIP once. Rename ManagerPath.txt to reset the saved path.

Requires Windows, .NET Framework 4.7.2+, internet, write access to both folders and local port 48261. Only two hash-verified 3.8.2.5 builds are supported (original and api.steamcmd.net patch). SteamCMD is copied from the manager or downloaded from Valve. The launcher temporarily patches the update URL in the manager executable to use a loopback service. Game updates remain under manager control. Do not upgrade the manager during a session. Allow 30 seconds for restoration after exiting. Keep the .ark-portable.bak file. Hold Shift during launch to restore without starting the manager.

At startup the launcher downloads the latest core package, checks RSA/SHA-256 and version, smoke-tests newer builds and retains the previous package. It works with a local package if GitHub is unavailable and restores a verified backup on corruption. Create offline.txt beside the launcher to skip GitHub checks. To roll back manually, close the launcher, create offline.txt and replace ARK-Core.pkg with ARK-Core.pkg.bak. The launcher itself is updated manually. Package signatures are separate from Windows Authenticode. See SteamCheck.log for diagnostics.

## Build

Run Build.ps1 with -Version matching VERSION in PowerShell on Windows. The ZIP uses the signed ARK-Core.pkg. Compiling Core.cs independently produces Core.exe for inspection. Only the publisher can sign a replacement package using the offline private key. Never upload private keys, live folders, logs or manager backups.
