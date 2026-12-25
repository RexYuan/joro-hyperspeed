# A dedicated 2.4 GHz receiver for the Razer Joro

**Hardware report · 25 December 2026 · Community preview 0.1.0**

**14 min 20 s estimated effective AI time** through hardware validation using GPT-6.3 Astra (medium) in Codex. Estimated API-equivalent token cost was US$6.91 through the 09:20 hardware completion message. Actual billing is unknown. Elapsed time was 1 h 06 min 37 s. The estimate excludes 52 min 17 s of outstanding manual-test requests, some overlapping other work. It does not measure model runtime. See the [full investigation journal](JOURNAL.md) and [timing ledger](JOURNAL.md#11-time-and-cost-ledger).

An **unprovisioned generic Razer HyperSpeed replacement dongle** accepted a Joro in its second device slot with the first slot inactive. The pair retained its connection across power cycles without mouse provisioning. Both devices kept their original firmware. This demonstrates the method on one physical pair. Broader hardware compatibility and production reliability remain open.

### Starting state matters

Windows reported the USB product description **Razer Unify Dongle**. The [front](receiver-front.jpg) reads “2.4 HyperSpeed”, the [back](receiver-back.jpg) carries certification IDs and the [end](receiver-end.jpg) reads “RAZER”. None says “Unify”. The replacement utility's generic profile matches its USB ID 1532:00FD. Before enrollment, the slot response began `02 00 00 FD 00 FF FF`. After enrollment it began `02 00 00 FD 01 02 DA`. The generic first entry stayed inactive while the second entry acquired the Joro. No model-specific firmware was loaded. An empty slot on a mouse-specific receiver is a different starting condition and was not tested. The printed label alone cannot establish firmware state.

## Test setup and outcome

| Item | Observation |
|---|---|
| Receiver | Windows USB description “Razer Unify Dongle”, USB 1532:00FD, device revision 0100 before pairing. PID remained 00FD. |
| Keyboard | Joro RZ03-0236, wired 1532:02CD, Bluetooth PID 02CE, wireless discovery ID 02DA |
| Host | Windows laptop with integrated keyboard. No Razer mouse used during enrollment or verification. |
| Firmware | Exact builds unknown. USB device revisions do not establish firmware versions. |
| Typing | Owner confirmed input with Bluetooth disabled on the PC and Joro USB cable detached. |
| Persistence | Owner confirmed automatic typing recovery after receiver removal and reconnection, then after keyboard power cycling. |
| Other modes | With the receiver out, owner confirmed wired typing and typing via an existing Bluetooth slot. A brief F1 + F3 restored HyperSpeed after reconnecting the receiver. |
| Synapse 4 visibility | After pairing, the owner observed absent on 2.4 GHz → visible on Bluetooth → absent again on 2.4 GHz. Keyboard input and Synapse recognition are separate outcomes. The cause and settings persistence were not tested. |
| Mac | Owner reported that the already-paired receiver also worked on a Mac. No Mac-side pairing test or independent OS instrumentation. |

## Why direct pairing was worth trying

The official replacement utility v1.00.16_r1 offered no Joro profile. Offline inspection identified 31 model-specific receiver resources, including nine keyboard profiles. The generic device selection path leads to firmware update logic. The receiver already exposed a 91-byte HID feature report on MI_00, and the slot query worked on generic firmware. That provided a way to test enrollment without provisioning. Synapse's exact eligibility rule remains unknown.

## Reproduction and evidence

Follow the [quick start](README.md). The successful trial used interactive Windows PowerShell with a small C# HID transport. Times below are local to the experiment. Payloads are observed prefixes in hexadecimal. The complete USB traffic was not recorded.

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

## Release readiness

The portable C# implementation passed a live status check on the paired receiver, a missing-receiver check and 23 offline assertions. Tests use synthesized full frames based on observed prefixes. The working hardware pairing was preserved, so the distributed build has not performed a second fresh enrollment. Before a stable release, repeat from empty receivers on independent Windows hosts and record the hardware revisions, discovery outcome and reconnection tests. Do not publish serial numbers or raw input logs.

## References

- [Razer Joro FAQ](https://www.razer.com/gaming-keyboards/razer-joro) and [Razer pairing guide](https://mysupport.razer.com/app/answers/detail/a_id/6188/) describe HyperSpeed compatibility and official workflows.
- [OpenRazer issue 1892](https://github.com/openrazer/openrazer/issues/1892) contains the published Naga and DeathStalker capture excerpts used to identify the secondary transaction. The raw archive was unavailable during analysis.
- [OpenRazer command helpers](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c) and [mouse driver](https://github.com/openrazer/openrazer/blob/master/driver/razermouse_driver.c) document a related two-step HyperPolling sequence. The Joro-specific ID and active-slot result were observed on hardware.
- [OpenRazer issue 2540](https://github.com/openrazer/openrazer/issues/2540) independently documents the Joro wired USB identity.
