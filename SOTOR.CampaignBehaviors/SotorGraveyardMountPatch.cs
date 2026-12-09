using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SOTOR.CampaignBehaviors;

/// <summary>
/// CHERRY-PICK Nº 1 do upstream SOTOR v3.3 (2026-08-31, ver ESTUDO_SOTOR_V33.md).
///
/// A versao do fork (julho) prefixava `ref bool forceDismounted` — parametro
/// que a 1.4.8/War Sails RENOMEOU para `spawnWithHorse` (semantica invertida).
/// O Harmony nao conseguia casar o parametro e o patch FALHAVA em toda sessao
/// ("Harmony patch FAILED ... Mission::SpawnTroop" no rgl_log): o desmonte do
/// jogador no duelo do cemiterio silenciosamente nao funcionava.
///
/// Receita do upstream, a prova de versao: Prefix(object[] __args) + static
/// ctor que resolve o INDICE do parametro POR NOME via reflection. Se um dia a
/// assinatura mudar de novo, vira no-op LOGADO em vez de falha de patch.
/// </summary>
[HarmonyPatch(typeof(Mission), "SpawnTroop")]
public static class SotorGraveyardMountPatch
{
	public static bool SuppressPlayerMount;

	private static readonly int MountArgIndex;

	private static readonly bool DismountValue;

	static SotorGraveyardMountPatch()
	{
		MountArgIndex = -1;
		try
		{
			ParameterInfo[] parameters = AccessTools.Method(typeof(Mission), "SpawnTroop")?.GetParameters();
			if (parameters != null)
			{
				for (int i = 0; i < parameters.Length; i++)
				{
					// 1.4.8: "spawnWithHorse" (desmontar = false).
					// Versoes antigas: "forceDismounted" (desmontar = true).
					if (parameters[i].Name == "spawnWithHorse")
					{
						MountArgIndex = i;
						DismountValue = false;
						break;
					}
					if (parameters[i].Name == "forceDismounted")
					{
						MountArgIndex = i;
						DismountValue = true;
						break;
					}
				}
			}
			if (MountArgIndex < 0)
			{
				SotorLog.Warn("SotorGraveyardMountPatch: SpawnTroop sem spawnWithHorse/forceDismounted; desmonte do jogador vira no-op.");
			}
		}
		catch (Exception ex)
		{
			SotorLog.Warn("SotorGraveyardMountPatch static init failed: " + ex.Message);
		}
	}

	public static void Prefix(object[] __args)
	{
		try
		{
			if (!SuppressPlayerMount || MountArgIndex < 0 || __args == null || __args.Length <= MountArgIndex)
			{
				return;
			}
			IAgentOriginBase origin = (__args.Length > 0 ? __args[0] as IAgentOriginBase : null);
			if (origin?.Troop != null && origin.Troop.IsPlayerCharacter)
			{
				__args[MountArgIndex] = DismountValue;
			}
		}
		catch (Exception ex)
		{
			SotorLog.Warn("SotorGraveyardMountPatch.Prefix failed: " + ex.Message);
		}
	}
}
