# ADR-003 — SaaS-first deployment

## Status

Accepted.

## Decision

Run Strata primarily as a managed SaaS, initially on Azure, and use that hosted service for Strata's own configuration. Support independent self-hosting without Azure or a connection to Strata's hosted service. Keep Azure-specific integrations at the deployment boundary so the application and data model stay portable.

Model each Strata customer as an isolated organisation from the outset. An organisation owns its applications and environments. Application tenants are the customer accounts those applications serve. Billing, subscription management and multi-region deployments are outside the MVP.

## Rationale and trade-offs

A managed service gives customers a deployment Strata operates and lets the team validate upgrades, availability and configuration delivery through its own use. A shared service adds responsibility for organisation isolation, operational cost and the effects of contention. Independent self-hosting preserves deployment choice and adds packaging, verification and support work. Prefer portable components where they meet operational needs and use Azure-specific services where their operational benefit justifies the dependency.
