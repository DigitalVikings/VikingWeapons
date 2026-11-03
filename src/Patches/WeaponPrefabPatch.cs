using HarmonyLib;
using UnityEngine;
using VikingWeapons.Configuration;

namespace VikingWeapons.Patches
{
    /// <summary>
    /// Patches ObjectDB to update registered weapon prefabs with custom animations and stagger tunings.
    /// Operates exclusively on registered prefab templates in ObjectDB (Rule 1).
    /// </summary>
    [HarmonyPatch]
    public static class WeaponPrefabPatch
    {
        [HarmonyPatch(typeof(ObjectDB), "Awake")]
        [HarmonyPostfix]
        public static void PostfixObjectDBAwake(ObjectDB __instance)
        {
            ApplyPrefabModifications(__instance);
        }

        [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.CopyOtherDB))]
        [HarmonyPostfix]
        public static void PostfixObjectDBCopyOtherDB(ObjectDB __instance)
        {
            ApplyPrefabModifications(__instance);
        }

        public static void ApplyPrefabModifications(ObjectDB? db)
        {
            if (!ModConfig.ModEnabled.Value || db == null || db.m_items == null || db.m_items.Count == 0) return;

            foreach (var go in db.m_items)
            {
                if (go == null) continue;
                var itemDrop = go.GetComponent<ItemDrop>();
                if (itemDrop?.m_itemData?.m_shared == null) continue;

                var shared = itemDrop.m_itemData.m_shared;

                // 1. Spear Primary Animation & Reach Calibration
                if (ModConfig.SpearOverhaulEnabled.Value && shared.m_skillType == Skills.SkillType.Spears &&
                    shared.m_itemType == ItemDrop.ItemData.ItemType.OneHandedWeapon)
                {
                    if (shared.m_attack != null)
                    {
                        string desiredAnim = ModConfig.SpearPrimaryAnimation.Value;
                        if (!string.IsNullOrEmpty(desiredAnim))
                        {
                            shared.m_attack.m_attackAnimation = desiredAnim;
                        }

                        if (ModConfig.SpearPrimaryReach.Value > 0f)
                        {
                            shared.m_attack.m_attackRange = ModConfig.SpearPrimaryReach.Value;
                        }

                        if (ModConfig.SpearPrimaryHeight.Value > 0f)
                        {
                            shared.m_attack.m_attackHeight = ModConfig.SpearPrimaryHeight.Value;
                        }
                    }
                }

                // 2. Polearm (Atgeir) Secondary Knockback & Stagger
                if (ModConfig.PolearmOverhaulEnabled.Value && shared.m_skillType == Skills.SkillType.Polearms)
                {
                    if (shared.m_secondaryAttack != null)
                    {
                        shared.m_secondaryAttack.m_staggerMultiplier = 1.0f; // Neutral stagger multiplier (atgeir secondary relies on knockback crowd control)
                        // Vanilla secondary has 5.0x forceMultiplier; scale relative to baseline vanilla spin
                        shared.m_secondaryAttack.m_forceMultiplier = 5.0f * ModConfig.PolearmSecondaryKnockbackMultiplier.Value;
                    }
                }

                // 3. Club / Mace Secondary Stagger Multiplier
                if (ModConfig.ClubOverhaulEnabled.Value && shared.m_skillType == Skills.SkillType.Clubs &&
                    shared.m_itemType == ItemDrop.ItemData.ItemType.OneHandedWeapon)
                {
                    if (shared.m_secondaryAttack != null)
                    {
                        shared.m_secondaryAttack.m_staggerMultiplier = ModConfig.ClubSecondaryStaggerMultiplier.Value;
                    }
                }

                // 4. Sledgehammer Secondary Attack (Haft Jab)
                if (ModConfig.SledgeSecondaryEnabled.Value && shared.m_skillType == Skills.SkillType.Clubs &&
                    shared.m_itemType == ItemDrop.ItemData.ItemType.TwoHandedWeapon)
                {
                    if (shared.m_secondaryAttack == null)
                    {
                        shared.m_secondaryAttack = new Attack();
                    }
                    shared.m_secondaryAttack.m_attackAnimation = "battleaxe_secondary";
                    shared.m_secondaryAttack.m_attackType = Attack.AttackType.Horizontal;
                    shared.m_secondaryAttack.m_hitTerrain = true;
                    shared.m_secondaryAttack.m_attackStamina = 12f;
                    shared.m_secondaryAttack.m_speedFactor = 0.2f;
                    shared.m_secondaryAttack.m_speedFactorRotation = 0.2f;
                    shared.m_secondaryAttack.m_damageMultiplier = ModConfig.SledgeSecondaryDamageRatio.Value;
                    shared.m_secondaryAttack.m_forceMultiplier = 2.0f;
                    shared.m_secondaryAttack.m_staggerMultiplier = 3.0f;
                    shared.m_secondaryAttack.m_attackRange = 2.5f;
                    shared.m_secondaryAttack.m_attackHeight = 1.0f;
                    shared.m_secondaryAttack.m_attackAngle = 30f;
                    shared.m_secondaryAttack.m_attackRayWidth = 0.5f;
                    shared.m_secondaryAttack.m_lowerDamagePerHit = true;
                    shared.m_secondaryAttack.m_multiHit = true;
                }

                // 5. Tower Shield Movement Speed Penalty
                if (ModConfig.ShieldOverhaulEnabled.Value && shared.m_itemType == ItemDrop.ItemData.ItemType.Shield &&
                    shared.m_timedBlockBonus <= 1.01f)
                {
                    shared.m_movementModifier = ModConfig.TowerShieldMovementModifier.Value;
                }
            }
        }
    }
}
