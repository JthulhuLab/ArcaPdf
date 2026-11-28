namespace ArcaPdf.Model;

/// <summary>
/// Tipo de documento del receptor. Values are the official ARCA codes.
/// </summary>
public enum DocumentType
{
    Cuit = 80,
    Cuil = 86,
    Dni = 96,

    /// <summary>"Doc. (Otro)", used for an unidentified consumidor final.</summary>
    Other = 99,
}
