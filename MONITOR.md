# Joro Monitor for Windows

**Joro Monitor is read-only.** It displays information from an already paired Joro over 2.4 GHz. It cannot adjust brightness, apply a profile, change power settings, pair or reset devices, or update firmware. It works independently of Synapse and does not add a Synapse tile.

## Open the dashboard

1. Use 64-bit Windows with the .NET Framework 4.x compiler and WPF. Extract the full [project ZIP](https://github.com/RexYuan/joro-hyperspeed/archive/refs/heads/main.zip). If you have already built `JoroMonitor.exe`, you can run it directly.
2. Plug in exactly one paired generic HyperSpeed receiver (`1532:00FD`). Disconnect the Joro data cable and wake the keyboard. Briefly tap **F1 + F3 together** to return from Bluetooth to HyperSpeed.
3. Double-click **[Monitor.cmd](Monitor.cmd)** in the extracted folder. It compiles a temporary executable locally and removes it on normal exit. No administrator access, cloud account, additional driver or background service is required.

For monitoring, leave `Joro.cmd` alone. Running it without arguments starts the separate [pairing workflow](README.md#quick-start).

![Owner screenshot of Joro Monitor showing the connected Joro with a 30% backlight](monitor-preview.png)

## Read the display

| Field | Meaning on the keyboard pictured |
|---|---|
| Receiver and Joro IDs | `1532:00FD` identifies the USB receiver. `02DA` identifies the wireless Joro in its second slot. |
| Battery estimate | 100% represents a raw 255/255. The [battery test](BATTERY.md) has yet to verify a lower charge level. |
| Polling setting | 1,000 Hz is the reported configuration. Actual radio cadence and keypress latency remain [unmeasured](REPORT.md#input-timing). |
| Sleep timer | 15 minutes is the keyboard's idle setting. The monitor has its own one-minute pause. |
| Keyboard backlight | Profile 1 reports 76/255, rounded to 30%. The bar is a meter, with its own timestamp. Effects and idle dimming can affect the visible light. |
| Snapshot details | Expand this section for [firmware, mode, layout and raw values](INFO.md). These belong to the last full snapshot, so the brightness here may be older than the bar. |

**On-keyboard controls** lists physical shortcuts. Use **F10** to dim and **F11** to brighten, with Fn if needed. F8 and F9 affect the screen. One step up from zero on the tested keyboard produced 12/255 (5%). A step down restored zero. See the [Joro manual](https://dl.razerzone.com/master-guides/RazerSynapse4/JORO-00000717-en.pdf#page=9) for profiles and lighting effects.

## Updates and troubleshooting

Brightness updates about once per second. Other fields refresh about once a minute. **Refresh** requests a full snapshot immediately. Automatic reads pause while minimized or after one minute without PC input. Restore the window or resume activity to continue. Close the window to stop monitoring.

| Symptom | What to check |
|---|---|
| No active Joro | Check that typing works with the cable detached on HyperSpeed. Wake the keyboard. Failed reads clear the display and retry after five seconds while active. |
| Missing or duplicate receiver | Connect only one generic `1532:00FD`. Mouse-specific receivers are unverified. |
| Partial snapshot or dashes | An optional query failed validation. Other verified fields remain available. Wait for the connection to settle and press **Refresh**. |
| Brightness unavailable | A different detected profile hides the profile 1 reading. Refresh after switching profiles. If detection fails, the bar still reads profile 1 explicitly. |
| Another operation is running | Let the other Joro tool finish. Avoid running simultaneous copies. |

Read-only monitoring uses active USB feature queries. It checks Windows idle time without recording keys, saves no brightness preferences and runs no tray process. The effect of regular reads on battery life is unmeasured. See [agent and developer notes](AGENTS.md#joro-monitor) for query validation and fallback behavior.

## Verification and single-file build

Run `Joro.cmd test` and `Monitor.cmd test` for offline protocol and dashboard checks. Run `Monitor.cmd check` with an awake Joro for a receiver snapshot and an independent brightness sample. The latter sends feature queries and does not change settings.

To build a portable Windows executable, run this from the extracted folder in Command Prompt. It embeds the interface so you can move the resulting executable on its own.

```cmd
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%NET%\csc.exe" /nologo /target:winexe /main:MonitorApp /out:JoroMonitor.exe /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:Monitor.xaml,Monitor.xaml Receiver.cs Monitor.cs
```
