# Joro HyperSpeed experiment index

[README](../README.md) · [All guides](../README.md#documentation) · [Pairing and persistence](#pairing-and-persistence) · [Follow-up checks](#follow-up-checks) · [Offline tests](#offline-checks)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

This is a results index for one Joro and one generic replacement receiver on Windows. The [chronological journal](JOURNAL.md) records the original request, failed attempts, manual checks and [time and cost cutoff](JOURNAL.md#11-time-and-cost-ledger). Use the [quick start](../README.md#quick-start) to reproduce pairing. Historical experiments include operations omitted from the release.

## Pairing and persistence

| Question | Observed result | Evidence |
|---|---|---|
| Was model-specific provisioning required? | The generic receiver accepted a secondary keyboard with the primary inactive. No mouse, firmware change or extra driver was needed. | [Hardware and compatibility](COMPATIBILITY.md) |
| Was an acknowledgment enough? | No. Early attempts left the second slot empty. The successful run detected a live wireless ID 02DA and then verified the active slot. | [Discovery and enrollment](PROTOCOL.md) |
| Could it type independently? | The owner confirmed typing with PC Bluetooth off and the cable detached, automatic recovery after reconnecting the receiver and cycling keyboard power, and working wired and Bluetooth input afterward. | [Results](REPORT.md) |
| Was pairing reproduced on a second unit? | No. The initial enrollment used the predecessor tool. The standalone pairing app was tested offline. Mac typing was reported with the already paired receiver. | [Independent testing](COMPATIBILITY.md#independent-testing) |

## Follow-up checks

| Question | Observed result | Evidence |
|---|---|---|
| Does Synapse manage the keyboard on this receiver? | The Joro tile remained absent on HyperSpeed. Wired and Bluetooth worked. The local detector lacked a usable receiver manifest. | [Connection comparison](SYNAPSE.md) |
| Do settings carry over? | Standard function keys persisted across the switch. Dimming worked on Bluetooth but failed in the HyperSpeed test, including with both apps closed. | [Settings comparison](FAQ.md#do-settings-from-bluetooth-carry-over-to-hyperspeed) |
| Does the timer follow the profile? | Sleep behaved as shared. Red and green each returned 900, 300 and 60 seconds in successive trials. Brightness and effect differed by profile. | [Profile lighting and sleep](MONITOR.md#profile-lighting-and-sleep) |
| Can we identify all five profiles? | The owner observed five colors. The receiver returned 01 through 05, including the wrap from cyan to white. | [Profile mapping](MONITOR.md#onboard-profiles) |
| Is the radio running at 1,000 Hz? | Two normal-mode setting reads indicated 1,000 Hz. Power saving changed only the extended code. USB intervals and Windows event gaps do not measure RF cadence or physical latency. | [Timing results](REPORT.md#input-timing) |
| Does sleep work with Monitor open? | With the PC idle, the normal-mode slot became inactive and recovered on wake. Power saving left it active at the comparison check. Monitor pauses when idle. Continuous polling and current draw remain untested. | [Idle trials](BATTERY.md#two-short-idle-trials) |
| Does disabling automatic sleep work? | The interval still read 60 seconds. One inactive sample and an interrupted repeat do not settle the question. | [Switch test](MONITOR.md#automatic-sleep-switch) |
| Does the gauge track discharge? | Only 255/255 with charging off was seen on hardware. Lower readings were not tested. | [Optional test](BATTERY.md#optional-bluetooth-comparison) |

## Offline checks

For the full suite, open Command Prompt at the root of the source archive. Run each command separately. The two standalone EXE tests also work without the archive.

```cmd
JoroPair.exe test
tools\Build.cmd
start "" /wait JoroMonitor.exe test
tools\WiredMode.cmd test
tools\Timing.cmd test
```

The standalone Monitor test exits silently. Run `echo %ERRORLEVEL%` immediately afterward in Command Prompt. A result of 0 means it passed. These tests use fixtures and do not establish a new physical pairing. For a live check, follow [Monitor verification](MONITOR.md#verification-and-single-file-build). If a connection fails, start with [recovery](RECOVERY.md). For implementation work, consult [AGENTS.md](AGENTS.md), the [query table](INFO.md#query-reference) and [machine-readable examples](protocol.json).
