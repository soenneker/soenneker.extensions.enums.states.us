using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Enums.States.US.Tests;

public sealed class USStatesExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void State_names_distinguish_similar_codes()
    {
        if (USStatesExtension.ToFullName(null) != string.Empty ||
            Soenneker.Enums.States.US.USState.AK.ToFullName() != "Alaska" ||
            Soenneker.Enums.States.US.USState.AR.ToFullName() != "Arkansas" ||
            Soenneker.Enums.States.US.USState.KS.ToFullName() != "Kansas")
            throw new System.InvalidOperationException();
    }
}
