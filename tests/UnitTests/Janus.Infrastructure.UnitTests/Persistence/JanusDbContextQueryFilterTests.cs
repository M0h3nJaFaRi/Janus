using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Janus.Infrastructure.Persistence.EF.Interceptors;
using Janus.Infrastructure.Persistence.EF.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.UnitTests.Persistence;

public sealed class JanusDbContextQueryFilterTests
{
    [Fact]
    public async Task Ledger_tenant_filter_hides_other_workspaces()
    {
        var ledgerA = Guid.NewGuid();
        var ledgerB = Guid.NewGuid();

        var databaseName = Guid.NewGuid().ToString();

        await using (var context = CreateContext(null, databaseName))
        {
            context.Ledgers.Add(Ledger.Create(ledgerA, LedgerName.Create("A")));
            context.Ledgers.Add(Ledger.Create(ledgerB, LedgerName.Create("B")));
            context.Accounts.Add(Account.Create(Guid.NewGuid(), ledgerA, "Cash A", AccountType.Asset, "IRR"));
            context.Accounts.Add(Account.Create(Guid.NewGuid(), ledgerB, "Cash B", AccountType.Asset, "IRR"));
            await context.SaveChangesAsync();
        }

        await using var scoped = CreateContext(ledgerA, databaseName);
        var names = await scoped.Accounts.OrderBy(a => a.Name).Select(a => a.Name).ToListAsync();

        Assert.Single(names);
        Assert.Equal("Cash A", names[0]);
    }

    [Fact]
    public async Task Soft_deleted_accounts_are_excluded()
    {
        var ledgerId = Guid.NewGuid();
        var accountId = Guid.NewGuid();

        await using var context = CreateContext(null);

        context.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("L")));
        var account = Account.Create(accountId, ledgerId, "Payable", AccountType.Liability, "IRR");
        context.Accounts.Add(account);
        await context.SaveChangesAsync();

        account.Delete();
        await context.SaveChangesAsync();

        var visible = await context.Accounts.Where(a => a.Id == accountId).ToListAsync();
        Assert.Empty(visible);

        var raw = await context.Accounts.IgnoreQueryFilters().Where(a => a.Id == accountId).SingleAsync();
        Assert.NotNull(raw.DeletedAt);
    }

    [Fact]
    public async Task Soft_delete_interceptor_converts_remove_to_mark_deleted()
    {
        var ledgerId = Guid.NewGuid();
        var accountId = Guid.NewGuid();

        await using var context = CreateContext(null);

        context.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("L")));
        var account = Account.Create(accountId, ledgerId, "Revenue", AccountType.Income, "IRR");
        context.Accounts.Add(account);
        await context.SaveChangesAsync();

        context.Accounts.Remove(account);
        await context.SaveChangesAsync();

        var tracked = await context.Accounts.IgnoreQueryFilters().SingleAsync(a => a.Id == accountId);
        Assert.NotNull(tracked.DeletedAt);
    }

    private static JanusDbContext CreateContext(Guid? ledgerId, string? databaseName = null)
    {
        ILedgerTenantContext tenant = ledgerId is null
            ? new NullLedgerTenantContext()
            : new FixedLedgerTenantContext(ledgerId);

        var options = new DbContextOptionsBuilder<JanusDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .AddInterceptors(new SoftDeleteSaveChangesInterceptor())
            .Options;

        return new JanusDbContext(options, tenant);
    }
}