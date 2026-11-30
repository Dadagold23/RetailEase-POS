# Phase 0R POS Hardware Assessment

## Identified dependencies

The licensing project contains dependencies consistent with POS hardware integration:

- `Microsoft.PointOfService`
- `AxInterop.MSCommLib`
- `EpsonStatusAPI`
- `IDAutomation.NetAssembly`
- `QRCodeFontNet`
- `Interop.NetFwTypeLib`

The repository also contains receipt, print-job and device integration code.

## Hardware categories

| Category | Status | Required evidence |
|---|---|---|
| Receipt printers | Unverified | Manufacturer/model, driver, protocol and Linux support |
| Barcode scanners | Unverified | USB/HID/serial behavior and test devices |
| Cash drawers | Unverified | Open protocol and relay/PRN support |
| Payment terminals | Unverified | Vendor SDK, PCI scope and certification |
| Customer displays | Unverified | Display protocol and driver |
| Scales and line devices | Unverified | Serial/native library inventory |

## Platform impact

The presence of native assemblies and COM-oriented components does not establish Linux compatibility. No printer, scanner or cash drawer was executed.

## Initial host inventory

- Windows printer inventory found Microsoft Print to PDF, OneNote and AnyDesk virtual/printer drivers.
- No confirmed physical receipt printer, barcode scanner, cash drawer or payment terminal was detected.
- A generic USB device/mouse inventory existed, but none was identified as a supported POS peripheral.

The absence of confirmed POS hardware remains a hardware-verification blocker.

## Required hardware abstraction

An implementation phase should isolate:

- Printer output
- Scanner input
- Cash drawer control
- Terminal authorization
- Display output
- Scale/line-device input
- Driver discovery and health

The abstraction must support Windows and Linux adapters without embedding hardware APIs in POS business logic.
