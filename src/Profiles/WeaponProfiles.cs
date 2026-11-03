using VikingLib.Combat;
using VikingLib.Combat.Attacks;
using VikingLib.StatusEffects;
using VikingWeapons.Configuration;

namespace VikingWeapons.Profiles
{
    public static class WeaponProfiles
    {
        public static void RegisterAll()
        {
            if (!ModConfig.ModEnabled.Value) return;

            // 1. Swords Overhaul: 25% cleave, +10% damage, Pierce secondary
            if (ModConfig.SwordOverhaulEnabled.Value)
            {
                var swordProfile = new WeaponAttackProfile();
                float cleave = ModConfig.SwordPrimaryCleave.Value;
                swordProfile.AddStep("primary_1", ModConfig.SwordDamageMultiplier.Value, cleave);
                swordProfile.AddStep("primary_2", ModConfig.SwordDamageMultiplier.Value, cleave);
                swordProfile.AddStep("primary_3", ModConfig.SwordFinisherMultiplier.Value, cleave);

                float secCleave = ModConfig.SwordSecondaryCleave.Value;
                var swordSec = new AttackStepModifiers(defaultMultiplier: ModConfig.SwordSecondaryDamageMultiplier.Value, cleave: secCleave);
                if (ModConfig.SwordSecondaryPierce.Value)
                {
                    swordSec.OverrideDamageType = DamageType.Pierce;
                }
                if (ModConfig.SwordRiposteEnabled.Value)
                {
                    swordSec.TraitLabel = "Riposte";
                    swordSec.TraitValue = $"+{UnityEngine.Mathf.RoundToInt((ModConfig.SwordRiposteDamageMultiplier.Value - 1f) * 100f)}% Pierce";
                }
                swordProfile.Steps["secondary"] = swordSec;
                WeaponAttackRegistry.Register("category_sword", swordProfile);
            }

            // 2. Battleaxes Overhaul: 40% cleave, +10% damage, Blunt secondary poke
            if (ModConfig.BattleaxeOverhaulEnabled.Value)
            {
                var battleaxeProfile = new WeaponAttackProfile();
                float cleave = ModConfig.BattleaxePrimaryCleave.Value;
                battleaxeProfile.AddStep("primary_1", ModConfig.BattleaxeDamageMultiplier.Value, cleave);
                battleaxeProfile.AddStep("primary_2", ModConfig.BattleaxeDamageMultiplier.Value, cleave);
                battleaxeProfile.AddStep("primary_3", ModConfig.BattleaxeFinisherMultiplier.Value, cleave);

                var battleaxeSec = new AttackStepModifiers(defaultMultiplier: ModConfig.BattleaxeSecondaryDamageMultiplier.Value, cleave: 0.375f);
                if (ModConfig.BattleaxeSecondaryDamageTypeBlunt.Value)
                {
                    battleaxeSec.OverrideDamageType = DamageType.Blunt;
                }
                if (ModConfig.BattleaxeHookDragEnabled.Value)
                {
                    battleaxeSec.TraitLabel = "Hook & Drag";
                    battleaxeSec.TraitValue = "Pulls target";
                }
                battleaxeProfile.Steps["secondary"] = battleaxeSec;
                WeaponAttackRegistry.Register("category_battleaxe", battleaxeProfile);
            }

            // 3. Polearms (Atgeirs) Overhaul: 40% cleave on spin, Slash damage conversion
            if (ModConfig.PolearmOverhaulEnabled.Value)
            {
                var atgeirProfile = new WeaponAttackProfile();
                atgeirProfile.AddStep("primary_1", 1.0f, 0.375f);
                atgeirProfile.AddStep("primary_2", 1.0f, 0.375f);
                atgeirProfile.AddStep("primary_3", 2.0f, 0.375f);

                var atgeirSec = new AttackStepModifiers(defaultMultiplier: ModConfig.PolearmSecondaryDamageMultiplier.Value, cleave: ModConfig.PolearmSecondaryCleave.Value);
                if (ModConfig.PolearmSecondarySlashDamage.Value)
                {
                    atgeirSec.OverrideDamageType = DamageType.Slash;
                }
                atgeirProfile.Steps["secondary"] = atgeirSec;
                WeaponAttackRegistry.Register("category_atgeir", atgeirProfile);
            }

            // 4. Spears Overhaul: Thrown spear inflicts Cripple / Hamstring
            if (ModConfig.SpearOverhaulEnabled.Value)
            {
                var spearProfile = new WeaponAttackProfile();
                spearProfile.AddStep("primary_1", 1.0f, 0.375f);

                var spearSec = new AttackStepModifiers(defaultMultiplier: 1.5f, cleave: 0f);
                if (ModConfig.SpearSecondaryHamstringEnabled.Value)
                {
                    spearSec.OnHitStatusEffect = CanonicalStatusEffects.CrippleId;
                    spearSec.StatusEffectDuration = ModConfig.SpearSecondaryHamstringDuration.Value;
                    spearSec.StatusEffectValue = ModConfig.SpearSecondaryHamstringPotency.Value;
                }
                spearProfile.Steps["secondary"] = spearSec;
                WeaponAttackRegistry.Register("category_spear", spearProfile);
            }

            // 5. Knives Overhaul: Slash on primary_1 & 2, Pierce on primary_3 & secondary
            if (ModConfig.KnifeOverhaulEnabled.Value)
            {
                var knifeProfile = new WeaponAttackProfile();
                float cleave = ModConfig.KnifePrimaryCleave.Value;

                var p1 = new AttackStepModifiers(defaultMultiplier: ModConfig.KnifeDamageMultiplier.Value, cleave: cleave);
                if (ModConfig.KnifePrimarySlashDamage.Value)
                {
                    p1.OverrideDamageType = DamageType.Slash;
                }
                knifeProfile.Steps["primary_1"] = p1;

                var p2 = new AttackStepModifiers(defaultMultiplier: ModConfig.KnifeDamageMultiplier.Value, cleave: cleave);
                if (ModConfig.KnifePrimarySlashDamage.Value)
                {
                    p2.OverrideDamageType = DamageType.Slash;
                }
                knifeProfile.Steps["primary_2"] = p2;

                var p3 = new AttackStepModifiers(defaultMultiplier: ModConfig.KnifeFinisherMultiplier.Value, cleave: cleave);
                if (ModConfig.KnifeFinisherPierceDamage.Value)
                {
                    p3.OverrideDamageType = DamageType.Pierce;
                }
                knifeProfile.Steps["primary_3"] = p3;

                float secCleave = ModConfig.KnifeSecondaryCleave.Value;
                var knifeSec = new AttackStepModifiers(defaultMultiplier: ModConfig.KnifeSecondaryDamageMultiplier.Value, cleave: secCleave);
                if (ModConfig.KnifeSecondaryPierceDamage.Value)
                {
                    knifeSec.OverrideDamageType = DamageType.Pierce;
                }
                knifeProfile.Steps["secondary"] = knifeSec;

                WeaponAttackRegistry.Register("category_knife", knifeProfile);
            }

            // 6. Fists & Claws Overhaul: 2-hit combo (no finisher), Blunt secondary kick
            if (ModConfig.FistOverhaulEnabled.Value)
            {
                // Base unarmed profile (bare fists / PlayerUnarmed): kick only, never chains into pounce
                var baseUnarmedProfile = new WeaponAttackProfile();
                float cleave = ModConfig.FistPrimaryCleave.Value;
                baseUnarmedProfile.AddStep("primary_1", ModConfig.FistDamageMultiplier.Value, cleave);
                baseUnarmedProfile.AddStep("primary_2", ModConfig.FistDamageMultiplier.Value, cleave);

                float secCleave = ModConfig.FistSecondaryCleave.Value;
                var baseKick = new AttackStepModifiers(defaultMultiplier: ModConfig.FistSecondaryDamageMultiplier.Value, cleave: secCleave);
                if (ModConfig.FistSecondaryBluntDamage.Value)
                {
                    baseKick.OverrideDamageType = DamageType.Blunt;
                }
                baseUnarmedProfile.Steps["secondary"] = baseKick;
                WeaponAttackRegistry.Register("category_unarmed", baseUnarmedProfile);
                WeaponAttackRegistry.Register("PlayerUnarmed", baseUnarmedProfile);
                WeaponAttackRegistry.Register("Unarmed", baseUnarmedProfile);

                // Equipped Fist & Claw weapon profile: includes secondary kick AND chained secondary_pounce leap
                var clawProfile = new WeaponAttackProfile();
                clawProfile.AddStep("primary_1", ModConfig.FistDamageMultiplier.Value, cleave);
                clawProfile.AddStep("primary_2", ModConfig.FistDamageMultiplier.Value, cleave);

                var clawKick = new AttackStepModifiers(defaultMultiplier: ModConfig.FistSecondaryDamageMultiplier.Value, cleave: secCleave);
                if (ModConfig.FistSecondaryBluntDamage.Value)
                {
                    clawKick.OverrideDamageType = DamageType.Blunt;
                }
                clawProfile.Steps["secondary"] = clawKick;

                if (ModConfig.ClawEnablePounceFollowup.Value)
                {
                    float pounceDmg = ModConfig.FistPounceDamageMultiplier.Value;
                    float pounceStag = ModConfig.FistPounceStaggerMultiplier.Value;
                    var pounceSec = new AttackStepModifiers(defaultMultiplier: pounceDmg, cleave: secCleave);
                    pounceSec.OverrideDamageType = DamageType.Slash;
                    pounceSec.StaggerMultiplier = pounceStag;
                    pounceSec.StaminaCost = 16f;
                    pounceSec.ForceMultiplier = 4.0f;
                    pounceSec.TraitLabel = "Pounce";
                    pounceSec.TraitValue = $"{pounceStag:0.#}x Stagger";
                    clawProfile.Steps["secondary_pounce"] = pounceSec;
                }

                WeaponAttackRegistry.Register("FistBjornClaw", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_bjorn", clawProfile);
                WeaponAttackRegistry.Register("FistBjornUndeadClaw", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_bjorn_undead", clawProfile);
                WeaponAttackRegistry.Register("FistFenrirClaw", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_fenris", clawProfile);
                WeaponAttackRegistry.Register("FistGold", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_gold", clawProfile);
                WeaponAttackRegistry.Register("FistGold_BloodLightning", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_gold_bloodlightning", clawProfile);
                WeaponAttackRegistry.Register("FistGold_FrostFire", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_frostfire_gold", clawProfile);
                WeaponAttackRegistry.Register("FistGoldUncooked", clawProfile);
                WeaponAttackRegistry.Register("$item_fistweapon_gold_uncooked", clawProfile);
            }

            // 7. Sledges Overhaul: 0.6x base secondary haft jab, fast blunt interrupt
            if (ModConfig.SledgeSecondaryEnabled.Value)
            {
                var sledgeProfile = new WeaponAttackProfile();
                sledgeProfile.AddStep("primary_1", 1.0f, 1.0f);

                var sledgeSec = new AttackStepModifiers(defaultMultiplier: ModConfig.SledgeSecondaryDamageRatio.Value, cleave: 0.375f);
                sledgeSec.OverrideDamageType = DamageType.Blunt;
                sledgeSec.TraitLabel = "Haft Jab";
                sledgeSec.TraitValue = $"{ModConfig.SledgeSecondaryDamageRatio.Value:0.#}x Blunt";
                sledgeProfile.Steps["secondary"] = sledgeSec;

                WeaponAttackRegistry.Register("category_sledge", sledgeProfile);
                WeaponAttackRegistry.Register("SledgeStagbreaker", sledgeProfile);
                WeaponAttackRegistry.Register("SledgeIron", sledgeProfile);
                WeaponAttackRegistry.Register("SledgeDemolisher", sledgeProfile);
            }

            // 7. Clubs / Maces Overhaul: 1.5x base secondary uppercut, 4.0x stagger executioner
            if (ModConfig.ClubOverhaulEnabled.Value)
            {
                var maceProfile = new WeaponAttackProfile();
                float cleave = ModConfig.ClubPrimaryCleave.Value;
                maceProfile.AddStep("primary_1", ModConfig.ClubDamageMultiplier.Value, cleave);
                maceProfile.AddStep("primary_2", ModConfig.ClubDamageMultiplier.Value, cleave);
                maceProfile.AddStep("primary_3", ModConfig.ClubFinisherMultiplier.Value, cleave);

                float secCleave = ModConfig.ClubSecondaryCleave.Value;
                var maceSec = new AttackStepModifiers(defaultMultiplier: ModConfig.ClubSecondaryDamageMultiplier.Value, cleave: secCleave);
                float staggerMult = ModConfig.ClubSecondaryStaggerDamageMultiplier.Value;
                if (staggerMult > 1.001f)
                {
                    maceSec.TraitLabel = "Stagger damage";
                    maceSec.TraitValue = $"{staggerMult:0.#}x";
                }
                maceProfile.Steps["secondary"] = maceSec;

                WeaponAttackRegistry.Register("category_mace", maceProfile);
            }

            // 8. 1H Axes Overhaul: 35% cleave on primary, 1.75x secondary uppercut
            if (ModConfig.AxeOverhaulEnabled.Value)
            {
                var axeProfile = new WeaponAttackProfile();
                float cleave = ModConfig.AxePrimaryCleave.Value;
                axeProfile.AddStep("primary_1", 1.0f, cleave);
                axeProfile.AddStep("primary_2", 1.0f, cleave);
                axeProfile.AddStep("primary_3", ModConfig.AxeFinisherMultiplier.Value, cleave);

                float secCleave = ModConfig.AxeSecondaryCleave.Value;
                var axeSec = new AttackStepModifiers(defaultMultiplier: ModConfig.AxeSecondaryDamageMultiplier.Value, cleave: secCleave);
                axeSec.OverrideDamageType = DamageType.Slash;
                float logMult = ModConfig.AxeSecondaryLogChopMultiplier.Value;
                if (logMult > 1.001f)
                {
                    axeSec.TraitLabel = "Log Splitter";
                    axeSec.TraitValue = $"{logMult:0.#}x Chop";
                }
                axeProfile.Steps["secondary"] = axeSec;

                WeaponAttackRegistry.Register("category_axe", axeProfile);
            }
        }
    }
}
