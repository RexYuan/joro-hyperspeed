# Receiver compatibility and test report

[README](README.md) · [All guides](README.md#documentation) · [Test template for forks](#copyable-test-template)

| USB receiver | Starting state | Verified outcome |
|---|---|---|
| 1532:00FD generic replacement | No model provisioning, inactive first entry, empty second entry | One mouse-free enrollment using the interactive predecessor on Windows. Reconnection, power cycle, wired and Bluetooth typing passed. Owner also reported typing on a Mac. |
| Other receiver PIDs | Unknown or model-specific | No Joro enrollment verified by this project. The shipped utility declines them. |

**Synapse 4 on the tested 00FD:** The owner saw the Joro disappear on 2.4 GHz, appear on Bluetooth and disappear again on 2.4 GHz. Record input and app visibility separately.

If you investigate another receiver in your own fork, see the [research guide](AGENTS.md). The template below is for your own records. Mark anything you could not verify as `unknown`.

## Copyable test template

```text
Title: [VID:PID] product name — observed result
Evidence level: inventory / observed official workflow / discovery / enrollment / persistence
Receiver origin and printed markings:
USB bus description, VID:PID and REV:
Known model provisioning and pairing history:
Receiver firmware version and source, if known:
Joro model and firmware version, if known:
Host OS, tool version or commit:
Interface, usage page, usage and report lengths:
Existing primary device and whether present, paired, awake or absent:
Initial slot state and evidence:
Actions in order, including timing of F1 + F3:
Expected result and actual result:
Sanitized response prefixes and direction, if available:
Was a mouse required at any point, including initial setup?
Input with keyboard cable detached and host Bluetooth off:
Did removing the receiver stop input?
Automatic recovery after reconnect and keyboard power cycle:
Wired, Bluetooth and existing primary rechecked:
Synapse version and visibility on 2.4 GHz / Bluetooth / 2.4 GHz again:
Other host tested after pairing:
What remains uncertain:
```

Include only observations you are comfortable making public. Omit serial numbers, device instance paths, personal information, typed content, raw captures and proprietary binaries.
