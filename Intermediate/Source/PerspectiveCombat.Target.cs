using UnrealBuildTool;

public class PerspectiveCombatTarget : TargetRules
{
	public PerspectiveCombatTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Game;
		ExtraModuleNames.Add("PerspectiveCombat");
	}
}
