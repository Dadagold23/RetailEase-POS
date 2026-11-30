# Phase 0R MFA Recovery Report

## Component evidence

- Package: `NEXTEP.Common.MFA`
- Manifest versions: 1.0.0 and 1.0.2
- Framework target: net452/net472 consumers
- Missing source project: `Shared/NEXTEP.Common.MFA/NEXTEP.Common.MFA.csproj`
- Missing NuGet packages: confirmed against the current NuGet.org-only feed
- Source archive: `kiosk-master.zip` contains package references and consumers but no MFA source project
- No MFA source or binary was found in the local package caches searched

## Original purpose

The component provides NEXTEP MFA integration for:

- Okta user lookup and factor administration
- Okta challenge enrollment and verification
- Apigee token acquisition
- Duo provider integration and bypass-code support
- MFA exception, factor and utility models

## Known consumers

Primary consumers include:

- `src/NEXTEP.Gateway/Login.aspx.cs`
- `src/NEXTEP.Gateway/Web/Account/AccountSettings.aspx.cs`
- `src/NEXTEP.Gateway/Web/CustomerMaintenance/Users.aspx.cs`
- `src/NEXTEP.Gateway/Web/AccountManagement/GuestAccounts.aspx.cs`
- `src/NEXTEP.Gateway.API/Business/LoginManager.cs`
- Gateway and Common Okta/Duo password-provider implementations

## Public API evidence

The source references:

- `NEXTEP.Common.MFA.Apigee`
- `NEXTEP.Common.MFA.Okta`
- `NEXTEP.Common.MFA.Models`
- `NEXTEP.Common.MFA.Utilities`
- Okta factor lookup, enrollment, challenge, verification, unlock and reset operations
- Duo web signing and verification operations

## Recovery status

Source recovery: **not possible from available authorized evidence**.

Package recovery: **blocked** because the configured NuGet source is NuGet.org and all NEXTEP packages returned not-found.

## Authorized-source verification

Public GitHub repository search found no authorized NEXTEP POS or mynextep source repository. Exact indexed code search for `NEXTEP.Common.MFA` returned no public result.

The package owner and private feed administrator have not supplied an MFA source, package feed or credentials. No feed credentials were inspected or exposed.

## Verified source contract

- `src/NEXTEP.Gateway.Common/Enumerations/Enumerations.cs` defines `FormsPlusDuo`, `ActiveDirectoryAndOkta`, and `FormsAndOkta`.
- `src/NEXTEP.Gateway.Common/Provider/PasswordProviders/ProviderFactory.cs` maps authentication modes to provider implementations.
- `src/NEXTEP.Gateway.Common/Provider/PasswordProviders/FormsAndOkta.cs` and `ActiveDirectoryAndOkta.cs` consume MFA factor models and Okta configuration.
- `src/NEXTEP.Gateway.Common/Provider/PasswordProviders/MyNextepDuo.cs` exposes Duo web and admin settings.
- `src/NEXTEP.Gateway.API/Business/LoginManager.cs` performs Okta factor lookup, challenge request and challenge verification.
- `src/NEXTEP.Gateway/Login.aspx.cs` performs login-page Duo/Okta enrollment and verification.

The API currently has explicit unsupported behavior for FormsPlusDuo: it returns an authorization failure instead of enabling a fallback. This must be preserved unless the approved replacement has a documented secure equivalent.

## Local archive verification

- Zero private `NEXTEP*.nupkg` archives were found in the repository package directory.
- No `NEXTEP.Common.MFA` source project or binary was found in authorized local locations searched.
- The available source archive and extracted copy contain references and consumers but no MFA implementation source.

## Replacement specification

Before implementation, an approved replacement must:

- Preserve or strengthen Forms/Duo/Okta authentication behavior.
- Use server-side challenge verification.
- Enforce MFA for protected account transitions.
- Use a managed identity provider or supported SDK.
- Separate credential/token acquisition from login orchestration.
- Implement factor lookup, enrollment, challenge, resend, reset and unlock contracts.
- Return consistent, non-account-enumerating outcomes.
- Record audit events without secrets or passcodes.
- Preserve backward-compatible contracts during migration.
- Add unit, integration and security tests.

**Security rule:** Do not remove MFA or add insecure fallback behavior without explicit security-owner approval.
