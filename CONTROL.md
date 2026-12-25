# Joro Control for Windows

Use **Control.cmd** with an already paired Joro on the generic 1532:00FD receiver. Extract the complete project before launching. The launcher compiles the desktop app locally with the Windows .NET Framework compiler. No administrator access, cloud account, startup item or additional driver is required. This is a separate dashboard. It does not add a device to Synapse.

![Joro Control with illustrative data at one backlight step](control-preview.png)

## Set and recall a brightness level

1. Leave the keyboard cable detached. Wake the Joro on HyperSpeed. Click **Refresh** if it was asleep.
2. Choose **Track for 30 s**. Press the keyboard backlight keys **F10** to dim or **F11** to brighten. Use Fn if needed for the printed function. Pause between presses so the display can catch up. F8 and F9 control the screen instead.
3. Stop tracking at a comfortable level and click **Save level**. This stores the displayed raw number in `%LOCALAPPDATA%\JoroControl\brightness.txt`. Saving replaces the previous target. To forget it, close the app and delete that single file.
4. Choose **Match saved level** after a change. The app checks which direction to go. Press the suggested key until the value matches. **Guide to off** targets zero without replacing the saved level. Neither button simulates a keypress.

On the test keyboard one press up from zero produced 12/255 (about 5%). One press down restored zero. Other steps may differ. A match refers to the reported profile 1 setting. Effects, idle dimming and power saving can affect what you actually see.

## Other controls and limits

- The [Joro manual](https://dl.razerzone.com/master-guides/RazerSynapse4/JORO-00000717-en.pdf#page=9) covers onboard shortcuts. Hold Fn and tap Right Alt to cycle profiles. White indicates profile 1. Use Fn + Ctrl + 1, 2, 3 or 4 for off, static, breathing or spectrum. Fn + Esc toggles power saving and can interrupt receiver queries.
- **Refresh** takes a snapshot. Battery, polling setting, sleep timer and expanded details stay at that snapshot until refreshed. Only the backlight bar updates during tracking. A valid profile other than 1 disables guidance. If the profile query fails, the app labels it unknown and can still track the profile 1 backlight. Refresh after changing profiles. A missing optional reading can produce a partial snapshot. Loss of the active Joro stops tracking and clears the display.
- [Battery](BATTERY.md) is an estimate. [Polling](INFO.md) is a reported setting. Sleep, profiles, effects and Snap Tap cannot be programmed from the dashboard. We found a [wired Joro brightness implementation](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L3992-L4015), but did not verify a wireless setter for this pairing.
- [Control.cs](Control.cs) and [Control.xaml](Control.xaml) use the validated queries in [Receiver.cs](Receiver.cs). Each backlight sample checks the active secondary, reads the profile 1 backlight directly and checks the slot again. The optional active-profile query runs only during a full refresh. Invalid getter replies receive up to two retries per field in the fallback path. Pairing commands are never retried by the dashboard. Workers share the CLI mutex. Polling runs only on request, about once per second for up to 30 seconds. The app does not monitor keystrokes.

## Verification and single-file build

Run `Joro.cmd test` and `Control.cmd test` for offline protocol and dashboard checks. Run `Control.cmd check` with an awake Joro for a receiver snapshot and an independent brightness sample. The latter sends feature queries and does not change settings.

To build a portable Windows executable, run this from the extracted folder in Command Prompt. It embeds the interface so you can move the resulting executable on its own.

```cmd
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%NET%\csc.exe" /nologo /target:winexe /main:ControlApp /out:JoroControl.exe /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:Control.xaml,Control.xaml Receiver.cs Control.cs
```
