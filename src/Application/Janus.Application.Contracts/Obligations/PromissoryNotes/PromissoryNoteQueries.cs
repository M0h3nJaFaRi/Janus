using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.PromissoryNotes;

public sealed record ListPromissoryNotesQuery(Guid LedgerId) : IQuery<IReadOnlyList<PromissoryNoteDto>>;

public sealed record GetPromissoryNoteQuery(Guid LedgerId, Guid ObligationId) : IQuery<PromissoryNoteDto>;