using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;

namespace VikingWeapons.Configuration
{
    public static class ModConfig
    {
        // Standardized Section Headers
        public const string SectionGeneral = "01 - General";
        public const string SectionSwords = "02 - Swords";
        public const string SectionAxes = "03 - Axes (1H)";
        public const string SectionBattleaxes = "04 - Battleaxes (2H)";
        public const string SectionClubs = "05 - Clubs & Maces";
        public const string SectionSledges = "06 - Sledges (2H)";
        public const string SectionPolearms = "07 - Polearms (Atgeir)";
        public const string SectionSpears = "08 - Spears";
        public const string SectionKnives = "09 - Knives & Daggers";
        public const string SectionFists = "10 - Fists & Claws";
        public const string SectionShields = "11 - Shields";
        public const string SectionBows = "12 - Bows & Crossbows";

        // 01 - General
        public static ConfigEntry<bool> ModEnabled = null!;

        // 02 - Swords
        public static ConfigEntry<bool> SwordOverhaulEnabled = null!;
        public static ConfigEntry<bool> SwordRiposteEnabled = null!;
        public static ConfigEntry<bool> SwordSecondaryPierce = null!;
        public static ConfigEntry<float> SwordRiposteWindowSeconds = null!;
        public static ConfigEntry<float> SwordRiposteSpeedMultiplier = null!;
        public static ConfigEntry<float> SwordRiposteDamageMultiplier = null!;
        public static ConfigEntry<float> SwordPrimaryCleave = null!;
        public static ConfigEntry<float> SwordDamageMultiplier = null!;
        public static ConfigEntry<float> SwordFinisherMultiplier = null!;
        public static ConfigEntry<float> SwordSecondaryDamageMultiplier = null!;
        public static ConfigEntry<float> SwordSecondaryCleave = null!;
        public static ConfigEntry<float> SwordAttackSpeedMultiplier = null!;

        // 03 - Axes (1H)
        public static ConfigEntry<bool> AxeOverhaulEnabled = null!;
        public static ConfigEntry<bool> AxeSecondarySpeedEnabled = null!;
        public static ConfigEntry<float> AxePrimaryCleave = null!;
        public static ConfigEntry<float> AxeFinisherMultiplier = null!;
        public static ConfigEntry<float> AxeSecondaryDamageMultiplier = null!;
        public static ConfigEntry<float> AxeSecondaryCleave = null!;
        public static ConfigEntry<float> AxeSecondarySpeedMultiplier = null!;
        public static ConfigEntry<float> AxeSecondaryLogChopMultiplier = null!;

        // 04 - Battleaxes (2H)
        public static ConfigEntry<bool> BattleaxeOverhaulEnabled = null!;
        public static ConfigEntry<bool> BattleaxeHookDragEnabled = null!;
        public static ConfigEntry<bool> BattleaxeSecondaryDamageTypeBlunt = null!;
        public static ConfigEntry<float> BattleaxePrimaryCleave = null!;
        public static ConfigEntry<float> BattleaxeDamageMultiplier = null!;
        public static ConfigEntry<float> BattleaxeFinisherMultiplier = null!;
        public static ConfigEntry<float> BattleaxeSecondaryDamageMultiplier = null!;

        // 05 - Clubs & Maces
        public static ConfigEntry<bool> ClubOverhaulEnabled = null!;
        public static ConfigEntry<bool> ClubSecondarySpeedEnabled = null!;
        public static ConfigEntry<float> ClubPrimaryCleave = null!;
        public static ConfigEntry<float> ClubDamageMultiplier = null!;
        public static ConfigEntry<float> ClubFinisherMultiplier = null!;
        public static ConfigEntry<float> ClubSecondaryDamageMultiplier = null!;
        public static ConfigEntry<float> ClubSecondaryCleave = null!;
        public static ConfigEntry<float> ClubSecondaryStaggerMultiplier = null!;
        public static ConfigEntry<float> ClubSecondaryStaggerDamageMultiplier = null!;
        public static ConfigEntry<float> ClubSecondarySpeedMultiplier = null!;

        // 06 - Sledges (2H)
        public static ConfigEntry<bool> SledgeSecondaryEnabled = null!;
        public static ConfigEntry<float> SledgeSecondaryDamageRatio = null!;

        // 07 - Polearms (Atgeir)
        public static ConfigEntry<bool> PolearmOverhaulEnabled = null!;
        public static ConfigEntry<bool> PolearmSecondarySlashDamage = null!;
        public static ConfigEntry<float> PolearmSecondaryKnockbackMultiplier = null!;
        public static ConfigEntry<float> PolearmSecondaryDamageMultiplier = null!;
        public static ConfigEntry<float> PolearmSecondaryCleave = null!;

        // 08 - Spears
        public static ConfigEntry<bool> SpearOverhaulEnabled = null!;
        public static ConfigEntry<bool> SpearSecondaryHamstringEnabled = null!;
        public static ConfigEntry<bool> SpearModelFlipEnabled = null!;
        public static ConfigEntry<bool> SpearModelFlipArmorStand = null!;
        public static ConfigEntry<string> SpearPrimaryAnimation = null!;
        public static ConfigEntry<float> SpearPokeSpeedMultiplier = null!;
        public static ConfigEntry<float> SpearPrimaryReach = null!;
        public static ConfigEntry<float> SpearPrimaryHeight = null!;
        public static ConfigEntry<float> SpearSecondaryHamstringDuration = null!;
        public static ConfigEntry<float> SpearSecondaryHamstringPotency = null!;
        public static ConfigEntry<float> SpearModelFlipAngleX = null!;
        public static ConfigEntry<float> SpearModelFlipAngleY = null!;
        public static ConfigEntry<float> SpearModelFlipAngleZ = null!;
        public static ConfigEntry<float> SpearModelPositionOffsetX = null!;
        public static ConfigEntry<float> SpearModelPositionOffsetY = null!;
        public static ConfigEntry<float> SpearModelPositionOffsetZ = null!;

        // 09 - Knives & Daggers
        public static ConfigEntry<bool> KnifeOverhaulEnabled = null!;
        public static ConfigEntry<bool> KnifePrimarySlashDamage = null!;
        public static ConfigEntry<bool> KnifeFinisherPierceDamage = null!;
        public static ConfigEntry<bool> KnifeSecondaryPierceDamage = null!;
        public static ConfigEntry<float> KnifePrimaryCleave = null!;
        public static ConfigEntry<float> KnifeDamageMultiplier = null!;
        public static ConfigEntry<float> KnifeFinisherMultiplier = null!;
        public static ConfigEntry<float> KnifeSecondaryDamageMultiplier = null!;
        public static ConfigEntry<float> KnifeSecondaryCleave = null!;

        // 10 - Fists & Claws
        public static ConfigEntry<bool> FistOverhaulEnabled = null!;
        public static ConfigEntry<bool> ClawEnablePounceFollowup = null!;
        public static ConfigEntry<bool> FistSecondaryBluntDamage = null!;
        public static ConfigEntry<float> FistPounceStaggerMultiplier = null!;
        public static ConfigEntry<float> FistPounceDamageMultiplier = null!;
        public static ConfigEntry<float> FistPrimaryAttackSpeedMultiplier = null!;
        public static ConfigEntry<float> FistSecondaryAttackSpeedMultiplier = null!;
        public static ConfigEntry<float> FistPrimaryCleave = null!;
        public static ConfigEntry<float> FistDamageMultiplier = null!;
        public static ConfigEntry<float> FistSecondaryDamageMultiplier = null!;
        public static ConfigEntry<float> FistSecondaryCleave = null!;

        // 11 - Shields
        public static ConfigEntry<bool> ShieldOverhaulEnabled = null!;
        public static ConfigEntry<bool> ShieldPoiseRetaliationEnabled = null!;
        public static ConfigEntry<float> TowerShieldMovementModifier = null!;
        public static ConfigEntry<float> ShieldBlockPoiseRatio = null!;
        public static ConfigEntry<float> ShieldParryPoiseMultiplier = null!;

        private static readonly HashSet<ConfigDefinition> s_boundDefinitions = new();

        public static void Init(ConfigFile config)
        {
            s_boundDefinitions.Clear();

            // 01 - General
            ModEnabled = Bind(
                config,
                SectionGeneral,
                "ModEnabled",
                true,
                "Master toggle for VikingWeapons.",
                order: 100,
                legacySection: "0. General"
            );

            // 02 - Swords
            SwordOverhaulEnabled = Bind(
                config,
                SectionSwords,
                "SwordOverhaulEnabled",
                true,
                "Enables the Sword archetype overhaul.",
                order: 100,
                legacySection: "3. Swords"
            );
            SwordRiposteEnabled = Bind(
                config,
                SectionSwords,
                "SwordRiposteEnabled",
                true,
                "Enables the Duelist Riposte counter-thrust for 1H Swords after executing a successful parry.",
                order: 90,
                legacySection: "3. Swords"
            );
            SwordSecondaryPierce = Bind(
                config,
                SectionSwords,
                "SwordSecondaryPierce",
                true,
                "Converts Sword secondary thrust attack damage to Pierce.",
                order: 85,
                legacySection: "3. Swords"
            );
            SwordRiposteWindowSeconds = Bind(
                config,
                SectionSwords,
                "SwordRiposteWindowSeconds",
                2.5f,
                "Duration in seconds of the riposte window following a successful parry.",
                order: 70,
                legacySection: "3. Swords"
            );
            SwordRiposteSpeedMultiplier = Bind(
                config,
                SectionSwords,
                "SwordRiposteSpeedMultiplier",
                1.4f,
                "Playback speed multiplier for the Sword secondary thrust when executed during a riposte window (1.4x = 40% faster).",
                order: 65,
                legacySection: "3. Swords"
            );
            SwordRiposteDamageMultiplier = Bind(
                config,
                SectionSwords,
                "SwordRiposteDamageMultiplier",
                1.35f,
                "Pierce damage multiplier applied to the Sword secondary thrust during a riposte window (1.35x = +35% Pierce damage).",
                order: 60,
                legacySection: "3. Swords"
            );
            SwordPrimaryCleave = Bind(
                config,
                SectionSwords,
                "SwordPrimaryCleave",
                0.25f,
                "Cleave efficiency factor for Sword primary attacks (reduced from native 100% to 25%).",
                order: 50,
                legacySection: "3. Swords"
            );
            SwordDamageMultiplier = Bind(
                config,
                SectionSwords,
                "SwordDamageMultiplier",
                1.10f,
                "Compensatory base damage step multiplier for Sword primary swings (1.10x).",
                order: 40,
                legacySection: "3. Swords"
            );
            SwordFinisherMultiplier = Bind(
                config,
                SectionSwords,
                "SwordFinisherMultiplier",
                2.20f,
                "Compensatory base damage step multiplier for Sword combo finisher (2.20x).",
                order: 30,
                legacySection: "3. Swords"
            );
            SwordSecondaryDamageMultiplier = Bind(
                config,
                SectionSwords,
                "SwordSecondaryDamageMultiplier",
                3.0f,
                "Damage multiplier for Sword secondary thrust attack (3.0x).",
                order: 20,
                legacySection: "3. Swords"
            );
            SwordSecondaryCleave = Bind(
                config,
                SectionSwords,
                "SwordSecondaryCleave",
                0.25f,
                "Cleave efficiency factor for Sword secondary thrust attack.",
                order: 15,
                legacySection: "3. Swords"
            );
            SwordAttackSpeedMultiplier = Bind(
                config,
                SectionSwords,
                "SwordAttackSpeedMultiplier",
                1.10f,
                "Compensatory attack animation speed multiplier for swords.",
                order: 10,
                legacySection: "3. Swords"
            );

            // 03 - Axes (1H)
            AxeOverhaulEnabled = Bind(
                config,
                SectionAxes,
                "AxeOverhaulEnabled",
                true,
                "Enables the 1H Axe archetype overhaul.",
                order: 100,
                legacySection: "1. Axes"
            );
            AxeSecondarySpeedEnabled = Bind(
                config,
                SectionAxes,
                "AxeSecondarySpeedEnabled",
                true,
                "Speeds up the 1H Axe secondary uppercut attack.",
                order: 90,
                legacySection: "1. Axes"
            );
            AxePrimaryCleave = Bind(
                config,
                SectionAxes,
                "AxePrimaryCleave",
                0.35f,
                "Cleave efficiency factor for 1H Axe primary attacks (default 35%).",
                order: 70,
                legacySection: "1. Axes"
            );
            AxeFinisherMultiplier = Bind(
                config,
                SectionAxes,
                "AxeFinisherMultiplier",
                2.0f,
                "Base damage step multiplier for 1H Axe combo finisher (2.0x).",
                order: 60,
                legacySection: "1. Axes"
            );
            AxeSecondaryDamageMultiplier = Bind(
                config,
                SectionAxes,
                "AxeSecondaryDamageMultiplier",
                1.6f,
                "Base damage step multiplier for 1H Axe secondary uppercut (1.75x).",
                order: 50,
                legacySection: "1. Axes"
            );
            AxeSecondaryCleave = Bind(
                config,
                SectionAxes,
                "AxeSecondaryCleave",
                0.20f,
                "Cleave efficiency factor for 1H Axe secondary attack (default 20%).",
                order: 40,
                legacySection: "1. Axes"
            );
            AxeSecondarySpeedMultiplier = Bind(
                config,
                SectionAxes,
                "AxeSecondarySpeedMultiplier",
                1.2f,
                "Playback speed multiplier for Axe secondary attack.",
                order: 30,
                legacySection: "1. Axes"
            );
            AxeSecondaryLogChopMultiplier = Bind(
                config,
                SectionAxes,
                "AxeSecondaryLogChopMultiplier",
                1.4f,
                "Chop damage multiplier applied to 1H Axe secondary overhead chop against felled trees and fallen logs (default 1.5x).",
                order: 20,
                legacySection: "1. Axes"
            );

            // 04 - Battleaxes (2H)
            BattleaxeOverhaulEnabled = Bind(
                config,
                SectionBattleaxes,
                "BattleaxeOverhaulEnabled",
                true,
                "Enables the Battleaxe archetype overhaul.",
                order: 100,
                legacySection: "2. Battleaxes"
            );
            BattleaxeHookDragEnabled = Bind(
                config,
                SectionBattleaxes,
                "BattleaxeHookDragEnabled",
                true,
                "On 2H Battleaxe secondary attack hit, pulls target toward the player and applies a brief slow.",
                order: 90,
                legacySection: "5. Battleaxes",
                legacySection2: "2. Battleaxes"
            );
            BattleaxeSecondaryDamageTypeBlunt = Bind(
                config,
                SectionBattleaxes,
                "BattleaxeSecondaryDamageTypeBlunt",
                true,
                "Converts Battleaxe secondary attack damage to Blunt.",
                order: 85,
                legacySection: "2. Battleaxes"
            );
            BattleaxePrimaryCleave = Bind(
                config,
                SectionBattleaxes,
                "BattleaxePrimaryCleave",
                0.40f,
                "Cleave efficiency factor for Battleaxe primary attacks (default 40%).",
                order: 60,
                legacySection: "2. Battleaxes"
            );
            BattleaxeDamageMultiplier = Bind(
                config,
                SectionBattleaxes,
                "BattleaxeDamageMultiplier",
                1.10f,
                "Base damage step multiplier for Battleaxe primary swings (1.10x).",
                order: 50,
                legacySection: "2. Battleaxes"
            );
            BattleaxeFinisherMultiplier = Bind(
                config,
                SectionBattleaxes,
                "BattleaxeFinisherMultiplier",
                2.20f,
                "Base damage step multiplier for Battleaxe combo finisher (2.20x).",
                order: 40,
                legacySection: "2. Battleaxes"
            );
            BattleaxeSecondaryDamageMultiplier = Bind(
                config,
                SectionBattleaxes,
                "BattleaxeSecondaryDamageMultiplier",
                0.60f,
                "Damage multiplier for Battleaxe secondary attack poke.",
                order: 30,
                legacySection: "2. Battleaxes"
            );

            // 05 - Clubs & Maces
            ClubOverhaulEnabled = Bind(
                config,
                SectionClubs,
                "ClubOverhaulEnabled",
                true,
                "Enables the 1H Club/Mace archetype overhaul.",
                order: 100,
                legacySection: "4. Clubs"
            );
            ClubSecondarySpeedEnabled = Bind(
                config,
                SectionClubs,
                "ClubSecondarySpeedEnabled",
                false,
                "Speeds up Club/Mace secondary attack to reduce enemy interruption (default false to keep vanilla uppercut timing).",
                order: 90,
                legacySection: "4. Clubs"
            );
            ClubPrimaryCleave = Bind(
                config,
                SectionClubs,
                "ClubPrimaryCleave",
                0.375f,
                "Cleave efficiency factor for Club/Mace primary attacks.",
                order: 70,
                legacySection: "4. Clubs"
            );
            ClubDamageMultiplier = Bind(
                config,
                SectionClubs,
                "ClubDamageMultiplier",
                1.0f,
                "Base damage step multiplier for Club/Mace primary swings 1 and 2 (1.0x).",
                order: 60,
                legacySection: "4. Clubs"
            );
            ClubFinisherMultiplier = Bind(
                config,
                SectionClubs,
                "ClubFinisherMultiplier",
                2.0f,
                "Base damage step multiplier for Club/Mace combo finisher (2.0x).",
                order: 50,
                legacySection: "4. Clubs"
            );
            ClubSecondaryDamageMultiplier = Bind(
                config,
                SectionClubs,
                "ClubSecondaryDamageMultiplier",
                1.5f,
                "Base damage multiplier for Club/Mace secondary uppercut (rebalanced from 2.5x to 1.5x).",
                order: 40,
                legacySection: "4. Clubs"
            );
            ClubSecondaryCleave = Bind(
                config,
                SectionClubs,
                "ClubSecondaryCleave",
                0.375f,
                "Cleave efficiency factor for Club/Mace secondary uppercut.",
                order: 30,
                legacySection: "4. Clubs"
            );
            ClubSecondaryStaggerMultiplier = Bind(
                config,
                SectionClubs,
                "ClubSecondaryStaggerMultiplier",
                2.0f,
                "Stagger multiplier for Club/Mace secondary uppercut (2.0x). Combined with 1.5x damage, deals 3.0x stagger poise.",
                order: 20,
                legacySection: "4. Clubs"
            );
            ClubSecondaryStaggerDamageMultiplier = Bind(
                config,
                SectionClubs,
                "ClubSecondaryStaggerDamageMultiplier",
                3.0f,
                "Conditional damage multiplier for Club/Mace secondary attack against staggered targets (4.0x * 1.5x base = 6.0x total damage).",
                order: 15,
                legacySection: "4. Clubs"
            );
            ClubSecondarySpeedMultiplier = Bind(
                config,
                SectionClubs,
                "ClubSecondarySpeedMultiplier",
                1.0f,
                "Playback speed multiplier for Club/Mace secondary attack.",
                order: 10,
                legacySection: "4. Clubs"
            );

            // 06 - Sledges (2H)
            SledgeSecondaryEnabled = Bind(
                config,
                SectionSledges,
                "SledgeSecondaryEnabled",
                true,
                "Enables the fast defensive Haft Jab secondary attack for 2H Sledgehammers.",
                order: 100,
                legacySection: "7. Sledges"
            );
            SledgeSecondaryDamageRatio = Bind(
                config,
                SectionSledges,
                "SledgeSecondaryDamageRatio",
                0.6f,
                "Damage multiplier for the Sledgehammer secondary haft jab (0.6x base damage).",
                order: 90,
                legacySection: "7. Sledges"
            );

            // 07 - Polearms (Atgeir)
            PolearmOverhaulEnabled = Bind(
                config,
                SectionPolearms,
                "PolearmOverhaulEnabled",
                true,
                "Enables the Polearm (Atgeir) archetype overhaul.",
                order: 100,
                legacySection: "6. Polearms"
            );
            PolearmSecondarySlashDamage = Bind(
                config,
                SectionPolearms,
                "PolearmSecondarySlashDamage",
                true,
                "Converts Atgeir secondary spin attack damage to Slash.",
                order: 90,
                legacySection: "6. Polearms"
            );
            PolearmSecondaryKnockbackMultiplier = Bind(
                config,
                SectionPolearms,
                "PolearmSecondaryKnockbackMultiplier",
                1.0f,
                "Knockback multiplier applied to the Atgeir secondary 360-spin attack relative to vanilla spin knockback (default 2.0x scales vanilla's 5x spin force to 10x, delivering 300 push force).",
                order: 70,
                legacySection: "6. Polearms"
            );
            PolearmSecondaryDamageMultiplier = Bind(
                config,
                SectionPolearms,
                "PolearmSecondaryDamageMultiplier",
                2.0f,
                "Base damage step multiplier for Atgeir secondary 360-spin (2.0x base damage).",
                order: 60,
                legacySection: "6. Polearms"
            );
            PolearmSecondaryCleave = Bind(
                config,
                SectionPolearms,
                "PolearmSecondaryCleave",
                0.40f,
                "Cleave efficiency factor for Atgeir secondary 360-spin (reduced from native 100% to 40%).",
                order: 50,
                legacySection: "6. Polearms"
            );

            // 08 - Spears
            SpearOverhaulEnabled = Bind(
                config,
                SectionSpears,
                "SpearOverhaulEnabled",
                true,
                "Enables the Spear archetype overhaul.",
                order: 100,
                legacySection: "5. Spears"
            );
            SpearSecondaryHamstringEnabled = Bind(
                config,
                SectionSpears,
                "SpearSecondaryHamstringEnabled",
                true,
                "Thrown spears inflict Hamstring/Cripple on struck targets.",
                order: 90,
                legacySection: "5. Spears"
            );
            SpearModelFlipEnabled = Bind(
                config,
                SectionSpears,
                "SpearModelFlipEnabled",
                true,
                "Flips equipped 1H spears 180 degrees in the hand so the spearhead points forward during thrusts.",
                order: 85,
                legacySection: "5. Spears"
            );
            SpearModelFlipArmorStand = Bind(
                config,
                SectionSpears,
                "SpearModelFlipArmorStand",
                false,
                "Whether to apply the spear flip to armor stands (default false keeps spears upright on stands).",
                order: 80,
                legacySection: "5. Spears"
            );
            SpearPrimaryAnimation = Bind(
                config,
                SectionSpears,
                "SpearPrimaryAnimation",
                "sword_secondary",
                "Primary attack animation trigger ('sword_secondary' for forward poke, 'knife_stab', or 'spear_poke').",
                order: 70,
                legacySection: "5. Spears"
            );
            SpearPokeSpeedMultiplier = Bind(
                config,
                SectionSpears,
                "SpearPokeSpeedMultiplier",
                0.45f,
                "Playback speed multiplier for the forward spear poke animation (default 0.45x provides a balanced, natural thrust cadence).",
                order: 65,
                legacySection: "5. Spears"
            );
            SpearPrimaryReach = Bind(
                config,
                SectionSpears,
                "SpearPrimaryReach",
                1.9f,
                "Attack range (reach in meters) for spear primary poke (native spear reach is 1.9m).",
                order: 60,
                legacySection: "5. Spears"
            );
            SpearPrimaryHeight = Bind(
                config,
                SectionSpears,
                "SpearPrimaryHeight",
                1.0f,
                "Vertical attack height in meters for spear primary poke (1.0m matches waist/chest underhand thrust; native overhand was 1.5m).",
                order: 55,
                legacySection: "5. Spears"
            );
            SpearSecondaryHamstringDuration = Bind(
                config,
                SectionSpears,
                "SpearSecondaryHamstringDuration",
                6.0f,
                "Duration in seconds for the spear hamstring/cripple effect.",
                order: 50,
                legacySection: "5. Spears"
            );
            SpearSecondaryHamstringPotency = Bind(
                config,
                SectionSpears,
                "SpearSecondaryHamstringPotency",
                0.50f,
                "Potency slice value for the cripple slow (0.50 = 33% slow).",
                order: 45,
                legacySection: "5. Spears"
            );
            SpearModelFlipAngleX = Bind(
                config,
                SectionSpears,
                "SpearModelFlipAngleX",
                180f,
                "Euler X rotation offset applied to equipped spears.",
                order: 40,
                legacySection: "5. Spears"
            );
            SpearModelFlipAngleY = Bind(
                config,
                SectionSpears,
                "SpearModelFlipAngleY",
                0f,
                "Euler Y rotation offset applied to equipped spears.",
                order: 35,
                legacySection: "5. Spears"
            );
            SpearModelFlipAngleZ = Bind(
                config,
                SectionSpears,
                "SpearModelFlipAngleZ",
                0f,
                "Euler Z rotation offset applied to equipped spears.",
                order: 30,
                legacySection: "5. Spears"
            );
            SpearModelPositionOffsetX = Bind(
                config,
                SectionSpears,
                "SpearModelPositionOffsetX",
                0f,
                "Local X position offset applied to equipped spears.",
                order: 25,
                legacySection: "5. Spears"
            );
            SpearModelPositionOffsetY = Bind(
                config,
                SectionSpears,
                "SpearModelPositionOffsetY",
                0f,
                "Local Y position offset applied to equipped spears.",
                order: 20,
                legacySection: "5. Spears"
            );
            SpearModelPositionOffsetZ = Bind(
                config,
                SectionSpears,
                "SpearModelPositionOffsetZ",
                0f,
                "Local Z position offset applied to equipped spears.",
                order: 15,
                legacySection: "5. Spears"
            );

            // 09 - Knives & Daggers
            KnifeOverhaulEnabled = Bind(
                config,
                SectionKnives,
                "KnifeOverhaulEnabled",
                true,
                "Enables the Knife archetype overhaul.",
                order: 100,
                legacySection: "7. Knives"
            );
            KnifePrimarySlashDamage = Bind(
                config,
                SectionKnives,
                "KnifePrimarySlashDamage",
                true,
                "Converts Knife primary swings 1 and 2 entirely to Slash damage to match slashing animations.",
                order: 90,
                legacySection: "7. Knives"
            );
            KnifeFinisherPierceDamage = Bind(
                config,
                SectionKnives,
                "KnifeFinisherPierceDamage",
                true,
                "Converts Knife combo finisher 3 entirely to Pierce damage to match thrust animation.",
                order: 85,
                legacySection: "7. Knives"
            );
            KnifeSecondaryPierceDamage = Bind(
                config,
                SectionKnives,
                "KnifeSecondaryPierceDamage",
                true,
                "Converts Knife secondary leap attack entirely to Pierce damage to match downward stab animation.",
                order: 80,
                legacySection: "7. Knives"
            );
            KnifePrimaryCleave = Bind(
                config,
                SectionKnives,
                "KnifePrimaryCleave",
                0.375f,
                "Cleave efficiency factor for Knife primary attacks (default 37.5%).",
                order: 60,
                legacySection: "7. Knives"
            );
            KnifeDamageMultiplier = Bind(
                config,
                SectionKnives,
                "KnifeDamageMultiplier",
                1.0f,
                "Base damage step multiplier for Knife primary swings 1 and 2 (1.0x).",
                order: 50,
                legacySection: "7. Knives"
            );
            KnifeFinisherMultiplier = Bind(
                config,
                SectionKnives,
                "KnifeFinisherMultiplier",
                2.0f,
                "Base damage step multiplier for Knife combo finisher thrust 3 (2.0x).",
                order: 40,
                legacySection: "7. Knives"
            );
            KnifeSecondaryDamageMultiplier = Bind(
                config,
                SectionKnives,
                "KnifeSecondaryDamageMultiplier",
                3.0f,
                "Damage multiplier for Knife secondary leap attack (3.0x).",
                order: 30,
                legacySection: "7. Knives"
            );
            KnifeSecondaryCleave = Bind(
                config,
                SectionKnives,
                "KnifeSecondaryCleave",
                0.375f,
                "Cleave efficiency factor for Knife secondary leap attack.",
                order: 20,
                legacySection: "7. Knives"
            );

            // 10 - Fists & Claws
            FistOverhaulEnabled = Bind(
                config,
                SectionFists,
                "FistOverhaulEnabled",
                true,
                "Enables the Fist/Claw weapon profile overhaul.",
                order: 100,
                legacySection: "8. Fists & Claws"
            );
            ClawEnablePounceFollowup = Bind(
                config,
                SectionFists,
                "ClawEnablePounceFollowup",
                true,
                "For claw/fist weapons, pressing secondary attack within 1.5s after an unarmed kick chains into a lunging pounce leap with savage double-claw slash damage.",
                order: 90,
                legacySection: "8. Fists & Claws"
            );
            FistSecondaryBluntDamage = Bind(
                config,
                SectionFists,
                "FistSecondaryBluntDamage",
                true,
                "Converts Fist secondary kick damage to Blunt.",
                order: 85,
                legacySection: "8. Fists & Claws"
            );
            FistPounceStaggerMultiplier = Bind(
                config,
                SectionFists,
                "FistPounceStaggerMultiplier",
                3.0f,
                "Stagger and poise damage multiplier applied to the Fist/Claw 2nd secondary pounce leap attack (e.g. 3.0x).",
                order: 75,
                legacySection: "8. Fists & Claws"
            );
            FistPounceDamageMultiplier = Bind(
                config,
                SectionFists,
                "FistPounceDamageMultiplier",
                2.0f,
                "Baseline damage multiplier applied to the Fist/Claw 2nd secondary pounce leap attack against unstaggered targets.",
                order: 70,
                legacySection: "8. Fists & Claws"
            );
            FistPrimaryAttackSpeedMultiplier = Bind(
                config,
                SectionFists,
                "FistPrimaryAttackSpeedMultiplier",
                1.15f,
                "Attack animation playback speed multiplier for Fist/Claw primary combo attacks (1.15x = 15% faster).",
                order: 60,
                legacySection: "8. Fists & Claws"
            );
            FistSecondaryAttackSpeedMultiplier = Bind(
                config,
                SectionFists,
                "FistSecondaryAttackSpeedMultiplier",
                1.2f,
                "Attack animation playback speed multiplier for Fist/Claw secondary kick attack.",
                order: 50,
                legacySection: "8. Fists & Claws"
            );
            FistPrimaryCleave = Bind(
                config,
                SectionFists,
                "FistPrimaryCleave",
                0.375f,
                "Cleave efficiency factor for Fist weapon primary attacks (default 37.5%).",
                order: 40,
                legacySection: "8. Fists & Claws"
            );
            FistDamageMultiplier = Bind(
                config,
                SectionFists,
                "FistDamageMultiplier",
                1.0f,
                "Base damage step multiplier for Fist primary swings 1 and 2 (1.0x).",
                order: 30,
                legacySection: "8. Fists & Claws"
            );
            FistSecondaryDamageMultiplier = Bind(
                config,
                SectionFists,
                "FistSecondaryDamageMultiplier",
                2.0f,
                "Base damage multiplier for Fist/Claw secondary kick attack (2.0x to deliver 2x primary hit damage).",
                order: 20,
                legacySection: "8. Fists & Claws"
            );
            FistSecondaryCleave = Bind(
                config,
                SectionFists,
                "FistSecondaryCleave",
                0.375f,
                "Cleave efficiency factor for Fist secondary kick attack.",
                order: 10,
                legacySection: "8. Fists & Claws"
            );

            // 11 - Shields
            ShieldOverhaulEnabled = Bind(
                config,
                SectionShields,
                "ShieldOverhaulEnabled",
                true,
                "Enables shield adjustments, including movement speed penalty calibrations for Tower Shields and retaliatory poise mechanics.",
                order: 100,
                legacySection: "9. Shields"
            );
            ShieldPoiseRetaliationEnabled = Bind(
                config,
                SectionShields,
                "ShieldPoiseRetaliationEnabled",
                true,
                "If true, blocking attacks with any shield retaliates with poise damage against the attacker (tower shields build up poise steadily over repeated blocks; non-tower shields retaliate modestly on block and burst heavily on timed parry).",
                order: 90,
                legacySection: "9. Shields"
            );
            TowerShieldMovementModifier = Bind(
                config,
                SectionShields,
                "TowerShieldMovementModifier",
                -0.25f,
                "Movement speed modifier applied while carrying a Tower Shield (default -0.25 = -25% speed, compensating for steady block poise retaliation and massive defense).",
                order: 70,
                legacySection: "9. Shields"
            );
            ShieldBlockPoiseRatio = Bind(
                config,
                SectionShields,
                "ShieldBlockPoiseRatio",
                0.15f,
                "Ratio of shield block power converted to retaliatory poise damage when successfully blocking an attack with any shield (0.5 = 50% of block power).",
                order: 60,
                legacySection: "9. Shields"
            );
            ShieldParryPoiseMultiplier = Bind(
                config,
                SectionShields,
                "ShieldParryPoiseMultiplier",
                2.5f,
                "Multiplier applied to shield block power when executing a timed parry with parry-capable shields (amplified further by the shield's timed block bonus and parry poise stat).",
                order: 50,
                legacySection: "9. Shields"
            );

            PurgeHistoricalKeys(config);

            config.SettingChanged += (_, _) =>
            {
                Profiles.WeaponProfiles.RegisterAll();
                if (ObjectDB.instance != null)
                {
                    Patches.WeaponPrefabPatch.ApplyPrefabModifications(ObjectDB.instance);
                }
            };
        }

        private static ConfigEntry<T> Bind<T>(
            ConfigFile config,
            string section,
            string key,
            T defaultValue,
            string description,
            int order = 0,
            AcceptableValueBase? acceptableValues = null,
            bool isAdminOnly = true,
            string? legacySection = null,
            string? legacySection2 = null)
        {
            if (!string.IsNullOrEmpty(legacySection))
            {
                MigrateValue(config, legacySection, key, ref defaultValue);
            }
            if (!string.IsNullOrEmpty(legacySection2))
            {
                MigrateValue(config, legacySection2, key, ref defaultValue);
            }

            var tags = new ConfigurationManagerAttributes
            {
                Order = order,
                Category = section,
                IsAdminOnly = isAdminOnly
            };
            var configDesc = new ConfigDescription(description, acceptableValues, tags);
            var entry = config.Bind(section, key, defaultValue, configDesc);
            s_boundDefinitions.Add(entry.Definition);
            return entry;
        }

        private static readonly System.Reflection.PropertyInfo? s_orphanedEntriesProp = typeof(ConfigFile).GetProperty(
            "OrphanedEntries",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public
        );

        private static Dictionary<ConfigDefinition, string>? GetOrphanedEntries(ConfigFile config)
        {
            return s_orphanedEntriesProp?.GetValue(config) as Dictionary<ConfigDefinition, string>;
        }

        private static void MigrateValue<T>(ConfigFile config, string legacySection, string key, ref T value)
        {
            var legacyDef = new ConfigDefinition(legacySection, key);
            if (config.TryGetEntry<T>(legacyDef, out var legacyEntry))
            {
                value = legacyEntry.Value;
                config.Remove(legacyDef);
            }
            else
            {
                var orphaned = GetOrphanedEntries(config);
                if (orphaned != null && orphaned.TryGetValue(legacyDef, out var orphanedStr))
                {
                    try
                    {
                        var converted = TomlTypeConverter.ConvertToValue(orphanedStr, typeof(T));
                        if (converted is T typedVal)
                        {
                            value = typedVal;
                        }
                    }
                    catch
                    {
                        // Fallback to default if string conversion fails
                    }
                    orphaned.Remove(legacyDef);
                }
            }
        }

        private static void PurgeHistoricalKeys(ConfigFile config)
        {
            var obsoleteDefs = new List<ConfigDefinition>();
            foreach (var def in config.Keys)
            {
                if (!s_boundDefinitions.Contains(def))
                {
                    obsoleteDefs.Add(def);
                }
            }

            foreach (var def in obsoleteDefs)
            {
                config.Remove(def);
            }

            var orphaned = GetOrphanedEntries(config);
            int orphanedCount = 0;
            if (orphaned != null)
            {
                var orphanedToRemove = new List<ConfigDefinition>();
                foreach (var kvp in orphaned)
                {
                    if (kvp.Key.Section.StartsWith("0. ") ||
                        kvp.Key.Section.StartsWith("1. ") ||
                        kvp.Key.Section.StartsWith("2. ") ||
                        kvp.Key.Section.StartsWith("3. ") ||
                        kvp.Key.Section.StartsWith("4. ") ||
                        kvp.Key.Section.StartsWith("5. ") ||
                        kvp.Key.Section.StartsWith("6. ") ||
                        kvp.Key.Section.StartsWith("7. ") ||
                        kvp.Key.Section.StartsWith("8. ") ||
                        kvp.Key.Section.StartsWith("9. "))
                    {
                        orphanedToRemove.Add(kvp.Key);
                    }
                }
                foreach (var def in orphanedToRemove)
                {
                    orphaned.Remove(def);
                    orphanedCount++;
                }
            }

            if (obsoleteDefs.Count > 0 || orphanedCount > 0)
            {
                config.Save();
                VikingWeaponsPlugin.Log.LogInfo($"[ModConfig] Cleaned {obsoleteDefs.Count} obsolete config entries and {orphanedCount} orphaned keys from previous schema.");
            }
        }
    }
}
