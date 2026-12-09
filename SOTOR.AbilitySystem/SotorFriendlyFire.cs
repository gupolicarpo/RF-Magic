using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SOTOR.AbilitySystem;

// [RF] Fogo amigo dos feiticos (MCM "Spell Friendly Fire", desligado por padrao).
// Desligado: efeito de dano ou negativo poupa o lancador e o lado dele, e o
// missil passa por aliados. Cura e buff (alvo Friendly/FriendlyHero/Self ou
// habilidade Self/SingleAlly/AlliesInAOE) nunca passam por aqui.
public static class SotorFriendlyFire
{
	public static bool IsHostile(TargetType targetType)
	{
		return targetType != TargetType.Friendly && targetType != TargetType.FriendlyHero && targetType != TargetType.Self;
	}

	public static bool IsHostile(AbilityTargetType targetType)
	{
		return targetType != AbilityTargetType.Self && targetType != AbilityTargetType.SingleAlly && targetType != AbilityTargetType.AlliesInAOE;
	}

	public static bool Spares(Agent caster, Agent victim)
	{
		if (SotorSettings.EnableSpellFriendlyFire || caster == null || victim == null)
		{
			return false;
		}
		// montaria segue o cavaleiro (a do proprio lancador incluida)
		Agent side = (victim.IsMount && victim.RiderAgent != null) ? victim.RiderAgent : victim;
		if (side == caster)
		{
			return true;
		}
		// Team com MBTeam nativo invalido faz IsFriendOf estourar NRE por dentro
		Team casterTeam = caster.Team;
		Team victimTeam = side.Team;
		if (casterTeam == null || victimTeam == null || !casterTeam.IsValid || !victimTeam.IsValid)
		{
			return false;
		}
		return casterTeam == victimTeam || casterTeam.IsFriendOf(victimTeam);
	}

	public static MBList<Agent> WithoutSpared(MBList<Agent> targets, Agent caster, string spellName)
	{
		if (SotorSettings.EnableSpellFriendlyFire || targets == null || targets.Count == 0)
		{
			return targets;
		}
		MBList<Agent> kept = new MBList<Agent>();
		foreach (Agent target in targets)
		{
			if (!Spares(caster, target))
			{
				kept.Add(target);
			}
		}
		if (kept.Count != targets.Count)
		{
			SotorLog.Debug($"FriendlyFire off: '{spellName}' spared {targets.Count - kept.Count} of {targets.Count} target(s) on the caster's side.");
		}
		return kept;
	}
}
