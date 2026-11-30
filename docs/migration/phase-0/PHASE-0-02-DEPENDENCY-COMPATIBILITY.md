# Phase 0 Dependency Compatibility

## Package management

All 15 projects use legacy `packages.config` dependencies. The repository's `nuget.config` clears feeds and exposes only NuGet.org. No private Azure Artifacts source is configured in the inspected file. Private `NEXTEP.*` packages are present in package manifests, but package ownership and private-feed availability are unresolved.

## Compatibility matrix

| Dependency | Existing version | Compatibility assessment | Migration risk |
|---|---|---|---|
| Entity Framework | 6.1.3 | Maintain for initial compatibility or migrate selected data access to EF Core; EF6 and EF Core are not API-compatible | High |
| Newtonsoft.Json | 12.0.3 / 13.0.1 | Newtonsoft remains usable in modern .NET, but serialization behavior must be regression-tested | Medium |
| MVC | 5.2.3 | MVC 5 is incompatible with ASP.NET Core; requires controller/view migration | High |
| Web API | 5.2.7 / Client 4.0.30506.0 / 5.2.7 | Web API 2 migration required; HTTP client surface can use modern `HttpClient` | High |
| OWIN | 3.0.1 | ASP.NET Core middleware replaces legacy OWIN hosting in a redesign | High |
| RestSharp | 105.2.3 | Legacy API should be replaced or upgraded behind an adapter | High |
| BouncyCastle | 1.8.5 | Mixed package/private compatibility; cryptographic replacement requires security review | High |
| Microsoft.Web.Services3/WSE | 3.0.0.0 | Windows/.NET Framework SOAP-era dependency; redesign required | High |
| SignalR | 2.2.2 | Move to ASP.NET Core SignalR with protocol analysis | High |
| jQuery | 1.10.2 | Legacy browser dependency; security and browser compatibility risk | High |
| jQuery Validation | 1.11.1 | Rebuild or modernize with UI migration | Medium |
| Bootstrap | 3.0.0 | Legacy UI framework; presentation replacement should standardize on an approved framework | Medium |
| NUnit/xUnit/MSTest | Mixed | Test adapters require modernization; test count not evidence of coverage | Medium |
| NEXTEP Common/MFA/Ordering/Transactions/etc. | 1.0.x | Private package ownership, source and version policy unresolved | Critical |
| Swashbuckle | 5.6.0 | API-specific migration required for ASP.NET Core | Medium |
| Silverlight assets | Present | Unsupported client runtime; no direct modern .NET replacement | Critical |
| Flash/SWF assets | Present | Unsupported runtime; rebuild or retire presentation media | Critical |
| Duo Web v1 | Referenced in audit | Verified package/source status remains unresolved in this repository inventory | High |
| Microsoft ReportViewer | 12.0.2.2402 | Windows/report-host compatibility requires case-by-case replacement or adapter | High |

## Front-end and native dependencies

- 185 JavaScript files include legacy preview, menu and UI scripts.
- Bootstrap 3 and old jQuery are deployed in the portal.
- Silverlight XAP and Flash/SWF assets are present.
- The repository contains WOFF/EOT/OTF assets and old browser-specific JS that require browser strategy decisions.

## Dependency policy

The current package inventory is extensive enough to block direct upgrade. Package versions should be recorded in an SBOM, vulnerable packages remediated in dedicated work, and private packages isolated behind documented contracts before source migration.
