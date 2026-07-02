namespace TrueCode.Shared.Settings;

public class BcryptSettings
{
    /// <summary>BCrypt work factor (cost). Higher = slower hash, more secure. Recommended: 12.</summary>
    public int WorkFactor { get; set; } = 12;
}
