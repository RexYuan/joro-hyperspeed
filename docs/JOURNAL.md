# How a Joro paired to a generic HyperSpeed dongle without a mouse

[README](../README.md) · [All guides](../README.md#documentation) · [First pairing](#8-the-minute-that-settled-the-question) · [Validation](#9-proving-the-keyboard-was-actually-working) · [Time and cost](#11-time-and-cost-ledger) · [Monitor](#18-building-a-standalone-dashboard) · [Profiles](#profile-cycling-on-hyperspeed)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

**Estimated effective AI time through hardware validation: 14 min 20 s.** The investigation ran for 1 h 06 min 37 s from the first hardware question to the owner's last confirmation. Eight manual-test windows accounted for 52 min 17 s of that span. The subtraction is a project timing estimate, not a measure of inference time.

**25 December 2026 · Codex with GPT-6.3 Astra, medium reasoning effort · US$6.91 estimated through the 09:20 hardware completion message.** This is a standard API equivalent calculated from recorded token counts. Running the utility requires no AI service.

The owner wanted to use a keyboard they already owned with a replacement dongle they already owned. At first, everything pointed toward needing a compatible mouse. The decisive observation was a seven-byte change in a receiver report. The first entry stayed generic and inactive. The second changed from empty to an active keyboard. The owner then proved it by typing with the cable detached and PC Bluetooth turned off.

This journal reconstructs the work from the owner's requests, timestamped session events, local research notes, utility inspection, recorded HID response prefixes, and physical tests. It paraphrases the conversation except for short quotations. Times are Taipei time (UTC+8). For the working procedure, start with the [README](../README.md). For the compact protocol description, see the [hardware report](REPORT.md).

## 1. The original question · 08:13:37

The owner asked whether a Razer Joro RZ03-0236 could be paired directly to a generic USB HyperSpeed replacement receiver without requiring a compatible mouse. They reported three things that seemed hard to reconcile.

- The keyboard had gained 2.4 GHz support through firmware.
- The USB HyperSpeed Dongle Utility offered a list of keyboards that did not include the Joro.
- Synapse 4 showed HyperSpeed Multi-Device Pairing for the Joro, but the pairing control was disabled.

The goal was a dedicated receiver. Borrowing a mouse for setup would still leave a dependency. Buying one would defeat the point of the project.

The initial request was explicitly read-only. Identify USB devices, descriptors and firmware where possible. Inspect installed software and OpenRazer research. Separate restrictions in the two Windows applications from possible limitations in the receiver or keyboard. Write down facts and hypotheses, propose a software route, then stop. No device changes, undocumented commands, resets, firmware work or software installation. Physical changes were the owner's job.

Four explanations survived that first description. The standalone utility might be missing a product entry. Synapse might require a recognized primary product. The receiver might have no pairing code until provisioned. The keyboard might itself reject an unprovisioned receiver. Seeing a disabled button could not distinguish them.

## 2. Finding the keyboard we actually meant · 08:13–08:18

The first Windows inventory attempt, Get-PnpDevice, failed with access denied. Windows PnPUtil still exposed connected devices, interface IDs, compatible IDs and bus descriptions. Historical device records were kept separate from live enumeration.

The first USB inventory included a DeathAdder V3, a 1532:029F keyboard and a 1532:00FD receiver. The tempting mistake was to treat the USB keyboard as the Joro. Its bus description said **Razer Blade**. The Joro was visible through Bluetooth LE, with PID 02CE and HID service 1812. Windows displayed **Razer Unify Dongle** as the USB product description. The [physical markings](../README.md#which-dongle) do not include the word “Unify”.

At 08:16:03 the owner was asked to connect the Joro by a data cable while leaving the receiver in place. The new USB parent appeared as **1532:02CD**. The existing Blade keyboard remained. This before-and-after check prevented later commands from being aimed at the built-in keyboard.

| Device | Windows observations | What we could infer |
|---|---|---|
| Joro over USB | REV 0200, four HID interfaces. MI_00 keyboard, MI_01 keyboard and extra controls, MI_02 mouse, MI_03 consumer control | A composite device can expose functions beyond its product category. |
| Generic receiver | REV 0100, five HID interfaces. MI_00 mouse, MI_01 mixed input, MI_02 keyboard, MI_03 and MI_04 additional collections | The host already had keyboard input paths. Whether the radio could enroll a keyboard was still unknown. |
| Joro over Bluetooth | PID 02CE, distinct from wired 02CD | We needed evidence before using either ID for a third transport. |

[OpenRazer issue 2540](https://github.com/openrazer/openrazer/issues/2540) independently described the same wired ID and four interfaces. Its endpoint dump came from somebody else's unit. Exact installed firmware builds stayed unknown. USB revision values and the version printed on an available updater do not establish the installed build.

## 3. What the applications told us · 08:18–08:22

The first write-up was saved at 08:18:28. The owner then asked us to continue until a solution or serious bottleneck, recording the process without seeking permission at every phase. The original device restrictions still applied.

The downloaded Razer package was v1.00.16_r1. While it was open, a separate extracted .NET application, RazerUSBWirelessDongleUtility.exe version 1.0.16.0, was present. Reflection-only inspection let us read metadata and method bodies without invoking the utility's device methods. Resolving framework references exposed the window classes that had been missing from the first pass.

A search for product names found nine keyboard profiles and no Joro. The stronger result came from resolving the actual initializer for Generic_Dongle_VidPid. It constructed **1532:00FD**, exactly the receiver on the desk. The utility recognized the hardware type. It lacked a matching Joro workflow.

The installed RazerAppEngine directory was version 4.0.896. We found HID and USB modules and searched the application archive. Some apparent ID matches were fragments of file hashes. Access to the per-user Razer directory was denied. We did not establish which Synapse condition disabled the button. The later success of direct pairing does not explain that UI decision.

### Why picking another model was risky

The local instruction trace, saved at 08:21:48, contained 740 lines of selected .NET instructions and headers. Following calls gave a better answer than searching for words such as “flash.”

| Code path in the inspected utility | Finding |
|---|---|
| PlugInGenericDongleView → CloseRazerAppWorker_RunWorkerCompleted | The generic branch opens model selection. The other branch can map a known PID to a pairing view. |
| SelectDevView.UserControl_Click, offset 25 | Clicking a product constructs UpdateFWView and loads a product-specific resource. |
| UpdateFWView.Window_Loaded, offset 504 | Loading the window calls CheckGenericDongleStatusAndEnterBL. |
| Generic branch, offset 65, then EnterBL, offset 78 | A successful device open can lead to EnterDevMode. |
| Update workers | Processing can lead to erase, programming, verification and bootloader exit. |
| PairingView.ConfigureUI, offset 84 | The pairing screen expects the selected profile's receiver identity. |

The nine keyboard receiver IDs were 025C, 0271, 0290, 0296, 02BA, 02C9, 02D2, 02D5 and 02C2. None of the 22 mouse entries used 00FD either. Bypassing the model menu would still leave an identity mismatch. We did not click a substitute model. This was a finding about the vendor workflow. It did not prove that the generic receiver needed new firmware to handle every pairing operation.

## 4. The evidence that kept the direct route open

[Razer's Joro FAQ](https://www.razer.com/gaming-keyboards/razer-joro) describes a compatible dongle and Synapse. The [pairing guide](https://mysupport.razer.com/app/answers/detail/a_id/6188/) discusses replacement provisioning and adding devices to multi-device receivers. A [community account](https://www.reddit.com/r/razer/comments/1mdguq5/razer_joro_24ghz_hyperspeed_dongle_wireless/) described getting the Joro working after pairing a supported mouse. That was useful evidence of a working configuration, but it left open whether the mouse was essential.

[OpenRazer issue 1892](https://github.com/openrazer/openrazer/issues/1892) had something more useful than a compatibility list. In published excerpts, a Naga V2 Pro receiver already had 00A8. When a DeathStalker joined, the second ID changed from FFFF to 0296. Those two IDs also occurred in the utility's own profile table. We could compare the shape of that response with our receiver without pretending the products were identical.

The [protocol wiki](https://github.com/openrazer/openrazer/wiki/Reverse-Engineering-USB-Protocol) describes comparing USB observations as one condition changes. The browser research tool could not retrieve the compressed capture attachment, direct network access failed, and the environment did not permit escalation. We used the published excerpts. We never independently decoded the complete capture. At 08:22:45, read-only evidence had reached its limit.

## 5. A change in authorization · 08:25:33

The owner made the trade-off explicit. “The replacement receiver is expendable. The Joro is not.” The scope now allowed receiver-side USB communication, custom tools, official provisioning, firmware analysis, bootloader experiments and even receiver reprogramming if necessary. The owner accepted the risk of losing the dongle. The Joro could participate through normal keyboard pairing only. No unverified keyboard writes or firmware changes. Other Razer devices were out of scope.

The plan was to preserve recovery options, test generic pairing, then consider provisioning a compatible receiver profile without completing mouse pairing. More invasive firmware work and recovery would come last. Before a destructive operation the owner would physically disconnect the keyboard and the target would have to be identified across PID changes. None of the destructive steps became necessary.

### Preserving what we could · 08:26–08:28

The temporary application disappeared after the utility closed. We verified the Razer USA Ltd. Authenticode signature on the downloaded wrapper and located its embedded ZIP by reading the central directory. The inner application could be inspected from memory. Looking only at its embedded .NET resources had turned up UI images and translations. The firmware resources were separate files in the wrapper.

We exported DevFWLine records in numerical order, parsed Intel HEX, checked lengths, checksums, duplicate addresses and end markers, and hashed the exports. All 31 passed. Payload sizes ranged from 42,044 to 62,096 bytes. They listed bootloader PID 110E. No generic 00FD restore image, separate bootloader backup or named Joro image was found in this package.

The strongest fallback was the 00A8 Naga V2 Pro resource, version 1.02.01, 51,132 bytes. It matched the published example of secondary keyboard enrollment. We had no evidence that this version would pair the Joro without a mouse. An export of another model's firmware would not let us undo provisioning. We left all vendor images out of the public project.

## 6. Talking to an unprovisioned receiver · 08:28–09:07

The physical receiver had an all-zero serial number. We recorded its USB location locally, checked that exactly one matching device was present and excluded the internal keyboard. The final public tool does not rely on that laptop's port number. It opens a single verified handle and keeps it for the operation.

Windows HID capabilities supplied an unexpected clue. The collection labeled as a mouse on MI_00 had a **91-byte feature buffer**. MI_03 and MI_04 offered 64-byte feature buffers. The other input collections lacked the 91-byte path. A mouse usage on a receiver interface did not mean a physical mouse was connected.

A small C# transport loaded from Windows PowerShell queried only the receiver. The firmware request 00:81 returned status 04 without a version. The slot-list request 00:BF was different. Transactions 1F, 08, FF and later 9F returned a valid checksum and the same prefix.

```text
02  00 00 FD  00 FF FF
    --------  --------
    generic   empty
```

That interpretation was provisional at the time. C5 returned 01 00 FD and BC returned zeros. The BF structure resembled the OpenRazer example even though our device had no mouse profile. That made a direct enrollment experiment more useful than flashing an image.

The owner had been asked to disconnect and switch off the Joro at 08:26:38. Meanwhile the offline work and receiver diagnostics proceeded. A Synapse window inspection also stalled, and the previous automation session could not be resumed. The timestamp record jumps from 08:29:50 to 09:06:14 around that tool call. It does not identify the reason for the entire gap. At 09:06:50 the owner checked whether disconnection was still needed. We confirmed it was. At 09:07:04 the owner confirmed isolation and Windows showed only the Blade and the generic receiver among Razer USB parents.

## 7. Acknowledgments that went nowhere · 09:07–09:14

The [OpenRazer pairing helpers](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c) encode two operations, start discovery and request pairing with a PID. The [mouse driver](https://github.com/openrazer/openrazer/blob/master/driver/razermouse_driver.c) uses transaction 1F for a related HyperPolling workflow. The multi-device excerpts showed 9F. We tried the secondary transaction against the generic dongle.

| Taipei time | Experiment | Result and next decision |
|---|---|---|
| 09:07:29 | Start discovery, command 46 with argument 01 | Receiver returned status 02. BF still showed an empty second slot. |
| 09:07:46 | Test the separate 0B operation with argument 05 seen in the excerpt | Windows briefly returned errors 1167 and 2. The same 00FD reappeared within about two seconds. Consistent with a restart. Left out of the release. |
| 09:08:41 | Request enrollment using 02CD, the wired ID | The request was acknowledged. No slot change. The keyboard's timing was uncertain. |
| 09:09:04 | Check possible state queries | C1 and 84 returned status 04. C6 returned a result we could track. |
| 09:09:13 | Repeat 46 and the 02CD request while reading C6 | C6 went from 02 to 01 after discovery began, then back to 02 after the request. BF stayed empty. |
| 09:10:03–09:10:14 | Start discovery without submitting a candidate | C6 returned to 02 after roughly 11 seconds on its own. We had a timing window to coordinate with the owner. |
| 09:11:23–09:13:36 | Run ten discovery windows, watching C6 and C5 | No new ID appeared. We could not confirm a simultaneous keyboard advertisement. This was not evidence of a permanent firmware restriction. |

The owner had been asked to put the keyboard in wireless mode near the receiver and hold F1 and F3 together. A [Joro review](https://techau.com.au/razer-joro-and-travel-case-folio-review/) described this shortcut. We could issue receiver commands ourselves, but a person had to operate the keyboard. At 09:14:12 we stopped the run and waited for a readiness message. At 09:15:28 the owner replied “ready.”

## 8. The minute that settled the question

### First live discovery · 09:15:34

We opened discovery and asked the owner to hold both keys for three seconds. Two seconds later a new value appeared.

```text
09:15:34   C6   01 00 00 00 00   scanning, no candidate
09:15:36   C6   01 01 02 DA 01   live candidate
09:15:45   C6   02 01 02 DA 01   discovery ended, ID retained
09:15:55   BF   02 00 00 FD 00 FF FF   still empty
```

The new ID was **02DA**. This explained why using a previously known ID was a weak approach. The Joro had now appeared under three different IDs across its three transports. More subtly, a candidate could still be visible after scanning ended.

### Correct ID, unsuccessful attempt · 09:16:04

We sent 41 with 01 02 DA against the retained result. The receiver acknowledged it. Five subsequent slot reads still showed empty. This was the strongest counterexample to treating a successful HID exchange as successful pairing. We changed the experiment so the request would be sent immediately when a live match appeared.

### Correct ID during discovery · 09:16:18–09:16:29

The owner held F1 and F3 again. This time the script performed discovery, matching, enrollment and verification in one loop. At 09:16:25 the response changed.

```text
Secondary transaction 9F
  46 request     01
  C6 response    01 01 02 DA 01
  41 request     01 02 DA
  41 response    01 02 DA

Receiver transaction 1F, command BF
  before         02 00 00 FD 00 FF FF
  after          02 00 00 FD 01 02 DA
```

The first verification and five more reads all showed the new state with valid checksums. C5 continued to say 01 00 FD. A tool watching C5 alone would have missed the success. There was no restart command in this successful sequence. The evidence supports acting on a live result. It does not establish a precise maximum delay or rule out every effect of the earlier experiments.

## 9. Proving the keyboard was actually working

The slot list was encouraging, but input could have been arriving over Bluetooth or a cable. We asked the owner to test with one transport at a time. Software checks and physical confirmations answered different questions.

| Check | How the owner isolated the test | Result |
|---|---|---|
| 2.4 GHz input | PC Bluetooth off, keyboard cable detached | Typing worked. |
| No additional mouse | USB inventory during successful enrollment and verification | Only the internal Blade keyboard and generic receiver were present among Razer USB parents. |
| Receiver persistence | Unplug at 09:17:28, reinsert at 09:17:47 without a pairing shortcut | Typing resumed. BF confirmed active 02DA at 09:17:58. |
| Keyboard persistence | Leave the receiver in place and power-cycle the Joro | Automatic typing recovery. BF showed active 02DA at 09:18:35. |
| Wired mode | Receiver removed, Bluetooth off, data cable attached | Windows saw wired 02CD from 09:19:10 to 09:19:17. Owner confirmed input. |
| Bluetooth mode | Remove the cable, keep the receiver out, restore Bluetooth and tap an existing slot | Owner confirmed input without replacing a Bluetooth pairing. |
| Return to HyperSpeed | Reconnect receiver, cable out, brief F1 + F3 | BF showed active 02DA at 09:20:10. Owner confirmed typing at 09:20:14. |

No operation wrote firmware to either device. The receiver stayed 1532:00FD. No custom write was directed at the Joro. The owner later explained why the receiver temporarily disappeared while we prepared the release. They were trying the paired receiver on a Mac. They reported that it worked there too. Pairing on macOS was never tested.

### Follow-up observation after publication — Synapse 4 visibility

The owner later checked the Joro in Synapse 4 while switching connection modes on the same setup. Over the directly paired 2.4 GHz receiver, the keyboard did not appear in Synapse. Switching to an existing Bluetooth connection made the Joro appear. Returning to 2.4 GHz made it disappear again.

This is a separate issue from the disabled pairing button at the start of the investigation. We verified keyboard input and persistence over the receiver. We did not establish Synapse configuration support over that link. Bluetooth provided a way to make the device visible again. We did not test whether individual settings followed the keyboard across modes or identify the cause. This follow-up is outside the original timing and cost cutoff.

## 10. From one successful session to a public utility

At 09:21:26 the owner asked whether the result was production-ready and requested a report and a low-friction public repository. The initial interactive code was tied to a particular USB port and laptop. It was useful as a lab record and unsuitable for strangers to run unchanged.

The first local PowerShell helper was updated to remove the wired-ID guess. A generated edit broke the port-check expression. PowerShell rejected it before execution. We corrected it, checked the live status path and passed seven offline decision tests. We did not clear the working pairing to rerun enrollment.

The first distribution used a Windows command launcher to compile the C# implementation locally. The original compiled mode defaulted to status. The launcher asked for explicit PAIR input before opening discovery on an empty receiver. The portable implementation checks the receiver identity, interface, feature length, response headers and checksum. It ignores expired results and refuses an unfamiliar slot or candidate. It does not identify a particular physical Joro by serial number. Keep other Joros away during pairing.

The later [standalone downloads](../README.md#verify-the-downloads) replaced the command launchers. Double-clicking `JoroPair.exe` opens interactive pairing with the same PAIR confirmation. Use `JoroPair.exe status` for a read-only query. The packaging change was checked offline.

The initial portable check found zero receivers and stopped. After the Mac test the owner plugged the receiver back in. The launcher recognized the active Joro and made no pairing change. Twenty-three offline assertions exercised request bytes, path selection, cancellation, unexpected responses, stale discovery, simulated enrollment and failure to verify. These are synthetic full frames based on observed prefixes. They are not independent captures.

The owner selected a public GitHub repository and explicitly chose **The Unlicense**. We prepared a clean distribution without firmware, vendor executables, local identifiers or raw session logs. The [first public commit](https://github.com/RexYuan/joro-hyperspeed/commit/6713346842ca918e2b4c45d92cfccf9eab4ded36) contained six files. After the owner emphasized the unprovisioned starting state and approved publication of their photo, a [second commit](https://github.com/RexYuan/joro-hyperspeed/commit/dff731201fc9d40e90782e90fed15b64f63722eb) added the [receiver photograph](../assets/generic-receiver.jpg) and clarified the documentation. A printed 2.4 HyperSpeed label is insufficient to identify this firmware state.

## 11. Time and cost ledger

**Primary metric: 14 min 20 s estimated effective AI time for the hardware investigation.** For this project the owner requested that we subtract the time spent awaiting human manual operations. We used wall-clock intervals from each request to the corresponding confirmation or readiness message. Follow-up reminders within an open interval do not start another clock. Calculations use unrounded session timestamps. Displayed clock times omit fractions of a second.

| Manual dependency | Request → owner response | Window |
|---|---|---:|
| Connect Joro by data cable for identification | 08:16:03 → 08:16:51 | 0:48 |
| Disconnect and switch off Joro, confirm isolation | 08:26:38 → 09:07:04 | 40:26 |
| Coordinate keyboard advertising and signal readiness | 09:07:34 → 09:15:28 | 7:54 |
| Type with Bluetooth off and cable out | 09:16:40 → 09:17:09 | 0:29 |
| Remove and reconnect receiver | 09:17:13 → 09:17:52 | 0:39 |
| Power-cycle keyboard | 09:18:03 → 09:18:39 | 0:36 |
| Test wired and Bluetooth separately | 09:18:44 → 09:19:44 | 1:01 |
| Return to HyperSpeed and verify typing | 09:19:49 → 09:20:14 | 0:24 |
| **Total outstanding manual requests** | **Eight non-overlapping intervals** | **52:17** |

The final five verification requests together took **3 min 09 s**. The biggest window began with the isolation request. It includes the owner's clarification and our reply. It also overlaps firmware inventory, diagnostics and the roughly 36-minute tool-call gap. The readiness interval includes scans and documentation. These timings measure when a manual dependency was outstanding. They cannot tell us how long the owner was actively operating the hardware or how long the AI was completely idle. One clearly identifiable pause was the 76 seconds from the end of the unsuccessful scan turn until “ready.” That pause is already included above.

| Milestone from the original 08:13:37 request | Elapsed | Manual windows excluded | Effective estimate |
|---|---:|---:|---:|
| First active slot, 09:16:25 | 1:02:48 | 0:49:08 | 0:13:40 |
| **Final owner confirmation, 09:20:14** | **1:06:37** | **0:52:17** | **0:14:20** |

The final receiver status read preceded the last owner reply by about four seconds. The earlier account sign-in question and this retrospective are outside the measurement.

This metric removes the full manual windows even when work overlapped. It leaves other elapsed time, including ordinary gaps between messages, software operations and publication decisions. It is **not** measured compute time, billable time or a claim that a human held up the project for 52 minutes.

### Token cost estimate

The session counters include cached input in total input and reasoning in total output. We subtracted the sign-in exchange before the hardware request and counted each category once. The cost cutoff is the final hardware success message at 09:20:31 Taipei time on 25 December 2026, 17 seconds after the owner confirmed typing. Only the main GPT-6.3 Astra session is counted. Separate automated reviews and all subsequent release, documentation and photo work are excluded.

| Milestone | Uncached input | Cached input | Output | Standard API equivalent |
|---|---:|---:|---:|---:|
| Hardware validation | 99,051 | 12,007,237 | 32,872 | US$6.91 |

Using [OpenAI's GPT-6.3 Astra API prices](https://openai.com/index/introducing-gpt-6-3-astra/), the estimated cost is (99,051 × $8 + 12,007,237 × $0.40 + 32,872 × $40) / 1,000,000 = **US$6.91**. These rates are per million tokens. The [ChatGPT rate card](https://help.openai.com/en/articles/12642688-chatgpt-rate-card-for-plus-pro-and-business) uses credits. Plan allowances, account balances and top-ups affect actual out-of-pocket cost. No invoice was used.

## 12. What is established and what remains open

**Established on the tested pair:** an unprovisioned generic 00FD receiver can accept a Joro as 02DA in its second slot with the first slot inactive. A mouse was unnecessary. Pairing persisted without a running utility and survived the physical tests. The original software obstacles did not establish a radio limitation.

**Still open:** the exact Synapse gate, installed firmware versions, compatibility across receiver batches, whether every earlier exploratory operation was irrelevant, the detailed timing limits and a verified undo procedure. There was no latency, interference, battery, rollover or long-duration reliability study. There was no test on a mouse-specific receiver.

The most valuable next experiment is a fresh enrollment using the published build on an independent, previously untouched 00FD. Record its initial slot state, the live discovery prefix, the verified post-pairing state and physical test results. Stop on a mismatch. Do not reset a working pair merely to collect another data point.

## 13. Follow-up after pairing validation

The owner asked what else could be read while the Joro was absent from Synapse. With the Joro stored but inactive, the receiver showed slot bytes `00 02 DA` and returned status `04` for both battery queries. After waking, the slot returned to `01 02 DA` and [battery queries](BATTERY.md) succeeded. The [info investigation](INFO.md) then recovered a firmware response, two matching polling settings, an idle timer and lighting fields. The owner independently confirmed that 15 minutes and zero brightness were exactly the settings selected over Bluetooth. No settings were changed to obtain those results. These follow-ups are outside the original time and cost ledger.

## 14. Interpreting mode and layout

The owner asked about the remaining `00` and `01 00` codes. The [route comparison](INFO.md#device-mode-and-physical-layout) reproduced both values with the Joro active. The owner confirmed a black case and US English keys. The layout mapping agrees with OpenRazer. Normal operation is likely from the one-byte mode reply. The color interpretation remains tentative because we had only one finish to test.

## 15. Does Synapse need driver mode first?

The owner exited and reopened Synapse with the Joro wired, then repeated the startup test over HyperSpeed. The [mode comparison](SYNAPSE.md) showed that a wired Joro starting at `00` became visible and reached `03`. The generic receiver remained usable but absent from the dashboard at `00`. We did not force driver mode. The experiment ended on working HyperSpeed with Synapse open.

## 16. Following the missing receiver tile through Synapse discovery

The next goal was to manage the Joro inside Synapse while it typed over 2.4 GHz. Direct access to per-user logs remained restricted. The owner ran local diagnostics that exported only predefined terms, device IDs and counts. The first summary contained both supported and unsupported terms for the receiver. Substring matching could count the word supported inside unsupported. The second pass separated the words and preserved their order around each ID.

An initial manifest miss also appeared for the wired and Bluetooth Joro. The decisive difference was the [final detector classification](SYNAPSE.md#where-discovery-fails). The receiver lacked usable manifest data and appeared as unknown. Wired and Bluetooth had database entries and appeared as available. No stock registration command was identified in the inspected application command list. The owner chose to retain the working generic firmware and pairing. No receiver provisioning, app edits or driver installation followed from this finding.

## 17. Comparing mouse receiver identities

The owner proposed making the generic dongle look like a supported mouse receiver. A [comparison of 22 profiles](SYNAPSE.md#would-a-mouse-receiver-identity-work) found several partial matches. Only offline copies changed. We could not present those copies to the installed Synapse detector under the agreed constraints. No new driver was installed. A normal mouse profile with no primary peripheral remains unverified.

## 18. Building a standalone dashboard

The owner requested a driver-free alternative while preserving the working pairing. The owner changed the backlight with F11 and restored it with F10. We read 0, 12, 12 and 0 on profile 1 through the receiver. [Joro Monitor](MONITOR.md) initially used this getter for manual tracking and local brightness targets. The separate snapshot and brightness checks passed on the paired keyboard. The application uses no wireless configuration setters. The verified scope does not include changing sleep time, remapping keys or controlling Snap Tap.

### Handling a rejected profile query

The first dashboard trial failed on 05/84 and cleared every field. Ten follow-up reads succeeded, so we could not determine the original error status. We moved the optional profile query out of tracking and added a partial snapshot fallback. A permanent simulated 05/84 failure retained the other validated fields. The owner confirmed that the revised desktop app displayed 0% to 5% to 0% on HyperSpeed. An instrumented UI check also stopped on a matched zero target. Saving a sample target was tested in an isolated temporary directory.

### Simplifying the dashboard

The owner pointed out that the controls suggested the app could change settings. We renamed the app Joro Monitor, removed the target and tracking controls and made the profile 1 bar update automatically. Adjustments still happen on the keyboard.

## Follow-up on 25 December 2026 — Fn + Esc

The owner asked whether to test power saving. The original Monitor screenshot showed Unknown polling and 5% brightness with dark keys. Typing and receiver queries continued. Two reads confirmed a change in the extended polling field alone among the two polling fields. The legacy field and USB intervals missed the transition. We confirmed the return to normal, including zero brightness after F10. See the [before and after readings](MONITOR.md#power-saving-test).

The first concurrent CLI check encountered the shared lock. After closing Monitor the live check passed. The new labels were tested offline with observed values. The new build was checked live in normal mode only.

## Automatic power-saving indication

The owner found that Fn + Esc required a manual refresh for immediate feedback. Only brightness had been sampled every second. We added both polling queries to that loop and a badge beside Refresh. The owner confirmed OFF → ON → OFF and 1,000 Hz → Reduced → 1,000 Hz on the paired keyboard without clicking Refresh. Offline checks also covered invalid replies and operation with the brightness field hidden. Battery impact remains unmeasured.

## Receiver removal and recovery with Monitor running

The initial snapshot on 25 December 2026 at 20:29 Taipei time showed an active Joro, 255/255 with charging off, 900 seconds, profile response 01, brightness zero and normal polling. Windows found zero matching receivers at 20:30:16 and 20:30:23 while the owner tested removal. After a session interruption the same Monitor process was running and the receiver reported active slot two at 20:39:46. The owner confirmed the display cleared and returned automatically and typing resumed. These timestamps bracket an interruption and do not measure reconnect latency. No pairing command was used.

## Profile shortcut and idle trial

The owner tried Fn + right Alt. The key appeared white when backlit and dark without lighting. The profile query (05/84) returned 01 before and twice after. No second profile was demonstrated. No onboard profile was created or edited. Profile 1 brightness was A6 during the lighting check and 00 again before the idle trial.

At 20:43:09 Taipei time the owner left the PC and Joro idle with the dashboard visible. The receiver reported active slot two, normal polling, 0/255 brightness, battery FF and a 900-second idle timer. The experiment made no additional diagnostic reads over the next 16 minutes. The app normally pauses after one minute of PC inactivity. Receiver-only slot checks at 20:59:16 and 20:59:25 returned 02 00 00 FD 00 02 DA 00. The active byte dropped to zero and the Joro ID remained stored. The same Monitor process was still running. This is consistent with automatic sleep. It does not measure current draw or the precise transition time.

The slot was still inactive at 21:01:13. The owner woke the keyboard and confirmed typing and live readings returned without Refresh. At 21:01:36 a full snapshot again showed an active Joro, battery FF with charging off, profile 01, brightness zero, a 900-second timer and normal polling. The battery endpoint was sampled after wake, not at the instant of sleep.

### Power-saving comparison

At 21:02:43 the owner started a second idle trial. The same device returned 01 / 00 20, brightness 00, level FF and a 900-second timer. The same Monitor process remained open. No separate diagnostic reads ran until the receiver slot checks at 21:18:51, 21:18:55 and 21:20:04. All three returned 02 00 00 FD 01 02 DA 00 (active). At 21:20:08 the keyboard route answered the same polling, brightness, level and timer queries with unchanged values. That last query could itself affect an idle device. The first slot check is the comparable endpoint.

A stored active flag cannot establish whether the keyboard entered a lower-power radio state, slept earlier and reconnected, or stayed awake. The trial did not log key activity or the dashboard's actual polling history. No conclusion about the cost of monitoring or the relative runtime of the two modes follows from the flag.

The owner confirmed both devices were untouched during the wait, typing worked and power saving was restored to OFF. The slot also read active at 21:33:01, but intervening queries (including the full snapshot at 21:22:16) preclude calling this an uninterrupted 30-minute test. At 21:37:14 a final snapshot showed 01 / 00 08, profile 01, brightness 00, battery FF with charging off and a 900-second timer. All 55 offline protocol checks and the offline dashboard suite passed.

### One-minute timer and two-second receiver sampling

After changing only the sleep timer in Synapse over Bluetooth, the owner reported success. At 21:39:28 on HyperSpeed, 07/83 returned 00 3C (60 seconds) instead of 03 84 (900 seconds). The slot went inactive by 21:40:34. That preliminary check lacked a precise start signal.

We closed Monitor, kept dimming disabled, and used the keyboard lighting for an independent visual check. At 21:42:47 the profile 1 brightness was FF and the timer was 00 3C. The following runs sampled only the receiver slot (1F / 00 / BF) every two seconds in a shared mutex. We recorded slot state, not key events. Times below are local to the test PC.

| Trial | Last inactive before wake | First active | Last active observed | First inactive after wake |
| --- | --- | --- | --- | --- |
| Normal, single Shift tap | 21:43:58 | 21:44:00 | 21:45:00 | 21:45:02 |
| Shift then Fn + Esc | 21:46:17 | 21:46:19 | 21:48:21 | None during sampling |

Normal mode produced 68 samples from 21:43:48 to 21:46:02. The owner saw the keys light and go dark. The sampled edges bound the active interval to roughly 60–64 seconds. In the 67-sample power-saving run, all samples from first active to the end remained active (122 seconds). At 21:48:26 the keyboard answered with 00 20 polling, 00 3C sleep timer and FF brightness. Fn + Esc also extinguishes the lights, so darkness cannot independently confirm sleep in the second run. The power-saving toggle followed wake and was not timestamped independently. Receiver queries could influence behavior. These are slot transitions, not electrical measurements.

### Dim timer and dashboard status

The owner set a one-minute dim timer in Synapse. On returning to HyperSpeed at 21:51:41, the receiver reported normal polling, a 900-second sleep timer (restored from 60) and profile 1 brightness FF. At 21:52:56 the slot was still active and brightness still FF. The owner observed that the keys stayed bright. Monitor was open and its live feature queries are a possible confounder. This is a single negative observation. We did not identify a verified dim-time query, and Monitor has no dependency on Synapse.

The updated header separates a connected Joro, an inactive Joro or empty secondary slot, a missing receiver, an unknown state and paused checks. Automatic recovery and error handling still use the same mutex and slot validation.

The owner observed physical dimming on Bluetooth and no dimming over HyperSpeed. Exiting Synapse normally and repeating Bluetooth still produced dimming. A process check at 21:58:42 found Monitor running and no RazerAppEngine. For the final HyperSpeed control the owner closed both apps, switched back and left the keyboard and mouse untouched for 75 seconds. A process check at 22:01:28 found neither process. The owner reported that the keys remained bright. No diagnostic receiver queries were made during the final control. This eliminates Monitor as a necessary cause of the difference. We cannot attribute the difference to any specific firmware component or conclude the setting is absent from the device.

### Lighting effects with Synapse closed

The owner started with solid green, selected spectrum cycling, then breathing, then Off. Two validated 0F/82 replies per effect showed 01 05 XX 00 00 01 00 FF 00 with XX equal to 01, 03, 02 and 00 respectively. The last three bytes stayed green, and 0F/84 stayed at FF throughout, including with dark keys. The separate 0F/80 value 05 19 03 06 16 did not track the effect. Monitor and the CLI now use only the [verified effect query](INFO.md#lighting-effect-readout). The live dashboard check returned Off at 255/255, and 62 offline checks passed.

### Simultaneous reads

While a separate diagnostic was querying the receiver, the owner saw Status unknown briefly during effect changes. The symptom disappeared on retest without the other reader. The previous dashboard did not wait for the shared lock. Monitor now waits up to 2.5 seconds in the worker and distinguishes Receiver busy from an unknown link. A controlled test held the lock for 1.6 seconds while launching the standalone check. It was still waiting at release and completed successfully afterward. The live check reported spectrum cycling, 255/255, 900 seconds and normal polling. This supports contention as the likely cause. No device setting was written.

### Standard function keys across transports

The owner selected regular function keys for the top row in Synapse over Bluetooth, closed Synapse, switched to 2.4 GHz and reported that the preference persisted. This supports onboard retention across a transport switch. The earlier keyboard power-cycle test concerned pairing only. We did not separately verify this preference after a power cycle, on another host or through a receiver query.

### Bluetooth notifications and the onboard memory panel

Two Bluetooth screenshots taken 21 seconds apart showed the default profile name and four loading indicators in the On-Board Memory panel. On USB the owner could open the red slot dropdown. The visible choices included None and the active profile. This did not establish the contents of every slot. The owner subsequently confirmed that the Bluetooth panel continued spinning while Fn + right Alt produced different profile names in Synapse notifications. No profile colors were seen on screen or on the keyboard. These are separate observations about the panel and the notification. The names alone cannot distinguish switching Synapse profiles from changing onboard slots.

### Profile cycling on HyperSpeed

The owner observed no Synapse notification over HyperSpeed but reported white, red and green across the whole keyboard. Holding Fn alone reveals the current profile. Fn plus right Alt cycles it. With the receiver active, 9F / 05 / 84 initially returned 01 twice. Later pairs of reads returned 02, then 01. During a requested red, green, white sequence the receiver briefly went inactive before the timed sequence. We discarded non-success replies and inactive samples. Repeated pairs of valid responses showed 02 from 22:23:09 through 22:23:21, 03 from 22:23:23 through 22:23:35, then 01 from 22:23:37 through 22:23:44. This supersedes the earlier inconclusive white-only test. We did not verify why only white appeared earlier, inspect profile names on the receiver or test blue and cyan. No profile writes were sent by the diagnostic.

### Blue, cyan and wraparound on HyperSpeed

At 22:24:45 the receiver reported 01 twice. The owner selected blue and confirmed it on the keyboard. Two 9F / 05 / 84 queries at 22:26:47 returned 04. One Fn + right Alt tap selected cyan, which returned 05 twice at 22:27:07. The owner confirmed white after one more tap and both reads at 22:27:25 returned 01. Each pair was bracketed by successful active Joro slot checks. The starting profile was restored. These reads identify the selected slot. They do not enumerate the names or contents of stored profiles. The diagnostic made no profile writes.

### Automatic profile badge and documentation review

The dashboard originally showed the profile only in the full snapshot. The new badge shows the active number and color. A validated 05/84 read runs every other live sample, bracketed by active-slot checks. Failed replies clear the badge to unknown without repeated requests in the same sample. Other valid readings remain available. Unknown numeric codes and slots 2–5 hide profile 1 lighting. The screenshot at that stage showed 76/255 (30%). The current [owner screenshot](../assets/monitor-preview.png) shows the later dashboard with profile, connection and lighting indicators.

The offline suite passed 69 protocol checks plus dashboard tests including color transitions, wraparound, invalid replies and stale data. The first live check found the remembered keyboard inactive. The earlier hardware traces validate the codes independently of the new UI. The documentation review updated the user and agent guides, the report and the machine-readable protocol examples.

### Profile-specific lighting and timer refresh

The owner verified the badge colors and numbers. After setting red to 15 minutes and green to 1 over Bluetooth, the receiver reported 03 84 (900 s) on each. The owner then used wired Synapse to choose red 15, green 1, blue 10 and cyan 5 minutes. Back on HyperSpeed, the active profile was checked before and after each timer read. Both red and green returned 01 2C (300 s). The initial monitor also had a display delay because sleep only refreshed once a minute. The dashboard now rechecks the timer on a valid profile change and retries a failed timer read at the next profile interval.

The old dashboard hid lighting outside profile 1. We compared the existing 0F/84 and 0F/82 getters using profile selectors 01 through 05 and LED 05. The initial 01-only probe missed the green profile change. Green returned Static and FF, then B3 (179/255) after the owner dimmed the keys. White remained Off at FF. Red also returned Off at FF. Blue and cyan returned FF and six-byte spectrum cycling replies. The diagnostic initially rejected the unexpected length. Repeat reads established the shorter reply form. The UI and CLI now query the selected slot and verify both selectors.

During offline test development a simulated reply queue ran out because a fallback test had been given a green fixture instead of white. This generated an unhandled Joro.exe error. The owner saw the same executable name. The fixture was corrected and a failing offline test now prints its error and exits with a failure code. All 74 protocol checks and dashboard tests passed.

The owner then set 1 minute once in wired Synapse and confirmed the value survived switching profiles within Synapse. Monitor correctly refused to query while Windows still reported the wired Joro. After cable removal the updated Monitor check read 60 seconds on red with Off at 102/255 (40%), and 60 seconds on green with Static at 12/255 (5%). Both checks included a full snapshot and a follow-up live read. This supports a shared timer on this unit. No manual save step was required. No receiver or keyboard writes were made by Monitor.

### Wireless Power Saving disabled in Synapse

The owner disabled Wireless Power Saving in wired Synapse. A screenshot showed the toggle off with 1 minute still selected and Dim Lighting off. Monitor was closed. After the owner reported dark keys, a receiver check at 23:01:08 Taipei time found the remembered Joro inactive. We lacked a timestamp for the last input.

After a Shift wake the owner reported lit keys. At 23:01:19.9 the receiver reported an active Joro, 07/83 = 00 3C (60 seconds) and extended polling 00 08. Slot-only samples every three seconds from 23:01:50.7 to 23:02:29.7 remained active. At 23:02:32.7 Windows reported the wired Joro and the reader refused further device access. This interrupted the planned 90-second comparison. No dedicated enable flag was identified. The UI now names the duration Sleep interval and distinguishes it from the Fn + Esc badge.
The owner was unsure whether the lights went dark again or input occurred before USB reconnection. The second run cannot be treated as confirmed continuous inactivity.

## Battery discharge comparison left untested

The owner planned to stay on Bluetooth with the lighting on to obtain a below-full battery reading. The proposed checkpoint was around 90% or lower. This is a target, not an observation. The [Bluetooth-first procedure](BATTERY.md#optional-bluetooth-comparison) records times, source, charging state and the raw HyperSpeed value. No below-full hardware sample had been supplied at this checkpoint. The latest verified receiver level remains 255/255 with charging off.
