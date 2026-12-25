# Razer Joro battery over 2.4 GHz HyperSpeed

[README](../README.md) · [All guides](../README.md#documentation) · [Read the battery once](#read-the-battery-once) · [Discharge test](#how-to-validate-a-changing-level) · [Building a tray indicator](#building-a-tray-indicator)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

**Tested on Windows with one Joro (RZ03-0236) paired directly to an unprovisioned generic Razer replacement receiver (`1532:00FD`).** No mouse was paired. The Joro was missing from Synapse 4 over HyperSpeed, but the receiver answered battery queries.

## Read the battery once

Keep the Joro awake on HyperSpeed with its cable detached. Double-click [Battery.cmd](../Battery.cmd) or run `Joro.cmd battery` from Command Prompt in the extracted folder. In PowerShell use `.\Joro.cmd battery`. Keep the files together. The launcher compiles [Receiver.cs](../src/Receiver.cs) locally.

```text
Joro battery estimate: 100% (raw 255/255), not charging.
```

The percentage is the raw level scaled to 0–100 and rounded to the nearest integer. The charging label comes from a separate query. Neither value estimates hours remaining. The utility installs no background process and makes no pairing or settings changes.

| What you see | What to do |
|---|---|
| No active Joro | Wake the keyboard. If using Bluetooth, briefly press F1 and F3 together to return to HyperSpeed. Verify typing and retry. |
| Expected exactly one receiver | Check the USB ID and leave only one generic `1532:00FD` attached. Other PIDs are unverified. |
| Disconnect the Joro USB cable | The utility deliberately refuses to run with a wired Joro present. |
| Another copy is running | Let the current operation finish. |
| Invalid reply, disconnect or HID error | Treat the reading as unavailable. Check the connection and retry once. Do not reset, re-pair or flash the receiver to obtain a reading. |
| Always 100% | Check against a fresh Bluetooth reading after normal use. The receiver might be returning a fixed or cached value. |

## What the hardware showed

Both battery commands returned status `04` on transaction `1F`. On `9F`, both repeatedly returned success (`02`) with matching headers and valid checksums. We saw level `00 FF` and charging payload `00 00`. Windows also stored 100% for the Joro, but the timestamp did not establish a simultaneous live reading. The [protocol notes](PROTOCOL.md#battery-queries) link to the OpenRazer sources behind our interpretation.

**Still unverified** are readings below full, the charging flag changing to 1, response freshness, behavior during sleep and the effect of periodic queries on battery life. The utility's offline tests include simulated values. Those tests establish parser behavior only.

## Two short idle trials

The owner left Joro Monitor open on the same PC with the keyboard cable detached, profile 1 lighting at zero and a 900-second timer. Each trial started at raw 255. The first diagnostic after each wait queried the receiver slot only.

| Power saving | First slot check | Slot state | Next valid battery sample |
| --- | --- | --- | --- |
| Off | 16 min 7 s | Inactive, Joro remembered | 255 after waking |
| On | 16 min 8 s | Active, still active at 17 min | 255 at 17 min 25 s |

These samples show no detectable change. The battery was at the top of its reported range. The samples were taken at different times relative to wake. Neither a flat reading nor the active flag establishes energy use. See the [trial log](JOURNAL.md#profile-shortcut-and-idle-trial).

For a runtime comparison, first establish that the raw level changes below full. Compare equal periods of similar typing with the same lighting, host, monitoring schedule and starting charge. Repeat in reverse order and record charging, idle periods and interruptions. Require a drop of several raw units before comparing rates. If the receiver stays at 255 as a fresh Bluetooth reading falls, investigate the telemetry before estimating runtime.

## How to validate a changing level

### Optional Bluetooth comparison

The investigation ended with a single observed level of 255/255 and charging off. If you want to check lower levels independently, use the following procedure with the cable detached.

1. Use the keyboard on battery. For this trial the suggested settings are static lighting at 100%, dimming off, automatic sleep off and Fn + Esc power saving off. Record the actual settings and any idle periods. The [sleep interval](MONITOR.md#automatic-sleep-switch) alone cannot tell you whether the switch is enabled.
2. Around 90% or lower, record the time, displayed percentage and source (Windows or Synapse) while typing works on Bluetooth. This target gives some separation from full charge. Any confirmed lower reading is useful. Mark uncertain freshness instead of assuming a cached value is current.
3. Leave the cable out. Briefly tap F1 + F3 together, verify HyperSpeed typing and run `Joro.cmd battery` from Command Prompt. Record the time, raw level, percentage and charging flag. Open Monitor, click Refresh and record the displayed estimate. Avoid running two queries simultaneously.
4. Repeat at a second lower level. If the receiver stays at 255, recheck after a short delay and confirm Bluetooth has updated. After the comparison, restore the lighting and power preferences you normally use.

Use this table for your own notes if you run the comparison in a fork.

| Time with zone | Connection and source | Raw /255 | Percent | Charging flag | Notes |
|---|---|---|---|---|---|
| | Bluetooth, Windows or Synapse | n/a | | n/a | Freshness and settings |
| | HyperSpeed, CLI | | | | Time since switch |
| | HyperSpeed, Monitor | n/a | | | Time since refresh |

A valid raw value below 255 shows the receiver can return a lower level. A downward trend across samples is stronger evidence of discharge tracking. A single mismatch cannot establish caching. Monitor and the CLI share a data source, so agreement between them checks display consistency only. Bluetooth is a separate reporting path, not a calibrated measurement. This test cannot establish battery life in hours.

### Optional follow-up starting on HyperSpeed

1. Run the command while typing works over HyperSpeed. Record time, raw level, percentage and flag.
2. After ordinary unplugged use, repeat when the battery is likely below full. Briefly tap an existing Bluetooth slot, wait for reconnection and check a fresh percentage in Windows or Synapse.
3. Briefly press F1 and F3 together, verify typing and repeat the HyperSpeed query. Compare the two HyperSpeed readings with the intervening Bluetooth value. Record rounding differences and any update delay.
4. Repeat after normal charging with the cable removed. A rising reading supports level tracking. It cannot validate the charging flag while connected. Keep the wired-device guard intact.

For a shared report include the receiver PID and which modes were actually tested. Omit serial numbers, device paths and personal logs.

## Building a tray indicator

This section describes a possible integration. The repository ships a one-shot reader only.

### Choose an integration

- **Manual check** — use `Joro.cmd battery`. The launcher prints a banner and recompiles on each call. [Battery.cmd](../Battery.cmd) pauses for a keypress. Bare `Joro.cmd` starts the pairing workflow. Neither launcher is designed for unattended polling.
- **Prototype** — build [Receiver.cs](../src/Receiver.cs) once and invoke the compiled executable with the explicit argument `battery`. Exit code 0 indicates a validated sample. Treat any other exit code, timeout or unexpected output as unavailable. Console text is human-readable and may change.
- **Maintainable integration** — extract the checked reads from `Protocol.Battery` into a typed result shared with the CLI. Keep raw level, charging flag and sample time separate from display formatting. Preserve the current CLI output and tests. Never call the pairing path as a fallback.

### Preserve the receiver checks

1. Serialize each complete sample with the same Windows mutex as the CLI (`Local\JoroHyperSpeed00FD`). Skip a busy receiver. Open one verified `Receiver` per sample, reuse its handle throughout and dispose it on completion. Release the mutex on the acquiring thread.
2. Query slots (`1F / 00 / BF`, transaction / class / command). Require the active prefix `02 00 00 FD 01 02 DA 00`. This implementation expects an inactive primary and the Joro in slot two.
3. Query level (`9F / 07 / 80`) and charging (`9F / 07 / 84`) with two zero payload bytes each. Reuse `Ask` and `Receiver.Exchange` for framing and validation. Each query sends a HID feature request before reading its reply. These are explicit queries, not passive notifications.
4. Require zero in the first payload byte of each reply and a flag of 0 or 1 in the second charging byte. Compute integer percent as `(raw * 100 + 127) / 255`. Recheck the active slot before displaying anything. Discard the entire sample if any check fails.

The [frame layout](PROTOCOL.md#feature-buffer-used-by-receivercs) and [machine-readable examples](protocol.json) apply to the tested receiver only. Do not assume the same transaction works on a mouse-specific receiver.

### Refresh and failure handling

Start with manual refresh. If adding automatic refresh, make it optional and test a conservative interval such as five minutes. That interval is a suggestion, not a measured safe rate. Each sample currently involves four synchronous exchanges with 80 ms waits. Keep them off the UI thread and prevent overlapping requests.

Pause when the receiver disappears or the host suspends. Revalidate on resume or reconnection. Back off after errors. Display **Unavailable** or a clearly dated last reading instead of treating an error as 0% or continuing to show stale data as live. Before enabling low-battery alerts, verify changing values and compare sleep behavior with monitoring on and off.

Run `Joro.cmd test` for the offline suite. [Tests.cs](../src/Tests.cs) covers full and simulated half charge, an empty slot, loss of connection during a sample, an invalid flag and a device error. For a tray app, add tests for stale data, suspension, busy mutex, unplug and reconnect, and duplicate notifications.
