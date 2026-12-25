<img align="right" width="48" height="48" src="joro-hyperspeed.svg" alt="Joro Monitor receiver">

# Razer Joro HyperSpeed pairing without a mouse

**Can I use the Razer Joro (RZ03-0236) over 2.4 GHz without owning a compatible Razer mouse?**

**Yes, with the tested unprovisioned generic Razer HyperSpeed replacement USB dongle (`1532:00FD`).** Its second slot accepted the Joro while the first stayed inactive. On Windows, run [Joro.cmd](Joro.cmd), type **PAIR** when prompted, then hold **F1 + F3** together for three seconds during discovery. No firmware flash, Synapse installation or background service is required.

**Synapse 4 limitation:** On the tested setup, the Joro worked for typing over 2.4 GHz but **did not appear in Synapse 4**. It appeared after switching to Bluetooth and disappeared again on returning to HyperSpeed. For Synapse access, tap an existing Bluetooth slot (F1, F2 or F3). Briefly press **F1 + F3 together** to return to 2.4 GHz. [What was tested](FAQ.md#why-does-my-joro-disappear-from-synapse-4-on-24-ghz)

**Which onboard profile is active?** Hold **Fn** alone to see the profile color across the keyboard. Hold **Fn** and tap **right Alt** to cycle. We verified [all five receiver profile codes](MONITOR.md#onboard-profiles) over HyperSpeed, including the change from cyan (05) back to white (01).

**Prefer regular F1–F12 keys?** The owner set the top row to standard function keys in Synapse over Bluetooth, closed Synapse and switched to HyperSpeed. F1–F12 still worked without holding Fn. [Which settings carry over?](FAQ.md#do-settings-from-bluetooth-carry-over-to-hyperspeed)

**Already paired? Get Joro Monitor for Windows**

Use this read-only dashboard on 64-bit Windows with .NET Framework 4.8. For first-time pairing, follow the [quick start](#quick-start) instead.

1. Click **[Download JoroMonitor.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroMonitor.exe)** and save it to **Downloads**. If GitHub opens a file page, click the **Download raw file** arrow. You only need this one file.
2. Plug in your paired receiver, unplug the keyboard cable and wake the Joro. If it is on Bluetooth, briefly press **F1 + F3** together.
3. Open **File Explorer → Downloads** and double-click **JoroMonitor.exe**. Look for **JORO CONNECTED** at the top.

The portable app is unsigned. [Check the file hash or build from source](MONITOR.md#open-the-dashboard). [Screenshot](monitor-preview.png) · [User guide](MONITOR.md) · [Agent guide](AGENTS.md#joro-monitor)

**What polling rate does the Joro report?** In normal operation, two HyperSpeed queries both indicated **1,000 Hz** without any manual polling adjustment. With **Fn + Esc** power saving on, Monitor automatically shows **Power saving ON** and **Reduced**. The backlight setting can stay above zero while the keys are dark. [Power-saving test](MONITOR.md#power-saving-test). The receiver and wired Joro also requested a 1 ms USB interval. Actual radio cadence, switch scanning and physical keypress latency remain unmeasured. [Timing tests](REPORT.md#input-timing)

**Check settings without switching to Bluetooth.** With the keyboard awake on HyperSpeed and its cable detached, run `Joro.cmd info` in Command Prompt or `.\Joro.cmd info` in PowerShell. Changing the sleep timer from 15 minutes to 1 in Synapse over Bluetooth carried over to HyperSpeed. [Timed sleep test](JOURNAL.md#one-minute-timer-and-two-second-receiver-sampling).

**The keys stayed bright past the one-minute dim timer on HyperSpeed.**[^dimming] With dimming set to 1 minute and sleep set to 15 minutes, the keys stayed bright over the generic 1532:00FD receiver even with both Synapse and Monitor closed. Bluetooth dimmed with Synapse open or closed. [Test conditions and results](MONITOR.md#dimming-and-sleep-are-separate). The command also checks battery, firmware and polling. [Reading the results](INFO.md)

**Check the receiver first.** The Joro can be missing from the Razer USB HyperSpeed Dongle Utility and the Synapse 4 pairing button can be disabled. Check Device Manager for `USB\VID_1532&PID_00FD` before trying this workaround. A different PID, including a mouse-specific receiver, is **untested**. Do not pick a substitute keyboard in the official utility.

[Download ZIP](https://github.com/RexYuan/joro-hyperspeed/archive/refs/heads/main.zip) · [Quick start](#quick-start) · [FAQ](FAQ.md) · [HID protocol](PROTOCOL.md) · [Research other dongles](AGENTS.md)

**Community preview · 0.1.0** · One keyboard and receiver pair tested. The owner also confirmed typing on a Mac after pairing on Windows. The tool itself runs on Windows only.

<img src="joro-and-receiver.jpg" width="720" alt="The generic HyperSpeed USB receiver resting beside the Joro model label on the underside of the keyboard">

Already paired? [Check the battery without switching to Bluetooth](#check-the-joro-battery-over-hyperspeed).

**Why is the tile missing?** On our installation Synapse detected the Unify dongle but found no usable device manifest for `00FD`. Its detector classified the receiver as unknown. Wired USB and Bluetooth reached the available state. HyperSpeed stayed at mode `00` and typing worked. [Log evidence and controlled comparison](SYNAPSE.md#where-discovery-fails)

## Which dongle?

| Front | Back | End |
|:---:|:---:|:---:|
| ![Front marked 2.4 HyperSpeed](receiver-front.jpg) | ![Rear with regulatory markings](receiver-back.jpg) | ![End embossed RAZER](receiver-end.jpg) |
| 2.4 HyperSpeed | Certification IDs | RAZER |

**There is no “Unify” marking on the casing.** Windows reported **Razer Unify Dongle** as the USB product description on the test machine. Use the hardware ID **1532:00FD** to identify the receiver. Similar-looking dongles may have different firmware.

The [receiver in use](generic-receiver.jpg) was still running generic firmware when we paired the Joro. A model-specific receiver with no mouse connected is a different starting point. Run `Joro.cmd status` from Command Prompt to check for an empty second slot. The USB ID stays the same after pairing.

If a previously paired keyboard stops typing, start with [connection recovery](RECOVERY.md) before running the pairing workflow.

## Quick start

1. Choose **Code → Download ZIP** on GitHub. Extract the entire ZIP to a local folder.
2. Plug in **one** generic replacement receiver. Close other pairing utilities. Disconnect the Joro cable, switch the keyboard to wireless mode and keep it close. Keep other keyboards out of pairing mode.
3. Double-click **Joro.cmd**. It builds the included C# source locally with the Windows .NET Framework compiler. If it reports an active Joro, you're done.
4. For an empty receiver, type **PAIR** and press Enter using another input method, such as the laptop keyboard or Windows On-Screen Keyboard. During the scan, hold **F1 + F3 together for three seconds** on the Joro. Repeat at the next prompt if needed.
5. When the tool reports an active Joro, try typing with the cable detached and PC Bluetooth temporarily off, if safe. Restore Bluetooth afterward. Unplug and reconnect the receiver to check persistence.

**Daily use:** Tap **F1 + F3 together** to return to HyperSpeed from Bluetooth. Tap one existing Bluetooth slot key (F1, F2 or F3) to switch back. You can close the utility.

## Before you run it

This unofficial tool uses undocumented receiver commands. Pairing can persist on the receiver. Use a spare generic receiver you own. The tool does not authenticate an individual keyboard by serial number. Keep other Joros away. It refuses an occupied or unfamiliar slot and contains no reset, unpair or firmware commands. There is no tested undo procedure. Avoid selecting a substitute model in the official replacement utility, which can start firmware provisioning.

This is an unsigned source distribution. Review the [launcher](Joro.cmd) and [code](Receiver.cs) before running. Requires a 64-bit Windows installation with the .NET Framework 4.x compiler. No downloads, admin rights or PowerShell policy changes are part of the procedure. If your system blocks execution, stop and follow your organization's policy.

## Joro Monitor

**Read-only.** Joro Monitor displays what the receiver reports. It cannot pair devices, change settings or update firmware. The backlight bar is a meter. The shortcuts shown in the window are keys you press on the keyboard.

With one paired `1532:00FD` receiver connected, unplug the keyboard cable and wake the Joro on HyperSpeed. **[Download JoroMonitor.exe](https://github.com/RexYuan/joro-hyperspeed/raw/refs/heads/main/JoroMonitor.exe)** and run it directly on Windows. The portable build is unsigned. [Check its SHA-256](MONITOR.md#open-the-dashboard) or build locally with **[Monitor.cmd](Monitor.cmd)** in the extracted folder. The separate `Joro.cmd` launcher starts the pairing workflow.

<img src="monitor-preview.png" width="720" alt="Joro Monitor connected over HyperSpeed 2.4 GHz with power saving off, Profile 1 / White, 100% battery, 1,000 Hz polling, a 15-minute sleep interval and spectrum cycling at 90% brightness">

*Joro Monitor on Windows 11, connected over HyperSpeed with Profile 1 (White) and spectrum cycling at 90% brightness. The dashboard is read-only. Last updated in the footer tracks live readings. Expand Snapshot details to see when the full snapshot was taken.*

The [HyperSpeed 2.4 GHz connection indicator](MONITOR.md#connection-indicator), power-saving badge, polling setting, [lighting effect](MONITOR.md#lighting-effects) and brightness update automatically about once a second while monitoring is active. The active profile badge updates about every two seconds and shows both number and color. Lighting follows the selected profile. Monitor rereads the sleep timer on a profile change and at each minute refresh. On our setup [sleep behaved as a shared setting](MONITOR.md#profile-lighting-and-sleep). Red and green reported different lighting and the same timer. **Sleep interval** displays a duration even when the Synapse switch is off. The [enable state is unverified](MONITOR.md#automatic-sleep-switch). **Refresh** requests a new snapshot. Minimize the app to pause automatic reads. On the tested PC, readings recovered automatically after receiver reconnection and keyboard wake. [Idle trials and limits](MONITOR.md#recovery-and-idle-behavior). [How to interpret the readings and troubleshoot](MONITOR.md)

## Check the Joro battery over HyperSpeed

Leave the receiver plugged in, disconnect the keyboard cable and wake the Joro on 2.4 GHz. Double-click [Battery.cmd](Battery.cmd) or open Command Prompt in the extracted folder and run

```cmd
Joro.cmd battery
```

In PowerShell use `.\Joro.cmd battery`. The command reads once and exits. You can use it while the Joro is missing from Synapse 4. It leaves pairing and power settings alone.

Our tested generic receiver returned this result.

```text
Joro battery estimate: 100% (raw 255/255), not charging.
```

**Experimental.** So far we've seen only the full-scale reading on one pair. We haven't verified whether it changes as the battery drains. If the command reports no active Joro, check that typing works over HyperSpeed, then retry. You don't need to re-pair.

[Pending Bluetooth comparison and recording sheet](BATTERY.md#current-bluetooth-first-comparison) · [Troubleshooting](BATTERY.md) · [Notes for tray app developers and AI agents](BATTERY.md#building-a-tray-indicator)

## Troubleshooting

| Message | Next step |
|---|---|
| Found 0 | Check Device Manager → Properties → Details → Hardware Ids for `VID_1532&PID_00FD`. Other receiver models are unsupported. |
| Found more than one | Unplug every other matching receiver. |
| Slot occupied or unfamiliar | Wake the Joro and tap F1 + F3. Check status. An inactive pairing can still be stored. |
| No live Joro | Hold both keys during the scan, within a few inches of the receiver. Check that the keyboard supports HyperSpeed. |
| Unconfirmed or invalid reply | Close other utilities and check status before retrying. Do not flash firmware to troubleshoot. |

## Investigation

[Experiment index](EXPERIMENTS.md) · [Complete journal](JOURNAL.md) · [Connection recovery](RECOVERY.md) · [Agent instructions](AGENTS.md) · [Protocol examples](protocol.json)

**14 min 20 s estimated effective AI time** to validate the hardware pairing with **GPT-6.3 Astra (medium)** in Codex. Estimated token cost at standard API rates was **US$6.91** through the 09:20 hardware completion message. Actual billing may differ. The utility itself runs offline without AI.

The investigation took 1 h 06 min 37 s elapsed, including 52 min 17 s with manual tests outstanding. The estimate subtracts those entire windows, including overlapping work. It is not metered model runtime.

[Investigation journal](JOURNAL.md) · [Time and cost ledger](JOURNAL.md#11-time-and-cost-ledger) · [Hardware report](REPORT.md)

## Verify or develop

From Command Prompt in the extracted folder, run `Joro.cmd status` to query the receiver without pairing, or `Joro.cmd test` for 74 offline checks. The launcher compiles into a temporary directory and removes its build after normal exit. The compiled program defaults to status.

`Joro.cmd info` also reports [device mode and physical layout](INFO.md#device-mode-and-physical-layout). The tested Joro reported likely normal operation (`00`) and US English keys (`01`). The second layout byte (`00`) may indicate a black edition. These fields do not determine the Windows input language or Snap Tap status.

The Joro appeared as **02DA** during live wireless discovery, **02CD** over USB and **02CE** over Bluetooth. The wireless ID identifies the keyboard model in the scan. It is not the USB receiver PID.

## Can an AI agent help with a different HyperSpeed dongle?

**Yes for investigation. Pairing is verified only on the generic `1532:00FD`.** If your receiver came with a mouse or has another PID, start with the [agent guide](AGENTS.md). Keep existing pairings intact. Changing the PID in the utility alone is unsafe because the slot layout and commands may differ.

Give your agent this prompt along with the repository:

> Read AGENTS.md and identify my receiver using Windows device information first. Compare its interfaces and existing pairing history with the tested 00FD. Find model-specific evidence before proposing any device commands. Preserve my mouse pairing and Joro firmware. Report what is known, what is uncertain and the least invasive next test. Ask before sending any device-specific requests.

| Research task | Available now | Proposed additions, not shipped |
|---|---|---|
| Identify the receiver | [Inventory steps](AGENTS.md) and [utility investigation](JOURNAL.md) | `RESEARCH.md` with the full 31-profile analysis, `receiver-profiles.json` and a descriptor-only `PROBE.cs` |
| Compare exchanges | [Protocol tables](PROTOCOL.md), [JSON reference](protocol.json) and [offline tests](Tests.cs) | `TRACES/` with sanitized exchanges from additional hardware |
| Adapt and validate | [Agent workflow](AGENTS.md), prompt above and [compatibility report](COMPATIBILITY.md) | A dedicated `PORTING.md` and standalone `AGENT_PROMPT.md` |

The 31 profiles belong to the official replacement utility. They are not a list of receivers confirmed to work with the Joro.

[Tests](Tests.cs) · [The Unlicense](LICENSE)

Independent community project. No affiliation with Razer. No vendor firmware or application binaries are included.

[^dimming]: The owner later saw the keys dim on 2.4 GHz. The time to dim was not measured, and we do not know whether a built-in timer caused it.
