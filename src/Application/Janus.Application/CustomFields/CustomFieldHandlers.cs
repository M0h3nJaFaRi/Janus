using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Application.Exceptions.Adapters;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.CustomFields;
using Janus.Application.Contracts.CustomFields.Definitions;
using Janus.Application.Contracts.CustomFields.Values;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.CustomFields;

internal sealed class CreateCustomFieldDefinitionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerCustomFieldDefinitionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerCustomFieldDefinitionCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateLedgerCustomFieldDefinitionCommandHandler(
    ILedgerRepository ledgers,
    ILedgerCustomFieldDefinitionRepository definitions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerCustomFieldDefinitionCommand, LedgerCustomFieldDefinitionDto>
{
    public async Task<LedgerCustomFieldDefinitionDto> HandleAsync(
        CreateLedgerCustomFieldDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        _ = await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ? true
            : throw new NotFoundException("Ledger", request.LedgerId);

        var existing = await definitions.GetByNameAsync(request.LedgerId, request.Name, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return existing.ToDto();

        var definition = LedgerCustomFieldDefinition.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            CustomFieldMapping.ToDomain(request.ValueType),
            CustomFieldMapping.ToDomain(request.AppliesTo),
            request.SelectOptions);

        await definitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return definition.ToDto();
    }
}

internal sealed class ListCustomFieldDefinitionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerCustomFieldDefinitionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerCustomFieldDefinitionsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListLedgerCustomFieldDefinitionsQueryHandler(
    ILedgerCustomFieldDefinitionRepository definitions) : IQueryHandler<ListLedgerCustomFieldDefinitionsQuery, IReadOnlyList<LedgerCustomFieldDefinitionDto>>
{
    public async Task<IReadOnlyList<LedgerCustomFieldDefinitionDto>> HandleAsync(
        ListLedgerCustomFieldDefinitionsQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await definitions.ListAsync(
            request.LedgerId,
            CustomFieldMapping.ToDomain(request.AppliesTo),
            cancellationToken).ConfigureAwait(false);

        return rows.Select(d => d.ToDto()).ToList();
    }
}

internal sealed class UpdateCustomFieldDefinitionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateLedgerCustomFieldDefinitionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateLedgerCustomFieldDefinitionCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateLedgerCustomFieldDefinitionCommandHandler(
    ILedgerCustomFieldDefinitionRepository definitions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateLedgerCustomFieldDefinitionCommand, LedgerCustomFieldDefinitionDto>
{
    public async Task<LedgerCustomFieldDefinitionDto> HandleAsync(
        UpdateLedgerCustomFieldDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        var definition = await definitions.GetByIdForUpdateAsync(request.LedgerId, request.DefinitionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerCustomFieldDefinition", request.DefinitionId);

        definition.Update(request.Name, request.SelectOptions);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return definition.ToDto();
    }
}

internal sealed class UpsertCustomFieldValueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpsertLedgerCustomFieldValueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpsertLedgerCustomFieldValueCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpsertLedgerCustomFieldValueCommandHandler(
    ILedgerCustomFieldDefinitionRepository definitions,
    ILedgerCustomFieldValueRepository values,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpsertLedgerCustomFieldValueCommand, LedgerCustomFieldValueDto>
{
    public async Task<LedgerCustomFieldValueDto> HandleAsync(
        UpsertLedgerCustomFieldValueCommand request,
        CancellationToken cancellationToken)
    {
        var definition = await definitions.GetByIdAsync(request.LedgerId, request.DefinitionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerCustomFieldDefinition", request.DefinitionId);

        _ = await transactions.GetByIdAsync(request.LedgerId, request.LedgerTransactionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerTransaction", request.LedgerTransactionId);

        var input = CustomFieldMapping.ToInput(request.Value);

        try
        {
            var existing = await values.GetAsync(
                request.LedgerId,
                request.DefinitionId,
                request.LedgerTransactionId,
                cancellationToken).ConfigureAwait(false);

            if (existing is null)
            {
                var created = LedgerCustomFieldValue.Create(
                    Guid.CreateVersion7(),
                    request.LedgerId,
                    request.DefinitionId,
                    request.LedgerTransactionId,
                    definition,
                    input);

                await values.AddAsync(created, cancellationToken).ConfigureAwait(false);
                await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return created.ToDto();
            }

            var forUpdate = await values.GetByIdForUpdateAsync(request.LedgerId, existing.Id, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("LedgerCustomFieldValue", existing.Id);

            forUpdate.Upsert(definition, input);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return forUpdate.ToDto();
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException(
                new Dictionary<string, string[]> { ["Value"] = [ex.Message] });
        }
    }
}

internal sealed class ListCustomFieldValuesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerCustomFieldValuesForTransactionQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerCustomFieldValuesForTransactionQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListLedgerCustomFieldValuesForTransactionQueryHandler(
    ILedgerCustomFieldValueRepository values) : IQueryHandler<ListLedgerCustomFieldValuesForTransactionQuery, IReadOnlyList<LedgerCustomFieldValueDto>>
{
    public async Task<IReadOnlyList<LedgerCustomFieldValueDto>> HandleAsync(
        ListLedgerCustomFieldValuesForTransactionQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await values.ListForTransactionAsync(
            request.LedgerId,
            request.LedgerTransactionId,
            cancellationToken).ConfigureAwait(false);

        return rows.Select(v => v.ToDto()).ToList();
    }
}