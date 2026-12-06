# GitHub Copilot Instructions for Medical Supplements (Continued) Mod

## Mod Overview and Purpose
The Medical Supplements (Continued) mod is an update to the original Medical Supplements mod. It introduces pharmaceuticals and new food items to the game, enhancing the medical and research aspects of RimWorld. The mod includes features such as the Drug Chemical Mixer, Drug Cabinet, Disinfectant Stand, Medical Mats, Precursor Chemicals, and various drugs with unique effects. It aims to provide a more comprehensive medical system with additional gameplay elements.

## Key Features and Systems
- **Drug Chemical Mixer**: An autonomous device that produces precursor chemicals for drug production.
- **Drug Cabinet**: A storage unit that boosts production in drug labs and maintains cleanliness.
- **Disinfectant Stand**: A passive sterilization station that improves cleanliness and adds aesthetic value.
- **Medical Mats**: Bedrolls for field use or caravan itineraries, available in different tech levels.
- **Precursor Chemicals**: Additional precursors required for drug generation, adding gameplay depth and balancing.
- **Drugs**: Various pharmaceuticals with unique effects, including immunizations, Cerebrax injections, and surgical procedures.
- **Battle Stims**: Short-term Mechanite boosters for combat.
- **Transcendence**: An advanced stim that enhances brain function.

## Coding Patterns and Conventions
- **C# Namespaces**: Use the `MedSupp` namespace for core functionality and `MedSupp.MSAddict` for addiction-related code.
- **HarmonyPatching**: Utilize HarmonyPatching to modify vanilla RimWorld behavior.
- **HediffComps**: Implement custom hediff components for unique drug effects.
- **XML Defs**: Define new game elements using XML files, following RimWorld's def structure.

## XML Integration
XML files are used to define new game elements such as buildings, drugs, and recipes. These files are located in the `Defs` directory and follow RimWorld's def structure. Key XML files include:
- `Defs_MS_DStand.xml`: Defines the Disinfectant Stand.
- `Defs_MSDrugCabinet.xml`: Defines the Drug Cabinet.
- `Defs_Antinites.xml`: Contains definitions for various drugs and their effects.

## Harmony Patching
Harmony patching is extensively used to modify vanilla RimWorld behavior. The `HarmonyPatching.cs` file contains the main Harmony patches. Key patches include:
- Modifying research tree readability.
- Adjusting production and storage mechanisms.
- Enhancing drug effects and interactions.

## Suggestions for Copilot
- **Coding Assistance**: Use Copilot for generating new Harmony patches and HediffComps.
- **XML Generation**: Use Copilot to create new XML def files for buildings, drugs, and recipes.
- **Debugging**: Use Copilot to assist in debugging Harmony patches and XML integration issues.
- **Documentation**: Use Copilot to generate documentation for new features and systems.

## Example Code Snippets

### Harmony Patching
csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace MedSupp
{
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ResearchFinished))]
    public static class HarmonyPatching
    {
        public static void Postfix(ResearchProjectDef project)
        {
            // Custom logic after a research project is finished
        }
    }
}


### XML Def Example
xml
<ThingDef Name="MS_DrugCabinet" ParentName="Building" abstract="false">
    <label>Drug Cabinet</label>
    <description>A storage unit for drugs and chemicals.</description>
    <costList>
        <Silver>40</Silver>
        <Medicine>4</Medicine>
        <MaterialChoice>40</MaterialChoice>
    </costList>
    <statBases>
        <WorkToMake>500</WorkToMake>
        <MarketValue>200</MarketValue>
    </statBases>
    <compClass>CompStorage</compClass>
    <compProps>
        <storeAll>
            <filter>
                <thingDefs>
                    <li>Drug</li>
                </thingDefs>
            </filter>
        </storeAll>
    </compProps>
</ThingDef>


By following these guidelines, you can effectively integrate GitHub Copilot into your Medical Supplements (Continued) mod development workflow, enhancing productivity and maintaining coding standards.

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
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

