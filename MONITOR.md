# Joro Monitor for Windows

Use **Monitor.cmd** with an already paired Joro on the generic 1532:00FD receiver. Extract the complete project before launching. The launcher compiles the desktop app locally with the Windows .NET Framework compiler. No administrator access, cloud account, startup item or additional driver is required. This is a separate dashboard. It does not add a device to Synapse.

![Joro Monitor with illustrative data at one backlight step](monitor-preview.png)

## Read brightness automatically

Wake the Joro on HyperSpeed with its cable detached. The read-only bar shows profile 1 brightness and updates about once per second. Use **F10** to dim and **F11** to brighten, with Fn if needed. F8 and F9 affect the screen. On the tested keyboard one step from zero returned 12/255 (5%), then a step down restored zero. Effects and idle dimming can change the visible lighting independently of this setting.

The other fields refresh once per minute or when you press **Refresh**. The monitor pauses automatic reads while minimized or after one minute without PC input. Reads resume automatically on restore or activity. If disconnected, the display clears and retries every five seconds while active.

## What the monitor reads

- Battery is an estimate. Polling is the reported setting. Snapshot details have their own timestamp. A failed optional query can produce a partial snapshot.
- A different detected profile hides the profile 1 value. Refresh after changing profiles. If profile detection fails, the bar still reads profile 1 explicitly.
- [Monitor.cs](Monitor.cs) and [Monitor.xaml](Monitor.xaml) use [Receiver.cs](Receiver.cs) for slot checks before and after reading the backlight. Reads run sequentially. The app checks the system idle timer without capturing individual keys. It saves no preferences and sends no settings commands. The effect of regular reads on battery life is unmeasured.
- See the [Joro manual](https://dl.razerzone.com/master-guides/RazerSynapse4/JORO-00000717-en.pdf#page=9) for physical shortcuts.

## Verification and single-file build

Run `Joro.cmd test` and `Monitor.cmd test` for offline protocol and dashboard checks. Run `Monitor.cmd check` with an awake Joro for a receiver snapshot and an independent brightness sample. The latter sends feature queries and does not change settings.

To build a portable Windows executable, run this from the extracted folder in Command Prompt. It embeds the interface so you can move the resulting executable on its own.

```cmd
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%NET%\csc.exe" /nologo /target:winexe /main:MonitorApp /out:JoroMonitor.exe /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:Monitor.xaml,Monitor.xaml Receiver.cs Monitor.cs
```
