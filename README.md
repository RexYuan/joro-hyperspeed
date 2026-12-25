# Joro HyperSpeed

Pair a **Razer Joro (RZ03-0236)** directly to an **unprovisioned generic Razer HyperSpeed replacement dongle** on Windows. No Razer mouse, firmware flashing, Synapse installation or background service required.

**Community preview · 0.1.0** · One keyboard and receiver pair tested. The owner also confirmed typing on a Mac after pairing on Windows. The tool itself runs on Windows only.

## Which dongle?

<img src="generic-receiver.jpg" width="480" alt="Tested generic USB replacement dongle marked 2.4 HyperSpeed, plugged into a laptop">

The receiver pictured above still had its generic firmware when we paired the Joro. It had never been assigned a mouse or keyboard profile during setup. **Skipping mouse pairing on a receiver already provisioned for a particular model does not restore this generic state.**

The printed **2.4 HyperSpeed** label alone cannot confirm compatibility. Look for **Razer Unify Dongle** with USB ID **1532:00FD**. Run `Joro.cmd status` from Command Prompt to check for an empty slot before first pairing. The receiver keeps the same USB ID after pairing, so an active Joro is also a valid result.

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

## Troubleshooting

| Message | Next step |
|---|---|
| Found 0 | Check Device Manager → Properties → Details → Hardware Ids for `VID_1532&PID_00FD`. Other receiver models are unsupported. |
| Found more than one | Unplug every other matching receiver. |
| Slot occupied or unfamiliar | Wake the Joro and tap F1 + F3. Check status. An inactive pairing can still be stored. |
| No live Joro | Hold both keys during the scan, within a few inches of the receiver. Check that the keyboard supports HyperSpeed. |
| Unconfirmed or invalid reply | Close other utilities and check status before retrying. Do not flash firmware to troubleshoot. |

## Verify or develop

From Command Prompt in the extracted folder, run `Joro.cmd status` to query the receiver without pairing, or `Joro.cmd test` for 23 offline checks. The launcher compiles into a temporary directory and removes its build after normal exit. The compiled program defaults to status. Its only other mode is `pair`.

[Hardware report and protocol](REPORT.md) · [Tests](Tests.cs) · [The Unlicense](LICENSE)

Independent community project. No affiliation with Razer. No vendor firmware or application binaries are included.
