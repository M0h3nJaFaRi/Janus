using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Platform;

public sealed record GetFinancialEducationContentQuery(
    string Context,
    string Locale) : IQuery<FinancialEducationContentDto>;

public sealed record GetLedgerFinancialEducationContentQuery(
    Guid LedgerId,
    string Screen,
    string Locale) : IQuery<FinancialEducationContentDto>;

public sealed record FinancialEducationContentDto(
    string Context,
    string Locale,
    string Title,
    string Summary,
    IReadOnlyList<FinancialEducationSectionDto> Sections,
    IReadOnlyList<string> RelatedContexts);

public sealed record FinancialEducationSectionDto(string Heading, string Body);