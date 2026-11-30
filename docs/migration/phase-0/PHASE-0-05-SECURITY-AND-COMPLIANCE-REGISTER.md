# Phase 0 Security and Compliance Register

## Verified exposure findings

No secret value is reproduced here. Each finding records category and path only.

| ID | Severity | Finding | Evidence | Release-blocking |
|---|---|---:|---|---|
| SEC-01 | Critical | AWS access key and secret material present in configuration | `src/NEXTEP.Gateway/Web.config`, QA and production transforms, and WebServices QA transforms | Yes |
| SEC-02 | Critical | SQL database credentials present in configuration | Gateway/API/WebServices configuration and environment transforms | Yes |
| SEC-03 | Critical | JWT signing key material present in application configuration | `src/NEXTEP.Gateway.API/Web.config` | Yes |
| SEC-04 | Critical | SMTP credentials present in configuration | Gateway and WebServices environment transforms | Yes |
| SEC-05 | High | Certificate password configuration is present | Licensing utility app configuration and resource settings | Yes |
| SEC-06 | High | Maps API key configuration is present | Gateway application settings | Yes |
| SEC-07 | High | Password recovery is a specially restricted WebForms location | `src/NEXTEP.Gateway/Web.config` | Yes pending authorization review |
| SEC-08 | High | Legacy membership provider uses hashed password format but minimum length 6 | Gateway/API configuration | Yes |

## Authentication and authorization findings

- API JWT tests exist, but source/configuration review is required to validate token issuer, audience, lifetime and algorithm assumptions.
- `AllowAnonymous`, authorization and API-controller patterns exist in the codebase and require route-by-route verification.
- The reported unauthenticated password-reset/synchronization risks remain **unverified** until endpoint review and runtime testing.
- No claim was made that any endpoint is currently exploitable in this repository-only assessment.

## Security actions

1. Rotate every confirmed or suspected credential immediately.
2. Remove credentials from source and environment transforms.
3. Use environment variables or a managed secret store.
4. Add secret scanning and pre-commit/pipeline blocking.
5. Audit password recovery, guest account, synchronization and ASMX endpoints.
6. Review JWT validation, claim authorization and open redirects.
7. Add CSRF, security headers, TLS and error-disclosure controls during ASP.NET Core migration.
8. Remediate SQL injection/dynamic SQL patterns through parameter and data-access review.

## Compliance status

- OWASP category coverage is planned but no scan was executed.
- No penetration test, SAST scan or DAST scan was executed.
- Secret exposure is release-blocking.
