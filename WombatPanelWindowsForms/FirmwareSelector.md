# Firmware selector for SW8B, SW8C, and SW18AB

For a connected chip, **Tools > Download New Firmware** loads its own catalog
from the SerialWombat repository on `main`:

| Chip | Catalog directory |
| --- | --- |
| SW8B | `SerialWombat8B/releases/latest` |
| SW8C | `SerialWombat8C/releases/latest` |
| SW18AB | `SerialWombat18A_18B/releases/latest` |

Each directory contains `firmware-catalog.json`. A catalog with the wrong chip
identity is rejected, even if its JSON and hashes would otherwise be valid.
The window title identifies the target chip, and modes come from that chip's
catalog rather than a combined list shared across chips.

- Choose an image radio button to display all its supported modes. While viewing
  an image, other image choices remain available for comparison.
- Click **Clear all pin modes**, then check required modes. Images missing any
  requirement become disabled. Every manual checkbox change clears the selected
  image, so a previous selection cannot accidentally be downloaded.
- Select a matching image, then **Download and install**. The download's SHA-256
  must match the catalog before the existing chip-specific bootloader is started.
- With no matching combination, the custom-build message and supplied tutorial
  link appear. Modes listed only for custom builds are selectable as requirements.
- **Use local HEX file...** remains available for every chip, including offline.
  Catalog errors can be retried with **Reload catalog**; closing cancels HTTP work.
- A valid catalog with `images: []` explicitly reports that no application images
  have been published. It offers local HEX loading without inventing firmware
  choices or implying that a required combination was the reason for no matches.

The initial catalogs contain eight SW8B images and one standard SW18AB image,
all from firmware 2.2.6. The SW8C catalog is ready for its first verified application
HEX; the repository currently contains bootloader artifacts but no released
application HEX. Its `images` list stays empty until an application is supplied.

Downloaded images use a temporary file so all three bootloaders follow exactly
their existing file paths, preserving per-chip marker/CRC/fill/crop preparation.
File parsing completes before the bootloader's worker thread starts. The
connection dialog's embedded-firmware recovery path remains separate.

## Deployment and testing before merge

Merge the firmware catalogs into `main` before distributing this WombatPanel
change. Later catalog/image updates need no application rebuild. Commit each
catalog and its HEX files together; SHA-256 checks block mismatched downloads
when files change between catalog loading and image download.

For testing both PRs before merge, temporarily replace the `RepositoryRoot` URL
in `FirmwareCatalog.cs` with:

```text
https://raw.githubusercontent.com/BroadwellConsultingInc/SerialWombat/codex/all-chip-firmware-catalogs/
```

That one change points every chip at the firmware PR branch. Keep the change
local and restore `/main/` before making a production build.

## Validation

Platform-independent target-routing, schema, selection, filtering, integrity,
and HTTP failure/cancellation tests:

```sh
dotnet run --project tests/FirmwareCatalogTests
```

Pass any or all local catalogs to also verify the real image hashes and
representative production combinations:

```sh
dotnet run --project tests/FirmwareCatalogTests -- ../SerialWombat/SerialWombat8B/releases/latest/firmware-catalog.json ../SerialWombat/SerialWombat18A_18B/releases/latest/firmware-catalog.json ../SerialWombat/SerialWombat8C/releases/latest/firmware-catalog.json
```

On Windows:

```sh
dotnet build WombatPanelWindowsForms/WombatPanelWindowsForms.csproj --configuration Release
```

Manual checks before distributing:

1. Connect each supported chip and confirm the correct window title, catalog,
   and mode list. Select radio buttons and edit/reset mode requirements.
2. On SW8B, Servo + Ultrasonic matches only Ultrasonic. TM1637 + IR Receive and
   Charlieplex alone require a custom build.
3. On SW18AB, select Standard and check its modes, including Capacitive Touch,
   IR Receive, and Charlieplex. The combined requirement fits the standard image.
4. On SW8C, verify the unpublished message and local HEX loading until an
   application is cataloged, then test selection and online installation.
5. Install a known correct image on each chip, read back the version and query
   mode support. Test offline/local loading, cancellation, high DPI, resizing,
   and keyboard navigation as well.
