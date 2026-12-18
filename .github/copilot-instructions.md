# GitHub Copilot Instructions for Simply More Melee (Continued)

## Mod Overview and Purpose

Simply More Melee (Continued) is a RimWorld mod that aims to diversify the vanilla melee weapons list by adding 33 new melee weapons. The mod seamlessly integrates with vanilla RimWorld, meaning no new research or crafting tables are required, and all of the weapons will spawn on vendors and pawns.

## Key Features and Systems

- **33 New Melee Weapons**: The mod adds a wide variety of new melee weapons across the tech tree.
- **Special Effects**: Some weapons have special effects, such as the mallet buffing smithing speed.
- **Integration with Vanilla**: The mod integrates seamlessly with vanilla RimWorld without adding any new research or crafting tables.
- **Vendor and Pawn Compatibility**: All new weapons will spawn on vendors and pawns.

## Coding Patterns and Conventions

- **HarmonyPatches**: The mod uses HarmonyPatches for patching vanilla RimWorld code.
- **XML Defs**: The mod defines new melee weapons in XML files.

## XML Integration

The mod defines new melee weapons in the following XML file:
- `E:\SteamLibrary\steamapps\common\RimWorld\Mods\SimplyMoreMelee\1.7\Defs\ThingDefs_Misc\Weapons\SMM_MeleeWeapons.xml`

Here is an example of how a new melee weapon is defined in the XML file:
xml
<ThingDef>
    <defName>MeleeWeapon_NewWeapon</defName>
    <label>New Weapon</label>
    <description>A new melee weapon with special effects.</description>
    <category>Weapon</category>
    <thingClass>Weapon</thingClass>
    <statBases>
        <DamageAmount>15</DamageAmount>
        <Speed>2</Speed>
        <AccuracyShot>0.8</AccuracyShot>
        <Range>1</Range>
    </statBases>
    <comps>
        <li Class="ThingComp_OversizedWeapon" />
    </comps>
</ThingDef>


## Harmony Patching

The mod uses HarmonyPatches for patching vanilla RimWorld code. Here is an example of a HarmonyPatch in C#:
csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace SimplyMoreMelee
{
    [HarmonyPatch(typeof(SmithingRecipeWorker), "ImproveWithQuality")]
    public static class SmithingRecipeWorker_ImproveWithQuality_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(ThingWithComps weapon, QualityCategory q)
        {
            if (weapon.def.defName == "MeleeWeapon_NewWeapon")
            {
                // Apply special effect
            }
        }
    }
}


## Suggestions for Copilot

- **XML Defs**: When creating new melee weapons, use the example XML file as a reference.
- **HarmonyPatches**: When creating HarmonyPatches, use the example HarmonyPatch as a reference.
- **Coding Patterns and Conventions**: Follow the coding patterns and conventions used in the mod.
- **Compatibility**: Ensure that the mod is compatible with other mods by testing it with them.
- **Bug Reporting**: If you find a bug or have a suggestion, join the mod's Discord server to report it or discuss it with the author.

## Additional Resources

- [Ludeon Forums](https://ludeon.com/forums/index.php?topic=34326)
- [Discord Server](https://discord.gg/invite)

## Conclusion

Simply More Melee (Continued) is a mod that adds 33 new melee weapons to the vanilla RimWorld game. The mod is designed to seamlessly integrate with vanilla RimWorld and provides special effects for some weapons. The mod uses HarmonyPatches for patching vanilla RimWorld code and defines new melee weapons in XML files. When working on the mod, follow the coding patterns and conventions used in the mod and ensure compatibility with other mods.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

