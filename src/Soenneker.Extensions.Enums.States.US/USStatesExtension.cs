using Soenneker.Enums.States.US;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.Enums.States.US;

/// <summary>
/// A collection of helpful US State enum extension methods
/// </summary>
public static class USStatesExtension
{
    /// <summary>
    /// Returns the full display name for a U.S. state value.
    /// </summary>
    /// <param name="state">The state value to expand.</param>
    /// <returns>The state's full display name.</returns>
    [Pure, MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToFullName(this USState? state)
    {
        if (state is null)
            return string.Empty;

        string code = state.Value;
        if (code.Length != 2)
            return code;

        int row = code[0] - 'A';
        int column = code[1] - 'A';
        if ((uint)row >= 26 || (uint)column >= 26)
            return code;

        return _names[row * 26 + column] ?? code;
    }

    private static readonly string?[] _names = CreateNames();

    private static string?[] CreateNames()
    {
        var names = new string?[26 * 26];
        void Set(string code, string name) => names[(code[0] - 'A') * 26 + code[1] - 'A'] = name;

        Set("AL", "Alabama");
        Set("AK", "Alaska");
        Set("AZ", "Arizona");
        Set("AR", "Arkansas");
        Set("CA", "California");
        Set("CO", "Colorado");
        Set("CT", "Connecticut");
        Set("DE", "Delaware");
        Set("FL", "Florida");
        Set("GA", "Georgia");
        Set("HI", "Hawaii");
        Set("ID", "Idaho");
        Set("IL", "Illinois");
        Set("IN", "Indiana");
        Set("IA", "Iowa");
        Set("KS", "Kansas");
        Set("KY", "Kentucky");
        Set("LA", "Louisiana");
        Set("ME", "Maine");
        Set("MD", "Maryland");
        Set("MA", "Massachusetts");
        Set("MI", "Michigan");
        Set("MN", "Minnesota");
        Set("MS", "Mississippi");
        Set("MO", "Missouri");
        Set("MT", "Montana");
        Set("NE", "Nebraska");
        Set("NV", "Nevada");
        Set("NH", "New Hampshire");
        Set("NJ", "New Jersey");
        Set("NM", "New Mexico");
        Set("NY", "New York");
        Set("NC", "North Carolina");
        Set("ND", "North Dakota");
        Set("OH", "Ohio");
        Set("OK", "Oklahoma");
        Set("OR", "Oregon");
        Set("PA", "Pennsylvania");
        Set("RI", "Rhode Island");
        Set("SC", "South Carolina");
        Set("SD", "South Dakota");
        Set("TN", "Tennessee");
        Set("TX", "Texas");
        Set("UT", "Utah");
        Set("VT", "Vermont");
        Set("VA", "Virginia");
        Set("WA", "Washington");
        Set("WV", "West Virginia");
        Set("WI", "Wisconsin");
        Set("WY", "Wyoming");

        return names;
    }
}
