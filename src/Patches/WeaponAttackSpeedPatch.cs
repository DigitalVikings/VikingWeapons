using HarmonyLib;
using UnityEngine;
using VikingLib.Combat.Attacks;
using VikingWeapons.Combat;
using VikingWeapons.Configuration;

namespace VikingWeapons.Patches
{
    /// <summary>
    /// Dynamically scales attack animation playback speed for specific weapon steps
    /// (e.g. faster Axe & Club secondary attacks, sword speed compensation, and snappy spear pokes).
    /// Intercepts both Attack.Start and CharacterAnimEvent.Speed to prevent embedded animation
    /// clip speed events (such as sword_secondary's slow-motion 0.2x curve) from overriding speed.
    /// Also manages 2-stage secondary chains (claw kick -> pounce) and riposte execution.
    /// </summary>
    [HarmonyPatch]
    public static class WeaponAttackSpeedPatch
    {
        private static readonly AccessTools.FieldRef<ZSyncAnimation, Animator> AnimatorRef =
            AccessTools.FieldRefAccess<ZSyncAnimation, Animator>("m_animator");

        private static readonly AccessTools.FieldRef<CharacterAnimEvent, Character> CharacterAnimRef =
            AccessTools.FieldRefAccess<CharacterAnimEvent, Character>("m_character");

        [HarmonyPatch(typeof(Attack), nameof(Attack.Start))]
        [HarmonyPrefix]
        public static void PrefixAttackStart(Attack __instance, Humanoid character, ItemDrop.ItemData weapon)
        {
            if (!ModConfig.ModEnabled.Value || character == null || weapon?.m_shared == null) return;

            bool isSecondary = weapon.m_shared.m_secondaryAttack != null &&
                               __instance.m_attackAnimation == weapon.m_shared.m_secondaryAttack.m_attackAnimation;

            if (isSecondary)
            {
                // 1. Claw Kick -> Pounce Chain (Exclusive to actual equipped fist/claw weapons, not bare unarmed)
                if (weapon.m_shared.m_skillType == Skills.SkillType.Unarmed &&
                    ModConfig.FistOverhaulEnabled.Value &&
                    ModConfig.ClawEnablePounceFollowup.Value &&
                    WeaponSecondaryStateManager.IsEquippedFistWeapon(weapon))
                {
                    if (WeaponSecondaryStateManager.IsPounceEligible(character))
                    {
                        WeaponSecondaryStateManager.ConsumePounce(character);

                        __instance.m_attackAnimation = "knife_secondary";
                        __instance.m_attackRange = 2.0f;
                        __instance.m_attackHeight = 0.5f;
                        __instance.m_attackAngle = 45f;
                        __instance.m_attackRayWidth = 0.3f;
                        __instance.m_attackStamina = 16f;
                        __instance.m_damageMultiplier = ModConfig.FistPounceDamageMultiplier.Value;
                        __instance.m_forceMultiplier = 4.0f;
                        __instance.m_staggerMultiplier = ModConfig.FistPounceStaggerMultiplier.Value;
                        __instance.m_speedFactor = 0.2f;
                        __instance.m_speedFactorRotation = 0.2f;
                    }
                    else
                    {
                        WeaponSecondaryStateManager.RecordKick(character);
                    }
                }
                // 2. Sword Riposte
                else if (weapon.m_shared.m_skillType == Skills.SkillType.Swords && ModConfig.SwordOverhaulEnabled.Value && ModConfig.SwordRiposteEnabled.Value)
                {
                    if (WeaponSecondaryStateManager.IsRiposteEligible(character))
                    {
                        WeaponSecondaryStateManager.ConsumeRiposte(character, __instance);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(Attack), nameof(Attack.Start))]
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Low)] // Executes after VikingLib baseline stat scaling
        public static void PostfixAttackStart(Attack __instance, bool __result, Humanoid character, ZSyncAnimation zanim)
        {
            if (!ModConfig.ModEnabled.Value || !__result || character == null || zanim == null) return;

            var weapon = __instance.GetWeapon() ?? character.GetCurrentWeapon();
            if (weapon?.m_shared == null) return;

            bool isSecondary = (weapon.m_shared.m_secondaryAttack != null &&
                                __instance.m_attackAnimation == weapon.m_shared.m_secondaryAttack.m_attackAnimation) ||
                               (__instance.m_attackAnimation == "knife_secondary" && weapon.m_shared.m_skillType == Skills.SkillType.Unarmed);

            if (isSecondary)
            {
                if (weapon.m_shared.m_skillType == Skills.SkillType.Axes && ModConfig.AxeSecondarySpeedEnabled.Value)
                {
                    MultiplyAnimSpeed(zanim, ModConfig.AxeSecondarySpeedMultiplier.Value);
                }
                else if (weapon.m_shared.m_skillType == Skills.SkillType.Clubs)
                {
                    if (weapon.m_shared.m_itemType == ItemDrop.ItemData.ItemType.TwoHandedWeapon && ModConfig.SledgeSecondaryEnabled.Value)
                    {
                        MultiplyAnimSpeed(zanim, 1.4f);
                    }
                    else if (ModConfig.ClubSecondarySpeedEnabled.Value)
                    {
                        MultiplyAnimSpeed(zanim, ModConfig.ClubSecondarySpeedMultiplier.Value);
                    }
                }
                else if (weapon.m_shared.m_skillType == Skills.SkillType.Swords && ModConfig.SwordRiposteEnabled.Value)
                {
                    if (WeaponSecondaryStateManager.IsActiveRiposteAttack(character, __instance))
                    {
                        MultiplyAnimSpeed(zanim, ModConfig.SwordRiposteSpeedMultiplier.Value);
                    }
                }
                else if (weapon.m_shared.m_skillType == Skills.SkillType.Unarmed && ModConfig.FistOverhaulEnabled.Value)
                {
                    MultiplyAnimSpeed(zanim, ModConfig.FistSecondaryAttackSpeedMultiplier.Value);
                }
            }
            else
            {
                if (weapon.m_shared.m_skillType == Skills.SkillType.Swords && ModConfig.SwordOverhaulEnabled.Value)
                {
                    MultiplyAnimSpeed(zanim, ModConfig.SwordAttackSpeedMultiplier.Value);
                }
                else if (weapon.m_shared.m_skillType == Skills.SkillType.Spears && ModConfig.SpearOverhaulEnabled.Value)
                {
                    if (ModConfig.SpearPrimaryAnimation.Value == "sword_secondary" && ModConfig.SpearPokeSpeedMultiplier.Value > 0f)
                    {
                        MultiplyAnimSpeed(zanim, ModConfig.SpearPokeSpeedMultiplier.Value);
                    }
                }
                else if (weapon.m_shared.m_skillType == Skills.SkillType.Unarmed && ModConfig.FistOverhaulEnabled.Value)
                {
                    MultiplyAnimSpeed(zanim, ModConfig.FistPrimaryAttackSpeedMultiplier.Value);
                }
            }
        }

        [HarmonyPatch(typeof(CharacterAnimEvent), nameof(CharacterAnimEvent.Speed))]
        [HarmonyPrefix]
        public static void PrefixCharacterAnimEventSpeed(CharacterAnimEvent __instance, ref float speedScale)
        {
            if (!ModConfig.ModEnabled.Value || __instance == null) return;
            var character = CharacterAnimRef(__instance);
            var humanoid = character as Humanoid;
            if (humanoid == null) return;

            var weapon = humanoid.GetCurrentWeapon();
            if (weapon?.m_shared == null) return;

            var currentAttack = HumanoidAttackHelper.GetCurrentAttack(humanoid);

            // 1. Spear Primary Attack (sword_secondary animation)
            if (weapon.m_shared.m_skillType == Skills.SkillType.Spears && ModConfig.SpearOverhaulEnabled.Value)
            {
                string currentAnim = currentAttack?.m_attackAnimation ?? weapon.m_shared.m_attack?.m_attackAnimation ?? "";
                if (currentAnim == "sword_secondary")
                {
                    // In Sword-Attack-R4, vanilla events are Speed(0.2) [windup], Speed(0.6) [thrust], Speed(0.2) [recovery].
                    // Those 0.2 values make the sword lunge take 1.75s!
                    // For a fast, snappy spear poke, map:
                    // <= 0.25f (windup/recovery) -> 1.0f
                    // > 0.25f (thrust forward) -> 1.5f
                    float baseSpeed = speedScale <= 0.25f ? 1.0f : 1.5f;
                    speedScale = baseSpeed * ModConfig.SpearPokeSpeedMultiplier.Value;
                    return;
                }
            }

            // 2. Axe Secondary Attack
            if (weapon.m_shared.m_skillType == Skills.SkillType.Axes && ModConfig.AxeSecondarySpeedEnabled.Value)
            {
                string currentAnim = currentAttack?.m_attackAnimation ?? weapon.m_shared.m_secondaryAttack?.m_attackAnimation ?? "";
                if (currentAnim == "axe_secondary")
                {
                    speedScale *= ModConfig.AxeSecondarySpeedMultiplier.Value;
                    return;
                }
            }

            // 3. Club / Sledge Secondary Attack
            if (weapon.m_shared.m_skillType == Skills.SkillType.Clubs)
            {
                if (weapon.m_shared.m_itemType == ItemDrop.ItemData.ItemType.TwoHandedWeapon && ModConfig.SledgeSecondaryEnabled.Value)
                {
                    bool isSecondary = HumanoidAttackHelper.IsCurrentAttackSecondary(humanoid);
                    if (isSecondary)
                    {
                        speedScale *= 1.4f;
                        return;
                    }
                }
                else if (ModConfig.ClubSecondarySpeedEnabled.Value)
                {
                    string currentAnim = currentAttack?.m_attackAnimation ?? weapon.m_shared.m_secondaryAttack?.m_attackAnimation ?? "";
                    if (currentAnim == "club_secondary")
                    {
                        speedScale *= ModConfig.ClubSecondarySpeedMultiplier.Value;
                        return;
                    }
                }
            }

            // 4. Sword Speed & Riposte
            if (weapon.m_shared.m_skillType == Skills.SkillType.Swords && ModConfig.SwordOverhaulEnabled.Value)
            {
                bool isSecondary = HumanoidAttackHelper.IsCurrentAttackSecondary(humanoid);
                if (isSecondary && ModConfig.SwordRiposteEnabled.Value &&
                    WeaponSecondaryStateManager.IsActiveRiposteAttack(humanoid, currentAttack))
                {
                    speedScale *= ModConfig.SwordRiposteSpeedMultiplier.Value;
                }
                else
                {
                    speedScale *= ModConfig.SwordAttackSpeedMultiplier.Value;
                }
                return;
            }

            // 5. Fist / Claws / Unarmed
            if (weapon.m_shared.m_skillType == Skills.SkillType.Unarmed && ModConfig.FistOverhaulEnabled.Value)
            {
                bool isSecondary = HumanoidAttackHelper.IsCurrentAttackSecondary(humanoid);
                float mult = isSecondary
                    ? ModConfig.FistSecondaryAttackSpeedMultiplier.Value
                    : ModConfig.FistPrimaryAttackSpeedMultiplier.Value;

                if (Mathf.Abs(mult - 1.0f) > 0.001f)
                {
                    speedScale *= mult;
                }
                return;
            }
        }

        [HarmonyPatch(typeof(Attack), nameof(Attack.Stop))]
        [HarmonyPostfix]
        public static void PostfixAttackStop(Attack __instance)
        {
            WeaponSecondaryStateManager.ClearRiposteAttack(__instance);
        }

        private static void MultiplyAnimSpeed(ZSyncAnimation zanim, float factor)
        {
            if (zanim == null || Mathf.Approximately(factor, 1.0f)) return;
            var animator = AnimatorRef(zanim);
            if (animator == null) return;
            float currentSpeed = animator.speed;
            zanim.SetSpeed(currentSpeed * factor);
        }
    }
}
