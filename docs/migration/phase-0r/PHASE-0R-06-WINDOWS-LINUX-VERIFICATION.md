# Phase 0R Windows and Linux Verification

## Windows verification

The host is Windows 10 Pro x64. Visual Studio 18 Build Tools and WebApplication targets are installed.

Verified legacy dependencies and requirements include:

- IIS-style ASP.NET/WebForms hosting
- Visual Studio WebApplication MSBuild targets
- .NET Framework 4.7.2 and 4.8 applications
- ASMX/WSE hosting
- Windows Web Deploy-style assemblies
- Windows Reporting components
- Native printer and POS libraries

Windows deployment was not executed. IIS availability and service deployment were not tested. Windows compatibility remains **unverified** until a successful build and deployment.

## Linux verification

No Linux host, Docker engine or Linux build/deployment environment was found in this assessment.

No `.NET` Linux deployment was executed, and no Dockerfile or Linux CI/CD procedure was verified.

WSL is available, but no installed distribution or active Linux deployment was verified.

Linux blockers include:

- WebForms and ASMX hosting model
- IIS configuration
- Windows session and certificate assumptions
- Native DLLs and COM dependencies
- Microsoft Point of Service dependencies
- Printer and peripheral integrations
- SQL connectivity and data access compatibility
- Case-sensitive filesystem behavior
- Legacy static assets and browser dependencies

Linux readiness is **not established**.

## Required verification plan

1. Rebuild or migrate a deployable Core host.
2. Deploy to a supported Linux server/container.
3. Configure Nginx or the approved reverse proxy.
4. Verify database and TLS connectivity.
5. Execute restart and worker recovery tests.
6. Deploy the same contracts to Windows/IIS and Linux.
7. Execute the same POS smoke and security tests on both platforms.
