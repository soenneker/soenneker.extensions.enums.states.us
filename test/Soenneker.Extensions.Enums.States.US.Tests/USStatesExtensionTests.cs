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

    [Test]
    public async System.Threading.Tasks.Task Every_state_has_a_distinct_full_name()
    {
        var names = new System.Collections.Generic.HashSet<string>();
        foreach (var field in typeof(Soenneker.Enums.States.US.USState).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
        {
            if (field.GetValue(null) is not Soenneker.Enums.States.US.USState state)
                continue;

            string name = state.ToFullName();
            await Assert.That(name.Length > 2 && names.Add(name)).IsTrue();
        }

        await Assert.That(names.Count).IsEqualTo(50);
    }
}
