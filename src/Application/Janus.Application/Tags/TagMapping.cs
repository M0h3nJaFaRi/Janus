using Janus.Application.Contracts.Tags;
using Janus.Domain.Models.Core.Aggregate.Tags;

namespace Janus.Application.Tags;

internal static class TagMapping
{
    internal static TransactionTagDto ToDto(this TransactionTag tag) =>
        new(tag.Id, tag.LedgerId, tag.Name, tag.IsTaxDeductible);
}