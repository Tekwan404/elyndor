namespace Elyndor.Domain;

public enum CharacterClass { Warrior, Mage, Archer }
public enum LocationType { City, CombatZone }
public enum EncounterStatus { Active, Won, Lost }
public enum ItemRarity { Common, Uncommon, Rare, Epic }
public enum EquipmentSlot { Weapon, Helmet, Chest, Gloves, Pants, Boots, Ring, Amulet, Artifact }
public enum ItemType { Sword, Staff, Bow, Helmet, Chest, Gloves, Pants, Boots, Ring, Amulet, Artifact }
public enum MonsterRank { Common, Elite, Boss, DungeonBoss }
public enum CombatAction { BasicAttack, PowerStrike, Guard }
public enum DungeonRunStatus { Active, Completed, Failed }
public enum DungeonAvailability { Locked, Available, Active, Failed, Completed }
public enum CombatEventType { Action, Damage, IncomingDamage, Miss, Healing, Effect, LevelUp, Reward, Loot, Victory, Defeat }
public enum TalentEffectType { Strength, Dexterity, Intelligence, Vitality, AttackPower, Armor, MaxHealth, MaxMana, DodgeChance }
