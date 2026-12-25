# Razer Joro 2.4 GHz pairing FAQ

[README](../README.md) · [All guides](../README.md#documentation) · [Dongles](#which-dongle-should-i-look-for) · [Settings](#do-settings-from-bluetooth-carry-over-to-hyperspeed) · [Maintenance and forks](#is-this-maintained) · [Test limits](#is-this-production-ready)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

## Can I pair a Razer Joro directly to a HyperSpeed dongle without a mouse?

Yes. One Razer Joro (RZ03-0236) paired directly to an unprovisioned generic Razer HyperSpeed replacement USB receiver (1532:00FD). The receiver's first slot stayed inactive. No mouse was needed to set it up or to type afterward. The pairing survived receiver reconnection and keyboard power cycling. [Hardware test report](REPORT.md)

## Which dongle should I look for?

The tested device reported **Razer Unify Dongle** to Windows. Its casing says **2.4 HyperSpeed** and **RAZER**. There is no printed “Unify” marking. See the [front, back and end photos](../README.md#which-dongle).

In Windows Device Manager, look under **Properties → Details → Hardware Ids** for `VID_1532&PID_00FD`. To identify the right entry, watch which device disappears when you unplug the idle receiver and returns when reconnected. Never interrupt a firmware update. A listing or photograph alone cannot establish compatibility. This project has no verified shopping SKU.

## I already have a dongle from a mouse. Can I use that?

Unknown. A receiver assigned to a mouse can remain model-specific even with the mouse off. This utility accepts only the generic 00FD receiver with the observed empty slot state. A different USB PID does not prove that the radio is incompatible. See [investigating other receivers](AGENTS.md) before proposing support. Do not replace the PID in the code and try it.

## Why does my Joro disappear from Synapse 4 on 2.4 GHz?

The owner reproduced this after successful direct pairing on the generic 1532:00FD receiver. The Joro was absent from Synapse 4 over 2.4 GHz, appeared on Bluetooth, and disappeared again when switched back to 2.4 GHz. Normal keyboard input over the receiver had already been verified. If typing works, absence from Synapse alone is not a reason to re-pair or flash the receiver.

On this installation, [Synapse detected the USB dongle but had no usable manifest for 00FD](SYNAPSE.md#where-discovery-fails). Its detector classified the receiver as unknown. For access to the Joro in Synapse 4, enable host Bluetooth and briefly tap the existing F1, F2 or F3 slot for that computer. To return to HyperSpeed, briefly press F1 and F3 together.

## Would forcing driver mode make the Joro appear?

We have no evidence it would. A wired Joro starting in normal mode became visible when Synapse launched and reached driver mode. The generic receiver stayed in normal mode throughout the same startup test. We did not force either mode. For Synapse access, wired USB also worked. [Results and diagnostic steps](SYNAPSE.md)

## Do settings from Bluetooth carry over to HyperSpeed?

Some settings carried over on the tested Joro and generic receiver.

- **Standard function keys.** The owner selected regular F1–F12 in Synapse over Bluetooth, closed Synapse and switched to HyperSpeed. The top row still acted as function keys without Fn. This is consistent with onboard retention. Persistence of this preference after a keyboard power cycle remains untested.
- **Sleep timer.** The receiver tracked changes from 15 minutes to 1 and back to 15. Treat this as a [shared timer](MONITOR.md#profile-lighting-and-sleep). Changing profiles did not recall different sleep times. The [timed test](JOURNAL.md#one-minute-timer-and-two-second-receiver-sampling) was consistent with one minute in normal mode.
- **Lighting.** The initial brightness matched. The [one-minute dim timer](MONITOR.md#dimming-and-sleep-are-separate) worked on Bluetooth but had no visible effect on this HyperSpeed setup.
- **Snap Tap.** Unverified. Neither the game LED flag nor the function-key preference establishes Snap Tap status.

## Can I see the Joro battery without Synapse on 2.4 GHz?

Yes, on the tested generic `1532:00FD`. Run `Joro.cmd battery` for a single estimate or double-click [Battery.cmd](../Battery.cmd). The receiver returned 255/255 and a zero charging flag. We still need a lower reading to verify that the level updates. [Battery guide](BATTERY.md)

## Why is Joro missing from the USB HyperSpeed Dongle Utility? Why is Synapse pairing greyed out?

The inspected replacement utility v1.00.16_r1 had 31 model-specific profiles and no Joro entry. Selecting a different product can start a firmware workflow. The exact Synapse 4 enablement rule remains unknown. On the tested 00FD, the receiver accepted direct enrollment despite those UI limitations. [Investigation journal](JOURNAL.md)

## How do I enable HyperSpeed or switch back from Bluetooth?

For first pairing, leave the cable out, put the Joro in wireless mode and start the [Windows utility](../README.md#quick-start). Type PAIR using another input method. When the scan begins, hold **F1 + F3 together for three seconds**. Once paired, a brief press of both keys switched the tested Joro back to HyperSpeed. Tap a single existing slot key to use Bluetooth. Avoid long-pressing a Bluetooth slot you want to keep.

## Do I need Synapse, a firmware update or a paid AI account?

The utility runs locally without Synapse or AI. The tested Joro already supported HyperSpeed. Neither device was flashed during the investigation. The minimum compatible firmware version is unknown. A USB revision number is not a reliable firmware version. Consult [Razer's Joro FAQ](https://www.razer.com/gaming-keyboards/razer-joro) for official support.

## Will the Joro work on macOS or Linux?

The owner confirmed typing on a Mac using the receiver paired on Windows. The launcher is Windows-only. Mac-side pairing and Linux operation have not been validated here.

## Why does the tool say “slot occupied” or “no live Joro”?

An inactive keyboard can still have a stored pairing. Wake the keyboard, tap F1 + F3 and run `Joro.cmd status` before retrying. The tool has no unpair or reset function. If the slot is empty, keep the Joro close and hold the shortcut during a fresh scan. The receiver can retain the keyboard ID after discovery expires. A cached result is insufficient evidence of live discovery.

## How do I prove I'm typing over 2.4 GHz?

Keep an alternate input method available. Detach the cable and temporarily disable host Bluetooth if safe. Type harmless text in a local editor. Remove the idle receiver and verify that Joro input stops. Reconnect it and confirm typing resumes without pairing again. Repeat after a keyboard power cycle and restore the host's original Bluetooth setting. The removal negative control is recommended for replication.

## Is this maintained?

No. This is a one-time publication of the investigation and tools. The author does not maintain this repository, provide support or accept contributions. Issues and pull requests are closed. Forks are welcome. You can build on the code and distribute your own version under [The Unlicense](../LICENSE).

## Is this production-ready?

The tools are experimental and provided as-is. An earlier tool completed the one verified pairing. The published build passed offline checks and read the paired receiver’s status. A fresh pairing with the published build remains unverified. [What was tested](REPORT.md#validation-limits).
