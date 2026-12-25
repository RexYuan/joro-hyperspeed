# Receiver compatibility

[README](../README.md) · [All guides](../README.md#documentation) · [Independent testing](#independent-testing)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

| USB receiver | Starting state | Verified outcome |
|---|---|---|
| 1532:00FD generic replacement | No model provisioning, inactive first entry, empty second entry | One mouse-free enrollment using the interactive predecessor on Windows. Reconnection, power cycle, wired and Bluetooth typing passed. Owner also reported typing on a Mac. |
| Other receiver PIDs | Unknown or model-specific | No Joro enrollment verified by this project. The shipped utility declines them. |

**Synapse 4 on the tested 00FD:** The owner saw the Joro disappear on 2.4 GHz, appear on Bluetooth and disappear again on 2.4 GHz. Record input and app visibility separately.

## Independent testing

If you want to build on these findings, use the [research guide](AGENTS.md) in your own fork. Keep your results there. The original repository does not collect test reports.

- **Before testing**, note the receiver ID, firmware, pairing history, existing devices and host OS. Preserve any working pairings.
- **During testing**, distinguish discovery, enrollment and actual typing. Record failures and uncertainties alongside successful results.
- **After pairing**, check reconnection, keyboard power cycling, wired and Bluetooth operation, and any previously paired device. Check Synapse visibility separately.

If you publish your own findings, omit serial numbers, device instance paths, personal information, typed content, raw captures and proprietary binaries.
