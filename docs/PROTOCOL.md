# Razer Joro pairing protocol for 1532:00FD

[README](../README.md) · [All guides](../README.md#documentation) · [Identities and evidence](#identities-and-evidence) · [Observed workflow](#observed-workflow) · [Reproduce the evidence](#reproduce-the-evidence)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

This document describes the tested generic HyperSpeed receiver. It is an interoperability record, not an official specification. For regular use follow the [quick start](../README.md#quick-start). For other PIDs start with [AGENTS.md](AGENTS.md).

## Identities and evidence

| Identifier | Role |
|---|---|
| 1532:00FD | USB receiver in both the unpaired and paired observations |
| 1532:02CD | Wired Razer Joro (RZ03-0236) |
| 02CE | Bluetooth PID observed for this Joro |
| 02DA | Wireless keyboard identifier in live discovery and in the second receiver entry |

The observed Windows HID interface was MI_00, usage page 0001, usage 0002, feature length 91 bytes. Its mouse usage did not require a connected mouse. The feature reports went to the receiver alone. The release holds one verified handle and stops if the transport fails.

## Feature buffer used by Receiver.cs

Offsets are zero-based and include the Windows report ID. Values and payloads are hex. Offsets and lengths are decimal. This describes the Windows buffer, not necessarily the exact on-wire USB capture.

| Bytes | Interpretation in this implementation |
|---|---|
| 0 | Report ID 00 |
| 1 | Request 00, successful response 02 |
| 2 | Transaction 1F for slots, 9F for the secondary workflow |
| 3–5 | Zero in requests, must match in replies |
| 6 | Payload length |
| 7 | Class 00 for pairing and slots, 07 for battery, other classes per [info query](INFO.md#query-reference) |
| 8 | Command |
| 9–88 | Payload area, unused request bytes initialized to zero |
| 89 | XOR of bytes 3 through 88 inclusive |
| 90 | Zero in generated requests |

The utility waits 80 ms between SetFeature and GetFeature. Even status queries send a request to the device. Status mode does not start discovery or enrollment. Validate length, report ID, status and checksum before interpreting a payload. For pairing and battery, require echoed bytes 2–8. For information queries, byte 6 is the expected reply length, which can differ from the request length. Validate bytes 2–5, class, command and any echoed selectors against the [operation-specific rules](INFO.md#query-reference).

## Additional information queries

For the wired and wireless mode getter comparison, see [SYNAPSE.md](SYNAPSE.md#diagnostic-details) and `synapse_restart_observations` in [protocol.json](protocol.json). The wired and receiver paths have different interface and transaction IDs.

[INFO.md](INFO.md#query-reference) lists the additional classes, payloads, selectors and expected reply lengths for `JoroPair.exe info`. The class and length conventions below for pairing are specific to that workflow.

## Battery queries

See [BATTERY.md](BATTERY.md) for the CLI, validation plan and tray application guidance. The `battery_queries.class_hex` field in [protocol.json](protocol.json) overrides the pairing class for the two battery requests only.

With the secondary Joro active, transaction `9F` returned status `02` and valid checksums for both class `07` queries below. Transaction `1F` returned status `04` for both, so the public battery command uses only `9F` for these queries. It checks the active Joro slot before and after reading. No enrollment, setting or firmware commands are involved.

| Query | Command | Request payload | Observed reply payload |
|---|---|---|---|
| Level | `80` | `00 00` | `00 FF` |
| Charging | `84` | `00 00` | `00 00` |

The [OpenRazer command definitions](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L968-L986) and [keyboard driver](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L702-L785) informed the queries. The second payload byte gives the inferred level (round 100 × value / 255) or charging flag (0 off, 1 on). Only the full-scale value and flag 0 have been observed on this pair. A single value cannot rule out a cached or fixed reading.

## Observed workflow

| Operation | Transaction | Command | Length | Request prefix | Accepted response prefix |
|---|---|---|---:|---|---|
| Inspect slots | 1F | BF | 49 | zeros | Empty: `02 00 00 FD 00 FF FF 00` |
| Discover | 9F | 46 | 1 | `01` | `01` |
| Poll | 9F | C6 | 16 | zeros | Live Joro: `01 01 02 DA 01 00 00 00` |
| Enroll | 9F | 41 | 3 | `01 02 DA` | `01 02 DA` |
| Verify slots | 1F | BF | 49 | zeros | Active: `02 00 00 FD 01 02 DA 00` |

The initial BF result must match the empty prefix both before and after confirmation. The tool returns immediately on an already active Joro. It refuses other states. During a scan, C6 starting with `01 00` indicates no candidate yet in the observed sequence. A leading `02` ends that scan, even if 02DA remains visible. The utility only enrolls following a live match. It checks BF again before reporting success.

In the failed delayed attempt the device acknowledged 41, but BF remained empty. In the successful attempt the owner held F1 + F3 during discovery, the request followed the live candidate immediately, and six slot reads showed the change. The owner verified typing separately. These observations do not establish a universal timing limit.

The four scan rounds, 32 polls per round, 300 ms poll delay and ten verification attempts spaced by 500 ms are implementation choices. A typical observed scan lasted about eleven seconds. The tool never issues reset, removal or firmware commands.

## Reproduce the evidence

- [protocol.json](protocol.json) records the IDs, request definitions and observed prefixes for offline comparisons. The runtime does not load commands from this file.
- [Receiver.cs](../src/Receiver.cs) implements the transport and matching rules. [Tests.cs](../src/Tests.cs) synthesizes complete frames from observed prefixes. Run `JoroPair.exe test` without attaching hardware.
- [REPORT.md](REPORT.md) and [JOURNAL.md](JOURNAL.md) document the test boundaries. No raw keyboard input or full packet capture is distributed.

## Prior work

[OpenRazer issue 1892](https://github.com/openrazer/openrazer/issues/1892) shows secondary-device traffic on a different receiver. [OpenRazer command helpers](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c) and the [mouse driver](https://github.com/openrazer/openrazer/blob/master/driver/razermouse_driver.c) document related HyperPolling operations. None establishes a universal transaction or command mapping across receiver families.
