# Joro Monitor for Windows

[README](../README.md) · [All guides](../README.md#documentation) · [Open the dashboard](#open-the-dashboard) · [Troubleshooting](#updates-and-troubleshooting) · [Onboard profiles](#onboard-profiles) · [Build and test](#verification-and-single-file-build)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

**Joro Monitor is read-only.** It displays information from an already paired Joro over 2.4 GHz. It cannot adjust brightness, apply a profile, change power settings, pair or reset devices, or update firmware. It works independently of Synapse and does not add a Synapse tile.

## Open the dashboard

1. Use 64-bit Windows with .NET Framework 4.8. Open the extracted project folder or [download JoroMonitor.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroMonitor.exe) to **Downloads**. If GitHub opens a file page, click **Download raw file**. The executable is unsigned. [Check the file hash](#check-the-file-hash) before opening it.
2. Plug in exactly one paired generic HyperSpeed receiver (`1532:00FD`). Disconnect the Joro data cable and wake the keyboard. Briefly tap **F1 + F3 together** to return from Bluetooth to HyperSpeed.
3. Double-click **JoroMonitor.exe** in the folder you chose. Look for **JORO CONNECTED**.

**Optional local build.** To build from source instead, extract the full [project ZIP](https://github.com/RexYuan/joro-hyperspeed/archive/refs/heads/main.zip) and double-click **[tools/Monitor.cmd](../tools/Monitor.cmd)**. It compiles a temporary executable locally and removes it on normal exit. No administrator access, cloud account, additional driver or background service is required.

For monitoring, leave `Joro.cmd` alone. Running it without arguments starts the separate [pairing workflow](../README.md#quick-start).

This Windows 11 screenshot shows live readings from the paired Joro. The header shows the connection, active profile and power-saving state. **Last updated** in the footer marks the latest successful dashboard refresh. Expand **Snapshot details** for the separate time of the last full or partial snapshot. Battery and other snapshot fields can be older than the live readings.

![Joro Monitor showing HyperSpeed connected, power saving off, Profile 1 / White and spectrum cycling at 90% brightness](../assets/monitor-preview.png)

## Connection indicator

The **HyperSpeed 2.4 GHz** header shows the connection status.

- **JORO CONNECTED** means the receiver reports the Joro active.
- **JORO DISCONNECTED** means the receiver is present but its secondary slot is empty or the remembered Joro is inactive. Bluetooth, sleep and power-off can look the same.
- **NO RECEIVER** means Windows found no matching receiver interface.
- **RECEIVER BUSY** means another tool held the shared lock for over 2.5 seconds. Monitor waits in the background for shorter operations.
- **STATUS UNKNOWN** covers ambiguous devices, a connected cable or failed communication. The explanation appears below the title.
- **CHECKS PAUSED** means idle monitoring stopped. Resume PC activity to check again. Minimized windows also pause and refresh on restore.

## Read the display

| Field | How to read the screenshot |
|---|---|
| Receiver and Joro IDs | `1532:00FD` identifies the USB receiver. `02DA` identifies the wireless Joro in its second slot. |
| Battery estimate | 100% represents a raw 255/255. The [battery test](BATTERY.md) has yet to verify a lower charge level. |
| Polling setting | 1,000 Hz in normal operation. Reduced matches the observed power-saving pattern. The indicator in the header switches automatically between **Power saving ON** and **Power saving OFF**. A dash means the mode is unknown. The badge is inferred from polling codes. Actual radio cadence and keypress latency remain [unmeasured](REPORT.md#input-timing). |
| Sleep interval | In the screenshot the receiver reported 15 minutes. A duration alone cannot confirm whether automatic sleep is enabled. The monitor has its own one-minute pause. A change to 1 minute in Synapse over Bluetooth carried over to HyperSpeed. [One-minute experiment](JOURNAL.md#one-minute-timer-and-two-second-receiver-sampling). |
| Backlight setting | Profile 1 shows Spectrum cycling at 230/255 (90%). The separate battery estimate is 100%. Effects and idle dimming can affect the visible light. |
| Snapshot details | Expand this section for [firmware, mode, layout and raw values](INFO.md). These belong to the last full snapshot, so the profile, polling and lighting details can lag behind the live readings. |

**On-keyboard controls** lists physical shortcuts. Use **F10** to dim and **F11** to brighten, holding Fn for those shortcuts if the top row defaults to standard F1–F12. The [function-key preference](FAQ.md#do-settings-from-bluetooth-carry-over-to-hyperspeed) persisted in this test. Monitor does not read that preference. F8 and F9 affect the screen. One step up from zero on the tested keyboard produced 12/255 (5%). A step down restored zero. See the [Joro manual](https://dl.razerzone.com/master-guides/RazerSynapse4/JORO-00000717-en.pdf#page=9) for profiles and lighting effects.

## Updates and troubleshooting

The power-saving badge, polling setting, lighting effect and brightness update about once per second. The profile badge updates about every two seconds. The sleep timer refreshes when the active profile changes. A full snapshot runs about once a minute. **Refresh** requests a full snapshot immediately. Automatic reads pause while minimized or after one minute without PC input. Restore the window or resume activity to continue. Close the window to stop monitoring.

| Symptom | What to check |
|---|---|
| No active Joro | Check that typing works with the cable detached on HyperSpeed. Wake the keyboard. Failed reads clear the display and retry after five seconds while active. |
| Missing or duplicate receiver | Connect only one generic `1532:00FD`. Mouse-specific receivers are unverified. |
| Partial snapshot or dashes | An optional query failed validation. Other verified fields remain available. Wait for the connection to settle and press **Refresh**. |
| Brightness unavailable | Allow about two seconds after switching. If no profile reply arrives, Monitor explicitly labels the profile 1 fallback. An invalid numeric profile hides lighting. |
| Receiver busy | Let the other Joro tool finish. Avoid running simultaneous copies. |

Read-only monitoring uses active USB feature queries. It checks Windows idle time without recording keys, saves no brightness preferences and runs no tray process. The effect of regular reads on battery life is unmeasured. See [agent and developer notes](AGENTS.md#joro-monitor) for query validation and fallback behavior.

## Recovery and idle behavior

On the tested Windows PC, unplugging the receiver cleared the dashboard. Plugging it back in restored both typing and readings without Refresh or re-pairing.

With power saving off, Monitor visible and the PC untouched, the 15-minute timer was followed by an inactive receiver slot at the 16-minute check. The Joro ID was still present. Waking the keyboard restored typing and readings automatically. Monitor pauses after one minute without PC input, so this test leaves open what happens if the mouse keeps Monitor active. See the [test log](JOURNAL.md#profile-shortcut-and-idle-trial).

With power saving on, the receiver still reported the slot active at 16 and 17 minutes. This single difference does not establish whether the keyboard slept or how much power it used. [Battery observations](BATTERY.md#two-short-idle-trials).

## Onboard profiles

Hold **Fn** alone to see the current profile color without changing profiles. On the tested Joro the whole keyboard lit up. Hold **Fn** and tap **right Alt** to cycle. The owner identified all five colors on the tested Joro. The receiver reported the following values across two trials.

| Color shown while holding Fn | Profile code |
| --- | --- |
| White | 01 |
| Red | 02 |
| Green | 03 |
| Blue | 04 |
| Cyan | 05 |

One tap of Fn + right Alt from cyan returned to white (05 → 01). The first trial cycled through only white, red and green. The number of visible colors alone does not establish the contents of every slot.

Look below Refresh for a colored dot and a label such as **Profile 4 / Blue**. This badge tracks the active slot automatically. **Profile unknown** means a missing or unfamiliar response. A dash means there is no current reading. Lighting follows the selected profile. The receiver query does not return Synapse profile names.

On Bluetooth, Synapse displayed different profile names even while the On-Board Memory panel showed four loading indicators. The wired USB panel allowed the owner to open a profile dropdown. If the panel stalls, try a USB data cable. On HyperSpeed, the owner observed profile switching without a Synapse notification.

## Profile lighting and sleep

Green reported Static at 179/255 (70%) after a physical brightness change. White and red still reported Off at 255/255. The receiver accepted separate brightness and effect queries for all five profiles.

The **Sleep interval** tile reports the duration returned over HyperSpeed. It cannot read the Synapse Wireless Power Saving switch. The separate **Power saving** badge tracks the Fn + Esc polling pattern. On this unit, red and green both returned 15 minutes after Bluetooth configuration and both returned 5 minutes after a wired session, even though the owner had selected different times in Synapse. The query has no verified profile selector. In a follow-up, the owner set 1 minute once in wired Synapse. Switching profiles in Synapse kept that value. On HyperSpeed, Monitor then read 60 seconds on both red and green, while the lighting readings differed (red Off at 40%, green Static at 5%). Treat sleep as a shared setting on this setup. Internal storage and other firmware versions remain unverified.

## Automatic sleep switch

The wired Synapse screen showed Wireless Power Saving off with the 1-minute choice still highlighted. The receiver later returned 60 seconds on HyperSpeed. That number alone does not establish whether sleep is enabled. The [Joro guide](https://dl.razerzone.com/master-guides/RazerSynapse4/JORO-00000717-en.pdf#page=23) describes a switch for automatic sleep. Whether that switch takes effect on this generic receiver remains unresolved.

The owner saw dark keys and we observed an inactive slot once. A second run showed an active slot roughly 70 seconds after wake before a USB connection interrupted the test. Neither observation establishes a mandatory wireless timeout. See the [test log](JOURNAL.md#wireless-power-saving-disabled-in-synapse).

## Lighting effects

Monitor and `Joro.cmd info` read the configured effect for the selected profile directly from the receiver with Synapse closed. The live label updates beside the brightness percentage. The keyboard shortcuts change the effect. Monitor stays read-only.

| Shortcut | Effect | Reply byte |
| --- | --- | --- |
| Fn + Ctrl + 1 | Off | 00 |
| Fn + Ctrl + 2 | Static | 01 |
| Fn + Ctrl + 3 | Breathing | 02 |
| Fn + Ctrl + 4 | Spectrum cycling | 03 |

**Off at 100% is valid.** Off disables the effect while the stored brightness remains at 255/255. The static green RGB bytes also persisted during cycling. The app does not claim to know which color is visible at a particular instant. An unavailable or unfamiliar effect is never treated as Off. See the [receiver query](INFO.md#lighting-effect-readout).

## Dimming and sleep are separate

The sleep timer comes from the receiver. The brightness meter shows the configured brightness level. Neither reading tells us the dim timer, whether dimming is disabled, or how bright the keys look right now. Monitor has no verified receiver query for dim timing. It does not read Synapse settings or require Synapse to run.

**Our generic HyperSpeed setup ignored the one-minute dim setting.** With sleep at 15 minutes, dimming at 1 minute, power saving off and the keys initially bright, the owner observed the following after about 75 seconds of inactivity.

| Connection | Synapse open | Synapse exited |
| --- | --- | --- |
| Bluetooth | Dimmed | Dimmed |
| HyperSpeed via generic 00FD | Stayed bright with Monitor running | Stayed bright with Monitor closed |

This comparison applies to one keyboard and this receiver route. It does not establish where the dim timer is stored or how other receivers behave. The [Joro manual](https://dl.razerzone.com/master-guides/RazerSynapse4/JORO-00000717-en.pdf#page=23) describes the two settings separately.

## Power saving test

On one Joro reporting firmware 1.03 over HyperSpeed, the owner pressed F11 once from zero, then Fn + Esc. Typing continued. The keys went dark while the profile 1 setting still read 12/255 (5%). Fn + Esc brought the light back. F10 restored zero. The timer stayed at 15 minutes and the battery estimate at 100%. This short test cannot establish battery life.

| Stage | Legacy 00/85 | Extended 00/C0 | Profile 1 setting | Visible keys |
| --- | --- | --- | --- | --- |
| Baseline | 01 | 00 08 | 0% | Dark |
| Saving on, two readings | 01 | 00 20 | 5% | Dark |
| Saving off | 01 | 00 08 | 5% | Lit |
| After F10 | 01 | 00 08 | 0% | Dark |

[Razer describes reduced polling and disabled lighting](https://www.razer.com/gaming-keyboards/razer-joro). We could still read these fields through the receiver. The original dashboard showed Unknown during the test. The updated dashboard displays **Reduced** for this exact pair of replies. This is an inference from one keyboard. We have no independent rate measurement or dedicated power-saving flag.

The owner verified both transitions on the updated Windows executable without clicking Refresh. The badge went OFF → ON → OFF and polling went 1,000 Hz → Reduced → 1,000 Hz.

To repeat, note the starting brightness and mode. Start in normal mode with visible lighting, press Fn + Esc once, and wait a few seconds for ON and Reduced without clicking Refresh. Compare the setting with the keys. Press Fn + Esc again, check for OFF and 1,000 Hz, then restore the starting brightness. Monitor only reads the device.

## Check the file hash

Open PowerShell in the folder containing the downloaded executable and run `Get-FileHash .\JoroMonitor.exe`. Compare the SHA-256 value with the one below for this revision. A locally compiled copy can have a different hash.

```text
C7B66DDD5D67B15C7D3B84874C78F18A59BEC8B570A8669A5A70F4E705F4D752
```

## Verification and single-file build

Run `Joro.cmd test` and `tools\Monitor.cmd test` for offline protocol and dashboard checks. Run `tools\Monitor.cmd check` with an awake Joro for a receiver snapshot and a separate live polling and brightness sample. The latter sends feature queries and does not change settings.

To build a portable Windows executable, run this from the extracted folder in Command Prompt. The executable embeds the interface and the [Windows taskbar icon](../assets/joro-hyperspeed.ico). Keep the original folder layout when building. The [SVG source](../assets/joro-hyperspeed.svg) shows the full receiver label. The icon uses the lettering from the [front photo](../assets/receiver-front.jpg) and shortens the USB plug to make a square silhouette. Windows icon sizes below 96 pixels use just the enlarged 2.4 mark.

```cmd
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%NET%\csc.exe" /nologo /target:winexe /main:MonitorApp /win32icon:assets\joro-hyperspeed.ico /out:JoroMonitor.exe /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:src\Monitor.xaml,Monitor.xaml src\Receiver.cs src\Monitor.cs
```
