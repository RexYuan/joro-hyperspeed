# A dedicated 2.4 GHz receiver for the Razer Joro

[README](../README.md) · [All guides](../README.md#documentation) · [Test setup and outcome](#test-setup-and-outcome) · [Input timing](#input-timing) · [Reproduction](#reproduction-and-evidence) · [Validation limits](#validation-limits)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

**Hardware report · 25 December 2026 · Published tools 0.1.0**

**14 min 20 s estimated effective AI time** through hardware validation using GPT-6.3 Astra (medium) in Codex. Estimated API-equivalent token cost was US$6.91 through the 09:20 hardware completion message. Actual billing is unknown. Elapsed time was 1 h 06 min 37 s. The estimate excludes 52 min 17 s of outstanding manual-test requests, some overlapping other work. It does not measure model runtime. See the [full investigation journal](JOURNAL.md) and [timing ledger](JOURNAL.md#11-time-and-cost-ledger).

An **unprovisioned generic Razer HyperSpeed replacement dongle** accepted a Joro in its second device slot with the first slot inactive. The pair retained its connection across power cycles without mouse provisioning. Both devices kept their original firmware. This demonstrates the method on one physical pair. Broader hardware compatibility and production reliability remain open.

### Starting state matters

Windows reported the USB product description **Razer Unify Dongle**. The [front](../assets/receiver-front.jpg) reads “2.4 HyperSpeed”, the [back](../assets/receiver-back.jpg) carries certification IDs and the [end](../assets/receiver-end.jpg) reads “RAZER”. None says “Unify”. The replacement utility's generic profile matches its USB ID 1532:00FD. Before enrollment, the slot response began `02 00 00 FD 00 FF FF`. After enrollment it began `02 00 00 FD 01 02 DA`. The generic first entry stayed inactive while the second entry acquired the Joro. No model-specific firmware was loaded. An empty slot on a mouse-specific receiver is a different starting condition and was not tested. The printed label alone cannot establish firmware state.

## Test setup and outcome

| Item | Observation |
|---|---|
| Receiver | Windows USB description “Razer Unify Dongle”, USB 1532:00FD, device revision 0100 before pairing. PID remained 00FD. |
| Keyboard | Joro RZ03-0236, wired 1532:02CD, Bluetooth PID 02CE, wireless discovery ID 02DA |
| Host | Windows laptop with integrated keyboard. No Razer mouse used during enrollment or verification. |
| Firmware | Joro route returned `01 03`, consistent with 1.03. Exact builds and receiver firmware remain unknown. |
| Typing | Owner confirmed input with Bluetooth disabled on the PC and Joro USB cable detached. |
| Persistence | Owner confirmed automatic typing recovery after receiver removal and reconnection, then after keyboard power cycling. |
| Top row | The owner selected regular F1–F12 over Bluetooth, closed Synapse and confirmed the same behavior over HyperSpeed. No receiver field was identified for this setting. |
| Other modes | With the receiver out, owner confirmed wired typing and typing via an existing Bluetooth slot. A brief F1 + F3 restored HyperSpeed after reconnecting the receiver. |
| Synapse 4 visibility | After pairing, the owner observed absent on 2.4 GHz → visible on Bluetooth → absent again on 2.4 GHz. The [detector logs](SYNAPSE.md#where-discovery-fails) showed no usable manifest for the generic receiver. The [settings readout](INFO.md) matched the owner's Bluetooth configuration for idle time and brightness. |
| Mac | Owner reported that the already-paired receiver also worked on a Mac. No Mac-side pairing test or independent OS instrumentation. |

## Synapse restart test

The [controlled comparison](SYNAPSE.md) found wired mode `03 → 00 → 03` across Synapse exit and relaunch. HyperSpeed remained at `00` and typing worked throughout the wireless test. Windows had model-specific Razer packages for wired and Bluetooth connections. All 19 inspected receiver entries used Windows inbox drivers. These differences do not establish the Synapse eligibility rule.

## Battery readout

With the Joro active in slot two and the first slot inactive, repeated HyperSpeed queries returned level `FF` and charging flag `00`. The utility displays this as **100%, not charging**. Windows also had a stored 100% value for the Joro. Its freshness was unknown. These observations verify a response at one level. In [two short idle trials](BATTERY.md#two-short-idle-trials), battery readings stayed at 255. The slot was inactive at the first 16-minute check with power saving off and active with it on. Discharge tracking, charging transitions and idle power consumption remain unverified. See the [battery investigation and validation plan](BATTERY.md).

## Onboard profiles

The [two profile trials](JOURNAL.md#blue-cyan-and-wraparound-on-hyperspeed) identified all five slot numbers. Holding Fn shows the color across the keyboard, and Fn + right Alt cycles slots. The [live badge](MONITOR.md#onboard-profiles) uses the number reported over HyperSpeed. It cannot recover a Synapse profile name. Bluetooth notifications showed names even when the memory panel stalled. The wired panel opened a slot dropdown.

## Sleep and lighting

**Automatic sleep remains unresolved.** Wired Synapse showed the switch off while retaining the one-minute selection. HyperSpeed still reported 60 seconds. An initial inactive slot lacked a precise last-input time. A repeat showed an active slot about 70 seconds after wake before USB reconnection interrupted sampling. We cannot conclude that sleep is mandatory or that the switch works over this receiver. See the [trial record](JOURNAL.md#wireless-power-saving-disabled-in-synapse).

The [profile comparison](MONITOR.md#profile-lighting-and-sleep) found that sleep behaved as a shared setting. Red and green both read 60 seconds after a single wired Synapse change. Their lighting differed. Monitor verified red at 102/255 with effect Off and green at 12/255 with Static.

The sleep setting changed from 900 to 60 seconds over HyperSpeed after the owner changed it in Synapse over Bluetooth. With Monitor closed, normal mode showed a roughly 60–64 second active interval. In power saving the receiver still indicated active 122 seconds after the first active sample. See the [slot sampling record](JOURNAL.md#one-minute-timer-and-two-second-receiver-sampling). Returning sleep to 15 minutes restored 900 seconds. The [separate dim timer](MONITOR.md#dimming-and-sleep-are-separate) produced visible dimming on Bluetooth with Synapse open and closed. We observed no dimming over the generic receiver at the same timeout, even with Monitor and Synapse closed.

## Input timing

In normal operation, two polling getters returned `01` and `00 08` through transaction `9F`. Both decode to a 1,000 Hz setting under [OpenRazer's two polling encodings](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L998-L1053). This is a configuration readout. The USB and Windows observations below measure different parts of the input path.

During the [Fn + Esc test](MONITOR.md#power-saving-test), only the extended polling response changed. All five USB intervals stayed at 1 ms. The USB descriptor alone cannot distinguish these modes.

With the paired Joro active, the Windows hub reported full speed on `1532:00FD` and five interrupt IN endpoints (`0x81` through `0x85`). Each had a 64-byte maximum packet and `bInterval=1`. For example, endpoint 0x81 returned `07 05 81 03 40 00 01`. At full speed that specifies one USB frame, **1 ms (1,000 Hz)**, per polling opportunity. No Synapse setting was applied for this test. We did not uninstall Synapse or capture bus traffic. See [Microsoft's endpoint interval table](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/usbspec/ns-usbspec-_usb_endpoint_descriptor).

With the receiver unplugged, the wired Joro (`1532:02CD`) also enumerated at full speed. All four interrupt IN endpoints (`0x81` through `0x84`) reported a 64-byte maximum packet and `bInterval=1`. Both USB paths therefore request the same 1 ms interval. Equal USB intervals do not establish equal latency.

### Reproduce on Windows

1. Run `tools\Timing.cmd usb` from a terminal. [UsbInterval.cs](../src/UsbInterval.cs) queries Windows hub descriptors for the receiver and wired Joro on ports 1–32 per hub. Speed code 1 means full speed. Bluetooth has no equivalent receiver endpoint in this test.
2. Run [tools/Timing.cmd](../tools/Timing.cmd) without arguments. Click inside the window. Roll and release ASDF and JKL continuously for 15 seconds. Avoid holding keys. Repeat separately over HyperSpeed, USB and an existing Bluetooth slot. Keep the window focused. Check that the displayed mode matches the intended connection.
3. Use **Copy aggregate results** to copy the counts. [Timing.cs](../src/Timing.cs) reads only foreground Raw Input headers and identifies the source by interface path. It times consecutive messages from the first matching device handle with the Windows performance counter. No key contents are collected. Disconnect any other keyboard sharing the tested receiver.

The six counts group gaps in milliseconds into [0, 0.5), [0.5, 1.5), [1.5, 2.5), [2.5, 4.5), [4.5, 10) and 10 or more. Finger movement, repeats, multiple changes in one report and Windows scheduling all influence the distribution. A short gap can come from queued events delivered together. Taking the reciprocal of the shortest gap would give a misleading polling rate.

### Windows event gaps

The owner ran 15-second trials on the same Joro. We excluded the initial HyperSpeed practice run (612 gaps, simultaneous key presses) and requested rolling finger movements. As planned, the final run for each mode is the primary comparison. Earlier runs are included to show variation. Each cell counts gaps in the indicated range, with the upper bound excluded.

| Mode | Total gaps | <0.5 ms | 0.5–1.5 ms | 1.5–2.5 ms | 2.5–4.5 ms | 4.5–10 ms | ≥10 ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| HyperSpeed, final | 545 | 14 | 42 | 51 | 83 | 102 | 253 |
| Wired USB, final | 579 | 7 | 55 | 48 | 70 | 118 | 281 |
| Bluetooth, final | 495 | 15 | 47 | 39 | 32 | 93 | 269 |
| HyperSpeed, earlier | 360 | 2 | 6 | 21 | 36 | 61 | 234 |
| Wired USB, earlier | 604 | 16 | 44 | 52 | 80 | 130 | 282 |
| Bluetooth, earlier | 513 | 12 | 38 | 41 | 28 | 90 | 304 |

In the final runs, gaps under 10 ms accounted for 53.6% on HyperSpeed, 51.5% on USB and 45.7% on Bluetooth. HyperSpeed alone varied from 35.0% to 53.6% between runs. All three modes delivered some messages less than 0.5 ms apart. With hand-generated input and no independent actuation timestamps, these results cannot rank latency or confirm a 1,000 Hz wireless link.

### What remains unmeasured

Actual USB transactions require a bus trace. Radio cadence requires a synchronized RF trace or device telemetry. Measuring matrix scan timing requires a scan signal or equivalent instrumentation. For end-to-end latency, timestamp a physical actuation and a defined response on the same timebase, then repeat across modes. Software event gaps alone cannot supply the physical start time.

## Why direct pairing was worth trying

The official replacement utility v1.00.16_r1 offered no Joro profile. Offline inspection identified 31 model-specific receiver resources, including nine keyboard profiles. The generic device selection path leads to firmware update logic. The receiver already exposed a 91-byte HID feature report on MI_00, and the slot query worked on generic firmware. That provided a way to test enrollment without provisioning. Synapse's exact eligibility rule remains unknown.

## Reproduction and evidence

Follow the [quick start](../README.md). The successful trial used interactive Windows PowerShell with a small C# HID transport. Times below are local to the experiment. Payloads are observed prefixes in hexadecimal. The complete USB traffic was not recorded.

| Time | Observation |
|---|---|
| 09:08–09:09 | Using wired ID 02CD yielded acknowledgments but no enrollment. Keyboard timing was unconfirmed. |
| 09:15:36 | During F1 + F3, discovery yielded `01 01 02 DA 01`. |
| 09:15:45 | Discovery ended. The prefix changed to `02 01 02 DA 01`, with the candidate still cached. |
| 09:16:04 | A delayed request for 02DA was acknowledged. Five slot queries still showed an empty slot. |
| 09:16:25 | During a fresh live result, immediate enrollment yielded `02 00 00 FD 01 02 DA` on the first and five subsequent slot queries. |
| 09:17–09:20 | After receiver reconnection, power cycling and mode changes, Windows still reported the active 02DA slot. |

Earlier exploration included a receiver command followed by brief USB re-enumeration. It was omitted from the successful sequence and the public utility. No factory-fresh second unit was available to isolate every prior condition. No keyboard feature writes, firmware updates or bootloader operations were used.

## Protocol summary

Windows HID feature buffer length is 91 bytes including the leading report ID. The utility holds one handle to the verified receiver while it runs. Class is 00. Transaction and command values below are hex. Lengths are decimal.

| Operation | Transaction | Command | Length | Request data or expected response |
|---|---|---|---:|---|
| Read slots | 1F | BF | 49 | Empty prefix `02 00 00 FD 00 FF FF 00` |
| Start discovery | 9F | 46 | 1 | Send `01` |
| Poll | 9F | C6 | 16 | Accept live prefix `01 01 02 DA 01 00 00 00` only |
| Enroll | 9F | 41 | 3 | Send `01 02 DA` once |
| Verify | 1F | BF | 49 | Require `02 00 00 FD 01 02 DA 00` |

The tool checks response status, transaction, header, command and XOR checksum. Acknowledgment alone is insufficient. The meaning of the status bytes is inferred from observed transitions. The tests do not establish exact timeout rules or measure latency, interference, battery life, rollover or Synapse configuration.

## Standalone backlight tracking

On the active 2.4 GHz Joro we recorded profile 1 brightness at 0/255. The owner tapped the keyboard backlight up key and reported that the keys lit. Two reads returned 12/255. After the owner tapped backlight down, the keys went dark and the receiver reported 0/255. The [standalone app](MONITOR.md) read the restored snapshot and a separate zero brightness sample. This validates the getter for these two levels. The utility sent no wireless brightness setter.

## Validation limits

The earlier launcher-based C# implementation passed a live status check on the paired receiver and a missing-receiver check. The original 23 offline assertions grew to 74 with profile tracking, battery, information, lighting and power-saving checks. Tests use synthesized full frames based on observed prefixes. The separate wired diagnostic has its own [test coverage and limits](SYNAPSE.md#diagnostic-details). The standalone JoroPair.exe passed the offline suite. The working hardware pairing was preserved, so the distributed build has not performed a second fresh enrollment. For independent replication, use spare empty receivers and record the Windows host, hardware revisions, discovery outcome and reconnection tests in your own notes. Do not publish serial numbers or raw input logs.

## References

- [Razer Joro FAQ](https://www.razer.com/gaming-keyboards/razer-joro) and [Razer pairing guide](https://mysupport.razer.com/app/answers/detail/a_id/6188/) describe HyperSpeed compatibility and official workflows.
- [OpenRazer issue 1892](https://github.com/openrazer/openrazer/issues/1892) contains the published Naga and DeathStalker capture excerpts used to identify the secondary transaction. The raw archive was unavailable during analysis.
- [OpenRazer command helpers](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c) and [mouse driver](https://github.com/openrazer/openrazer/blob/master/driver/razermouse_driver.c) document a related two-step HyperPolling sequence. The Joro-specific ID and active-slot result were observed on hardware.
- [OpenRazer issue 2540](https://github.com/openrazer/openrazer/issues/2540) independently documents the Joro wired USB identity.
