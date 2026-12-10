# Logi Battery

[Русский](README.md) · **English**

A system tray widget for Windows 10 and 11. It shows the battery level of compatible Logitech devices and reminds you when it's time to charge them.

## [⬇ Download Logi Battery for Windows](https://github.com/Rom1ko315/logi-battery/releases/latest)

On the release page, download the `.exe` file from **Assets** and run it. The app is portable and works without G HUB or Logi Options+.

![Logi Battery card with demo battery levels](preview-en.png)

## Usage

- Hover over the tray icon to see battery levels. Click it to open a card with all detected devices.
- The right-click menu lets you refresh the battery, test the notification, enable start with Windows and switch the language. If the icon is hidden, look for it under the `^` arrow on the taskbar.
- The widget polls devices every two minutes. When a battery drops below **30%**, Windows shows a reminder. It fires again after the battery recovers to **33%** and drops below the threshold once more.

## Language

The interface is available in English and Russian. By default it follows the Windows display language: Russian on a Russian Windows, English otherwise. You can change it from the tray menu: **Language / Язык**. The choice is saved in `HKCU\Software\LogiBattery`.

## Compatibility

The widget reads data over HID++ 1.0 and 2.0. Support depends on the model, firmware and connection type. Compatible devices work through LIGHTSPEED, Unifying, Logi Bolt and some Nano receivers, as well as over USB or Bluetooth when HID++ is available.

G PRO Wireless, PRO X Superlight and G733 are handled in the code. Whether the battery can actually be read depends on Windows granting access to the HID interface. The `≈` sign marks an estimate based on voltage. Some devices report only a battery band, such as "Low" or "Good". The 30% reminder works only when a percentage is available. Devices without available battery data usually don't appear in the card.

The widget only sends read commands. It doesn't need internet access.

## Building

Run from the repository root in PowerShell on Windows with .NET Framework 4.8.

```powershell
.\build.ps1
```

The executable will be written to `dist\LogiBattery.exe`.

## License

The project is distributed under the [MIT](LICENSE) license.

Protocol references: the [HID++ 2.0 specification](https://lekensteyn.nl/files/logitech/logitech_hidpp_2.0_specification_draft_2012-06-04.pdf), [Solaar receivers](https://pwr-solaar.github.io/Solaar/devices/) and the [G733 measurement description](https://openlogi.org/hidpp/features/x1f20-adc-measurement).
