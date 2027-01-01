
using Nobara.Core;
using Nobara.Event;

[assembly: ModuleEntry(typeof(Example.Bell.BellModule))]

namespace Example.Bell;

/// <summary>Rings on demand.</summary>
public sealed class BellModule : IModule
{
    /// <summary>Returns whether an event bus can be rung.</summary>
    public static bool CanRing(IEventBus bus) => bus is not null;
}
