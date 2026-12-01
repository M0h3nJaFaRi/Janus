using System.ComponentModel;

namespace Common.Framework.Extentions.Strings.Enums;

/// <summary>
/// Direction for Persian/English keyboard layout conversion.
/// </summary>
public enum KeyboardLayoutDirection : byte
{
    /// <summary>
    /// Map Persian keyboard input to English characters.
    /// </summary>
    [Description("فارسی به انگلیسی")]
    PersianToEnglish = 0,

    /// <summary>
    /// Map English keyboard input to Persian characters.
    /// </summary>
    [Description("انگلیسی به فارسی")]
    EnglishToPersian = 1,
}