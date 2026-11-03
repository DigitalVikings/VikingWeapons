using System.Runtime.CompilerServices;
using UnityEngine;
using VikingLib.Combat.Attacks;

namespace VikingWeapons.Combat
{
    /// <summary>
    /// Manages transient state for weapon secondary mechanics:
    /// 1. Duelist Riposte window and active attack tracking for 1H Swords.
    /// 2. 2-Stage secondary kick-to-pounce combo chaining for Fist/Claw weapons.
    /// </summary>
    public static class WeaponSecondaryStateManager
    {
        // -------------------------------------------------------------
        // 1. Sword Riposte State
        // -------------------------------------------------------------
        private sealed class RiposteInfo
        {
            public float WindowExpiresAt = -100f;
            public Attack? ActiveRiposteAttack;
            public float RiposteStartTime = -100f;
        }

        private static readonly ConditionalWeakTable<Humanoid, RiposteInfo> _riposteStates = new();

        public static void OpenRiposteWindow(Humanoid humanoid, float duration)
        {
            if (humanoid == null || duration <= 0f) return;
            var info = _riposteStates.GetOrCreateValue(humanoid);
            info.WindowExpiresAt = Time.time + duration;
        }

        public static bool IsRiposteEligible(Humanoid humanoid)
        {
            if (humanoid == null || !_riposteStates.TryGetValue(humanoid, out var info)) return false;
            return Time.time <= info.WindowExpiresAt;
        }

        public static void ConsumeRiposte(Humanoid humanoid, Attack attack)
        {
            if (humanoid == null) return;
            var info = _riposteStates.GetOrCreateValue(humanoid);
            info.WindowExpiresAt = -100f;
            info.ActiveRiposteAttack = attack;
            info.RiposteStartTime = Time.time;
        }

        public static bool IsActiveRiposteAttack(Humanoid humanoid, Attack? attack)
        {
            if (humanoid == null || !_riposteStates.TryGetValue(humanoid, out var info)) return false;
            if (attack != null && info.ActiveRiposteAttack == attack) return true;
            return info.RiposteStartTime > 0f && (Time.time - info.RiposteStartTime <= 2.0f);
        }

        public static void ClearRiposteAttack(Attack? attack)
        {
            if (attack == null) return;
            var character = HumanoidAttackHelper.GetCharacter(attack);
            if (character != null && _riposteStates.TryGetValue(character, out var info))
            {
                if (info.ActiveRiposteAttack == attack)
                {
                    info.ActiveRiposteAttack = null;
                    info.RiposteStartTime = -100f;
                }
            }
        }

        // -------------------------------------------------------------
        // 2. Claw Pounce Combo State
        // -------------------------------------------------------------
        private sealed class ClawInfo
        {
            public float LastKickTime = -100f;
        }

        private static readonly ConditionalWeakTable<Humanoid, ClawInfo> _clawStates = new();

        /// <summary>
        /// Determines whether an equipped weapon item represents an actual crafted fist/claw weapon
        /// rather than bare unarmed hands (or PlayerUnarmed default weapon).
        /// </summary>
        public static bool IsEquippedFistWeapon(ItemDrop.ItemData? weapon)
        {
            if (weapon?.m_shared == null) return false;
            if (weapon.m_shared.m_skillType != Skills.SkillType.Unarmed) return false;

            // PlayerUnarmed is registered with m_name = "Unarmed" and m_itemType = OneHandedWeapon (3) without a drop prefab
            // Real fist/claw weapons in vanilla and mods are TwoHandedWeapon (14) or OneHandedWeapon (3) with distinct item names (e.g. $item_fistweapon_*)
            if (string.Equals(weapon.m_shared.m_name, "Unarmed", System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Must have a valid dropPrefab or dropPrefab asset name that is not PlayerUnarmed
            if (weapon.m_dropPrefab != null && string.Equals(weapon.m_dropPrefab.name, "PlayerUnarmed", System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }

        public static bool IsPounceEligible(Humanoid humanoid)
        {
            if (humanoid == null || !_clawStates.TryGetValue(humanoid, out var info)) return false;
            return (Time.time - info.LastKickTime) <= 1.5f;
        }

        public static void RecordKick(Humanoid humanoid)
        {
            if (humanoid == null) return;
            var info = _clawStates.GetOrCreateValue(humanoid);
            info.LastKickTime = Time.time;
        }

        public static void ConsumePounce(Humanoid humanoid)
        {
            if (humanoid == null) return;
            if (_clawStates.TryGetValue(humanoid, out var info))
            {
                info.LastKickTime = -100f;
            }
        }
    }
}
