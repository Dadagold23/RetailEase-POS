# Phase 0R Credential Containment Report

This report does not reproduce secret values.

## Exposure register

| Category | Locations | Risk | Required owner |
|---|---|---|---|
| AWS access/secret credentials | Gateway and WebServices environment configuration | Critical | AWS/cloud credential owner |
| SQL credentials | Gateway, API and WebServices configuration/transforms | Critical | Database owner |
| JWT signing key | `src/NEXTEP.Gateway.API/Web.config` | Critical | Identity/security owner |
| SMTP credentials | Gateway and WebServices configuration/transforms | Critical | Mail infrastructure owner |
| Certificate password | Licensing utility app/configuration | Critical | PKI/certificate owner |
| Maps API key | Gateway application settings | High | Maps provider owner |
| Duo/Okta integration configuration | Provider and application configuration/source | Critical | Identity/MFA owner |

## Immediate containment

1. Revoke and rotate confirmed provider credentials.
2. Rotate SQL identities and remove stored passwords.
3. Replace JWT signing material and invalidate issued tokens where appropriate.
4. Rotate SMTP credentials and reissue provider secrets.
5. Reissue or replace the affected certificate and secure its private key.
6. Restrict the Maps API key to approved origins/services.
7. Rotate Duo/Okta and Apigee credentials.
8. Remove secrets from source, transforms and build artifacts.

## Secure replacement

- Use environment variables or a managed secret store.
- Restrict secret read permissions to required identities.
- Enable secret rotation and audit logging.
- Scan source and build artifacts in CI.
- Do not place secret values in reports, logs or screenshots.

## Verification status

Credential rotation was **not performed** and cannot be claimed. Each category requires written confirmation from the authorized owner.

## Evidence and disposition fields

For each exposure, the owner-confirmed clearance record must contain:

| Field | Requirement |
|---|---|
| Exposure category | AWS, SQL, JWT, SMTP, certificate, Maps, Duo/Okta or other |
| Affected environments | Development, QA, staging or production |
| Owner | Named authorized credential owner |
| Revocation action | Provider-specific revoke/delete/disable event |
| Rotation action | New credential issuance date and scope |
| Replacement location | Secret-store/environment identifier only, never the value |
| Access review | Users and workloads authorized to read/use the replacement |
| Verification evidence | Provider audit or rotation ticket reference |
| Residual references | Source, artifact and configuration cleanup confirmation |
