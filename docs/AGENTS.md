# Working in a Joro HyperSpeed fork

[README](../README.md) · [All guides](../README.md#documentation) · [Start here](#starting-a-fork) · [Joro Monitor](#joro-monitor) · [Other receivers](#1-define-the-actual-question) · [Validation](#5-validate-and-report)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

## Starting a fork

1. Confirm the goal and check the working directory and Git remote. Keep changes and test records in the owner's fork. Issues and pull requests are closed on the original repository.
2. Use the [source map](../README.md#building-on-this-work) to pick an entry point. Read [the experiment index](EXPERIMENTS.md) before treating a recorded observation as a general rule.
3. Run `Joro.cmd test` and `tools\Monitor.cmd test` in Windows Command Prompt from the repository root. Both compile the local sources. The checked-in `JoroMonitor.exe` runs the published build until you rebuild it. In PowerShell, prefix each launcher with `.\`.
4. For protocol changes, add a simulated case in [Tests.cs](../src/Tests.cs) using the existing exchange callback. Test the expected reply and a failure case. Rerun both checks and distinguish simulated results from physical observations. Even `Joro.cmd status` sends a device query. Keep offline work separate from any authorized hardware test.
5. If distributing a fork, review the ZIP and EXE links in [README.md](../README.md) and [MONITOR.md](MONITOR.md). They point to the original repository. Link to your own artifacts and update the [checksum](MONITOR.md#check-the-file-hash) for any rebuilt executable.

## Start with the current task

- For an existing pair that stopped typing, follow [RECOVERY.md](RECOVERY.md). Use `Joro.cmd status` first. An inactive or unfamiliar slot is not proof of a lost pairing.
- For results and evidence limits, see [EXPERIMENTS.md](EXPERIMENTS.md). Historical snapshots in the [journal](JOURNAL.md) describe the build at the time. Follow the [current monitor guide](MONITOR.md) for shipped behavior.
- For parsing, use the [frame layout](PROTOCOL.md#feature-buffer-used-by-receivercs), [query table](INFO.md#query-reference), [observed values](protocol.json) and [offline tests](../src/Tests.cs) together. JSON contains examples, not executable commands. Verify the expected reply length per operation.

## Synapse 4 cannot see a working Joro

Start with the [controlled restart test](SYNAPSE.md) and [machine-readable observations](protocol.json). Treat typing, dashboard visibility, Windows driver binding and device mode as separate observations.

Review the [manifest comparison](SYNAPSE.md#where-discovery-fails) before suggesting a mode change. On the tested installation the detector had no manifest data for `00FD` and classified it as unknown. Compare final availability against `02CD` and `02CE`. Initial cache misses alone also occurred for those two working IDs. Keep raw application logs private.

- Wired USB `02CD` was visible at `03`, changed to `00` on normal Synapse exit and returned to `03` on relaunch. The Windows driver entries remained present.
- Generic `00FD` with active secondary `02DA` stayed at `00` and typed normally. Synapse omitted it both before and after the restart. Bluetooth visibility was confirmed separately. Bluetooth mode was never measured.
- Use `Joro.cmd info` for HyperSpeed. For wired research with the receiver removed, see [tools/WiredMode.cmd](../tools/WiredMode.cmd) and its [validation limits](SYNAPSE.md#diagnostic-details). Both paths use active getter requests. Discard failed or mismatched replies, including during startup.
- The experiment cannot isolate receiver identity from the inactive primary slot. Do not infer a mode fix, a lost pairing or a required driver installation from the missing tile. Preserve the pair. A useful next comparison is an already-paired supported receiver with a known primary awake and asleep.

## Joro Monitor

**Read-only device access.** For dashboard requests use [tools/Monitor.cmd](../tools/Monitor.cmd) with an already paired Joro. Never start bare `Joro.cmd` to inspect a keyboard. That launcher selects pairing. Monitor neither enrolls devices nor changes firmware, device mode, lighting, polling, sleep or profiles. Keyboard shortcuts in [Monitor.xaml](../src/Monitor.xaml) are reference text.

- [Monitor.cs](../src/Monitor.cs) selects `MonitorApp` as its entry point. Use `Protocol.Dashboard` for the full snapshot and partial fallback, and `Protocol.TrackLive` for the one-second loop. Check both polling codes even when lighting is unavailable. Clear the mode on unrecognized codes or failed validation. [Receiver.cs](../src/Receiver.cs) is shared with the CLI. Keep pairing calls out of the monitor. Windows `HidD_SetFeature` sends a getter request before `HidD_GetFeature` receives the result. Read-only here describes device state, not passive USB listening.
- Validate the [0F/82 effect reply](INFO.md#lighting-effect-readout) independently of brightness. Use the selected profile byte (01 through 05) in both 0F/82 and 0F/84. Require both echoed selectors. Never infer current illumination or cycling colors from the trailing RGB bytes.
- [Profile testing](MONITOR.md#onboard-profiles) confirmed 9F / 05 / 84 returns 01 white, 02 red, 03 green, 04 blue and 05 cyan on this Joro. Treat other values as unknown. Hold Fn alone to inspect the color. Keep numeric responses separate from Synapse names. Do not infer empty slots from a spinner, a white-only trial or the available-memory percentage.
- The owner confirmed regular F1–F12 behavior after closing Synapse and switching from Bluetooth to HyperSpeed. Treat this as a behavioral observation. Do not infer the preference from device mode or profile number. See the [settings comparison](FAQ.md#do-settings-from-bluetooth-carry-over-to-hyperspeed).
- Keep Monitor standalone. Never substitute a Synapse preference, visible brightness, or the 07/83 sleep timer for a dim timeout. Only add a dim field after an independent receiver getter tracks multiple intervals and the disabled state with Synapse closed.
- Distinguish an inactive Joro from no receiver, a paused monitor and a failed read. An inactive slot cannot establish Bluetooth, sleep or power-off.
- Decode both validated polling replies together. Only 01 / 00 20 matches the [observed power-saving pattern](MONITOR.md#power-saving-test). Keep missing or unfamiliar combinations unknown. Never infer illumination from the profile setting alone.
- Preserve the single verified receiver handle per operation, active-slot checks, reply validation and shared mutex. Treat missing data as unavailable. Run the optional `05/84` getter once every other live sample. On invalid replies clear the badge to unknown and wait for the next profile interval. Preserve unrelated fields. A missing reply permits an explicitly labeled profile 1 sample. Hide lighting for unfamiliar numeric codes. Recheck 07/83 when the selected slot changes. Do not infer a timer from the slot number. The 07/83 duration does not validate the Synapse enable switch. Keep it separate from Fn + Esc and lighting dimming. Check [protocol.json](protocol.json) for sanitized monitor examples.
- When Monitor source, embedded XAML or icon changes, rebuild the tracked JoroMonitor.exe using MONITOR.md, run its offline test and refresh the SHA-256 in that guide.
- Run `Joro.cmd test` and `tools\Monitor.cmd test` offline. With the correct hardware awake, `tools\Monitor.cmd check` performs a snapshot and independent live polling and brightness read. Verify automatic updates, minimize/restore and recovery after disconnect. Changing a setting with physical keys is a separate owner action. The tested F11/F10 sequence was 0 → 12 → 0. The [owner screenshot](../assets/monitor-preview.png) shows Profile 1 (White) with Spectrum cycling at 230/255 (90% brightness), a 100% battery estimate and Last updated in the footer. Do not replace it with the synthetic preview.
- See the [user guide](MONITOR.md) for refresh timing, limitations and build instructions. A successful getter and a documented wired setter do not establish a safe wireless write.

## Battery status and tray apps

The original investigation only observed 255/255 with charging off. The [optional discharge comparison](BATTERY.md#optional-bluetooth-comparison) is available for independent testing. Preserve failed queries as missing readings. Monitor and the CLI share a data source. Never treat a simulated fixture, an old Windows value or the proposed 90% checkpoint as a new hardware result.

For a manual snapshot of firmware, polling, idle time and other fields, use `Joro.cmd info` and read [INFO.md](INFO.md). Keep the shorter battery query for battery-only use. Preserve the two command-specific reply lengths and the stricter pairing checks.

For a battery request on an already paired generic receiver, start with [BATTERY.md](BATTERY.md#building-a-tray-indicator), [Protocol.Battery](../src/Receiver.cs) and [the query definitions](PROTOCOL.md#battery-queries). Use `Joro.cmd battery` for a manual check. Bare `Joro.cmd` selects the pairing workflow. Keep monitoring independent of discovery and enrollment. Only the full-scale level and zero charging flag have been observed on hardware.

## What you can tell the owner now

Direct, mouse-free pairing was demonstrated on one unprovisioned generic Razer HyperSpeed replacement USB receiver, 1532:00FD. The first entry stayed inactive. The Joro appeared as 02DA in the second entry. The tested keyboard still worked over Bluetooth and USB. A different receiver PID is **unverified**. The lack of a printed “Unify” label does not distinguish receiver families.

Read [the test report](REPORT.md), [the failed attempts](JOURNAL.md), [the protocol](PROTOCOL.md) and [the source](../src/Receiver.cs). Keep those observations scoped to the tested hardware. Treat [protocol.json](protocol.json) as reference data only.

## 1. Define the actual question

Separate these cases before designing an experiment.

- Can the receiver deliver keyboard reports at all?
- Can it add a keyboard while preserving a primary pairing?
- Does the primary have to be awake during setup? During normal use?
- Can a receiver that has **never** had a mouse enrolled accept a keyboard first?

An owner turning a paired mouse off can answer part of the third question. It cannot establish the fourth. If a borrowed receiver once had a mouse paired, keep that history in the report.

## 2. Identify the target without sending device-specific commands

Ask the owner for the receiver's origin, current paired devices, acceptable changes and an alternative input method. Record the starting state in your own notes using the [compatibility checklist](COMPATIBILITY.md#independent-testing). If losing a pairing would be unacceptable, limit this run to inventory and existing evidence.

On Windows, these commands enumerate present devices and HID interfaces. Filter locally before sharing output.

```powershell
pnputil /enum-devices /connected /bus USB /deviceids
pnputil /enum-interfaces /enabled /class "{4d1e55b2-f16f-11cf-88cb-001111000030}"
```

1. With the receiver idle and no updater active, compare inventories before removal, while absent and after reinsertion. Have the owner perform physical changes. Identify the USB parent first, then its HID children. Distinguish the keyboard cable, internal keyboard, mouse and receiver.
2. Keep the location path and instance IDs private. Record VID, PID, USB revision, bus description, interfaces, usage pages, report IDs and feature lengths. A placeholder serial cannot uniquely identify a receiver. If multiple targets match, stop until isolated.
3. Use descriptor inspection such as HidD_GetPreparsedData and HidP_GetCaps where available. A mouse collection with a 91-byte feature report is a lead. A keyboard collection indicates an input path. Neither proves a compatible enrollment protocol.
4. Note installed firmware only when available from a trustworthy existing source. USB REV and downloadable package versions are different facts.

## 3. Collect model-specific evidence before proposing writes

Start with the manufacturer's compatibility and multi-device instructions, the exact receiver PID in [OpenRazer](https://github.com/openrazer/openrazer), and existing pairing traces. The [USB research guide](https://github.com/openrazer/openrazer/wiki/Reverse-Engineering-USB-Protocol) explains differential capture. [Issue 1892](https://github.com/openrazer/openrazer/issues/1892) is useful for comparison with an already provisioned Naga V2 Pro. It does not demonstrate first-device enrollment on that receiver.

If official software is available, inspect the matching product profile offline. Record how it identifies the receiver, which interface it opens, and whether model selection can initiate a bootloader or firmware workflow. Do not select a substitute model to see what happens.

If the owner authorizes a capture, use only their isolated test receiver. Collect the minimum relevant USB control transfers. Avoid capturing keystrokes, unrelated traffic, radio secrets or personal identifiers. Keep raw captures local. Do not publicly attach a full bus recording.

| Observation | Compare | What would distinguish the cases? |
|---|---|---|
| Idle vs official software open | Receiver queries and responses | Which reports repeat without user interaction? |
| Idle vs start discovery vs expiry | Request, transaction, payload, elapsed time | Which state returns to idle? Does the last candidate remain cached? |
| No candidate vs owner holding F1 + F3 | Changes in discovery responses | Does a stable ID appear only while that keyboard advertises? |
| Before vs after an authorized normal enrollment | Persistent device entries and input behavior | Did a new keyboard entry appear? Did the primary remain intact? |
| Primary awake vs asleep, if available | Same slot query and independent typing test | Is the observed dependency in the UI, enrollment or ordinary input? |

Change one variable at a time. Label directions explicitly. In a Windows trace, account for whether the report ID byte is included. Compare header fields, echoed transaction, status, payload length and integrity checks against that model's own evidence. Distinguish a host request, a successful reply and a persistent state change. If a PID changes, stop and identify the new device before continuing.

## 4. Implement a separate, testable receiver profile

Do not broaden the shipped 00FD selector or substitute another PID in the existing enrollment request. Even a query uses a feature-report write on Windows. Require a model-specific source or observed official exchange before sending one. Do not send experimental commands to the Joro.

- Keep transport selection separate from the per-model decoder. Start with an offline parser for sanitized samples. Preserve incomplete or unknown fields as unknown.
- Define explicit rules for device selection, transactions, slot layout, discovery expiry, candidate identity, enrollment acknowledgment and verification. Keep unsupported models out of the default path.
- Test the parser against observed positive **and** negative samples. Include a missing or duplicate receiver, occupied but sleeping primary, stale Joro result, different candidate, short reply, failed checksum, unplug mid-flow and an acknowledgment with unchanged slots.
- Before live changes, establish ownership, acceptable risk and an empty destination slot. Maintain one verified handle. Require explicit pairing confirmation. Stop on disagreement, ambiguity, unexpected device changes or any firmware prompt. Do not erase the primary, reset pairings or flash firmware as part of this workflow.
- If an unmodified official workflow already meets the owner's objective, document it. If the evidence is insufficient, report the missing observation instead of guessing a command.

## 5. Validate and report

Run `Joro.cmd test` on Windows for the existing offline suite. Add new fixture tests alongside [Tests.cs](../src/Tests.cs) for any proposed model. Never clear a working receiver simply to rerun a test.

Verify normal typing with the cable out and host Bluetooth off, using a safe fallback input method. Test receiver removal as a negative control, reconnection without repeating pairing, keyboard power cycling, wired input and Bluetooth input. Restore the owner's preferred mode and confirm any pre-existing primary still works. Report whether a mouse was ever required. Keep enrollment host and later typing hosts separate.

Test Synapse visibility separately from keyboard input. On the original 00FD, the owner saw the Joro absent in Synapse 4 on 2.4 GHz, visible on Bluetooth and absent on returning to 2.4 GHz. Repeat that sequence on the same host if possible. Record the app version, whether typing still works and whether settings were actually tested. Do not infer a lost pairing or a specific software gate from a missing device tile.

In your own fork, record [compatibility results](COMPATIBILITY.md) with exact tested conditions, failures and confidence level. Add a README support claim only for physically verified outcomes. Preserve prior evidence, limitations and owner privacy. Never publish local paths, raw device serials, USB instance IDs, private logs or vendor firmware.
