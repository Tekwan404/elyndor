# Elyndor — Database Rules

## Database

PostgreSQL.

ORM:

Entity Framework Core.

---

# Principles

Important gameplay state belongs in the database.

Do not store authoritative progression only on the client.

---

# Core Entities

Expected long-term entities include:

- Player
- Character
- CharacterStats
- Item
- InventoryItem
- Equipment
- Location
- Enemy
- Quest
- QuestProgress
- Expedition
- Dungeon
- Battle
- CurrencyTransaction
- Reward
- Skill

Exact names should follow the existing project conventions.

---

# Migrations

Every schema change must have an EF Core migration.

Do not manually modify the database schema without updating migrations.

---

# Indexes

Add indexes for frequently queried fields.

Especially:

- TelegramUserId;
- CharacterId;
- Inventory ownership;
- active expeditions;
- quest progress;
- timestamps;
- marketplace queries in the future.

---

# Data Integrity

Use:

- foreign keys;
- constraints;
- transactions;
- concurrency protection.

Never rely exclusively on application-level validation.