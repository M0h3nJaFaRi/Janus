using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests;

[Collection(MySqlIntegrationTestCollection.Name)]
public sealed class JanusDbContextMySqlTests(MySqlContainerFixture fixture)
{
    [RequiresDockerFact]
    public async Task Migrations_allow_persisting_a_ledger()
    {
        var ledgerId = Guid.NewGuid();

        await using var context = fixture.CreateContext(null);
        context.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("Integration")));
        await context.SaveChangesAsync();

        var name = await context.Ledgers.Where(l => l.Id == ledgerId).Select(l => l.Name).SingleAsync();
        Assert.Equal("Integration", name);
    }

    [RequiresDockerFact]
    public async Task Ledger_tenant_filter_hides_other_workspaces_on_mysql()
    {
        var ledgerA = Guid.NewGuid();
        var ledgerB = Guid.NewGuid();

        await using (var seed = fixture.CreateContext(null))
        {
            seed.Ledgers.Add(Ledger.Create(ledgerA, LedgerName.Create("A")));
            seed.Ledgers.Add(Ledger.Create(ledgerB, LedgerName.Create("B")));
            seed.Accounts.Add(Account.Create(ledgerA, "Cash A", AccountType.Asset, "IRR"));
            seed.Accounts.Add(Account.Create(ledgerB, "Cash B", AccountType.Asset, "IRR"));
            await seed.SaveChangesAsync();
        }

        await using var scoped = fixture.CreateContext(ledgerA);
        var names = await scoped.Accounts.OrderBy(a => a.Name).Select(a => a.Name).ToListAsync();

        Assert.Single(names);
        Assert.Equal("Cash A", names[0]);
    }

    [RequiresDockerFact]
    public async Task Soft_deleted_rows_stay_hidden_on_mysql()
    {
        var ledgerId = Guid.NewGuid();

        await using var context = fixture.CreateContext(null);
        context.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("L")));
        var account = Account.Create(ledgerId, "Payable", AccountType.Liability, "IRR");
        context.Accounts.Add(account);
        await context.SaveChangesAsync();

        var accountId = account.Id;
        account.Delete();
        await context.SaveChangesAsync();

        var visible = await context.Accounts.Where(a => a.Id == accountId).ToListAsync();
        Assert.Empty(visible);
    }
}