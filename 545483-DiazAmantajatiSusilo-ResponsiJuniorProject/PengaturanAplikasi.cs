using System.Configuration;

namespace _545483_DiazAmantajatiSusilo_ResponsiJuniorProject;

internal sealed class PengaturanAplikasi : ApplicationSettingsBase
{
    [ApplicationScopedSetting]
    [DefaultSettingValue("Responsi Junior Project")]
    public string Title => (string)this[nameof(Title)];
}
