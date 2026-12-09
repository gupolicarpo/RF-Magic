using System.Collections.Generic;
using System.Linq;
using SOTOR.Extensions;
using TaleWorlds.MountAndBlade;

namespace SOTOR.AbilitySystem.AI;

public class WizardAIComponent : HumanAIComponent
{
	private const float EvalInterval = 3f;

	private float _dtSinceLastOccasional;

	public AbstractAgentCastingBehavior CurrentCastingBehavior;

	private List<IAgentBehavior> _availableCastingBehaviors;

	public List<IAgentBehavior> AvailableCastingBehaviors => _availableCastingBehaviors ?? (_availableCastingBehaviors = AgentCastingBehaviorConfiguration.PrepareCastingBehaviors(Agent).Cast<IAgentBehavior>().ToList());

	/// <summary>
	/// [RF-B] Antecipa a proxima revisao de decisao. Chamado quando o feitico
	/// escolhido se revela impossivel (mana), para o agente nao passar o resto da
	/// janela de 3s martelando um pedido que nunca vai passar.
	///
	/// Reavaliar e barato perto de ficar parado, mas nao e de graca: o intervalo
	/// minimo evita que um mago sem mana nenhuma re-pontue todo o repertorio a
	/// cada frame.
	/// </summary>
	private const float MinReevalInterval = 0.4f;

	public void RequestImmediateReevaluation()
	{
		if (_dtSinceLastOccasional < EvalInterval - MinReevalInterval)
		{
			_dtSinceLastOccasional = EvalInterval - MinReevalInterval;
		}
	}

	public WizardAIComponent(Agent agent)
		: base(agent)
	{
		_dtSinceLastOccasional = (float)(agent.Index % 30) / 30f * 3f;
		foreach (HumanAIComponent item in (from c in agent.Components.OfType<HumanAIComponent>()
			where c != this
			select c).ToList())
		{
			agent.RemoveComponent(item);
		}
	}

	public override void OnTick(float dt)
	{
		if (!Agent.IsPaused)
		{
			_dtSinceLastOccasional += dt;
			if (_dtSinceLastOccasional >= EvalInterval)
			{
				TickOccasionally();
			}
			FiringOrder? firingOrder = Agent?.Formation?.FiringOrder;
			if (firingOrder.HasValue && firingOrder.Value.OrderType == OrderType.HoldFire)
			{
				CurrentCastingBehavior?.Terminate();
				CurrentCastingBehavior?.TacticalBehavior?.Terminate();
			}
			else
			{
				CurrentCastingBehavior?.TacticalBehavior?.Execute();
				CurrentCastingBehavior?.Execute();
			}
		}
	}

	private void TickOccasionally()
	{
		_dtSinceLastOccasional = 0f;
		CurrentCastingBehavior = DetermineBehavior(AvailableCastingBehaviors, CurrentCastingBehavior);
		DiagnoseIdleCaster();
	}

	// DIAGNOSTICO (2026-09-30, autor: "meus troops tambem nao lancaram feitico"): na batalha das 13:09 oito mage_cavalry
	// viraram casters e NENHUMA linha 'TryCast' apareceu, ou seja, a IA nunca chegou a tentar - e nada dizia por que.
	// Uma linha a cada DiagInterval por caster que ainda nao tentou lancar: o que ela empunha, se tem alvo, se o feitico
	// pode ser pago/lancado e a distancia ao alvo. Para de logar depois da primeira tentativa (o TryCast ja loga).
	private const float DiagInterval = 12f;
	private float _diagTimer;
	internal bool CastAttempted;

	private void DiagnoseIdleCaster()
	{
		if (CastAttempted)
		{
			return;
		}
		_diagTimer += EvalInterval;
		if (_diagTimer < DiagInterval)
		{
			return;
		}
		_diagTimer = 0f;
		try
		{
			Agent agent = Agent;
			AbstractAgentCastingBehavior behavior = CurrentCastingBehavior;
			string wielded = agent.WieldedWeapon.IsEmpty ? "nothing" : (agent.WieldedWeapon.Item?.StringId ?? "?");
			int enemyFormations = 0;
			try
			{
				enemyFormations = agent.Team?.GetEnemyTeams().Sum((Team t) => t.GetFormations().Count()) ?? -1;
			}
			catch { enemyFormations = -2; }
			string chosen = "none";
			if (behavior != null)
			{
				Ability ability = agent.GetAbility(behavior.AbilityIndex);
				string canCast = "no ability";
				if (ability != null)
				{
					canCast = ability.CanCast(agent, out var reason) ? "yes" : ("NO: " + (reason?.ToString() ?? "?"));
				}
				Target target = behavior.CurrentTarget;
				var targetPos = target?.GetPositionPrioritizeCalculated() ?? TaleWorlds.Library.Vec3.Invalid;
				string distance = targetPos == TaleWorlds.Library.Vec3.Invalid ? "no target position" : agent.Position.Distance(targetPos).ToString("0.0");
				chosen = $"{behavior.AbilityTemplate?.StringID} utility={target?.UtilityValue:0.00} targetFormation={(target?.Formation != null)} distance={distance} max={behavior.AbilityTemplate?.MaxDistance} canCast={canCast}";
			}
			SotorLog.Info($"CastingAI idle: '{agent.Character?.StringId}' wielded={wielded} mounted={agent.HasMount} formation={(agent.Formation != null)} enemyFormations={enemyFormations} behaviors={AvailableCastingBehaviors.Count} chosen={chosen}");
		}
		catch (System.Exception ex)
		{
			SotorLog.Warn("CastingAI idle diag failed: " + ex.Message);
		}
	}

	private AbstractAgentCastingBehavior DetermineBehavior(List<IAgentBehavior> available, AbstractAgentCastingBehavior current)
	{
		BehaviorOption behaviorOption = DecisionManager.EvaluateCastingBehaviors(available);
		if (behaviorOption == null)
		{
			return current;
		}
		if (behaviorOption.Behavior != current)
		{
			current?.Terminate();
			current?.TacticalBehavior?.Terminate();
		}
		if (behaviorOption.Behavior is AbstractAgentCastingBehavior abstractAgentCastingBehavior)
		{
			abstractAgentCastingBehavior.CurrentTarget = behaviorOption.Target;
			return abstractAgentCastingBehavior;
		}
		return null;
	}
}
