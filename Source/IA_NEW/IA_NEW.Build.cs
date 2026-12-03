// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class IA_NEW : ModuleRules
{
	public IA_NEW(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"IA_NEW",
			"IA_NEW/Variant_Platforming",
			"IA_NEW/Variant_Platforming/Animation",
			"IA_NEW/Variant_Combat",
			"IA_NEW/Variant_Combat/AI",
			"IA_NEW/Variant_Combat/Animation",
			"IA_NEW/Variant_Combat/Gameplay",
			"IA_NEW/Variant_Combat/Interfaces",
			"IA_NEW/Variant_Combat/UI",
			"IA_NEW/Variant_SideScrolling",
			"IA_NEW/Variant_SideScrolling/AI",
			"IA_NEW/Variant_SideScrolling/Gameplay",
			"IA_NEW/Variant_SideScrolling/Interfaces",
			"IA_NEW/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
