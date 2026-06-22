using UnrealBuildTool;
using System.Collections.Generic;

public class myde01Target : TargetRules
{
    public myde01Target(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.V6;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_7;
        ExtraModuleNames.Add("myde01");
    }
}
