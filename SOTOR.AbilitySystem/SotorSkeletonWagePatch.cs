using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Localization;

namespace SOTOR.AbilitySystem;

/// <summary>
/// CHERRY-PICK Nº 3 do upstream v3.3 (2026-08-31): esqueletos sem soldo, agora
/// pelo TOTAL do party em vez de zerar o salario-base do personagem.
///
/// A versao antiga (GetCharacterWage -> 0) vazava para TUDO que consulta
/// salario: custo de contratacao, limites de folha, ordenacao da IA. A do
/// upstream SUBTRAI os soldos de esqueleto do GetTotalWage com uma linha
/// explicada "Undead (no wages)" — aparece no tooltip da folha e nao toca o
/// salario-base de ninguem. Assinatura conferida na 1.4.8:
/// GetTotalWage(MobileParty, TroopRoster, bool).
/// </summary>
[HarmonyPatch(typeof(DefaultPartyWageModel), "GetTotalWage")]
public static class SotorSkeletonWagePatch
{
	private static void Postfix(MobileParty mobileParty, TroopRoster troopRoster, ref ExplainedNumber __result)
	{
		try
		{
			if (troopRoster == null)
			{
				return;
			}
			int skeletonWages = 0;
			for (int i = 0; i < troopRoster.Count; i++)
			{
				TroopRosterElement element = troopRoster.GetElementCopyAtIndex(i);
				if (SkeletonUpkeep.IsSkeletonChar(element.Character))
				{
					skeletonWages += element.Character.TroopWage * element.Number;
				}
			}
			if (skeletonWages > 0)
			{
				__result.Add(-skeletonWages, new TextObject("{=rf_undead_no_wages}Undead (no wages)"));
			}
		}
		catch (Exception ex)
		{
			SotorLog.Warn("SkeletonWagePatch failed: " + ex.Message);
		}
	}
}
