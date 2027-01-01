// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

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
