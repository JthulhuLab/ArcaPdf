namespace ArcaPdf.Model;

/// <summary>
/// Condición frente al IVA. Values are the official ARCA codes (RG 5616).
/// </summary>
// TODO: ARCA defines more codes (7 Sujeto No Categorizado, 8/9 exterior, 10 IVA Liberado,
// 13 Monotributista Social, 15 IVA No Alcanzado, 16 Monotributo Trabajador Independiente
// Promovido). They are left out until it is confirmed which letter each one receives.
public enum VatCondition
{
    ResponsableInscripto = 1,
    Exento = 4,
    ConsumidorFinal = 5,
    Monotributo = 6,
}
