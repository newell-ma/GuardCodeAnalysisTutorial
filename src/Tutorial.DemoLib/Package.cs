using CommunityToolkit.Diagnostics;

namespace Tutorial.DemoLib;

/// <summary>
/// an example of a class where constructor parameters are not checked for null
/// </summary>
public class Package
{
    private readonly string _name;

    public Package(string name)
    {
        Guard.IsNotNull(name, nameof(name)); // Uncommenting this line would satisfy the analyzer
        _name = name;
    }
}
