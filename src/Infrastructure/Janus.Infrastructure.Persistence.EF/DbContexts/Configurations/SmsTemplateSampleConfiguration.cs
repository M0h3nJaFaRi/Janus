using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class SmsTemplateSampleConfiguration : JanusConfiguration<SmsTemplateSample, Guid>
{
    protected override string GetTableName() => "sms_template_sample";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<SmsTemplateSample> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_sms_template_sample");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<SmsTemplateSample> builder, ColumnOrder order)
    {
        builder.Property(x => x.SampleMessage)
            .HasColumnName("sample_message")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("varchar(2048)");

        builder.Property(x => x.ExpectedCapturesJson)
            .HasColumnName("expected_captures_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<SmsTemplateSample> builder, ColumnOrder order)
    {
        builder.Property(x => x.PatternId)
            .HasColumnName("pattern_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<SmsTemplateSample> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<SmsTemplateSample> builder)
    {
        builder.HasIndex(x => x.PatternId).HasDatabaseName("ix_sms_template_sample_pattern_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<SmsTemplateSample> builder) { }
}