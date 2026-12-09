using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace SOTOR.AbilitySystem;

internal static class AbilityMissionModeHelper
{
	public static bool IsAbilityHudMissionMode(Mission mission)
	{
		if (mission == null)
		{
			return false;
		}
		int mode = (int)mission.Mode;
		if (mode != 2)
		{
			return mode == 4;
		}
		return true;
	}

	/// <summary>
	/// Visita PACIFICA a um assentamento (rua, taverna, castelo...): sem magia. Em 1.5.3 `Mission.IsFriendlyMission` nasce
	/// true e NENHUM codigo do jogo o poe em false (conferido no decompilado 2026-09-30: unico escritor e o inicializador do
	/// campo), entao `!IsFriendlyMission` era sempre falso e o HUD/o lancamento nunca apareciam em batalha nenhuma. Amigavel
	/// de verdade = missao de LOCAL de assentamento (CampaignMission.Current.Location) com a bandeira ainda em true; o saque
	/// a pe do RF (Storm the village) poe a bandeira em false e libera a magia na vila.
	/// </summary>
	public static bool IsFriendlySettlementVisit(Mission mission)
	{
		if (mission == null)
		{
			return false;
		}
		if (!mission.IsFriendlyMission)
		{
			return false;
		}
		try
		{
			return CampaignMission.Current?.Location != null;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>Missao onde se pode lancar: combate de verdade, fora de arena/torneio e fora de visita pacifica.</summary>
	public static bool IsCastingMission(Mission mission)
	{
		if (mission == null)
		{
			return false;
		}
		if (IsFriendlySettlementVisit(mission) || mission.CombatType == Mission.MissionCombatType.ArenaCombat)
		{
			return false;
		}
		return mission.CombatType != Mission.MissionCombatType.NoCombat;
	}

	public static bool IsBattleAbilityContext(Mission mission)
	{
		if (mission == null)
		{
			return false;
		}
		if (IsAbilityHudMissionMode(mission))
		{
			return true;
		}
		return IsCastingMission(mission);
	}
}
