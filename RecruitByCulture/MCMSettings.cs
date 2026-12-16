using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace RecruitByCulture
{
    public sealed class MCMSettings : AttributeGlobalSettings<MCMSettings>
    {
        public override string Id => "RecruitByCulture_v1";
        public override string DisplayName => "Recruit By Culture";
        public override string FolderName => "RecruitByCulture";
        public override string FormatType => "json2";

        [SettingPropertyInteger(
            displayName: "Required Reputation for Foreign Cultures",
            minValue: 10,
            maxValue: 100,
            Order = 0,
            RequireRestart = false,
            HintText = "Minimum relation required with a fief owner or cultural ruler to recruit foreign-culture troops (default: 50).")]
        [SettingPropertyGroup("General Settings")]
        public int RequiredReputation { get; set; } = 50;

        [SettingPropertyBool(
            displayName: "Allow recruiting foreign culture from kingdom fiefs?",
            Order = 1,
            RequireRestart = false,
            HintText = "If enabled, you can recruit from any fief owned by your kingdom regardless of culture. If disabled, you can only recruit from your own personal fiefs, matching cultures, or high-relation lords/cultural kings.")]
        [SettingPropertyGroup("General Settings")]
        public bool AllowForeignCultureInKingdomFiefs { get; set; } = true;
    }
}
