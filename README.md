<p align="center"><img src="docs/banner.png" alt="LightWinUI3" width="720"></p>

# LightWinUI3

LightWinUI3 gives Windows Forms apps the look of Windows 11: rounded corners, soft colors, smooth animations and light, dark and black themes. Your app keeps working on older systems too, from Windows 7 to Windows 11, and even under Wine on Linux.

## What you get

- **Familiar controls with a new look.** Every common control has a LightWinUI3 version: buttons, check boxes, text boxes, lists, menus, pickers and more. They work just like the ones you already know.
- **Light, dark and black themes.** Follow the Windows setting or pick one yourself, black is the dark theme on pure black for OLED screens. Everything switches instantly.
- **Your own colors.** Give any control its own color for any state, like a purple button that gets lighter on hover. Whatever you don't set keeps following the theme.
- **Made for the designer.** Drag the controls from the toolbox and arrange them in Visual Studio as usual.
- **Smooth popups.** Drop-down lists, context menus and tool tips have rounded corners and a soft shadow on every Windows version.
- **Runs almost anywhere.** Windows 7, 8.1, 10 and 11, with .NET Framework or modern .NET.

## Getting started

1. Add the LightWinUI3 project to your solution and reference it.
2. Make your windows inherit from `LightForm` instead of `Form`.
3. Pick the Light controls from the toolbox, for example `LightButton` instead of `Button`.

That's it. To choose the theme yourself, set `Theme.Mode` to `Light`, `Dark` or `Black` (dark on pure black, for OLED screens).

The included Gallery app shows every control and lets you try every theme.

## Controls

Every control in every state, shown in the light theme. The dark and black themes are linked below each picture.

### Buttons

Regular, accent, subtle and link buttons.

<img src="docs/buttons-light.png" alt="Buttons in every state">

[Light](docs/buttons-light.png) · [Dark](docs/buttons-dark.png) · [Black](docs/buttons-black.png)

### Toggles

Check boxes, radio buttons and toggle switches.

<img src="docs/toggles-light.png" alt="Toggles in every state">

[Light](docs/toggles-light.png) · [Dark](docs/toggles-dark.png) · [Black](docs/toggles-black.png)

### Text input

Text, password, number and multi-line boxes.

<img src="docs/text-input-light.png" alt="Text input in every state">

[Light](docs/text-input-light.png) · [Dark](docs/text-input-dark.png) · [Black](docs/text-input-black.png)

### Selection

Combo boxes, lists, date and time pickers and a calendar.

<img src="docs/selection-light.png" alt="Selection in every state">

[Light](docs/selection-light.png) · [Dark](docs/selection-dark.png) · [Black](docs/selection-black.png)

### Ranges

Sliders, progress bars, progress rings and scroll bars.

<img src="docs/ranges-light.png" alt="Ranges in every state">

[Light](docs/ranges-light.png) · [Dark](docs/ranges-dark.png) · [Black](docs/ranges-black.png)

### Containers

Cards, expanders, message bars, tabs and split views.

<img src="docs/containers-light.png" alt="Containers in every state">

[Light](docs/containers-light.png) · [Dark](docs/containers-dark.png) · [Black](docs/containers-black.png)

### Text

Headings and text in the Windows 11 type styles.

<img src="docs/text-light.png" alt="Text in every state">

[Light](docs/text-light.png) · [Dark](docs/text-dark.png) · [Black](docs/text-black.png)

### Data

List views, tree views and data grids.

<img src="docs/data-light.png" alt="Data in every state">

[Light](docs/data-light.png) · [Dark](docs/data-dark.png) · [Black](docs/data-black.png)

### Menus

Menu bars, tool bars, context menus and tool tips.

<img src="docs/menus-light.png" alt="Menus in every state">

[Light](docs/menus-light.png) · [Dark](docs/menus-dark.png) · [Black](docs/menus-black.png)

### Custom colors

Every control has a **Colors** property, in the Properties window or in code. Each part of the control (its fill, border, text and so on) has one color per state: at rest, hovered, pressed, disabled, and checked or focused where that applies. Leave a color empty and that state keeps the theme's color.

```csharp
button.Colors.Fill.Default = Color.MediumPurple;
button.Colors.Fill.Hovered = Color.Plum;
```

<img src="docs/custom-colors-light.png" alt="Controls with their own colors">

[Light](docs/custom-colors-light.png) · [Dark](docs/custom-colors-dark.png) · [Black](docs/custom-colors-black.png)

## Credits

Made by Cranch the wolf, 2026.
