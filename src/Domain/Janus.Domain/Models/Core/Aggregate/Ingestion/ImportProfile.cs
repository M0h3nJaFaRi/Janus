using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>
/// Saved column mapping for spreadsheet import (ING-01).
/// </summary>
public sealed class ImportProfile : AggregateRoot<Guid>, ILedgerScoped
{
    private ImportProfile() { }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = null!;

    /// <summary>JSON mapping payload (column headers and options).</summary>
    public string MappingJson { get; private set; } = null!;

    public static ImportProfile Create(Guid id, Guid ledgerId, string name, string mappingJson, ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(mappingJson);

        return new ImportProfile(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            MappingJson = mappingJson,
        };
    }

    public void Update(string name, string mappingJson, ulong? modifiedBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(mappingJson);
        Name = name.Trim();
        MappingJson = mappingJson;
        Touch(modifiedBy);
    }

    public void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    private ImportProfile(Guid id, ulong? createdBy) : base(id, createdBy) { }
}