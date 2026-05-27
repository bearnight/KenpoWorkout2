# Xamarin.Forms → .NET MAUI Migration Guide
## KenpoWorkout

---

## What changed at a glance

| Xamarin.Forms | .NET MAUI |
|---|---|
| 3 projects (Shared, Android, iOS) | 1 single project |
| `Xamarin.Forms` NuGet | `Microsoft.Maui.Controls` NuGet |
| `App.xaml` + `MainPage` | `App.xaml` + `AppShell` (Shell routing) |
| `TabbedPage` in XAML | Shell `<TabBar>` in `AppShell.xaml` |
| `Device.StartTimer` | `IDispatcherTimer` via `Application.Current.Dispatcher.CreateTimer()` |
| `ArrayList` for data | `List<Technique>` typed model |
| Logic in code-behind | ViewModels with `CommunityToolkit.Mvvm` |
| `Xamarin.Forms.Color` | `Microsoft.Maui.Graphics.Color` |
| `Frame` | `Border` with `StrokeShape` |
| `StackLayout` | `VerticalStackLayout` / `HorizontalStackLayout` |
| `[DesignTimeVisible(false)]` | Removed (not needed) |
| Platform projects | `Platforms/` folders inside single project |

---

## Step-by-step setup

### 1. Prerequisites
- Visual Studio 2022 17.8+ **or** JetBrains Rider 2024+
- .NET 9 SDK (`dotnet --version` should show `9.x`)
- MAUI workload: `dotnet workload install maui`
- Android SDK 21+ / Xcode 15+ for iOS

### 2. Open the solution
Open `KenpoWorkout.sln`. The single `KenpoWorkout` project targets
`net9.0-android`, `net9.0-ios`, `net9.0-maccatalyst` (and optionally Windows).

### 3. Restore packages
```
dotnet restore
```
This pulls in:
- `Microsoft.Maui.Controls 9.x`
- `CommunityToolkit.Mvvm 8.x`

### 4. Add placeholder app icon assets
MAUI needs SVG or PNG sources under `Resources/AppIcon/`:
- `appicon.svg` — your app icon background
- `appiconfg.svg` — foreground layer (optional)

And a splash screen under `Resources/Splash/`:
- `splash.svg`

You can drop in any SVG/PNG to unblock the build. The project references
`#FF6B35` (orange) as the icon background tint.

### 5. Add fonts
Drop `OpenSans-Regular.ttf` and `OpenSans-Semibold.ttf` into
`Resources/Fonts/`. These are included in the MAUI default template
and available at https://fonts.google.com/specimen/Open+Sans.

### 6. Build & run
```bash
# Android emulator
dotnet build -f net9.0-android -t:Run

# iOS simulator (Mac only)
dotnet build -f net9.0-ios -t:Run
```

---

## Architecture overview

```
KenpoWorkout/
├── MauiProgram.cs          ← DI container, font registration
├── App.xaml(.cs)           ← Application root
├── AppShell.xaml(.cs)      ← Tab bar + route registration
│
├── Models/
│   └── Technique.cs        ← Data model (Name, Description, BeltLevel)
│
├── Services/
│   └── TechniqueService.cs ← All 38 techniques; GetUpTo/GetFrom/GetRandom
│
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── WorkoutViewModel.cs     ← Timer logic, belt/mode selection
│   ├── TechniquesViewModel.cs  ← Search + filter
│   ├── TechniqueDetailViewModel.cs
│   └── AboutViewModel.cs
│
├── Views/
│   ├── WorkoutPage.xaml(.cs)
│   ├── TechniquesPage.xaml(.cs)
│   ├── TechniqueDetailPage.xaml(.cs)
│   └── AboutPage.xaml(.cs)
│
├── Converters/
│   └── ValueConverters.cs  ← InverseBoolConverter, BoolToColorConverter
│
├── Resources/
│   ├── Styles/
│   │   ├── Colors.xaml
│   │   └── Styles.xaml
│   ├── Fonts/              ← Drop OpenSans TTF files here
│   ├── Images/             ← Tab bar icons (icon_flame.png etc.)
│   └── AppIcon/            ← appicon.svg, appiconfg.svg
│
└── Platforms/
    ├── Android/MainActivity.cs
    ├── iOS/AppDelegate.cs, Program.cs
    ├── MacCatalyst/AppDelegate.cs
    └── Windows/App.xaml.cs
```

---

## Key API replacements

### Timer
```csharp
// Xamarin.Forms (REMOVED — Device is obsolete)
Device.StartTimer(TimeSpan.FromSeconds(25), () => { ... return true; });

// .NET MAUI
var timer = Application.Current!.Dispatcher.CreateTimer();
timer.Interval = TimeSpan.FromSeconds(1);
timer.Tick += (_, _) => { /* update UI */ };
timer.Start();
// To stop:
timer.Stop();
```

### Colors
```csharp
// Xamarin.Forms
Color.FromHex("#FF6B35")

// .NET MAUI
Color.FromArgb("#FF6B35")
```

### Frame → Border
```xml
<!-- Xamarin.Forms -->
<Frame CornerRadius="14" HasShadow="False" BackgroundColor="#181818">

<!-- .NET MAUI -->
<Border BackgroundColor="#181818">
    <Border.StrokeShape>
        <RoundRectangle CornerRadius="14" />
    </Border.StrokeShape>
</Border>
```

### StackLayout
```xml
<!-- Still works but prefer the typed variants -->
<VerticalStackLayout />
<HorizontalStackLayout />
```

### Navigation
```csharp
// Xamarin.Forms
await Navigation.PushAsync(new DetailPage(...));

// .NET MAUI Shell routing
await Shell.Current.GoToAsync(nameof(TechniqueDetailPage),
    new Dictionary<string, object> { ["Technique"] = technique });
```

---

## Tab bar icons

The `AppShell.xaml` references `icon_list.png`, `icon_flame.png`, and
`icon_info.png`. Place 32×32 PNG versions in `Resources/Images/`.
Any icons work — Material Icons or SF Symbols exports are fine.

---

## Namespace change

All `using Xamarin.Forms;` becomes `using Microsoft.Maui.Controls;`
(already handled by global usings in the MAUI SDK — you typically need
no explicit using for common types).

XAML namespace:
```xml
<!-- Xamarin.Forms -->
xmlns="http://xamarin.com/schemas/2014/forms"

<!-- .NET MAUI -->
xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
```
