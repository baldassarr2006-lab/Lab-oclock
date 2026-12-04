# Лабораторная работа № 2 — часы и секундомер

Приложение на **C# / .NET MAUI 7** для Windows. Оно показывает текущее локальное время аналоговыми часами и содержит секундомер.

## Что реализовано

- **Аналоговые часы** автоматически показывают локальное системное время с точностью до секунды.
- **Компонент часов** вынесен в `Components/AnalogClockView.cs` и `Components/AnalogClockDrawable.cs`. Его можно повторно использовать на других страницах MAUI.
- **Секундомер** поддерживает запуск, паузу, продолжение и сброс. Реальное прошедшее время измеряет `System.Diagnostics.Stopwatch`; таймер интерфейса только обновляет изображение.
- **Показания секундомера** рисуются семисегментными цифрами. Сегменты — прямоугольники, точки-разделители — эллипсы. Для отображения времени не используются `Label`, `TextBlock`, `TextBox` или `ProgressBar`.
- **Графика** рисуется через `GraphicsView`, `IDrawable` и `ICanvas`.
- **GitHub Actions** выполняет сборку только на Windows (`windows-latest`) и публикует self-contained сборку `win10-x64`. При отправке тега `v*` архив прикрепляется к GitHub Release.

## Требования

- Windows 10 версии 19041 или новее / Windows 11.
- .NET 7 SDK (в workflow используется 7.0.410).
- .NET MAUI workload для Windows.
- Для работы через Visual Studio — Visual Studio 2022 с workload **Разработка интерфейса .NET Multi-platform App UI**. Можно использовать Visual Studio Code с установленными .NET SDK и MAUI workload. Отладочный логгер не подключается, поэтому дополнительный пакет Microsoft.Extensions.Logging.Debug не требуется.

> Важно: .NET 7 выбран по требованию лабораторной. Эта версия уже снята с поддержки Microsoft, но целевая платформа проекта оставлена именно `net7.0-windows10.0.19041.0`.

## Установка MAUI workload

Открой PowerShell в корневой папке проекта и выполни:

```powershell
dotnet --list-sdks
dotnet workload install maui
dotnet workload list
```

В списке workload должна присутствовать поддержка MAUI для Windows. Если MAUI уже установлен через Visual Studio Installer, повторно устанавливать workload из командной строки не нужно.

## Запуск из PowerShell

```powershell
dotnet workload restore .\ChronoLab\ChronoLab.csproj
dotnet restore .\ChronoLab\ChronoLab.csproj
dotnet run --project .\ChronoLab\ChronoLab.csproj -f net7.0-windows10.0.19041.0
```

## Сборка Release локально

```powershell
dotnet publish .\ChronoLab\ChronoLab.csproj -f net7.0-windows10.0.19041.0 -c Release -r win10-x64 --self-contained true -p:WindowsPackageType=None -o .\artifacts\publish
```

После успешной публикации запускай `ChronoLab.exe` из `artifacts\publish`.

## GitHub Actions

1. Создай пустой репозиторий GitHub.
2. Загрузи в репозиторий всё содержимое этой папки.
3. Открой вкладку **Actions**. Workflow **Windows MAUI build** соберёт приложение на Windows.
4. В завершившемся запуске workflow скачай artifact `ClockApp-win-x64`.
5. Для создания GitHub Release создай тег и отправь его:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

ZIP появится во вкладке Releases.

## Структура проекта

```text
ClockLab_MAUI/
├── .github/workflows/windows-build.yml
├── ChronoLab/
│   ├── Components/
│   │   ├── AnalogClockView.cs
│   │   ├── AnalogClockDrawable.cs
│   │   ├── SevenSegmentDisplay.cs
│   │   └── SevenSegmentDrawable.cs
│   ├── Platforms/Windows/
│   │   ├── App.xaml
│   │   └── App.xaml.cs
│   ├── Resources/AppIcon/appicon.svg
│   ├── Resources/Splash/splash.svg
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainPage.xaml
│   ├── MainPage.xaml.cs
│   ├── MauiProgram.cs
│   └── ChronoLab.csproj
├── ClockLab.sln
└── README.md
```
