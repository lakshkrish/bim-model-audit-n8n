# Automated BIM Model Audit & Notification Pipeline (n8n + C# .NET)

An event-driven workflow automation pipeline built with **n8n**, **C# (.NET)**, and **AI Agents** to validate structural BIM model changes in real time during multi-user local-to-central synchronization.

## Architecture Overview
1. **Trigger (`C# HttpClient` -> `n8n Webhook`)**: Whenever a builder/engineer pushes structural model changes from the .NET BIM desktop application, a JSON payload containing member metadata is sent to n8n.
2. **Rule Validation (`Code Node`)**: Validates structural parameters (e.g., bolt count > 0, minimum 12mm bolt diameter).
3. **Conditional Routing (`IF Node`)**: Filters clean updates from models with structural anomalies.
4. **AI Summarization & Alerting (`AI Agent` + `Email/Jira`)**: Generates an actionable audit report and notifies the structural lead when issues are detected.

## Repository Contents
* `bim-model-audit-workflow.json` — Importable n8n workflow definition.
* `BimAuditWebhookClient.cs` — C# `.NET` `HttpClient` integration snippet.

## Quick Start
1. Start n8n locally:
   ```bash
   npx n8n