namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Prevents cycles when reparenting LED-04 categories.
/// </summary>
public static class CategoryHierarchyRules
{
    /// <summary>
    /// Returns true when setting <paramref name="newParentId"/> under <paramref name="categoryId"/> would create a cycle.
    /// </summary>
    public static bool WouldCreateCycle(
        Guid categoryId,
        Guid? newParentId,
        IReadOnlyDictionary<Guid, Guid?> parentById)
    {
        if (newParentId is null || newParentId == categoryId)
            return newParentId == categoryId;

        var visited = new HashSet<Guid> { categoryId };
        var current = newParentId;

        while (current is not null)
        {
            if (!visited.Add(current.Value))
                return true;

            if (current == categoryId)
                return true;

            parentById.TryGetValue(current.Value, out var next);
            current = next;
        }

        return false;
    }
}