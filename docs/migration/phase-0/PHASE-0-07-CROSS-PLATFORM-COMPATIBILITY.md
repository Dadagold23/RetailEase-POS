# Phase 0 Windows and Linux Compatibility

## Windows incompatibilities or constraints

| Component | Assessment |
|---|---|
| ASP.NET WebForms | Requires IIS historically; Core migration must rebuild UI or use a compatibility decision |
| WSE/ASMX | Windows/.NET Framework hosting assumptions; requires redesign or hosted adapter |
| Windows WebApplication MSBuild targets | Build blocker in current environment |
| Windows Services | Replace with cross-platform Worker Services |
| IIS configuration | Not portable unchanged |
| COM/native assemblies | Classified unresolved until inventory |
| Registry access | Unresolved; search/result is not yet complete |
| Printing/peripherals | Requires hardware inventory and a platform abstraction |
| Certificate storage | Configuration must migrate to OS-neutral secret/certificate stores |
| ReportViewer | Requires compatibility/Windows dependency analysis |

## Linux blockers

- WebForms and ASMX cannot be assumed to execute under Linux after framework migration.
- Legacy IIS configuration, session-state assumptions and Windows deployment scripts require redesign.
- POS printer, cash drawer and barcode hardware support is not portable merely by moving the API to ASP.NET Core.
- Case-sensitive paths and resource names must be regression-tested.
- Native DLL and COM dependencies are unresolved.

## Hardware abstraction recommendation

Create a hardware abstraction layer for:

- Receipt printers
- Barcode scanners
- Cash drawers
- Customer displays
- Card/payment devices
- Scale and line devices
- USB/serial/network communication

The Linux implementation can use OS-supported drivers/services behind this abstraction. Hardware certification is required for every target POS device.
