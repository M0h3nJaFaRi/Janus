using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Categories;

public sealed class CategoryHierarchyRulesTests
{
    [Fact]
    public void WouldCreateCycle_selfParent_returns_true()
    {
        var id = Guid.CreateVersion7();
        var map = new Dictionary<Guid, Guid?>();

        Assert.True(CategoryHierarchyRules.WouldCreateCycle(id, id, map));
    }

    [Fact]
    public void WouldCreateCycle_ancestorLoop_returns_true()
    {
        var a = Guid.CreateVersion7();
        var b = Guid.CreateVersion7();
        var map = new Dictionary<Guid, Guid?> { [a] = b, [b] = null };

        Assert.True(CategoryHierarchyRules.WouldCreateCycle(b, a, map));
    }

    [Fact]
    public void WouldCreateCycle_valid_reparent_returns_false()
    {
        var a = Guid.CreateVersion7();
        var b = Guid.CreateVersion7();
        var map = new Dictionary<Guid, Guid?> { [a] = null, [b] = a };

        Assert.False(CategoryHierarchyRules.WouldCreateCycle(a, null, map));
    }
}