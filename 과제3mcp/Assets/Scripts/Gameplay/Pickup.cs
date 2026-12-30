using UnityEngine;

namespace RebornBoss
{
    public enum PickupType
    {
        Score, Power, Health, Bomb
    }

    public struct Pickup
    {
        public float X { get; private set; }
        public float Y { get; private set; }
        public float Age { get; private set; }
        public PickupType Type { get; }
        public bool Attracted { get; private set; }

        internal Pickup(float x, float y, PickupType type)
        {
            X = x;
            Y = y;
            Type = type;
            Age = 0f;
            Attracted = false;
        }

        internal void Update(float seconds, Player player)
        {
            float previousAge = Age;
            Age += seconds;
            float dx = player.X - X;
            float dy = player.Y - Y;
            float distance = Mathf.Sqrt(dx * dx + dy * dy);
            bool challenging = Type == PickupType.Score || Type == PickupType.Power;
            if (distance <= (challenging ? 36f : 80f))
            {
                Attracted = true;
            }
            else if (challenging)
            {
                Attracted = false;
            }

            if (Attracted && distance > 0.001f)
            {
                float travel = Mathf.Min(distance, (challenging ? 220f : 280f) * seconds);
                X += dx * travel / distance;
                Y += dy * travel / distance;
            }
            else if (!Attracted)
            {
                float rising = Mathf.Min(seconds, Mathf.Max(0f, 0.25f - previousAge));
                Y += -40f * rising + (challenging ? 90f : 28f) * (seconds - rising);
            }
        }
    }
}
