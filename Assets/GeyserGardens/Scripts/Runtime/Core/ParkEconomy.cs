using System;
using System.Collections.Generic;

namespace GeyserGardens.Core
{
    public enum ParkResourceKind
    {
        Cash = 0,
        ConservationSparks = 1,
        VoxelScrap = 2
    }

    public enum EconomyReason
    {
        StartingGrant = 0,
        Construction = 1,
        Repair = 2,
        DemolitionRefund = 3,
        Salvage = 4,
        Research = 5,
        VisitorIncome = 6,
        WildlifeDocumentation = 7,
        FieldOperation = 8,
        BasinCertification = 9,
        RestorationWork = 10,
        ReopeningIncome = 11,
        ReopeningCertification = 12,
        GeothermalOperations = 13,
        GeothermalMaintenance = 14,
        GeothermalDebtRecovery = 15,
        PublicAccessOperations = 16,
        PublicAccessShuttle = 17,
        PublicAccessDebtRecovery = 18,
        EcologyRestoration = 19,
        LivingYellowstoneWork = 20,
        LivingYellowstoneIncome = 21
    }

    public readonly struct ParkResourceCost
    {
        public ParkResourceCost(int cash, int sparks = 0, int scrap = 0)
        {
            Cash = Math.Max(0, cash);
            Sparks = Math.Max(0, sparks);
            Scrap = Math.Max(0, scrap);
        }

        public int Cash { get; }
        public int Sparks { get; }
        public int Scrap { get; }
    }

    public readonly struct EconomyTransaction
    {
        public EconomyTransaction(
            long sequence,
            ParkResourceKind resource,
            int amount,
            int balanceAfter,
            EconomyReason reason,
            string sourceId)
        {
            Sequence = sequence;
            Resource = resource;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Reason = reason;
            SourceId = sourceId ?? string.Empty;
        }

        public long Sequence { get; }
        public ParkResourceKind Resource { get; }
        public int Amount { get; }
        public int BalanceAfter { get; }
        public EconomyReason Reason { get; }
        public string SourceId { get; }
    }

    public sealed class ParkEconomy
    {
        private const int TransactionHistoryLimit = 64;
        private readonly List<EconomyTransaction> _transactions =
            new List<EconomyTransaction>();
        private long _nextSequence = 1;

        public ParkEconomy(int startingCash)
        {
            Restore(startingCash, 0, 0);
            if (startingCash > 0)
            {
                Record(
                    ParkResourceKind.Cash,
                    startingCash,
                    startingCash,
                    EconomyReason.StartingGrant,
                    ParkContentIds.BisonBasinScenario);
            }
        }

        public int Cash { get; private set; }
        public int Sparks { get; private set; }
        public int Scrap { get; private set; }
        public IReadOnlyList<EconomyTransaction> Transactions => _transactions;

        public bool CanAfford(ParkResourceCost cost)
        {
            return Cash >= cost.Cash &&
                   Sparks >= cost.Sparks &&
                   Scrap >= cost.Scrap;
        }

        public bool TrySpend(
            ParkResourceCost cost,
            EconomyReason reason,
            string sourceId,
            out string failure)
        {
            if (!CanAfford(cost))
            {
                failure =
                    $"Need ${cost.Cash}, {cost.Sparks} Conservation Credits, and {cost.Scrap} salvage; " +
                    $"available ${Cash}, {Sparks} Conservation Credits, and {Scrap} salvage.";
                return false;
            }

            Apply(ParkResourceKind.Cash, -cost.Cash, reason, sourceId);
            Apply(ParkResourceKind.ConservationSparks, -cost.Sparks, reason, sourceId);
            Apply(ParkResourceKind.VoxelScrap, -cost.Scrap, reason, sourceId);
            failure = string.Empty;
            return true;
        }

        public void Credit(
            ParkResourceKind resource,
            int amount,
            EconomyReason reason,
            string sourceId)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Apply(resource, amount, reason, sourceId);
        }

        public void Restore(int cash, int sparks, int scrap)
        {
            Cash = Math.Max(0, cash);
            Sparks = Math.Max(0, sparks);
            Scrap = Math.Max(0, scrap);
            _transactions.Clear();
            _nextSequence = 1;
        }

        private void Apply(
            ParkResourceKind resource,
            int amount,
            EconomyReason reason,
            string sourceId)
        {
            if (amount == 0)
            {
                return;
            }

            int balance;
            switch (resource)
            {
                case ParkResourceKind.Cash:
                    Cash = CheckedBalance(Cash, amount);
                    balance = Cash;
                    break;
                case ParkResourceKind.ConservationSparks:
                    Sparks = CheckedBalance(Sparks, amount);
                    balance = Sparks;
                    break;
                case ParkResourceKind.VoxelScrap:
                    Scrap = CheckedBalance(Scrap, amount);
                    balance = Scrap;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
            }

            Record(resource, amount, balance, reason, sourceId);
        }

        private void Record(
            ParkResourceKind resource,
            int amount,
            int balanceAfter,
            EconomyReason reason,
            string sourceId)
        {
            _transactions.Add(new EconomyTransaction(
                _nextSequence++,
                resource,
                amount,
                balanceAfter,
                reason,
                sourceId));
            if (_transactions.Count > TransactionHistoryLimit)
            {
                _transactions.RemoveAt(0);
            }
        }

        private static int CheckedBalance(int current, int amount)
        {
            long result = (long)current + amount;
            if (result < 0 || result > int.MaxValue)
            {
                throw new InvalidOperationException("Economy transaction would create an invalid balance.");
            }

            return (int)result;
        }
    }
}
