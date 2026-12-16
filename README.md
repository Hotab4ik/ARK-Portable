<div align="center">

# ARK Portable

**Проверка обновлений серверов ARK: Survival Ascended через SteamCMD**  
**SteamCMD update checks for ARK: Survival Ascended servers**

[![Latest release](https://img.shields.io/github/v/release/Hotab4ik/ARK-Portable?style=flat-square&label=Release&color=168466)](https://github.com/Hotab4ik/ARK-Portable/releases/latest)
![Windows](https://img.shields.io/badge/Windows-.NET%204.7.2%2B-2463a6?style=flat-square)
![Manager version](https://img.shields.io/badge/ASADedicatedManager-3.8.2.5-475569?style=flat-square)

[![Скачать ARK-Portable.zip / Download ZIP](https://img.shields.io/badge/Скачать%20ZIP%20%20%7C%20%20Download%20ZIP-08785D?style=for-the-badge)](https://github.com/Hotab4ik/ARK-Portable/releases/latest/download/ARK-Portable.zip)

[Русский](#ru) · [English](#en) · [Releases](https://github.com/Hotab4ik/ARK-Portable/releases) · [Issues](https://github.com/Hotab4ik/ARK-Portable/issues)

</div>

<a id="ru"></a>
## Русский

**ARK Portable** — неофициальная утилита для Windows. Если ASADedicatedManager 3.8.2.5 не получает сведения о новой версии или просит обновить уже актуальную карту, запустите менеджер через ARK Portable. Он запросит номер публичной сборки у Steam через SteamCMD. Карты и настройки останутся в привычном менеджере.

![Пример ошибки проверки до запуска ARK Portable](https://raw.githubusercontent.com/Hotab4ik/ARK-Portable/main/update-error.png)

*Пример сбоя проверки. Одно и то же сообщение может появляться по разным причинам.*

> **Важно.** Утилита временно меняет адрес проверки в EXE менеджера. Установкой обновлений и автозапуском карт по-прежнему управляет сам менеджер. Ошибки скачивания SteamCMD, включая 0x6, требуют отдельной диагностики.

### Быстрый старт

1. Закройте менеджер, включая значок в трее. [Скачайте ARK-Portable.zip](https://github.com/Hotab4ik/ARK-Portable/releases/latest/download/ARK-Portable.zip) и распакуйте архив целиком в отдельную папку.
2. Запустите **ARK-Portable.exe**. Оставьте рядом **ARK-Core.pkg**. Если откроется окно выбора, укажите **ASADedicatedManager.exe**. При первом запуске загрузка SteamCMD может занять несколько минут.
3. Откройте вкладку карты и посмотрите раздел **Updates**. В дальнейшем запускайте менеджер через **ARK-Portable.exe**. Пользователям Easy достаточно один раз перейти на новый ZIP.

**Как проверить результат.** В журнале карты сравните строки `Local Manifest Value` и `Current Manifest from API`. Если значения совпали и указано `Update needed: False`, обновление этой карты не требуется.

### Совместимость

| Что нужно | Условия |
| --- | --- |
| Менеджер | Две проверенные по SHA-256 копии 3.8.2.5 — исходная и с исправлением api.steamcmd.net. Другие сборки, включая SadYurr, не поддерживаются. |
| Система | Windows, .NET Framework 4.7.2 или новее, интернет, запись в обе папки и свободный локальный порт 48261. |
| SteamCMD | Утилита копирует steamcmd.exe из папки менеджера или скачивает его с сервера Valve. Проверка анонимная. Вводить пароль в ARK Portable не нужно. |

### Частые вопросы

<details>
<summary><b>Что меняется при запуске и как вернуть исходный EXE?</b></summary>

Утилита сохраняет копию рядом с менеджером с расширением `.ark-portable.bak` и направляет проверку на `127.0.0.1:48261`. Не обновляйте сам менеджер во время сеанса. Полностью закройте его и дайте утилите до 30 секунд на восстановление. Сохраните резервную копию. Для восстановления без запуска удерживайте **Shift** при открытии ARK Portable до появления сообщения.

</details>

<details>
<summary><b>Менеджер не открылся или выбрана другая папка. Что делать?</b></summary>

Проверьте `SteamCheck.log` рядом с утилитой. Закройте старый экземпляр менеджера и проверьте доступ к папкам. Чтобы сбросить сохранённый путь, переименуйте `ManagerPath.txt`. Если нужна помощь, [откройте обращение](https://github.com/Hotab4ik/ARK-Portable/issues/new) и укажите версию, шаги и текст ошибки. Удалите личные данные, пароли и токены из фрагментов журнала.

</details>

<details>
<summary><b>Как отключить автообновления утилиты или вернуться к предыдущему модулю?</b></summary>

Загрузчик проверяет номер версии и подпись RSA/SHA-256 пакета из GitHub Releases. Перед заменой он тестирует запуск нового модуля и сохраняет старый как `ARK-Core.pkg.bak`. При недоступности GitHub используется локальный пакет. Если пакет повреждён, загрузчик пытается восстановить проверенную копию. Сам загрузчик обновляется вручную. Подпись пакета отличается от подписи Windows Authenticode.

Создайте рядом с EXE пустой файл `offline.txt`, чтобы отключить проверку GitHub. Для ручного отката закройте программу, создайте этот файл и скопируйте `ARK-Core.pkg.bak` поверх `ARK-Core.pkg`. Для проверки версии игры по-прежнему нужен интернет.

</details>

---

<a id="en"></a>
## English

**ARK Portable** is an unofficial Windows launcher for ASADedicatedManager 3.8.2.5. If the **Updates** panel shows “Steam last public update: not checked yet” or flags an up-to-date map, launch the manager through ARK Portable. It queries SteamCMD for the public server build. You keep using your existing maps and settings.

![Updates panel showing the error before launching ARK Portable](https://raw.githubusercontent.com/Hotab4ik/ARK-Portable/main/update-error.png)

*The red message reads “Error. Please check the logs.” The text beside it says “Steam last public update: not checked yet.” This message alone does not identify the cause.*

> **Before you start:** ARK Portable temporarily changes the update URL in the manager executable. The manager still controls game updates and automatic server starts. SteamCMD download failures such as 0x6 require separate troubleshooting.

### Quick start

1. Exit the manager completely, including its tray icon. [Download ARK-Portable.zip](https://github.com/Hotab4ik/ARK-Portable/releases/latest/download/ARK-Portable.zip) and extract the entire ZIP into a separate writable folder.
2. Run **ARK-Portable.exe** with **ARK-Core.pkg** beside it. Select **ASADedicatedManager.exe** if prompted. SteamCMD may take a few minutes to install on first use.
3. Open a map and check **Updates**. Use **ARK-Portable.exe** for future sessions. Easy users need to download the new ZIP once.

**Verify the result.** In the map log, matching `Local Manifest Value` and `Current Manifest from API` entries followed by `Update needed: False` mean the map is up to date.

### Requirements

Only two SHA-256 verified 3.8.2.5 builds are supported, the original and the api.steamcmd.net patch. SadYurr builds are unsupported. You need Windows, .NET Framework 4.7.2+, internet access, write access to both folders and local port 48261 available. SteamCMD is copied from the manager folder or downloaded from Valve. The check uses anonymous login.

### FAQ

<details>
<summary><b>How do I restore the manager?</b></summary>

A backup with the suffix `.ark-portable.bak` is saved beside the manager. Keep it. The launcher points update checks to `127.0.0.1:48261` for the session. Do not upgrade the manager during this time. Exit it completely and allow 30 seconds for restoration. Hold **Shift** while opening ARK Portable until a message appears to restore without starting the manager.

</details>

<details>
<summary><b>What if the manager fails to start or the path is wrong?</b></summary>

Check `SteamCheck.log`, close any existing manager instance and check folder permissions. Rename `ManagerPath.txt` to reset the saved path. [Report an issue](https://github.com/Hotab4ik/ARK-Portable/issues/new) with your version, steps and error text. Remove personal data, passwords and tokens from logs first.

</details>

<details>
<summary><b>How do core updates and rollback work?</b></summary>

The launcher checks the version and RSA/SHA-256 signature of the package from GitHub Releases, tests startup and keeps the previous package as `ARK-Core.pkg.bak`. It uses the local package if GitHub is unavailable and attempts to restore a verified backup on corruption. The launcher itself updates manually. Package signatures are separate from Windows Authenticode.

Create an empty `offline.txt` beside the launcher to skip GitHub checks. To roll back, close the launcher, create that file and copy `ARK-Core.pkg.bak` over `ARK-Core.pkg`. Game version checks still need internet access.

</details>

### Build from source

On Windows, run the following from the repository root in PowerShell.

```powershell
./Build.ps1 -Version (Get-Content VERSION -Raw).Trim()
```

The ZIP uses the signed ARK-Core.pkg. Compiling Core.cs independently produces Core.exe for inspection. Keep signing keys, logs and manager backups out of the repository.
