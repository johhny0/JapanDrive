using UnrealBuildTool;
using System.Collections.Generic;

public class JapanDriveTarget : TargetRules
{
	public JapanDriveTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Game;
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		ExtraModuleNames.Add("JapanDrive");
	}
}
