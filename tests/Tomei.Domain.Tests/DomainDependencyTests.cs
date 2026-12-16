namespace Tomei.Domain.Tests;

public class DomainDependencyTests
{
    [Fact]
    public void Domain_references_only_the_base_class_library()
    {
        var domain = typeof(DomainAssemblyMarker).Assembly;

        var foreignReferences = domain.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name != "netstandard" && !name.StartsWith("System", StringComparison.Ordinal))
            .ToList();

        Assert.Empty(foreignReferences);
    }
}
