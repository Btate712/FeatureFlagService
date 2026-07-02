# Feature Flag Service

## Overview
The purpose of this repo is to provide a simple feature flag service for my applications. It will be maintained in a public repository so that other users can clone and deploy their own versions.

## Architecture
The service will consist solely of a ReST API with a layered architecture. The layers will consist of:
- Controller Layer - DotNET Minimal API
- Service Layer - Organized by Domain Models and Aggregates
- Repository Layer - Entity Framework with PostgreSQL

## Authentication
Authentication will use a simple API key approach.

## Local Development
An instance of the service can be run in Docker for local development.

## Automated Testing
The service will be fully testable using unit tests (all code paths) and integration tests (happy-path and critical error paths) using test containers for the DB.

## Infrastructure as Code (IaC)
IaC will be managed using Bicep.

## Continuous Integration / Continuous Delivery (CI/CD)
The CI and CD pipelines will require all tests to path prior to allowing a merge to the main branch, and prior to deployment, respectively.

## Security / Secrets Management
Secrets will be managed using Azure Key Vault for the source of truth and DotNET user secrets for local secret storage.