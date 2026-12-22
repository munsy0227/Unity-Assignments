using System;

namespace FallenBell
{
    public sealed class Life
    {
        public const int Capacity = 100;
        public const int RestLimit = 20;
        public const int LeapCost = 10;
        public const int MendCost = 30;

        private int ticksUntilSoul;

        public int Health { get; private set; }
        public int Souls { get; private set; }
        public bool Dead => Health == 0;

        public Life()
        {
            Revive();
        }

        public void Revive()
        {
            Health = Capacity;
            Souls = RestLimit;
            ticksUntilSoul = Journey.Hz / 5;
        }

        public void Rest()
        {
            Health = Capacity;
            Souls = Math.Max(Souls, RestLimit);
        }

        public void Tick()
        {
            if (Dead || Souls >= RestLimit)
            {
                return;
            }
            if (--ticksUntilSoul == 0)
            {
                Souls++;
                ticksUntilSoul = Journey.Hz / 5;
            }
        }

        public void Absorb(int amount)
        {
            if (!Dead && amount > 0)
            {
                Souls += Math.Min(Capacity - Souls, amount);
            }
        }

        public bool TryLeap()
        {
            return Spend(LeapCost);
        }

        public bool TryMend()
        {
            if (Health == Capacity || !Spend(MendCost))
            {
                return false;
            }
            Health = Math.Min(Capacity, Health + 25);
            return true;
        }

        public void Damage(int amount)
        {
            Health = Math.Max(0, Health - Math.Max(0, amount));
        }

        private bool Spend(int amount)
        {
            if (Dead || Souls < amount)
            {
                return false;
            }
            Souls -= amount;
            ticksUntilSoul = Journey.Hz / 5;
            return true;
        }
    }

    public struct PlayerInput
    {
        public int Move;
        public bool Jump;
        public bool Down;
        public bool Dash;
        public bool Attack;
        public bool Heal;
        public bool Interact;
    }
}
