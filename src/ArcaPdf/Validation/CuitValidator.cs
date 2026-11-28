namespace ArcaPdf.Validation;

/// <summary>
/// CUIT check digit (módulo 11), following pyafipws: a result of 11 maps to 0 and 10 maps to 9.
/// </summary>
internal static class CuitValidator
{
    private static readonly int[] Weights = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];

    public static bool IsValid(string? cuit)
    {
        if (cuit is null || cuit.Length != 11 || !cuit.All(char.IsAsciiDigit))
        {
            return false;
        }

        int sum = 0;
        for (int i = 0; i < Weights.Length; i++)
        {
            sum += (cuit[i] - '0') * Weights[i];
        }

        int checkDigit = (11 - (sum % 11)) switch
        {
            11 => 0,
            10 => 9,
            int digit => digit,
        };

        return checkDigit == cuit[10] - '0';
    }
}
