using System.Collections.Generic;
using UnityEngine;
using VikingLib.Combat;
using VikingLib.Combat.Attacks;
using VikingLib.Combat.Stagger;
using VikingLib.UI.Tooltip;
using VikingWeapons.Configuration;

namespace VikingWeapons.Combat
{
    public static class WeaponCombatHandlers
    {
        public static void Init()
        {
            RegisterDamageHandlers();
            RegisterTooltipProviders();
            RegisterShieldPoiseProvider();
            RegisterParryListener();
        }

        private static void RegisterParryListener()
        {
            DamagePipeline.OnParry += (defender, attacker, hit) =>
            {
                if (!ModConfig.ModEnabled.Value || !ModConfig.SwordRiposteEnabled.Value) return;
                if (defender is not Humanoid humanoid) return;
                var weapon = humanoid.GetCurrentWeapon();
                if (weapon?.m_shared?.m_skillType == Skills.SkillType.Swords)
                {
                    WeaponSecondaryStateManager.OpenRiposteWindow(humanoid, ModConfig.SwordRiposteWindowSeconds.Value);
                }
            };
        }

        private static void RegisterShieldPoiseProvider()
        {
            StaggerManager.ShieldPoiseMultiplierProvider = (blocker, isParry) =>
            {
                if (!ModConfig.ModEnabled.Value || !ModConfig.ShieldOverhaulEnabled.Value)
                    return null;

                if (!ModConfig.ShieldPoiseRetaliationEnabled.Value)
                    return 0f;

                if (isParry)
                {
                    return ModConfig.ShieldParryPoiseMultiplier.Value;
                }
                return ModConfig.ShieldBlockPoiseRatio.Value;
            };
        }

        private static void RegisterDamageHandlers()
        {
            // 1. Mace Secondary Stagger Executioner: 4.0x multiplier against staggered enemies (1.5x * 4.0x = 6.0x total)
            DamagePipeline.RegisterHandler(DamagePhase.AttackerModifiers, priority: 95, ctx =>
            {
                if (ctx.IsPreview) return;
                if (!ModConfig.ModEnabled.Value || !ModConfig.ClubOverhaulEnabled.Value) return;
                if (ctx.Target == null || !ctx.Target.IsStaggering()) return;
                if (!WeaponAttackRegistry.TryGetHitAttack(ctx.Hit, out var atkInfo) || atkInfo == null) return;
                if (atkInfo.StepKey != "secondary") return;
                if (atkInfo.Weapon?.m_shared == null) return;
                if (atkInfo.Weapon.m_shared.m_skillType != Skills.SkillType.Clubs) return;
                if (atkInfo.Weapon.m_shared.m_itemType != ItemDrop.ItemData.ItemType.OneHandedWeapon) return;

                float mult = ModConfig.ClubSecondaryStaggerDamageMultiplier.Value;
                if (mult > 1.001f)
                {
                    ctx.AddMultiplier(mult, $"Mace Stagger Executioner ({mult:F1}x)");
                }
            });

            // 2. Polearm (Atgeir) Secondary Spin Knockback & Stagger Rebalance
            DamagePipeline.RegisterHandler(DamagePhase.AttackerModifiers, priority: 80, ctx =>
            {
                if (ctx.IsPreview) return;
                if (!ModConfig.ModEnabled.Value || !ModConfig.PolearmOverhaulEnabled.Value) return;
                if (!WeaponAttackRegistry.TryGetHitAttack(ctx.Hit, out var atkInfo) || atkInfo == null) return;
                if (atkInfo.StepKey != "secondary") return;
                if (atkInfo.Weapon?.m_shared == null) return;
                if (atkInfo.Weapon.m_shared.m_skillType != Skills.SkillType.Polearms) return;

                // Neutralize native 6x stagger multiplier to 1.0x (standard poise damage)
                ctx.Hit.m_staggerMultiplier = 1.0f;

                // Scale push force dynamically using PolearmSecondaryKnockbackMultiplier
                // Vanilla secondary spin force multiplier is 5.0x (base attackForce * 5.0)
                float baseForce = atkInfo.Weapon.m_shared.m_attackForce * 5.0f;
                float mult = ModConfig.PolearmSecondaryKnockbackMultiplier.Value;
                if (mult > 0f)
                {
                    ctx.Hit.m_pushForce = baseForce * mult;
                }

                // Ensure horizontal direction validity so knockback doesn't zero out if hit point is directly above/below
                var horizontalDir = new Vector3(ctx.Hit.m_dir.x, 0f, ctx.Hit.m_dir.z);
                if (horizontalDir.sqrMagnitude < 0.001f && ctx.Attacker != null && ctx.Target != null)
                {
                    horizontalDir = ctx.Target.transform.position - ctx.Attacker.transform.position;
                    horizontalDir.y = 0f;
                    if (horizontalDir.sqrMagnitude > 0.001f)
                    {
                        ctx.Hit.m_dir = horizontalDir.normalized;
                    }
                    else
                    {
                        ctx.Hit.m_dir = ctx.Attacker.transform.forward;
                    }
                }
            });

            // 3. 1H Axe Secondary Overhead Chop Bonus against Felled Trees
            DamagePipeline.RegisterHandler(DamagePhase.AttackerModifiers, priority: 85, ctx =>
            {
                if (ctx.IsPreview) return;
                if (!ModConfig.ModEnabled.Value || !ModConfig.AxeOverhaulEnabled.Value) return;
                if (!EnvironmentalTargetHelper.IsFelledTree(ctx)) return;
                if (!WeaponAttackRegistry.TryGetHitAttack(ctx.Hit, out var atkInfo) || atkInfo == null) return;
                if (atkInfo.StepKey != "secondary") return;
                if (atkInfo.Weapon?.m_shared == null) return;
                if (atkInfo.Weapon.m_shared.m_skillType != Skills.SkillType.Axes) return;
                if (atkInfo.Weapon.m_shared.m_itemType != ItemDrop.ItemData.ItemType.OneHandedWeapon) return;

                float mult = ModConfig.AxeSecondaryLogChopMultiplier.Value;
                if (mult > 1.001f)
                {
                    ctx.AddMultiplier(mult, $"Axe Log Splitter ({mult:F1}x)", DamageType.Chop);
                }
            });

            // 4. Sword Riposte Counter-Thrust: +35% Pierce damage after parry
            DamagePipeline.RegisterHandler(DamagePhase.AttackerModifiers, priority: 90, ctx =>
            {
                if (ctx.IsPreview) return;
                if (!ModConfig.ModEnabled.Value || !ModConfig.SwordRiposteEnabled.Value) return;
                if (ctx.Attacker is not Humanoid humanoid) return;
                if (!WeaponAttackRegistry.TryGetHitAttack(ctx.Hit, out var atkInfo) || atkInfo == null) return;
                if (atkInfo.StepKey != "secondary") return;
                if (atkInfo.Weapon?.m_shared == null) return;
                if (atkInfo.Weapon.m_shared.m_skillType != Skills.SkillType.Swords) return;

                var currentAttack = HumanoidAttackHelper.GetCurrentAttack(humanoid);
                if (WeaponSecondaryStateManager.IsActiveRiposteAttack(humanoid, currentAttack))
                {
                    float mult = ModConfig.SwordRiposteDamageMultiplier.Value;
                    if (mult > 1.001f)
                    {
                        ctx.AddMultiplier(mult, $"Sword Riposte (+{Mathf.RoundToInt((mult - 1f) * 100f)}% Pierce)", DamageType.Pierce);
                    }
                }
            });

            // 5. Battleaxe Hook & Drag: Invert pushback to pull target 1.5m - 2.0m closer
            DamagePipeline.RegisterHandler(DamagePhase.AttackerModifiers, priority: 82, ctx =>
            {
                if (ctx.IsPreview) return;
                if (!ModConfig.ModEnabled.Value || !ModConfig.BattleaxeHookDragEnabled.Value) return;
                if (ctx.Target == null || ctx.Attacker == null) return;
                if (!WeaponAttackRegistry.TryGetHitAttack(ctx.Hit, out var atkInfo) || atkInfo == null) return;
                if (atkInfo.StepKey != "secondary") return;
                if (atkInfo.Weapon?.m_shared == null) return;
                if (atkInfo.Weapon.m_shared.m_skillType != Skills.SkillType.Axes) return;
                if (atkInfo.Weapon.m_shared.m_itemType != ItemDrop.ItemData.ItemType.TwoHandedWeapon) return;

                Vector3 pullDir = ctx.Attacker.transform.position - ctx.Target.transform.position;
                pullDir.y = 0f;
                if (pullDir.sqrMagnitude > 0.001f)
                {
                    ctx.Hit.m_dir = pullDir.normalized;
                }
                else
                {
                    ctx.Hit.m_dir = -ctx.Attacker.GetLookDir();
                    ctx.Hit.m_dir.y = 0f;
                    ctx.Hit.m_dir.Normalize();
                }
                ctx.Hit.m_pushForce = 75.0f; // Calibrated for ~1.5m - 2.0m pull displacement

                ctx.Trace?.RecordStep(DamagePhase.AttackerModifiers, "Battleaxe Hook & Drag",
                    $"Inverted pushback direction towards attacker (push force: {ctx.Hit.m_pushForce:F1})", ctx.Hit.m_pushForce);
            });

            // 6. Battleaxe Hook & Drag: Apply 35% slow for 1.5s
            DamagePipeline.RegisterHandler(DamagePhase.PostHitProcs, priority: 82, ctx =>
            {
                if (ctx.IsPreview || ctx.IsCancelled || ctx.IsKillingBlow) return;
                if (!ModConfig.ModEnabled.Value || !ModConfig.BattleaxeHookDragEnabled.Value) return;
                if (ctx.Target == null || ctx.Attacker == null) return;
                if (!WeaponAttackRegistry.TryGetHitAttack(ctx.Hit, out var atkInfo) || atkInfo == null) return;
                if (atkInfo.StepKey != "secondary") return;
                if (atkInfo.Weapon?.m_shared == null) return;
                if (atkInfo.Weapon.m_shared.m_skillType != Skills.SkillType.Axes) return;
                if (atkInfo.Weapon.m_shared.m_itemType != ItemDrop.ItemData.ItemType.TwoHandedWeapon) return;

                VikingLib.StatusEffects.StatusEffectRegistry.ApplySlice(ctx.Target, VikingLib.StatusEffects.CanonicalStatusEffects.CrippleId, 0.54f, duration: 1.5f, source: ctx.Attacker);

                ctx.Trace?.RecordStep(DamagePhase.PostHitProcs, "Battleaxe Hook & Drag",
                    "Applied 35% Cripple slow for 1.5s", 0.54f);
            });
        }

        private static void RegisterTooltipProviders()
        {
            TooltipEngine.RegisterLineProvider((item, player) =>
            {
                if (item?.m_shared == null || !ModConfig.ModEnabled.Value) return null;

                if (ModConfig.ClubOverhaulEnabled.Value &&
                    item.m_shared.m_skillType == Skills.SkillType.Clubs &&
                    item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.OneHandedWeapon &&
                    item.HaveSecondaryAttack())
                {
                    float staggerMult = ModConfig.ClubSecondaryStaggerDamageMultiplier.Value;
                    if (staggerMult > 1.001f)
                    {
                        return new[] { $"• Stagger damage (Secondary Attack): <color=#EAA858>{staggerMult:0.#}x</color>" };
                    }
                }

                if (ModConfig.AxeOverhaulEnabled.Value &&
                    item.m_shared.m_skillType == Skills.SkillType.Axes &&
                    item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.OneHandedWeapon &&
                    item.HaveSecondaryAttack())
                {
                    float logMult = ModConfig.AxeSecondaryLogChopMultiplier.Value;
                    if (logMult > 1.001f)
                    {
                        return new[] { $"• Log Splitter (Secondary Chop): <color=#EAA858>{logMult:0.#}x</color> vs fallen logs" };
                    }
                }

                if (ModConfig.SwordRiposteEnabled.Value &&
                    item.m_shared.m_skillType == Skills.SkillType.Swords &&
                    item.HaveSecondaryAttack())
                {
                    float dmgPct = Mathf.RoundToInt((ModConfig.SwordRiposteDamageMultiplier.Value - 1f) * 100f);
                    float spdPct = Mathf.RoundToInt((ModConfig.SwordRiposteSpeedMultiplier.Value - 1f) * 100f);
                    return new[] { $"• Riposte (Secondary): <color=#EAA858>+{dmgPct}%</color> Pierce damage & <color=#EAA858>+{spdPct}%</color> speed after parry" };
                }

                if (ModConfig.BattleaxeHookDragEnabled.Value &&
                    item.m_shared.m_skillType == Skills.SkillType.Axes &&
                    item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.TwoHandedWeapon &&
                    item.HaveSecondaryAttack())
                {
                    return new[] { "• Hook & Drag (Secondary): <color=#EAA858>Pulls targets closer</color>" };
                }

                if (ModConfig.SledgeSecondaryEnabled.Value &&
                    item.m_shared.m_skillType == Skills.SkillType.Clubs &&
                    item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.TwoHandedWeapon &&
                    item.HaveSecondaryAttack())
                {
                    float ratio = ModConfig.SledgeSecondaryDamageRatio.Value;
                    return new[] { $"• Haft Jab (Secondary): <color=#EAA858>{ratio:0.#}x</color> fast blunt interrupt" };
                }

                if (ModConfig.FistOverhaulEnabled.Value &&
                    item.m_shared.m_skillType == Skills.SkillType.Unarmed)
                {
                    var lines = new List<string>();
                    float speedMult = ModConfig.FistPrimaryAttackSpeedMultiplier.Value;
                    if (Mathf.Abs(speedMult - 1.0f) > 0.01f)
                    {
                        lines.Add($"• Attack Speed: <color=#EAA858>+{Mathf.RoundToInt((speedMult - 1f) * 100f)}%</color>");
                    }
                    if (ModConfig.ClawEnablePounceFollowup.Value && WeaponSecondaryStateManager.IsEquippedFistWeapon(item))
                    {
                        lines.Add("• Pounce Chain (Secondary): <color=#EAA858>Kick chains into lunging slash leap</color>");
                    }
                    if (lines.Count > 0) return lines.ToArray();
                }

                return null;
            }, priority: 110);
        }
    }
}
