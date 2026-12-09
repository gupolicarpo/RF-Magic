## Appendix: every marked change in SOTOR-derived files

Generated from the `[RF-x]` markers in the source. Marker kinds: `RF-A` = decompilation artifact fix, `RF-B` = one-line hook into RF layer, `RF-C` = UI change, `RF-D` = identity/rename.

### `SOTOR.AbilitySystem.AI/AbstractAgentCastingBehavior.cs`
- line 49, RF-B: O LOOP TRAVADO.
- line 69, RF-A: 1.4.7: classe concreta renomeada
- line 102, RF-B: o original so testava o teto de distancia. Sem piso, a IA lancava
- line 116, RF-B: Entrega a mira da IA antes do lancamento. Sem isto, GetSpawnFrame

### `SOTOR.AbilitySystem.AI/AgentCastingBehaviorConfiguration.cs`
- line 180, RF-B: "Poupar mana" so deve competir quando a mana esta REALMENTE baixa.
- line 199, RF-B: SITUACAO: o feitico e julgado pelo ALCANCE DELE, nao pela classe
- line 202, RF-B: Fogo amigo: nao lancar area onde a propria linha esta dentro.
- line 216, RF-B: SITUACAO: defesa vale quando ha contato iminente, flecha caindo ou
- line 231, RF-B: SITUACAO: sopro/cone e arma de PERTO — o perfil ja mede isso pelo
- line 234, RF-B: Fogo amigo: o cone sai do conjurador e varre a propria linha.
- line 245, RF-B: Piso 1 para o TETO dos eixos de poder.

### `SOTOR.AbilitySystem.AI/CommonAIDecisionFunctions.cs`
- line 13, RF-B: (see code)
- line 16, RF-B: tropa nao tem HeroExtendedInfo: o ratio caia em 1.0 fixo e a IA

### `SOTOR.AbilitySystem.AI/MissileCastingBehavior.cs`
- line 39, RF-B: Este ramo so trocava o Agent e deixava SelectedWorldPosition
- line 74, RF-A: artefato ILSpy: o decompilador emitiu um unico `if` de cinco termos

### `SOTOR.AbilitySystem.AI/SotorCastingAIMissionLogic.cs`
- line 12, RF-B: o interruptor "EnableCompanionSpellcasters" desligava a IA de
- line 40, RF-B: Diagnostico: uma linha por tropa CONJURADORA que nao recebeu a IA,
- line 72, RF-B: Um mago-HEROI desarmado nao vira caster de IA: sem foco empunhado
- line 89, RF-B: Os dois MissionLogic tem OnAgentBuild, e a ordem entre eles

### `SOTOR.AbilitySystem.AI/WizardAIComponent.cs`
- line 21, RF-B: Antecipa a proxima revisao de decisao. Chamado quando o feitico

### `SOTOR.AbilitySystem.Crosshairs/AbilityCrosshair.cs`
- line 124, RF-A: 1.4.7: parametro virou out
- line 169, RF-A: 1.4.7: parametro virou out
- line 171, RF-A: 1.4.7: parametro virou out

### `SOTOR.AbilitySystem.Crosshairs/SingleTargetCrosshair.cs`
- line 91, RF-A: 1.4.7: parametro virou out

### `SOTOR.AbilitySystem.StatusEffects/StatusEffectManager.cs`
- line 60, RF-D: identidade: o modulo hospedeiro agora e RF_Magic, nao SOTOR
- line 77, RF-B: efeitos de status do RF em rf_*.xml na mesma pasta.

### `SOTOR.AbilitySystem.TriggeredScripts/SummonHelper.cs`
- line 50, RF-A: 1.4.7: classe concreta renomeada

### `SOTOR.AbilitySystem.TriggeredScripts/TriggeredScriptRegistry.cs`
- line 14, RF-B: Skull of Terror: unico feitico do RF sem equivalente no SOTOR — ele

### `SOTOR.AbilitySystem/Ability.cs`
- line 38, RF-B: A MIRA DA IA.
- line 70, RF-B: Mira da IA para subclasse que repassa o lancamento a outro feitico (ThrownWeaponAbility).</summary>
- line 81, RF-B: identidade do RF: sem foco arcano empunhado, nao se conjura.
- line 149, RF-B: projetil: o missil E o prefab do efeito (a particula fica no proprio entity), sem entity filha. Crash
- line 228, RF-B: segundo eixo da afinidade: cajado afim rearma mais rapido.
- line 311, RF-B: PONTARIA DA IA.
- line 345, RF-B: Cone: nasce no conjurador, mas APONTADO para o alvo. Sem isto

### `SOTOR.AbilitySystem/AbilityFactory.cs`
- line 38, RF-D: identidade: o modulo hospedeiro agora e RF_Magic, nao SOTOR
- line 55, RF-B: feiticos do RF vivem em rf_*.xml na mesma pasta; StringID repetido

### `SOTOR.AbilitySystem/AbilityHUDMissionView.cs`
- line 27, RF-A: artefato ILSpy: emitiu "((MissionBehavior)this).OnBehaviorInitialize()".

### `SOTOR.AbilitySystem/AbilityHUD_VM.cs`
- line 221, RF-B: sem foco arcano empunhado nao ha bateria para mostrar — a barra de
- line 234, RF-C: "atual/maximo" em vez de so o atual: no RF o TETO vem do

### `SOTOR.AbilitySystem/AbilityManagerMissionLogic.cs`
- line 103, RF-B: o pool e indexado por Agent e vale so dentro da batalha; sem isto
- line 225, RF-B: regeneracao do pool das tropas conjuradoras. FORA do bloco de
- line 268, RF-B: Segunda tentativa de anexar o AbilityComponent, agora que o agente
- line 451, RF-B: no RF a magia E o cajado: com foco na mao nao se embainha nada.
- line 558, RF-B: lancamento com o foco na mao = gesto de pedra.
- line 626, RF-B: com foco na mao a postura de mira e a de arremesso de pedra.
- line 757, RF-B: o cast EMBAINHA a arma; sem registrar o foco que saiu da mao o
- line 797, RF-B: arma de volta a mao: o gate volta a ler o item empunhado.

### `SOTOR.AbilitySystem/AbilityScript.cs`
- line 268, RF-B: sem GetBodyShape().ManualInvalidate() a cada quadro: soltava a referencia nativa do corpo do missil

### `SOTOR.AbilitySystem/SotorNavalBridge.cs`
- line 211, RF-A: 1.4.7: parametro virou out
- line 247, RF-A: 1.4.7: parametro virou out
- line 328, RF-A: NavalDLC: renomeado, mesma semantica
- line 398, RF-A: 1.4.7: parametro virou out
- line 416, RF-A: 1.4.7: parametro virou out
- line 555, RF-A: SinkingState e enum aninhado em NavalPhysics
- line 696, RF-A: NavalDLC: ganhou parametro inflictedDamage
- line 722, RF-A: NavalDLC: ganhou parametro inflictedDamage

### `SOTOR.AbilitySystem/SotorSkills.cs`
- line 15, RF-B: gancho: a magia progride pela skill 'arcane' do RF; SotorSpellcraft
- line 22, RF-B: SkillObject e por jogo: solta o cache da resolucao entre partidas.

### `SOTOR.AbilitySystem/SotorSpellcraftHelper.cs`
- line 76, RF-B: preco por tier, ou preco proprio do feitico, vindo do XML.
- line 112, RF-B: o cajado e a bateria e a skill AMPLIFICA o instrumento (nao soma por
- line 122, RF-B: o cajado multiplica a recarga; sem foco nao regenera.
- line 133, RF-B: o cajado multiplica a efetividade do feitico.
- line 145, RF-B: perks "Talisman" de Arcane do RF multiplicam o DANO do feitico.

### `SOTOR.AbilitySystem/Spell.cs`
- line 24, RF-B: lorde da IA usa o pool da tropa
- line 44, RF-B: tropa conjuradora tem pool proprio: sem isto ela conjuraria sem
- line 66, RF-B: cobra o pool da tropa (heroi segue pelo caminho de baixo).

### `SOTOR.AbilitySystem/ThrownWeaponAbility.cs`
- line 34, RF-B: O JAVELIN DE VERDADE E SO DO JOGADOR.

### `SOTOR.AbilitySystem/TriggeredEffect.cs`
- line 36, RF-B: perks "Staff" de Arcane do RF multiplicam o RAIO de area. Aplicado

### `SOTOR.AbilitySystem/TriggeredEffectManager.cs`
- line 31, RF-D: identidade: o modulo hospedeiro agora e RF_Magic, nao SOTOR
- line 48, RF-B: efeitos disparados do RF em rf_*.xml na mesma pasta.

### `SOTOR.CampaignBehaviors/SotorGraveyardBehavior.cs`
- line 307, RF-A: 1.4.7: classe concreta renomeada

### `SOTOR.CampaignBehaviors/SotorGraveyardFightMissionController.cs`
- line 13, RF-A: API do jogo mudou depois do build do SOTOR: MissionAgentSpawnLogic
- line 26, RF-A: (see code)

### `SOTOR.Extensions.ExtendedInfoSystem/HeroExtendedInfo.cs`
- line 96, RF-B: o TETO agora depende do cajado empunhado, e o valor atual e

### `SOTOR.Extensions/AgentExtensions.cs`
- line 78, RF-B: heroi IA sem spellbook cai no foco
- line 83, RF-B: tropa sem heroi: repertorio vem da CULTURA dela, limitado pelo tier
- line 105, RF-B: lorde da IA com foco arcano conjura como tropa (jogador e cla ficam de fora).
- line 123, RF-B: tropa que CARREGA um foco arcano e conjuradora, mesmo sem

### `SOTOR.Extensions/HeroExtensions.cs`
- line 90, RF-B: afinidade do cajado: instrumento afim com a escola gasta menos Mana,

### `SOTOR.GameManagers/SotorKeyInputManager.cs`
- line 20, RF-A: 1.4.7: sobrecarga perdeu o bool

### `SOTOR/CharacterDeveloperSpellBookButtonExtension.cs`
- line 7, RF-C: O RealmsForgotten TROCA o movie da tela de personagem: o
- line 42, RF-C: Mesma extensao, para o movie que o RealmsForgotten coloca no lugar.

### `SOTOR/SotorSettings.cs`
- line 95, RF-D: identidade: o modulo hospedeiro agora e RF_Magic, nao SOTOR

### `SOTOR/SotorSpellBookVM.cs`
- line 24, RF-C: "Magic Scroll", nao "SpellBook": a tela deixou de ser um livro de duas
- line 299, RF-B: preco base do XML (sotor_spell_prices.xml) quando listado, e desconto
- line 336, RF-B: piso de Arcane da escola, ja ajustado pela cultura do heroi.
- line 347, RF-B: mensagem do piso de Arcane: diz o exigido E o que o heroi tem, para

### `SOTOR/SotorSpellItemVM.cs`
- line 269, RF-C: removida a linha "Spell Name:" — no layout do RF o nome e o

### `SOTOR/SotorSpellcraftBarVM.cs`
- line 670, RF-C: convencao VANILLA: "SPPerks\" + StringId, sem tirar o prefixo

### `SOTOR/SubModule.cs`
- line 33, RF-B: registro dos focos arcanos (rf_arcane_foci.xml). Se o XML faltar o
- line 39, RF-B: escolas por cultura + piso de Arcane por escola. Ambos fail-open:
- line 43, RF-B: economia da magia editavel por XML — o SOTOR distribuia o arquivo
- line 53, RF-A: PatchAllUncategorized aplica tudo numa unica operacao: basta UMA
- line 72, RF-A: Aplica os patches Harmony NAO categorizados uma classe por vez, cada
