# Pair the Razer Joro with a 2.4 GHz HyperSpeed USB dongle

<img src="assets/joro-and-receiver.jpg" width="100%" alt="A 2.4 HyperSpeed USB dongle beside the Razer Joro name and RZ03-0236 model number on the underside of the keyboard">

We paired a **Razer Joro (RZ03-0236)** directly with a **generic Razer HyperSpeed replacement dongle (`1532:00FD`)** on Windows. The keyboard already supported HyperSpeed. We used no mouse, Synapse or firmware flash for pairing.

> **One-time release · No ongoing maintenance**
>
> I'm sharing these findings and tools as-is. I won't maintain this repository, provide support or accept contributions. Issues and pull requests are closed.
>
> **Forks are welcome.** Feel free to build on this work and publish your own version under [The Unlicense](LICENSE). [Start here for forks and AI agents](#building-on-this-work).

**What was tested.** An earlier tool paired one Joro with one unprovisioned receiver. The standalone pairing app passed offline tests. **A fresh pairing with this build remains unverified.** [Test evidence](docs/REPORT.md#validation-limits)

**Windows downloads** · [Download JoroPair.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroPair.exe) · [Download JoroMonitor.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroMonitor.exe) (optional)

Each EXE runs on its own. No ZIP, installer or compiler is needed. Both files are unsigned. [Check the file hashes](#verify-the-downloads).

[1. Identify the dongle](#1-identify-the-dongle) · [2. Pair the Joro](#2-pair-the-joro) · [3. Use Joro Monitor](#3-use-joro-monitor) · [Troubleshooting](#troubleshooting) · [Documentation](#documentation)

<a name="which-dongle"></a>

## 1. Identify the dongle

We used an **unprovisioned replacement dongle** with its original generic firmware. Look for **2.4 HyperSpeed** on the front and **RAZER** on the end.

<p align="center">
  <img src="assets/receiver-front.jpg" width="49%" alt="Front of the receiver marked 2.4 HyperSpeed">
  <img src="assets/receiver-back.jpg" width="49%" alt="Regulatory markings on the back of the receiver"><br>
  <img src="assets/receiver-end.jpg" width="49%" alt="RAZER embossed on the end of the receiver">
  <img src="assets/generic-receiver.jpg" width="49%" alt="The 2.4 HyperSpeed label remains visible when the receiver is in a USB port">
</p>

Windows 11 listed this receiver as **Razer Unify Dongle** under **Settings → Bluetooth & devices → Devices → Input**. The casing doesn’t say “Unify”. Similar-looking receivers can have different firmware, so verify the USB ID before pairing.

1. Plug the receiver into your Windows PC and open **Device Manager**.
2. Expand **Universal Serial Bus controllers** and look for the receiver. If you're unsure which entry it is, watch which one disappears and returns when you unplug and reconnect the idle receiver. Never interrupt an update.
3. Right-click the entry and choose **Properties → Details → Hardware Ids**. Look for `USB\VID_1532&PID_00FD`.

**Continue only if the ID matches.** If yours has a different ID or came with a mouse, see [receiver compatibility](docs/COMPATIBILITY.md). Don't select a substitute model in Razer's utility. It may reprogram the receiver.

<a name="quick-start"></a>

## 2. Pair the Joro

You’ll need **64-bit Windows with .NET Framework 4.8**, a spare receiver you own and a second input method such as the laptop keyboard or Windows On-Screen Keyboard. If this Joro was paired before and stopped typing, try [connection recovery](docs/RECOVERY.md) first.

> **Before pairing**
>
> **Pairing is stored on the receiver. There is no tested way to undo it.** The tool uses undocumented commands and refuses to overwrite an occupied or unfamiliar slot. Keep other Joros out of pairing mode. The tool checks the model but cannot distinguish individual keyboards by serial number.

1. **[Download JoroPair.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroPair.exe)** and save it to **Downloads**. If GitHub opens a file page, click **Download raw file**.
2. **Prepare the hardware.** Connect only one generic receiver. Close Monitor and other pairing utilities. Unplug the Joro's USB cable, set the keyboard to wireless and place it close to the receiver.
3. **Double-click JoroPair.exe** in Downloads. It checks the receiver first. If it says **Joro active**, skip to step 6. For any error, stop and check [troubleshooting](#troubleshooting).
4. **Confirm the empty slot.** When prompted, type `PAIR` using your other keyboard and press Enter. Press Enter alone to cancel.
5. **When the scan starts, hold F1 + F3 together on the Joro for three seconds.** Repeat only if another scan prompts you.
6. **Verify typing.** Once the tool reports **Joro active**, leave the cable detached. If safe, temporarily turn off PC Bluetooth and type in a blank document. Restore Bluetooth afterward. You can close the tool.

**For everyday switching, tap the keys briefly.** Tap **F1 + F3 together** to return to HyperSpeed. Tap **F1**, **F2** or **F3** alone to use an existing Bluetooth slot. The three-second hold is for pairing.

<a name="joro-monitor"></a>

## 3. Use Joro Monitor

<img align="right" width="48" height="48" src="assets/joro-hyperspeed.svg" alt="Joro Monitor receiver">

**Joro Monitor is optional and read-only.** It requires 64-bit Windows with .NET Framework 4.8. It shows connection status, battery estimate, polling setting, sleep interval, profile and lighting. The keyboard works with Monitor closed.

1. **[Download JoroMonitor.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroMonitor.exe)** and save it to **Downloads**. You can skip the pairing app if your Joro is already paired.
2. Connect the paired receiver, detach the keyboard cable and wake the Joro. If it’s on Bluetooth, briefly tap **F1 + F3** together.
3. **Double-click JoroMonitor.exe** and look for **JORO CONNECTED** at the top.

<img src="assets/monitor-preview.png" width="720" alt="Joro Monitor on Windows 11 showing a connected Joro, Profile 1 White, 100% battery estimate, 1,000 Hz polling, 15-minute sleep interval and spectrum cycling at 90% brightness">

**Last updated** tracks live readings. Expand **Snapshot details** to check when the full snapshot was taken, or click **Refresh** to request a new snapshot. Automatic checks pause when minimized or after a minute of inactivity. [Monitor guide](docs/MONITOR.md)

## Troubleshooting

| What you see | What to do |
|---|---|
| Download opens a GitHub file page | Click **Download raw file** for the EXE you want. [Verify the download](#verify-the-downloads) before running it. |
| No receiver or multiple receivers | Check the [hardware ID](#1-identify-the-dongle) and connect exactly one matching receiver. |
| Slot occupied or unfamiliar | Wake the Joro, tap **F1 + F3** and follow [connection recovery](docs/RECOVERY.md). An inactive pairing can still be stored. |
| No live Joro found | Check that the keyboard supports HyperSpeed. Move it closer and hold **F1 + F3** during the scan. |
| Enrollment unconfirmed or unexpected reply | Close other utilities. Run `JoroPair.exe status` in Command Prompt from the folder containing the EXE. [Interpret the result](docs/RECOVERY.md#typing-stopped) before retrying. |
| Monitor shows JORO DISCONNECTED | Check that the keyboard is awake, the cable is detached and HyperSpeed typing works. [Connection indicators](docs/MONITOR.md#connection-indicator) |
| Joro absent from Synapse 4 | This happened on our generic receiver even while typing worked. Use Bluetooth or wired USB to access Synapse. [Discovery findings](docs/SYNAPSE.md) |

## Settings and limitations

- **Profiles and function keys.** Hold **Fn** to see the profile color across the keyboard. Press **Fn + Right Alt** to cycle profiles. The regular F1–F12 preference set in Synapse over Bluetooth carried over to HyperSpeed. [Settings that carried over](docs/FAQ.md#do-settings-from-bluetooth-carry-over-to-hyperspeed)
- **Polling and power saving.** The keyboard reported **1,000 Hz** in normal mode. **Fn + Esc** toggled power saving, which Monitor showed as **Reduced**. The backlight went dark while the saved brightness stayed above zero. We did not measure radio cadence or keypress latency. [Timing tests](docs/REPORT.md#input-timing)
- **Sleep and dimming.** The sleep interval carried over from Bluetooth and appeared shared across profiles. A reported interval alone cannot confirm sleep is enabled. In the [one-minute dimming test](docs/MONITOR.md#dimming-and-sleep-are-separate), Bluetooth dimmed while HyperSpeed stayed bright after 75 seconds.[^dimming]

<a name="check-the-joro-battery-over-hyperspeed"></a>

## Command-line checks

Open Command Prompt in the folder containing the EXE. For PowerShell, use `.\JoroPair.exe` followed by the command name. These commands do not start pairing.

| Command | Result |
|---|---|
| `JoroPair.exe status` | Check whether the Joro is active or the second slot is empty. |
| `JoroPair.exe battery` | Read the battery estimate and charging flag once. |
| `JoroPair.exe info` | Read firmware, device mode, physical layout, polling and power settings. |
| `JoroPair.exe test` | Run 74 offline checks without accessing USB devices. |
| `start "" /wait JoroMonitor.exe test` | Test the dashboard offline in Command Prompt. Run `echo %ERRORLEVEL%` next. Zero means success. |

**Battery readings are experimental.** The tested receiver reported 100% (255/255). The investigation did not establish whether the estimate tracks discharge.

## Verify the downloads

In PowerShell, open the download folder and run `Get-FileHash .\JoroPair.exe` or `Get-FileHash .\JoroMonitor.exe`. Compare the SHA-256 value with the matching file below.

```text
JoroPair.exe     E1551B444E37A2ACE1245B3F9542AEF66904809DBF465D1B94791F61CD594B41
JoroMonitor.exe  998600EB25B1EAEBC8766CE39AB53FCA8DCDE8E2195FFB140143954FECCF6AAF
```

## Building on this work

### Build both apps locally

On 64-bit Windows with .NET Framework 4.8, clone your fork or extract the [source ZIP](https://github.com/RexYuan/joro-hyperspeed/archive/refs/heads/main.zip). Open Command Prompt in the folder containing `src`, `assets` and `tools`, then run

```cmd
tools\Build.cmd
```

The [build script](tools/Build.cmd) compiles and tests both apps offline. It needs no prebuilt EXEs, dongle, Visual Studio or package downloads. Run the copies in **`build\`** to try your changes. The downloads at the repository root stay unchanged.

<details>
<summary>Compiler, source files and embedded resources</summary>

Both builds use `%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`. The script contains the exact compiler flags. For a source-only build, keep that script and the six files below in their original folders.

| Output | Compiler inputs |
|---|---|
| `build\JoroPair.exe` | [Pair.cs](src/Pair.cs) provides the console entry point, [Receiver.cs](src/Receiver.cs) handles USB communication and [Tests.cs](src/Tests.cs) supplies the offline tests. |
| `build\JoroMonitor.exe` | [Monitor.cs](src/Monitor.cs) and the same [Receiver.cs](src/Receiver.cs) compile against WPF. The compiler embeds [Monitor.xaml](src/Monitor.xaml) and the [Windows icon](assets/joro-hyperspeed.ico). |

The script runs each new executable with the `test` argument. Look for **Offline checks passed**. If compilation fails, check the compiler path above and the adjacent `WPF` folder. For a Monitor build with console output, use `tools\Build.cmd console`.

</details>

### Where to start in the code

| Your goal | Where to start |
|---|---|
| Understand or change pairing | Start at [Pair.cs](src/Pair.cs) and follow [the observed sequence](docs/PROTOCOL.md#observed-workflow) through `Protocol.Run` in [Receiver.cs](src/Receiver.cs). Add a simulated reply sequence in [Tests.cs](src/Tests.cs) first. |
| Investigate another receiver | Start with [receiver identification](docs/AGENTS.md#2-identify-the-target-without-sending-device-specific-commands). Compare the device with the [tested receiver](docs/COMPATIBILITY.md). A PID change alone cannot establish compatible slot layouts or commands. |
| Customize Joro Monitor | Edit [Monitor.xaml](src/Monitor.xaml) for layout and [Monitor.cs](src/Monitor.cs) for refresh behavior. Use the [build instructions](docs/MONITOR.md#verification-and-single-file-build) to produce your own EXE. |
| Build a battery or tray app | Read [the tray guide](docs/BATTERY.md#building-a-tray-indicator) and follow `Protocol.Battery` in [Receiver.cs](src/Receiver.cs). Only the full-charge reading was verified. |

**Working with an AI agent?** Open your fork as its workspace and give it a specific goal. You can start with this prompt.

> Read [docs/AGENTS.md](docs/AGENTS.md#starting-a-fork) and [docs/EXPERIMENTS.md](docs/EXPERIMENTS.md). My goal is [describe the change]. Identify the relevant code and tests, run the offline checks and explain what still needs hardware validation. Ask me before communicating with a device. Keep all changes in my fork.

## Documentation

### Setup and daily use

| Guide | What you'll find |
|---|---|
| [FAQ](docs/FAQ.md) | Common pairing questions, switching modes and Synapse settings. |
| [Compatibility](docs/COMPATIBILITY.md) | Tested receiver IDs, starting conditions and limits of the evidence. |
| [Recovery](docs/RECOVERY.md) | Restore typing while preserving an existing pairing. |
| [Monitor](docs/MONITOR.md) | Dashboard fields, shortcuts, troubleshooting, file verification and build instructions. |
| [Battery](docs/BATTERY.md) | Battery readings, discharge tests and notes for tray app developers. |
| [Device information](docs/INFO.md) | How to interpret `JoroPair.exe info`, including firmware, layout and mode codes. |

### Research and development

| Guide | What you’ll find |
|---|---|
| [Synapse](docs/SYNAPSE.md) | Why the generic receiver failed discovery and how wired and Bluetooth modes compared. |
| [Hardware report](docs/REPORT.md) | The pairing method, hardware validation and limits of the timing tests. |
| [Experiment index](docs/EXPERIMENTS.md) | A short list of what worked, what failed and what remains open. |
| [Investigation journal](docs/JOURNAL.md) | The chronological investigation, decisions, manual tests and cost estimates. |
| [HID protocol](docs/PROTOCOL.md) | Receiver commands, replies and [machine-readable examples](docs/protocol.json). |
| [Agent guide](docs/AGENTS.md) | How to start a fork, test changes offline and investigate other receivers while preserving pairings and firmware. |

<a name="investigation"></a>

## Validation and project history

On the tested receiver, the Joro occupied the second slot while the first stayed inactive. Typing survived receiver reconnection and keyboard power cycling. Wired and Bluetooth typing still worked. The owner also confirmed typing on a Mac with the paired receiver. The tools run on Windows.

The Joro appeared as `02DA` over HyperSpeed, `02CD` over USB and `02CE` over Bluetooth. The generic receiver stayed at `1532:00FD`. Other models may use different slot layouts and commands. Follow the [agent guide](docs/AGENTS.md) before adapting the [source](src/Receiver.cs) or [tests](src/Tests.cs).

**Estimated effective AI time to validate pairing was 14 min 20 s** using GPT-6.3 Astra (medium) in Codex. Of 1 h 06 min 37 s elapsed, the [time and cost ledger](docs/JOURNAL.md#11-time-and-cost-ledger) excludes 52 min 17 s awaiting manual tests, including overlapping work. Estimated token cost through the 09:20 completion message was **US$6.91** at standard API rates. Actual billing may differ. The tools run offline without AI.

Independent research. No affiliation with Razer. No vendor firmware or vendor applications are included. [The Unlicense](LICENSE)

[^dimming]: The owner later confirmed that the backlight dimmed on HyperSpeed. The time to dim was not measured.
