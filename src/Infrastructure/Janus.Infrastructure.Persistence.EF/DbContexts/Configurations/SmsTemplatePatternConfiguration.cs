using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class SmsTemplatePatternConfiguration : JanusConfiguration<SmsTemplatePattern, Guid>
{
    protected override string GetTableName() => "sms_template_pattern";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<SmsTemplatePattern> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_sms_template_pattern");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<SmsTemplatePattern> builder, ColumnOrder order)
    {
        builder.Property(x => x.BankCode)
            .HasColumnName("bank_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(32)
            .HasColumnType("varchar(32)");

        builder.Property(x => x.MessageKind)
            .HasColumnName("message_kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.Pattern)
            .HasColumnName("pattern")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("varchar(1024)");

        builder.Property(x => x.NamedGroupsJson)
            .HasColumnName("named_groups_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json");

        builder.Property(x => x.SortOrder)
            .HasColumnName("sort_order")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("smallint unsigned");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<SmsTemplatePattern> builder, ColumnOrder order)
    {
        builder.Property(x => x.PackId)
            .HasColumnName("pack_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<SmsTemplatePattern> builder)
    {
        builder.HasMany<SmsTemplateSample>("_samples")
            .WithOne()
            .HasForeignKey(x => x.PatternId)
            .HasConstraintName("fk_sms_template_sample_pattern_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<SmsTemplatePattern> builder)
    {
        builder.HasIndex(x => new { x.PackId, x.BankCode, x.MessageKind, x.SortOrder })
            .HasDatabaseName("ix_sms_template_pattern_pack_bank_kind");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<SmsTemplatePattern> builder)
    {
        builder.Ignore(x => x.Samples);
    }
}