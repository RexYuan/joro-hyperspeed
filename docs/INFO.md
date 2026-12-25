# Reading Joro settings over HyperSpeed

[README](../README.md) · [All guides](../README.md#documentation) · [Readings](#what-we-found-on-one-pair) · [Query reference](#query-reference) · [Lighting effect readout](#lighting-effect-readout)

> **One-time release.** The author does not maintain this repository, provide support or accept contributions. **Forks are welcome.** You can build on this work under [The Unlicense](../LICENSE).

With one generic `1532:00FD` connected, wake the paired keyboard on 2.4 GHz and leave its cable detached. From the folder containing JoroPair.exe run `JoroPair.exe info` in Command Prompt or `.\JoroPair.exe info` in PowerShell. This Windows command takes a single snapshot. It sends feature queries through the receiver without changing settings, firmware or pairing. For battery alone use [JoroPair.exe battery](BATTERY.md).

## What we found on one pair

| Field | Reading | Interpretation |
|---|---|---|
| Polling setting | 1,000 Hz | Two distinct getters agree in normal mode. See the [power-saving exception](MONITOR.md#power-saving-test). The [USB interval](REPORT.md#input-timing) is also 1 ms. Neither measures RF traffic or end-to-end latency. |
| Idle timer | 60, 300 and 900 seconds | Changing the Bluetooth Synapse timer from 15 minutes to 1 changed the HyperSpeed reply from 03 84 to 00 3C. [Timed slot checks](JOURNAL.md#one-minute-timer-and-two-second-receiver-sampling) were consistent with one minute in normal mode. |
| Brightness by profile | White 0 → 12 → 0, green 179 and later 12, red 102 | Initially matched the owner's Bluetooth setting. The [dashboard test](MONITOR.md) confirmed a change and return using physical backlight keys. |
| Firmware | 1.03 | The two bytes agree with the major and minor version of [Razer's Joro 1.03.00_r1 updater](https://mysupport.razer.com/app/answers/detail/a_id/19909/). They do not identify the full build or receiver firmware. |
| Low battery threshold | 22/255 | Approximately 8.6% on a linear scale. The actual warning point and rounding are unverified. |
| Battery | 255/255, charging flag 0 | Only this level has been verified on hardware. |
| Profile query | 01 through 05 | [Fn + right Alt](MONITOR.md#onboard-profiles) changed the number in a follow-up trial. Hold Fn alone to check the color. Monitor checks the slot every other live sample. The CLI prints the numeric code and color once. |
| Game LED flag | 0 | Indicator query only. No conclusion about Snap Tap, key filtering or remaps. |
| Device mode | 00 | Likely normal operation. This field does not identify the wireless transport or Gaming Mode. |
| Physical keyboard layout | 01 | US English (en_US), confirmed against the owner's key legends and Enter key. |
| Edition | 00 | Possibly black. The case is black, but a default zero would look the same on this sample. |

The first readings matched the settings configured over Bluetooth. Later, the owner changed the sleep timer in Synapse and used physical shortcuts to switch profiles and lighting. The receiver queries remained read-only. The [disabled-switch experiment](MONITOR.md#automatic-sleep-switch) showed that a duration can still be returned with the switch off. No enable flag was verified. The separate [dim timer test](MONITOR.md#dimming-and-sleep-are-separate) produced a different outcome from sleep.

## Device mode and physical layout

**Device mode** describes how the keyboard operates with host software. [OpenRazer's mode getter](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L35-L48) associates the first byte `00` with normal operation and `03` with driver mode. Our Joro declared one valid byte. In a [Synapse restart test](SYNAPSE.md), the wired keyboard changed from `03` to `00` and back to `03`. HyperSpeed stayed at `00`. The mode alone cannot establish whether Synapse is running or Snap Tap is enabled.

**Layout** uses the first byte of `01 00`. The [OpenRazer keyboard driver](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L485-L503) reads that byte and its [layout table](https://github.com/openrazer/openrazer/wiki/Keyboard-layouts) maps `01` to US English. The owner confirmed English-only US legends and a wide horizontal Enter key. Windows can use a different input language without changing those physical keys.

**Edition** is a tentative interpretation of the second byte. [Uncoil's protocol notes](https://uncoil.justinthevoid.com/docs/protocol/) associate `00` with black on related Razer hardware. The owner confirmed a black Joro. A different finish with the same layout would help distinguish a color field from a constant. The utility preserves both raw bytes and leaves other layouts and editions unmapped.

**Route check.** We read mode and layout through `9F`, repeated the same requests through `1F`, then repeated `9F` in reverse order. Both `9F` passes returned status `02` and identical payloads with valid checksums. Both `1F` requests returned status `04`. The zero-filled error responses carry no usable mode or layout information. No mode switches or configuration writes were performed.

## Query reference

Use [Receiver.cs](../src/Receiver.cs) and the [91-byte frame layout](PROTOCOL.md#feature-buffer-used-by-receivercs). All rows use transaction `9F`. Class, command and payload are hexadecimal. A successful reply has status `02`. These are observed payloads on this pair, not defaults.

| Field | Class / command | Request | Reply |
|---|---|---|---|
| Firmware | 00 / 81 | 00 00 | 01 03 |
| Polling | 00 / 85 | 00 | 01 |
| Extended polling | 00 / C0 | 00 | 00 08 normal, 00 20 in power saving |
| Idle seconds, big endian | 07 / 83 | 00 00 | 00 3C, 01 2C or 03 84 |
| Low battery threshold | 07 / 81 | 00 | 16 |
| Profile | 05 / 84 | 00 | One byte, 01 through 05 observed |
| Effect (profile 1 example) | 0F / 82 | 01 05 00 | 01 05 01 00 00 01 00 FF 00 (static) |
| Backlight | 0F / 84 | 01 05 00 | 01 05 00 |
| Game LED | 03 / 80 | 01 08 00 | 01 08 00 |
| Device mode | 00 / 84 | 00 00 | 00 |
| Keyboard layout | 00 / 86 | 00 00 | 01 00 |

The first attempt rejected the extended polling and mode replies because their lengths differed from the requests. Both replies had valid checksums. Repeated reads confirmed the two specific lengths. `ReadInfo` checks each expected response length and both LED selectors. Pairing and battery commands retain their original header checks. Transaction `1F` returned status `04` for firmware and both polling getters. No serial number query or arbitrary command scan was needed.

The command first requires [a successful battery read](PROTOCOL.md#battery-queries) with the Joro active in slot two and the first slot inactive. It checks the slots again at the end. Failed required queries stop the CLI snapshot. An invalid effect reply makes the effect unavailable. Monitor can fall back to a partial snapshot. The observed pairing of 01 and 00 20 is displayed as reduced polling, consistent with power saving. Other unrecognized combinations remain unverified. If the keyboard is asleep, wake it and retry. Avoid using this multi-query snapshot for periodic battery checks.

## Evidence for developers

- OpenRazer documents the [firmware getter](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L60-L63), [polling encodings](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L998-L1053) and [idle and threshold fields](https://github.com/openrazer/openrazer/blob/master/driver/razerchromacommon.c#L1227-L1273).
- Its keyboard driver provides context for [layout](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L485-L503), [profile](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L665-L695), [game LED](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L1000-L1095) and [brightness](https://github.com/openrazer/openrazer/blob/master/driver/razerkbd_driver.c#L4166-L4186). The generic receiver route and payloads above come from our hardware tests.
- Run `JoroPair.exe test` for synthetic checks including command order, mismatched rate codes, response lengths, selectors, checksums and disconnects. No other receiver PID is verified.

## Lighting effect readout

On this Joro, send a getter via transaction 9F, class 0F, command 82 with three argument bytes PP 05 00. PP is the validated profile 01 through 05. Require matching selectors PP 05. The normal observed reply has nine bytes. Blue and cyan also returned six bytes for cycling (PP 05 03 00 00 00). Brightness uses 0F/84 with the same arguments and a three-byte reply PP 05 level. Decode argument index 2 using the [observed effect table](MONITOR.md#lighting-effects). Validate the active Joro slot before and after, checksum, transaction, status, class, command, reply length and selectors. Preserve unknown codes. A failed effect response must not invalidate an otherwise valid brightness read.

The [uchroma protocol reference](https://hyperb1iss.github.io/uchroma/reference/razer-protocol-reference.html) identified the candidate matrix getter. Hardware observations established this request length and mapping. Standard 03/82, 03/81 and 03/80 with selectors 01 05 returned status 05. Extended 0F/80 returned the same five bytes for all four modes. Only 0F/82 is used for effect detection. No setter was used.
