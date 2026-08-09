using Elyndor.Domain;
using Microsoft.EntityFrameworkCore;

namespace Elyndor.Infrastructure;

public sealed class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<GameUser> Users => Set<GameUser>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<CharacterStats> CharacterStats => Set<CharacterStats>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<MonsterTemplate> MonsterTemplates => Set<MonsterTemplate>();
    public DbSet<LocationMonster> LocationMonsters => Set<LocationMonster>();
    public DbSet<CharacterLocationProgress> CharacterLocationProgress => Set<CharacterLocationProgress>();
    public DbSet<Encounter> Encounters => Set<Encounter>();
    public DbSet<ItemTemplate> ItemTemplates => Set<ItemTemplate>();
    public DbSet<ItemInstance> ItemInstances => Set<ItemInstance>();
    public DbSet<LootEntry> LootEntries => Set<LootEntry>();
    public DbSet<DungeonTemplate> DungeonTemplates => Set<DungeonTemplate>();
    public DbSet<DungeonStage> DungeonStages => Set<DungeonStage>();
    public DbSet<DungeonRun> DungeonRuns => Set<DungeonRun>();
    public DbSet<SkillTemplate> SkillTemplates => Set<SkillTemplate>();
    public DbSet<EncounterSkillCooldown> EncounterSkillCooldowns => Set<EncounterSkillCooldown>();
    public DbSet<EconomyOperation> EconomyOperations => Set<EconomyOperation>();
    public DbSet<CharacterTalent> CharacterTalents => Set<CharacterTalent>();
    public DbSet<EncounterEffect> EncounterEffects => Set<EncounterEffect>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameUser>(entity =>
        {
            entity.HasIndex(x => x.TelegramUserId).IsUnique();
            entity.Property(x => x.DisplayName).HasMaxLength(64);
        });
        modelBuilder.Entity<Character>(entity =>
        {
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(32);
            entity.Property(x => x.Version).IsConcurrencyToken();
            entity.Property(x => x.CurrentHealth).HasDefaultValue(50);
            entity.HasOne(x => x.Stats).WithOne(x => x.Character).HasForeignKey<CharacterStats>(x => x.CharacterId);
        });
        modelBuilder.Entity<CharacterStats>().HasKey(x => x.CharacterId);
        modelBuilder.Entity<CharacterTalent>(entity =>
        {
            entity.HasKey(x => new { x.CharacterId, x.TalentId });
            entity.Property(x => x.TalentId).HasMaxLength(64);
            entity.HasOne(x => x.Character).WithMany(x => x.Talents).HasForeignKey(x => x.CharacterId);
        });
        modelBuilder.Entity<Location>(entity =>
        {
            entity.Property(x => x.Id).HasMaxLength(64);
            entity.Property(x => x.Name).HasMaxLength(100);
        });
        modelBuilder.Entity<MonsterTemplate>(entity =>
        {
            entity.Property(x => x.Id).HasMaxLength(64);
            entity.Property(x => x.Name).HasMaxLength(100);
        });
        modelBuilder.Entity<LocationMonster>(entity =>
        {
            entity.HasKey(x => new { x.LocationId, x.MonsterTemplateId });
            entity.HasOne(x => x.Location).WithMany(x => x.Monsters).HasForeignKey(x => x.LocationId);
            entity.HasOne(x => x.MonsterTemplate).WithMany(x => x.Locations).HasForeignKey(x => x.MonsterTemplateId);
        });
        modelBuilder.Entity<CharacterLocationProgress>(entity =>
        {
            entity.HasKey(x => new { x.CharacterId, x.LocationId });
            entity.HasOne(x => x.Character).WithMany(x => x.LocationProgress).HasForeignKey(x => x.CharacterId);
            entity.HasOne(x => x.Location).WithMany().HasForeignKey(x => x.LocationId);
        });
        modelBuilder.Entity<Encounter>(entity =>
        {
            entity.Property(x => x.Version).IsConcurrencyToken();
            entity.Property(x => x.TurnNumber).HasDefaultValue(1);
            entity.HasIndex(x => new { x.CharacterId, x.Status });
            entity.HasOne(x => x.DungeonRun).WithMany(x => x.Encounters).HasForeignKey(x => x.DungeonRunId);
        });
        modelBuilder.Entity<SkillTemplate>(entity =>
        {
            entity.Property(x => x.Id).HasMaxLength(64);
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.Property(x => x.Icon).HasMaxLength(8);
            entity.HasIndex(x => new { x.Class, x.SortOrder }).IsUnique();
        });
        modelBuilder.Entity<EncounterSkillCooldown>(entity =>
        {
            entity.HasKey(x => new { x.EncounterId, x.SkillTemplateId });
            entity.HasOne(x => x.Encounter).WithMany(x => x.SkillCooldowns).HasForeignKey(x => x.EncounterId);
            entity.HasOne(x => x.SkillTemplate).WithMany(x => x.Cooldowns).HasForeignKey(x => x.SkillTemplateId);
        });
        modelBuilder.Entity<EncounterEffect>(entity =>
        {
            entity.Property(x => x.SourceTalentId).HasMaxLength(64);
            entity.HasIndex(x => new { x.EncounterId, x.Target, x.Type });
            entity.HasOne(x => x.Encounter).WithMany(x => x.Effects).HasForeignKey(x => x.EncounterId);
        });
        modelBuilder.Entity<ItemTemplate>(entity =>
        {
            entity.Property(x => x.Id).HasMaxLength(64);
            entity.Property(x => x.Name).HasMaxLength(100);
        });
        modelBuilder.Entity<ItemInstance>(entity =>
        {
            entity.HasIndex(x => new { x.CharacterId, x.IsEquipped });
        });
        modelBuilder.Entity<EconomyOperation>(entity =>
        {
            entity.Property(x => x.Type).HasMaxLength(32);
            entity.HasIndex(x => new { x.CharacterId, x.RequestId }).IsUnique();
            entity.HasOne(x => x.Character).WithMany().HasForeignKey(x => x.CharacterId);
        });
        modelBuilder.Entity<LootEntry>(entity =>
        {
            entity.HasOne(x => x.MonsterTemplate).WithMany(x => x.LootEntries).HasForeignKey(x => x.MonsterTemplateId);
            entity.HasOne(x => x.ItemTemplate).WithMany(x => x.LootEntries).HasForeignKey(x => x.ItemTemplateId);
        });
        modelBuilder.Entity<DungeonTemplate>(entity =>
        {
            entity.Property(x => x.Id).HasMaxLength(64);
            entity.Property(x => x.Name).HasMaxLength(100);
        });
        modelBuilder.Entity<DungeonStage>(entity =>
        {
            entity.HasKey(x => new { x.DungeonTemplateId, x.StageIndex });
            entity.HasOne(x => x.DungeonTemplate).WithMany(x => x.Stages).HasForeignKey(x => x.DungeonTemplateId);
            entity.HasOne(x => x.MonsterTemplate).WithMany().HasForeignKey(x => x.MonsterTemplateId);
        });
        modelBuilder.Entity<DungeonRun>(entity =>
        {
            entity.Property(x => x.Version).IsConcurrencyToken();
            entity.HasIndex(x => new { x.CharacterId, x.Status });
        });

        GameDataSeed.Configure(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries().Where(x =>
                     x.Entity is Character or Encounter or DungeonRun && x.State is EntityState.Added or EntityState.Modified))
        {
            entry.Property(nameof(Character.Version)).CurrentValue = Guid.NewGuid();
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
