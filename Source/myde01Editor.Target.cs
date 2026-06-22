using UnrealBuildTool;
using System.Collections.Generic;

public class myde01EditorTarget : TargetRules
{
    public myde01EditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.V6;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_7;
        bOverrideBuildEnvironment = true;
        ExtraModuleNames.Add("myde01");
    }
}
