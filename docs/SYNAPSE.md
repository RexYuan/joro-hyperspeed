# Does driver mode explain the missing Joro in Synapse 4?

[README](../README.md) · [All guides](../README.md#documentation) · [Controlled comparison](#controlled-comparison) · [Where discovery fails](#where-discovery-fails) · [Software-only options](#software-only-options)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

**The wired Joro entered driver mode after Synapse launched. The generic HyperSpeed connection stayed in normal mode.** The wired keyboard started at `00` and still appeared when Synapse opened. This makes `03` a useful sign of software management on this setup. We have no evidence that forcing it would make the receiver appear.

## Controlled comparison

One Windows laptop, RazerAppEngine 4.0.896, one Razer Joro and one unprovisioned replacement receiver. The owner checked the dashboard and performed the physical switches. We queried mode and counted running RazerAppEngine processes. Each restart kept the same connection throughout. Exit means the owner used the Razer tray menu and the observed process count fell to zero. We did not stop Windows services.

| Connection | Synapse open | After normal exit | After reopening |
|---|---|---|---|
| Wired USB `1532:02CD`, receiver out | Visible, `03` | `00` | Visible again, `03` |
| Generic `1532:00FD`, active secondary `02DA`, cable out | Absent, `00` | `00`, typing worked | Absent, `00`, typing worked |

The initial HyperSpeed observation preceded the wired test. We exited Synapse while wired, switched back to HyperSpeed, checked the closed baseline and relaunched. On wired USB the sampled mode remained `00` during early startup and settled at `03`. Several startup replies failed validation. One later wireless response had status `01`. We excluded all unsuccessful or mismatched replies. The timing of the dashboard tile relative to the exact transition is unknown.

The Razer wired driver entries remained present after Synapse exited. Accordingly, a loaded Windows filter driver alone does not imply mode `03`. Bluetooth visibility was previously verified separately. We did not read Bluetooth device mode.

## Where discovery fails

The owner ran two local log summaries after the restart experiment. The first scanned 58 Synapse logs and counted allowlisted terms near product IDs. The second retained the order of selected terms in detector and manifest messages. The summaries omitted full lines, paths, serial numbers and user identifiers. They represent historical records, not a timestamped trace of a single startup.

| Device | Manifest evidence | Connection classification |
|---|---|---|
| Generic receiver `00FD` | Missing manifest for the Unify dongle, failed cache lookup, no manifest data | Unknown, with an unsupported type entry |
| Wired Joro `02CD` | Manifest data present in the database | Available |
| Bluetooth Joro `02CE` | Manifest data present in the database | Available |

Two log groups contained nine and three matches respectively for each of three `00FD` patterns — detector start, no manifest data and unsupported type unknown. These are counts of retained matches, not necessarily unique events. Some disconnect records included the word supported. We used the connect and detector records for classification. An initial manifest miss occurred for working IDs too, so that message by itself is inconclusive.

**Synapse sees the USB receiver but lacks a usable device description for it on this installation.** This identifies a discovery blocker before normal management can be established. We did not observe an HTTP response code, prove the file is absent from every Razer server, or establish whether an inactive primary would be a second blocker. The summaries did not show a separate detection result for wireless slot ID `02DA`.

## What might explain the difference?

- Windows had Joro-specific Razer driver packages for USB `02CD` and Bluetooth `02CE`. The 19 present `00FD` device entries inspected used inbox Windows driver packages. The slot identifier `02DA` did not appear as a separate connected Windows PID. The receiver still carried working input and configuration queries.
- The installed RazerAppEngine bundle tracks device mode commands and includes a path named `addUsbDeviceWithoutFilterDriver`. The absence of a model-specific driver alone cannot prove a driver requirement.
- A plausible explanation is that Synapse must recognize a supported receiver or primary-device profile before it manages a secondary keyboard. The generic PID and inactive primary were both constant. This experiment cannot distinguish those factors or rule out other eligibility conditions.

[OpenRazer's mode definitions](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L35-L48) support the normal and driver labels. [Its keyboard driver](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L5760-L5765) describes a separate discovery and driver-mode sequence. That is an example from another implementation. [Razer's Joro FAQ](https://www.razer.com/gaming-keyboards/razer-joro) describes using a compatible dongle in Synapse without specifying its internal discovery rules.

## Repeat without changing pairing

Use a fallback input device. Skip this test if an update or pairing is underway or if exiting Synapse would disrupt other work. Record readings only after the dashboard settles. No forced mode, driver installation, pairing reset or firmware operation is necessary.

1. With the receiver unplugged, connect the Joro by USB in wired mode. Run `tools\WiredMode.cmd test` for the offline checks. Then run `tools\WiredMode.cmd read` in Command Prompt. Record the result and dashboard visibility.
2. Exit Synapse normally through its tray menu. Repeat the read. Reopen Synapse with the same cable attached and repeat after startup.
3. Exit Synapse again. Detach the cable, reconnect the paired receiver and wake the Joro on HyperSpeed. Run `JoroPair.exe info` before and after reopening Synapse. Verify typing separately.
4. If a reply fails validation, let the app settle and retry manually. An error is never a mode value. Leave the keyboard on the desired transport.

### Diagnostic details

The wired experiment used a temporary Windows HID reader. [WiredMode.cs](../src/WiredMode.cs) packages the same fixed request separately from [Receiver.cs](../src/Receiver.cs) and requires a one-byte successful reply. The packaged version passed synthetic tests and refused a live connected generic receiver. It has not received a separate positive wired hardware test. The pairing utility still refuses a wired Joro.

| Path | HID collection | Transaction | Validated response prefix including report ID |
|---|---|---|---|
| Wired | `02CD MI_03`, page 0C, usage 01 | `1F` | `00 02 1F 00 00 00 01 00 84 00` or final byte `03` |
| HyperSpeed | `00FD MI_00`, page 01, usage 02 | `9F` | `00 02 9F 00 00 00 01 00 84 00` |

Both use the [91-byte feature buffer](PROTOCOL.md#feature-buffer-used-by-receivercs), class `00`, command `84`, request payload `00 00`. Windows SetFeature submits the getter and GetFeature reads the reply. This is an active query. Neither diagnostic sends a mode setter. Normal Synapse startup and exit can themselves change how the keyboard operates.

## Software-only options

The owner chose to preserve the generic pairing and avoid additional drivers. We found no supported registration command for a generic receiver in the inspected app command list. [Razer's multi-device instructions](https://mysupport.razer.com/app/answers/detail/a_id/6188/) start from a recognized device profile. We did not edit the Synapse database, substitute another product's manifest, change the receiver identity or install a virtual controller.

### Would a mouse receiver identity work?

We compared copies of the live generic USB descriptor with 22 mouse profiles in the official replacement utility v1.00.16_r1. The device descriptor was 18 bytes long. Replacing just its product ID in memory produced an exact device descriptor match for 14 profiles. This comparison does not include the strings referenced by descriptor indexes, the configuration, the actual HID reports or radio behavior. No modified bytes went to Windows, Synapse or the receiver.

The generic USB configuration was 134 bytes long. Its five HID report descriptor lengths in interface number order were 97, 314, 61, 348 and 325 bytes. We searched the profile images for plausible report descriptor lengths followed by type 0x22 and a pointer to a report ending in End Collection. None yielded exactly that set. These are static hints from firmware images. A missing entry may reflect the extraction method or runtime assembly.

| Profile | Device descriptor matches after PID change | Lengths found in image order |
|---|---|---|
| DeathAdder V2 X HyperSpeed `009C` | Yes | 94, 61, 314, 348, 325 |
| Naga V2 HyperSpeed `00B4` | Yes | 97, 61, 314 |
| Basilisk V3 X HyperSpeed `00B9` | Yes | 97, 61, 314 |
| Naga V2 Pro `00A8` | No | 100, 61, 314 |
| Basilisk Mobile `00D4` | No | 100, 61, 314, 327, 327 |

Windows [derives hardware identifiers from the USB descriptor](https://learn.microsoft.com/en-us/windows-hardware/drivers/install/standard-usb-identifiers). A friendly-name edit leaves the USB PID unchanged. The separate receiver slot query also reported primary bytes `00 00 FD` and a stored Joro `00 02 DA` during the comparison. Editing a copied USB descriptor leaves that reply untouched. Editing the copied primary ID as well still leaves its active flag at zero. We have no evidence that Synapse checks every field or that it would accept a simulated primary. The inactive Joro sample is distinct from the earlier active `01 02 DA` reading.

We found no supported way to present an alternate PID to the running Synapse installation within the driver-free, firmware-preserving scope. The offline comparison did not exercise Synapse recognition. Do not forward another product's commands to the real hardware.

For a future Synapse release, check whether the detector now reports a usable manifest for `00FD`. If so, verify whether the Joro appears and opens its settings while USB is detached, Bluetooth is off and typing works over HyperSpeed. A tile alone is insufficient if the settings page cannot reach the keyboard.

Another useful comparison would be an existing owner report from a supported receiver with a known primary pairing. Compare Windows identity, visibility and mode with that primary awake and asleep. Such a test would still differ from a never-provisioned receiver. Preserve the working generic pairing.
