using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class SmsTemplatePackConfiguration : JanusConfiguration<SmsTemplatePack, Guid>
{
    protected override string GetTableName() => "sms_template_pack";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<SmsTemplatePack> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_sms_template_pack");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<SmsTemplatePack> builder, ColumnOrder order)
    {
        builder.Property(x => x.PackKey)
            .HasColumnName("pack_key")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(64)
            .HasColumnType("varchar(64)")
            .HasComment("Stable catalog key.");

        builder.Property(x => x.VersionLabel)
            .HasColumnName("version_label")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(32)
            .HasColumnType("varchar(32)")
            .HasComment("Semantic version label.");

        builder.Property(x => x.PublishedAtUtc)
            .HasColumnName("published_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("datetime(6)")
            .HasComment("UTC publish instant.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<SmsTemplatePack> builder, ColumnOrder order) { }

    protected override void ConfigureRelationships(EntityTypeBuilder<SmsTemplatePack> builder)
    {
        builder.HasMany<SmsTemplatePattern>("_patterns")
            .WithOne()
            .HasForeignKey(x => x.PackId)
            .HasConstraintName("fk_sms_template_pattern_pack_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<SmsTemplatePack> builder)
    {
        builder.HasIndex(x => new { x.PackKey, x.VersionLabel })
            .IsUnique()
            .HasDatabaseName("ux_sms_template_pack_key_version");

        builder.HasIndex(x => new { x.PackKey, x.PublishedAtUtc })
            .HasDatabaseName("ix_sms_template_pack_key_published_at");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<SmsTemplatePack> builder)
    {
        builder.Ignore(x => x.DomainEvents);
        builder.Ignore(x => x.Patterns);
    }
}