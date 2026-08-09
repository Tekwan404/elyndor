# Elyndor — Development Workflow

## Before Coding

For every non-trivial task:

1. Inspect repository.
2. Find existing implementation.
3. Find related tests.
4. Identify dependencies.
5. Identify database impact.
6. Identify security impact.
7. Identify gameplay impact.

---

# Planning

Before implementation, provide:

## Goal

What are we changing?

## Gameplay

Why does the player need this?

## Domain

What entities and rules change?

## Database

What schema changes?

## API

What endpoints or contracts change?

## Frontend

What UI changes?

## Tests

What must be tested?

## Risks

What can break?

---

# Implementation

Prefer small coherent changes.

Do not modify unrelated code.

Do not rewrite working systems unnecessarily.

---

# Testing

After implementation:

1. Run unit tests.
2. Run integration tests where applicable.
3. Check build.
4. Check migrations.
5. Check API behavior.
6. Check critical security assumptions.

---

# Review

Before finishing:

- Is the backend authoritative?
- Can the action be duplicated?
- Can the client manipulate it?
- Can concurrent requests break it?
- Does it fit the game design?
- Does it introduce unnecessary complexity?
- Does it belong to the current roadmap phase?

---

# Documentation

If architecture or gameplay behavior changes:

update the relevant documentation.

Do not allow documentation to become stale.