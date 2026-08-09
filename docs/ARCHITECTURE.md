# Elyndor — Architecture

## Stack

Frontend:
- Vue 3
- TypeScript
- Phaser

Backend:
- ASP.NET Core
- C#

Database:
- PostgreSQL
- Entity Framework Core

Platform:
- Telegram Mini App

---

# Architecture Style

Use Modular Monolith.

Do not introduce microservices unless there is a demonstrated requirement.

---

# Backend Modules

Application:

- Characters
- Combat
- Items
- Inventory
- Equipment
- Quests
- Expeditions
- Dungeons
- Economy
- World
- Authentication

---

# Domain Rules

Business rules must not depend on:

- HTTP;
- Vue;
- Telegram UI;
- database implementation details.

Domain logic should remain testable.

---

# Client Responsibilities

Client:

- rendering;
- UI;
- animations;
- input;
- presentation;
- sending player intentions.

Client must NOT determine authoritative:

- damage;
- loot;
- XP;
- gold;
- inventory;
- item stats.

---

# Server Responsibilities

Server:

- authentication;
- authorization;
- combat;
- progression;
- loot;
- inventory;
- economy;
- rewards;
- quests;
- expeditions;
- dungeon state.

---

# API Principles

API endpoints should represent player actions and game operations.

Examples:

POST /api/combat/attack

POST /api/quests/{id}/claim

POST /api/expeditions

POST /api/expeditions/{id}/claim

POST /api/inventory/equip

POST /api/items/{id}/sell

---

# Transactions

Any operation affecting:

- currency;
- inventory;
- equipment;
- rewards;
- progression

must use appropriate transactional guarantees.

---

# Concurrency

Assume requests may arrive concurrently.

Do not assume the client sends only one request.

Critical operations must protect against:

- duplicate execution;
- race conditions;
- stale state.