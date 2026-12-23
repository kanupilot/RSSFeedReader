<!--
Sync Impact Report:
- Version change: 0.0.0 -> 1.0.0
- Modified principles: none (initial governance replacement)
- Added sections: Core Principles; Security and Reliability; Development Workflow and Quality Gates
- Removed sections: placeholder template sections
- Follow-up TODOs: RATIFICATION_DATE is unknown and is recorded as TODO.
-->

# RSS Feed Reader Constitution

## Core Principles

### I. MVP Scope and Incremental Delivery

Implementation MUST preserve the documented MVP boundary: subscription add and list
management are the initial capabilities. Feed fetching, persistence, removal, polling,
organization, and richer item features MUST remain deferred until their enabling MVP work is
complete. Changes MUST add only the complexity required for the requested phase.

### II. Security by Default

The application MUST treat all input and remote content as untrusted. API and CORS configuration
MUST use explicit, environment-appropriate origins and limits; production configuration MUST NOT
contain secrets in source control. Feeds and rendered content MUST be handled with safe parsing
and HTML sanitization before display. HTTP integrations MUST use bounded timeouts and validated
redirect and content behavior before they are enabled.

### III. Maintainable Architecture

Backend and frontend responsibilities MUST remain separated: ASP.NET Core owns APIs and data or
feed operations, while Blazor WebAssembly owns user interaction. Projects, types, and services
MUST have single, documented responsibilities. The MVP MUST use the simplest appropriate storage
and model, while persistence and background processing MUST be introduced behind clear interfaces
without a rewrite.

### IV. Test and Quality Gates

Code MUST compile cleanly and build-specific routing conflicts MUST be verified before feature
work proceeds. Behavior changes MUST include focused automated tests covering successful and
failure cases that are observable through the relevant API or UI. Integration tests MUST cover
backend-to-frontend contracts and CORS behavior when those surfaces are active. Test coverage
MUST target risks, not implementation details.

### V. Reliability and Operational Clarity

Failures MUST be explicit and useful to users and operators. Remote-feed and network operations
MUST have bounded retries, timeouts, and surfaced error states when implemented. Configuration
MUST be externalized, including frontend API URLs and backend listening origins. Build, startup,
and test commands MUST remain deterministic on Windows, macOS, and Linux.

## Security and Reliability Requirements

- Credentials, tokens, connection strings, and private keys MUST NOT be committed to the
  repository or embedded in frontend assets.
- The frontend MUST use configuration for its API base address and MUST NOT use a hardcoded
  production endpoint.
- CORS MUST allow only the configured frontend origins required for local development or deployment.
- URL inputs, RSS/Atom XML, and feed-derived HTML MUST be validated or sanitized before use,
  storage, or rendering.
- Dependency changes MUST be reviewed for compatibility and known security issues before adoption.
- Performance work MUST be justified by a measured bottleneck; premature caching or parallelism
  is not allowed.

## Development Workflow and Quality Gates

- New feature work MUST begin by identifying the MVP or Extended-MVP scope in stakeholder documents
  and recording affected API and UI behavior.
- Blazor template demo routes and pages MUST be removed and verified as conflict-free before MVP
  UI feature implementation.
- Backend and frontend ports and API configuration MUST remain consistent across launch settings,
  app configuration, and CORS policy.
- Reviews MUST verify scope, security, maintainability, test evidence, cross-platform behavior,
  and the absence of accidental secrets or unrelated changes.
- A change MUST NOT be considered complete until the smallest relevant build and test commands
  pass and the documented acceptance behavior is demonstrated.

## Governance

This constitution governs repository practices and supersedes conflicting informal conventions.
Amendments MUST document the rationale, affected principles or sections, migration expectations,
and the version impact. Semantic versioning applies: MAJOR for incompatible governance or
principle removal or redefinition, MINOR for a new or materially expanded principle or section,
and PATCH for clarifications or non-semantic refinements.

The project owner or designated maintainers MUST approve amendments. Every implementation review
MUST verify compliance with all applicable principles and quality gates; unresolved exceptions
MUST be documented with a named owner and resolution date. The constitution MUST be reviewed when
the project moves between MVP, Extended-MVP, and post-MVP phases.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): determine original adoption date | **Last Amended**: 2026-12-23
