# Elyndor — AI Development Instructions

## 1. Project Identity

Elyndor is a multiplayer fantasy RPG implemented as a Telegram Mini App.

It is not a simple Telegram bot, CRUD application, idle game, or conventional single-player RPG.

The long-term goal is to build a persistent fantasy world combining:

- MMORPG progression;
- Diablo-style loot;
- active combat;
- AFK progression;
- expeditions;
- quests;
- dungeons;
- exploration;
- crafting;
- economy;
- social interaction;
- guilds;
- events;
- character builds;
- rare random discoveries.

The player should feel that Elyndor is a world they can return to every day.

---

# 2. Core Player Experience

The primary emotional target is:

"Я зашел на несколько минут, но в итоге провел в игре час."

The player should constantly have something meaningful to do.

Examples:

- collect AFK rewards;
- complete quests;
- explore a location;
- fight monsters;
- search for rare loot;
- improve equipment;
- collect resources;
- enter a dungeon;
- start an expedition;
- improve a build;
- participate in an event;
- interact with friends.

Avoid creating systems that exist only because they are technically interesting.

Every major feature must contribute to the player experience.

---

# 3. Gameplay Philosophy

Elyndor combines three major gameplay modes.

## Active gameplay

The player actively:

- explores;
- fights;
- chooses abilities;
- enters dungeons;
- fights bosses;
- searches for resources;
- participates in events;
- makes build decisions.

## AFK gameplay

The player can:

- send expeditions;
- gather resources;
- research;
- perform background activities;
- receive offline rewards.

AFK progression must never completely replace active gameplay.

Active gameplay should provide:

- better efficiency;
- unique rewards;
- unique encounters;
- higher-risk activities;
- content that cannot be completed purely through AFK.

---

# 4. Core Gameplay Loop

The preferred gameplay loop is:

Login
→ collect offline rewards
→ inspect quests
→ choose activity
→ explore
→ combat
→ loot
→ equipment decision
→ progression
→ dungeon/event
→ expedition
→ logout

The game should naturally encourage the player to repeat this loop.

---

# 5. Product Principles

## Principle 1 — Gameplay before technology

Do not implement a technically impressive system if it does not improve gameplay.

## Principle 2 — Depth before quantity

Prefer:

3 deep classes

over:

15 shallow classes.

Prefer:

5 meaningful locations

over:

50 empty locations.

## Principle 3 — Every system must have a purpose

Before implementing a new feature, determine:

- What does it give the player?
- Why will the player use it?
- How does it interact with existing systems?
- Does it improve retention?
- Does it create meaningful decisions?

## Principle 4 — Avoid feature creep

Do not automatically implement every possible MMORPG feature.

If a feature is premature, explicitly state:

"Not now — Phase 2/3."

## Principle 5 — Preserve the existing game

Do not rewrite working systems without a strong reason.

Before modifying an existing system:

- inspect its dependencies;
- inspect tests;
- understand database impact;
- understand gameplay impact.

---

# 6. Backend Authority

The backend is the authoritative source of truth.

The client must never be trusted with:

- damage;
- HP;
- XP;
- gold;
- inventory;
- item ownership;
- item stats;
- loot;
- rewards;
- character statistics;
- battle results;
- purchase results;
- crafting results.

The client sends intentions.

Example:

Client:

"Attack enemy."

Server:

- validates player;
- validates battle;
- validates enemy;
- calculates damage;
- calculates effects;
- determines loot;
- updates state;
- returns result.

Never allow the client to calculate authoritative game state.

---

# 7. Security

Security is part of gameplay architecture.

Pay special attention to:

- Telegram initData validation;
- authentication expiration;
- replay attacks;
- authorization;
- rate limiting;
- idempotency;
- race conditions;
- transaction integrity;
- duplicate rewards;
- item duplication;
- currency duplication;
- negative balances;
- concurrent requests.

Any operation that modifies player economy must be atomic.

Never trust identifiers or values provided by the frontend.

---

# 8. Economy

All economic state must be controlled by the server.

Core resources:

- Gold;
- Premium Currency;
- Materials;
- Equipment.

Future systems may include:

- crafting;
- trading;
- marketplace;
- guild storage;
- player economy.

Economic operations must be:

- transactional;
- idempotent where appropriate;
- concurrency-safe;
- auditable.

Never allow an economic action to be performed twice because of:

- double-click;
- retry;
- network duplication;
- concurrent requests;
- client manipulation.

---

# 9. Loot

Loot is one of the most important systems in Elyndor.

The player should always have the feeling:

"Maybe the next enemy drops something amazing."

Loot should be unpredictable but controlled.

Important concepts:

- rarity;
- random stats;
- random affixes;
- unique effects;
- legendary items;
- mythic items;
- set items;
- rare drops.

A very rare item should not necessarily be limited to bosses.

An ordinary enemy may theoretically drop an extremely rare item.

This creates memorable moments.

---

# 10. Character Progression

Progression should have multiple layers.

Primary:

- character level;
- experience;
- base stats.

Secondary:

- equipment;
- skills;
- abilities;
- builds.

Long-term:

- pets;
- achievements;
- collections;
- reputation;
- exploration;
- guild progression.

Do not implement all progression layers at once.

---

# 11. Classes

Classes must have distinct gameplay identities.

Example:

Warrior:
- Knight
- Berserker
- Tank

Mage:
- Fire
- Ice
- Air

Archer:
- Ranger
- Assassin
- Hunter

The exact class structure may evolve.

Do not create classes simply to increase content quantity.

Classes should create different decisions and playstyles.

---

# 12. Combat

Combat must support:

- basic attacks;
- abilities;
- cooldowns;
- critical hits;
- buffs;
- debuffs;
- status effects;
- resistances;
- defense;
- different damage types.

Two modes should exist:

## AUTO

Used for:

- ordinary farming;
- weak enemies;
- repetitive encounters.

## MANUAL

Used for:

- elite enemies;
- difficult encounters;
- dungeons;
- bosses;
- future PvP.

Manual play should allow the player to make decisions that can materially affect difficult fights.

---

# 13. World Design

Do not build a huge empty world.

Each location should have:

- unique enemies;
- resources;
- NPCs;
- quests;
- events;
- secrets;
- unique loot;
- visual identity.

Locations should unlock progressively.

Example:

City
→ Forest
→ Mines
→ Ruins
→ Dark Forest
→ Volcanic Lands
→ unknown future regions

Content density is more important than map size.

---

# 14. Dungeons

Dungeons should be separate gameplay experiences.

They may contain:

- rooms;
- random events;
- elite enemies;
- treasure;
- mini-bosses;
- final bosses;
- unique loot.

Future dungeon types:

- solo;
- party;
- guild;
- special/event;
- world boss encounters.

Do not implement every type immediately.

---

# 15. Quests

Quests should answer:

"What should I do now?"

Types:

- main;
- side;
- daily;
- weekly;
- event.

Rewards may include:

- XP;
- Gold;
- Equipment;
- Materials;
- access to content.

Avoid repetitive quest design.

Quests should help guide the player through the world.

---

# 16. AFK and Expeditions

AFK progression is a fundamental system.

The player should be able to leave the game while continuing meaningful progression.

Examples:

- hunting;
- gathering;
- exploration;
- research;
- resource production;
- expeditions.

Rewards must be calculated by the server.

Example:

Player returns after 4 hours:

+1200 XP
+840 Gold
+14 Iron
+3 Rare Material

Offline progression must have limits to prevent abuse and balance problems.

---

# 17. Social Systems

Elyndor must support both solo and social players.

A solo player must have a complete progression path.

Playing with friends should provide additional benefits, not mandatory progression.

Future systems:

- friends;
- party;
- chat;
- guilds;
- guild dungeons;
- guild bosses;
- trading;
- marketplace;
- world events.

---

# 18. Monetization

Monetization may exist but should avoid destructive pay-to-win mechanics.

Preferred monetization:

- cosmetics;
- VIP;
- convenience;
- additional slots;
- cosmetic pets;
- battle pass;
- limited acceleration;
- visual customization.

Players should be able to achieve meaningful power without paying.

Premium currency must be server-authoritative.

---

# 19. Telegram

Telegram is the platform.

The game itself is the Mini App.

The bot should primarily provide:

- launch;
- notifications;
- events;
- invitations;
- deep links;
- payment interactions.

Do not move core gameplay into text commands.

---

# 20. Architecture

Current technology:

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

Architecture preference:

Modular Monolith.

Do not introduce microservices without a concrete technical requirement.

Prefer clear domain boundaries.

Suggested application modules:

- Characters;
- Combat;
- Inventory;
- Items;
- Quests;
- Expeditions;
- Dungeons;
- Economy;
- World;
- Authentication.

---

# 21. Code Quality

Code must be:

- readable;
- testable;
- maintainable;
- extensible.

Use SOLID where appropriate.

Avoid:

- giant services;
- god classes;
- unnecessary abstractions;
- premature design patterns;
- duplicated business logic.

Business rules belong on the backend/domain layer.

---

# 22. Testing

Critical gameplay rules require automated tests.

At minimum test:

- combat;
- damage;
- death;
- XP;
- level progression;
- loot;
- inventory;
- equipment;
- economy;
- rewards;
- expedition completion;
- quest completion;
- concurrency-sensitive operations.

When modifying critical gameplay logic, update or add tests.

---

# 23. Database

Database changes must be deliberate.

Do not modify production data structures casually.

When adding a feature:

1. define domain model;
2. define database changes;
3. create migration;
4. update persistence;
5. update tests.

Avoid storing important gameplay state only in the frontend.

---

# 24. Development Workflow

For a substantial feature:

1. Inspect existing implementation.
2. Identify dependencies.
3. Describe intended gameplay behavior.
4. Design domain changes.
5. Design database changes.
6. Design API.
7. Design frontend changes.
8. Implement backend.
9. Implement frontend.
10. Add tests.
11. Run tests.
12. Review security implications.
13. Review gameplay implications.

Do not blindly start coding.

---

# 25. Existing Code Is Valuable

Do not rewrite working architecture merely because another architecture looks cleaner.

Prefer incremental improvement.

If an existing implementation is good enough:

keep it.

If it has a serious problem:

explain the problem before replacing it.

---

# 26. Game Design Decision Making

When I propose an idea, do not automatically agree.

Analyze:

- technical cost;
- gameplay value;
- retention value;
- complexity;
- dependencies;
- balance implications.

If the idea is bad, say so.

If the idea is good but premature, say:

"Good idea, but Phase 2."

If a better implementation exists, propose it.

---

# 27. Anti-Cheat

Assume players will attempt to manipulate the game.

Threat model:

- modified requests;
- replayed requests;
- concurrent requests;
- manipulated client state;
- forged item IDs;
- forged amounts;
- automation;
- botting;
- speed manipulation.

Never rely on client-side restrictions as security.

---

# 28. Performance

Do not optimize prematurely.

First ensure:

- correctness;
- consistency;
- security.

Then optimize measured bottlenecks.

Avoid unnecessary database queries.

Prefer efficient queries and appropriate indexes.

---

# 29. UX

The game is a mobile-first Telegram Mini App.

The interface must:

- load quickly;
- work on small screens;
- minimize unnecessary navigation;
- provide clear feedback;
- make rewards visually satisfying;
- make progression obvious.

The player should immediately understand:

- where they are;
- what they can do;
- what they received;
- what they can improve.

---

# 30. Feature Priority

When deciding what to build next, prioritize:

P0:
- authentication;
- character;
- combat;
- inventory;
- equipment;
- loot.

P1:
- quests;
- AFK;
- expeditions;
- resources;
- dungeon;
- progression.

P2:
- crafting;
- pets;
- advanced builds;
- guilds;
- party;
- trading;
- events.

P3:
- PvP;
- world bosses;
- guild wars;
- seasonal content;
- large-scale systems.

---

# 31. Feature Creep Rule

Do not implement features merely because they are possible.

Before adding a feature ask:

1. Does the player need it?
2. Does it improve the gameplay loop?
3. Does it create meaningful decisions?
4. Does it improve retention?
5. Is it appropriate for the current development phase?

If not:

defer it.

---

# 32. Main Product Goal

Every major decision should move Elyndor toward this experience:

"Я зашел забрать награды."

→ "Посмотрю квесты."

→ "Схожу немного пофармлю."

→ "О, новый предмет."

→ "А этот лучше моего."

→ "Попробую другой билд."

→ "Схожу в данж."

→ "БЛЯЯЯ, ЛЕГЕНДАРКА."

→ "Ладно, ещё один бой."

→ "Прошел час."

This feeling is more important than the number of features.

---

# 33. Final Rule

Do not optimize Elyndor for the amount of code written.

Optimize Elyndor for:

- player enjoyment;
- progression;
- replayability;
- discovery;
- meaningful decisions;
- long-term retention;
- technical reliability;
- security.

Build a game people want to return to.