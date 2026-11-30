# Phase 0 RetailEase Rebranding Register

## Scope

The repository uses NEXTEP/NEXTEP.Gateway/mynextep identities across assemblies, namespaces, configuration, URLs, resource names and build pipelines.

## Classification register

| Identifier/category | Location examples | Classification | Required action |
|---|---|---|---|
| Project and assembly names | `NEXTEP.Gateway*` projects | Namespace/assembly | Assess staged namespace and assembly identity migration |
| Solution | `mynextep.sln` | Product/build identity | Rename only in an implementation phase with pipeline verification |
| Database names | `dev_mynextep`, `qa_mynextep`, `nexgateway` | Database identifier | Preserve aliases until integrations and scripts are verified |
| Product URLs | Configuration and templates containing Nextep domains | External integration | Contract/redirect decision; do not blindly replace |
| Email templates | Scheduling and Gateway email resources | Product branding | Controlled copy and template migration |
| MFA package | `NEXTEP.Common.MFA` | Internal package/legal/assembly | Establish ownership, source and migration before rename |
| Membership/role providers | `NextepMembershipProvider`, `NextepRoleProvider` | Internal implementation/configuration | Rename through stable compatibility plan |
| Database server and environment values | Web config transforms | Configuration | Externalize and avoid breaking contracts |
| Azure and AWS integration names | Source/configuration | External integration | Preserve contracts during migration unless provider config changes |
| Copyright/legal identity | Source headers, package metadata | Legal identity | Ownership verification required |
| Historical file names | `Nextep*` classes/assets | Historical reference | Preserve when rename is technically unnecessary |

## High-risk occurrences

- `NEXTEP.Gateway.csproj` references missing Shared MFA source.
- Private NuGet packages retain NEXTEP identities.
- Database connection names and application names are used as provider configuration contracts.
- ASMX/WSDL/service references may embed assembly and service identities.
- Build pipelines and deployment names depend on current solution/product names.

## Renaming rules

1. Do not globally replace source text.
2. Separate brand copy, public URLs, assembly identities, namespaces and database identifiers.
3. Preserve compatibility aliases during migration.
4. Require integration and license-owner approval before renaming externally visible contracts.
