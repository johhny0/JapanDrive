using UnrealBuildTool;
using System.Collections.Generic;

public class JapanDriveEditorTarget : TargetRules
{
	public JapanDriveEditorTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		ExtraModuleNames.Add("JapanDrive");
	}
}
