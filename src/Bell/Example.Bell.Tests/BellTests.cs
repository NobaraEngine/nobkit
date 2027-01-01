// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

using Xunit;

namespace Example.Bell.Tests;

public class BellTests
{
    [Fact]
    public void Needs_a_bus() => Assert.False(BellModule.CanRing(null!));
}
