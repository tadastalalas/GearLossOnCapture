using GearLossOnCapture.Core;
using GearLossOnCapture.Data;

namespace GearLossOnCapture.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override float Chance() => MCMSettings.Instance?.Chance ?? ModConfiguration.ChanceDefault;

    internal override float SlotChance() => MCMSettings.Instance?.SlotChance ?? ModConfiguration.SlotChanceDefault;

    internal override int MinItemValue() => MCMSettings.Instance?.MinItemValue ?? ModConfiguration.MinItemValueDefault;

    internal override bool ReequipOnRelease() => MCMSettings.Instance?.ReequipOnRelease ?? ModConfiguration.ReequipOnReleaseDefault;

    internal override bool LoseBattle() => MCMSettings.Instance?.LoseBattle ?? ModConfiguration.LoseBattleDefault;

    internal override bool LoseCivilian() => MCMSettings.Instance?.LoseCivilian ?? ModConfiguration.LoseCivilianDefault;

    internal override bool LoseStealth() => MCMSettings.Instance?.LoseStealth ?? ModConfiguration.LoseStealthDefault;

    internal override bool AI() => MCMSettings.Instance?.AI ?? ModConfiguration.AIDefault;

    internal override bool Player() => MCMSettings.Instance?.Player ?? ModConfiguration.PlayerDefault;

    internal override bool PlayerClan() => MCMSettings.Instance?.PlayerClan ?? ModConfiguration.PlayerClanDefault;

    internal override bool PlayerCaravanMasters() => MCMSettings.Instance?.PlayerCaravanMasters ?? ModConfiguration.PlayerCaravanMastersDefault;

    internal override bool PlayerCaptorTakes() => MCMSettings.Instance?.PlayerCaptorTakes ?? ModConfiguration.PlayerCaptorTakesDefault;

    internal override bool BanditsAlways() => MCMSettings.Instance?.BanditsAlways ?? ModConfiguration.BanditsAlwaysDefault;

    internal override bool HonorableSpares() => MCMSettings.Instance?.HonorableSpares ?? ModConfiguration.HonorableSparesDefault;

    internal override bool MercifulSpares() => MCMSettings.Instance?.MercifulSpares ?? ModConfiguration.MercifulSparesDefault;

    internal override bool DishonorableAlways() => MCMSettings.Instance?.DishonorableAlways ?? ModConfiguration.DishonorableAlwaysDefault;

    internal override bool RelationSpares() => MCMSettings.Instance?.RelationSpares ?? ModConfiguration.RelationSparesDefault;

    internal override int SpareRelation() => MCMSettings.Instance?.SpareRelation ?? ModConfiguration.SpareRelationDefault;

    internal override bool ExecutionTakesAll() => MCMSettings.Instance?.ExecutionTakesAll ?? ModConfiguration.ExecutionTakesAllDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
