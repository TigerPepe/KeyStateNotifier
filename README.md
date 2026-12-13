# KeyStateNotifier

A lightweight Windows system tray utility that shows an on-screen notification and dynamic tray icon whenever **Caps Lock**, **Num Lock**, or **Scroll Lock** is toggled, recommended for keyboards without physical indicator LEDs.

## AI Disclosure
The C# / Windows Forms codebase was generated using Gemini. Functionality testing, building, and publishing were handled manually by the repository author.

## Features
- **On-screen overlay:** Semi-transparent popup showing the toggled key and its current state (e.g., `Caps Lock: ON`).
- **Dynamic tray icon:** Three status dots representing `Caps Lock | Num Lock | Scroll Lock` from left to right (**Green** = ON, **Gray** = OFF).
- **Tray context menu:** Right-click the icon to select **Check Current Status** or **Exit**.

## Requirements & Scope
- **OS:** Windows 10 / 11 (Windows-only; Linux and macOS are not supported).
- **Runtime:** May require the [.NET 10.0 Desktop Runtime](https://microsoft.com) (currently tested on Windows 11 x64).
- **Memory:** ~20MB of free RAM

## License
Licensed under the [Apache License 2.0](LICENSE).
