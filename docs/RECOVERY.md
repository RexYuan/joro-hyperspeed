# Restore a Joro connection without losing the pairing

[README](../README.md) · [All guides](../README.md#documentation) · [Typing stopped](#typing-stopped) · [Recovery limits](#recovery-limits)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

These steps apply to the tested generic receiver `1532:00FD`. If a firmware update or profile transfer is underway, let it finish before changing the connection. No firmware update is part of this project.

## Typing stopped

1. Keep a laptop keyboard or another input method available. Confirm that only the intended generic receiver is attached. Disconnect the Joro data cable and put the keyboard in wireless mode.
2. Tap Shift to wake it. If it is on Bluetooth, **briefly press F1 + F3 together** to return to HyperSpeed. A three-second hold starts pairing mode. Save that for the [initial pairing procedure](../README.md#quick-start).
3. If necessary, reconnect the idle receiver to the same port. Wait for Windows to recognize it. We verified reconnection and keyboard power cycling on one pair.
4. Close Monitor and run `JoroPair.exe status` from Command Prompt in the folder containing JoroPair.exe. This sends a receiver query without starting pairing. In PowerShell use `.\JoroPair.exe status`.

| Result | What to do |
|---|---|
| Joro active | Test typing with the cable detached. If safe, disable PC Bluetooth temporarily to verify the route. Restore its previous state afterward. |
| Slot occupied or unfamiliar | A sleeping Joro can still be paired. Check the keyboard mode, wake it and retry status. Leave other occupied or unfamiliar slots alone. |
| Second slot empty | Check the receiver identity and history first. Only follow the pairing guide if this is the intended empty receiver and you want to store a pairing. |
| No receiver, multiple receivers or a connected cable | Check the physical connection and [USB identity](../README.md#which-dongle). The casing alone is insufficient. |
| Busy, interrupted or invalid response | Let other tools finish. Retry status after the connection settles. An error cannot establish that a slot is empty. |

If typing works but Synapse has no Joro tile, see [Synapse discovery](SYNAPSE.md). Use [Monitor](MONITOR.md) for read-only checks or wired USB for configuration. A missing tile alone calls for no pairing changes.

## Recovery limits

The public tool has no unpair, factory reset, firmware flash or rollback operation. We have no verified procedure for undoing enrollment or restoring a provisioned receiver to generic firmware. The inspected 31 vendor images did not include a generic restore image. Bootloader ID `110E` alone cannot identify a target. If the receiver no longer enumerates on a known working port, stop and contact vendor support. Keep the Joro usable over its existing Bluetooth slot or USB.

For other receiver IDs, use the [agent investigation guide](AGENTS.md) before considering any device-specific operation. See the [experiment record](EXPERIMENTS.md) for the scope of validation.
