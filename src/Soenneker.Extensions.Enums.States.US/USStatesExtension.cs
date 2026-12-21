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

        return (code[0], code[1]) switch
        {
            ('A', 'L') => "Alabama",
            ('A', 'K') => "Alaska",
            ('A', 'Z') => "Arizona",
            ('A', 'R') => "Arkansas",
            ('C', 'A') => "California",
            ('C', 'O') => "Colorado",
            ('C', 'T') => "Connecticut",
            ('D', 'E') => "Delaware",
            ('F', 'L') => "Florida",
            ('G', 'A') => "Georgia",
            ('H', 'I') => "Hawaii",
            ('I', 'D') => "Idaho",
            ('I', 'L') => "Illinois",
            ('I', 'N') => "Indiana",
            ('I', 'A') => "Iowa",
            ('K', 'S') => "Kansas",
            ('K', 'Y') => "Kentucky",
            ('L', 'A') => "Louisiana",
            ('M', 'E') => "Maine",
            ('M', 'D') => "Maryland",
            ('M', 'A') => "Massachusetts",
            ('M', 'I') => "Michigan",
            ('M', 'N') => "Minnesota",
            ('M', 'S') => "Mississippi",
            ('M', 'O') => "Missouri",
            ('M', 'T') => "Montana",
            ('N', 'E') => "Nebraska",
            ('N', 'V') => "Nevada",
            ('N', 'H') => "New Hampshire",
            ('N', 'J') => "New Jersey",
            ('N', 'M') => "New Mexico",
            ('N', 'Y') => "New York",
            ('N', 'C') => "North Carolina",
            ('N', 'D') => "North Dakota",
            ('O', 'H') => "Ohio",
            ('O', 'K') => "Oklahoma",
            ('O', 'R') => "Oregon",
            ('P', 'A') => "Pennsylvania",
            ('R', 'I') => "Rhode Island",
            ('S', 'C') => "South Carolina",
            ('S', 'D') => "South Dakota",
            ('T', 'N') => "Tennessee",
            ('T', 'X') => "Texas",
            ('U', 'T') => "Utah",
            ('V', 'T') => "Vermont",
            ('V', 'A') => "Virginia",
            ('W', 'A') => "Washington",
            ('W', 'V') => "West Virginia",
            ('W', 'I') => "Wisconsin",
            ('W', 'Y') => "Wyoming",
            _ => code
        };
    }
}