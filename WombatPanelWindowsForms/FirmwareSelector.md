# SW8B firmware selector

For a connected SW8B chip, **Tools > Download New Firmware** loads the catalog at:

https://raw.githubusercontent.com/BroadwellConsultingInc/SerialWombat/main/SerialWombat8B/releases/latest/firmware-catalog.json

- Choose an image radio button to show all its supported pin modes. While viewing
  an image, all image choices remain available for comparison.
- Click **Clear all pin modes**, then check required modes. Images missing any
  requirement become disabled. Every manual checkbox change clears the selected
  image, so a previous selection cannot accidentally be downloaded.
- Select a matching image to see all its capabilities, then click **Download and
  install** to hand the verified HEX data to the existing SW8B bootloader.
- If no image matches, the form shows a custom-build message and the supplied
  YouTube tutorial link. Custom-only modes are included in the checklist.
- **Use local HEX file...** handles custom builds and offline operation. Catalog
  failures can be retried with **Reload catalog**. Closing cancels pending HTTP work.

The existing SW18AB and SW8C local-file workflows are unchanged. This selector
is separate from the connection dialog's embedded-firmware recovery path.

## Deployment

Merge the SerialWombat repository change adding `SerialWombat8B/releases/latest`
first. Until that catalog is on `main`, online selection reports a loading error;
local HEX selection remains available. Afterward, updating the catalog and HEX
files together changes the choices without rebuilding WombatPanel. Per-image
SHA-256 hashes block corrupt downloads and catalog/image update races.

## Validation

Run the platform-independent tests:

```sh
dotnet run --project tests/FirmwareCatalogTests
```

Optionally pass a local catalog to also validate all real image hashes and
representative production combinations:

```sh
dotnet run --project tests/FirmwareCatalogTests -- ../SerialWombat/SerialWombat8B/releases/latest/firmware-catalog.json
```

Build the application on Windows:

```sh
dotnet build WombatPanelWindowsForms/WombatPanelWindowsForms.csproj --configuration Release
```

Manual Windows/hardware checks before distributing:

1. Connect an SW8B, open the selector, and compare Default, Front Panel, and IR.
2. Clear modes and check Servo + Ultrasonic Distance: only Ultrasonic matches.
3. Clear modes and check TM1637 Display + IR Receive: no image matches and the
   custom-build link opens the tutorial. Charlieplex alone also needs a custom build.
4. Clear modes again, select an image, and install it. Read version and query mode
   support on the chip. Exercise local-file loading and cancellation as well.
5. Test network unavailable, high DPI, resizing, and keyboard navigation. Confirm
   SW18AB and SW8C still open their file dialogs.
