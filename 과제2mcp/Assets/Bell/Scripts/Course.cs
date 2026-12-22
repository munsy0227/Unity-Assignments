using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallenBell
{
    public enum Surface
    {
        Stone,
        Perch,
        Crumbling,
        Floating
    }

    public sealed class Ledge
    {
        public readonly float Left;
        public readonly float Right;
        public readonly float Base;
        public readonly Surface Kind;
        public readonly float Phase;
        public float Y { get; private set; }
        public float LastY { get; private set; }
        public int Cracks { get; private set; }
        public float Width => Right - Left;
        public float Center => (Left + Right) * 0.5f;
        public bool Gone => Cracks > 49;
        public bool Safe => Kind == Surface.Stone;

        public Ledge(float left, float width, float y, Surface kind)
        {
            Left = left;
            Right = left + width;
            Base = Y = LastY = y;
            Kind = kind;
            Phase = left * 0.42f;
        }

        public bool Contains(float x, float padding = 0)
        {
            return !Gone && x >= Left - padding && x <= Right + padding;
        }

        public void Step(int tick, bool occupied)
        {
            LastY = Y;
            if (Kind == Surface.Floating)
            {
                Y = Base + 0.49f * Mathf.Sin(tick * 0.026f) + 0.09f * Mathf.Sin(tick * 0.055f + Phase);
            }
            if (Kind == Surface.Crumbling && (occupied || Cracks > 0))
            {
                Cracks = (Cracks + 1) % 170;
            }
        }
    }

    public sealed class Course
    {
        public static readonly string[] Scenes = { "Greenwood", "Tidemourn", "RedCrown" };
        public static readonly string[] Names = { "저주받은 숲", "침몰한 왕국", "붉은 달의 성" };
        public static readonly string[] BossNames = { "숲의 수호자", "심연의 기사", "몰락한 국왕" };
        public readonly int Index;
        public readonly List<Ledge> Ground = new();
        public readonly List<Enemy> Enemies = new();
        public readonly List<Vector2> Thorns = new();
        public readonly List<Vector2> Faults = new();
        public readonly List<Vector2> Wisps = new();
        public readonly List<(float x, string text)> Hints = new();
        public readonly float[] Bells = new float[3];
        public float InnerGate { get; private set; }
        public float OuterGate { get; private set; }
        public float Arena { get; private set; }
        public float Exit { get; private set; }
        public float BelfryHeight { get; private set; }
        public Enemy Boss => Enemies[Enemies.Count - 1];

        private Ledge floor;
        private float Edge => floor.Right;

        public Course(int index)
        {
            Index = index;
            floor = Add(-8, 18, 0);
            if (index == 0)
            {
                Forest();
            }
            else if (index == 1)
            {
                Cathedral();
            }
            else
            {
                Citadel();
            }
            Shrine(2);
            Arena = Edge;
            floor = Add(Arena, index == 2 ? 19 : 31, 0);
            if (Index == 1)
            {
                Add(Arena + 2.4f, 3.1f, 1.45f, Surface.Floating);
                Add(Arena + 10.8f, 3.1f, 1.45f, Surface.Floating);
            }
            Enemies.Add(new Enemy(Index, floor, Arena + 12.2f, true));
            Exit = Arena + 21;
            if (index == 2)
            {
                // A quiet ascent after the king. There are no enemies or lethal falls here.
                Step(1.45f, 4.2f, 1.15f);
                Step(1.7f, 4.1f, 2.25f);
                Step(1.6f, 4.1f, 3.35f);
                Step(1.55f, 17, 4.4f);
                Exit = floor.Left + 5.5f;
                BelfryHeight = floor.Y;
            }
        }

        private Ledge Add(float left, float width, float height, Surface kind = Surface.Stone)
        {
            var ledge = new Ledge(left, width, height, kind);
            Ground.Add(ledge);
            return ledge;
        }

        // Gaps are measured from the end of the previous route segment.
        private void Step(float gap, float width, float y, Surface kind = Surface.Stone)
        {
            floor = Add(Edge + gap, width, y, kind);
        }

        private void Battle(float gap, float length, float y, params int[] enemies)
        {
            Step(gap, length, y);
            for (int i = 0; i < enemies.Length; i++)
            {
                float x = floor.Left + length * (i + 1f) / (enemies.Length + 0.6f);
                Enemies.Add(new Enemy(enemies[i], floor, x));
            }
        }

        private void Guard(int type)
        {
            Step(1.8f, 16, 0);
            var guard = new Enemy(type, floor, floor.Left + 8.5f, false, true);
            Enemies.Add(guard);
        }

        private void Shrine(int number)
        {
            Step(1.5f, 12, 0);
            Bells[number] = floor.Left + 5;
        }

        private void Memory(float offset, float height)
        {
            var ledge = Add(floor.Left + offset, 3.1f, floor.Base + height, Surface.Perch);
            Wisps.Add(new Vector2(ledge.Center, ledge.Base + 0.75f));
        }

        private void Hint(float offset, string message)
        {
            Hints.Add((floor.Left + offset, message));
        }

        private void Briars(float offset)
        {
            Thorns.Add(new Vector2(floor.Left + offset, floor.Base));
        }

        private void Rocks(float offset)
        {
            Faults.Add(new Vector2(floor.Left + offset, floor.Base));
        }

        private void Forest()
        {
            Hint(8, "A   D    이동      ·      Space    점프");
            Step(2, 6, 0.65f);
            Battle(2.3f, 15, 0, 0);
            Hint(0, "J    검으로 베기      ·      길게 눌러 연속 공격");
            Step(2.1f, 10, 0.4f);
            Hint(1, "Space    공중에서 한 번 더 점프      −10 SP");
            Step(4.9f, 7, 0.6f);
            Battle(2, 15, 0, 0, 0);
            Memory(6.6f, 2.5f);
            Hint(0, "높은 샛길의 푸른 영혼을 만나면 검에 힘이 깃듭니다");
            Step(2.4f, 12, 0);
            Hint(1, "Shift    대시      ·      가시덩굴을 뛰어넘으세요");
            Briars(6.8f);
            Step(2.6f, 4.5f, 1.05f);
            Step(2.7f, 4, 2, Surface.Crumbling);
            Battle(2.5f, 14, 0.8f, 0, 0);
            Hint(0, "K    영혼 30을 써서 체력 25 회복");
            Step(2, 9, 0);
            Hint(0, "주황빛 봉인을 지키는 망자를 쓰러뜨리세요");
            Guard(0);
            InnerGate = Edge;
            Step(2.4f, 5, 1.15f);
            Step(2.5f, 5, 2.25f);
            Step(2.5f, 3.4f, 2.25f, Surface.Crumbling);
            Battle(3.7f, 18, 0.9f, 0, 0, 0);
            Add(floor.Left + 5.1f, 4.3f, 2.85f, Surface.Perch);
            Step(2.3f, 13.5f, 0);
            Briars(4.5f);
            Briars(10.4f);
            Step(2.4f, 3.9f, 0.9f, Surface.Crumbling);
            Battle(2.7f, 14, 1.4f, 0, 0);
            Step(2.4f, 7, 0);
            Step(2.7f, 4, 1.2f, Surface.Crumbling);
            Step(2.5f, 3, 1.8f, Surface.Crumbling);
            Step(3.1f, 7.5f, 0);
            Hint(0, "묘지 너머에서 작은 종소리가 들립니다");
            Guard(0);
            Shrine(1);
            Hint(0, "작은 종이 울리면 이곳에서 다시 깨어납니다");
            Step(2.3f, 14, 0);
            Briars(5);
            Briars(11.2f);
            Battle(3, 13, 0.5f, 0, 0);
            Step(2, 4, 1.5f, Surface.Crumbling);
            Step(3.2f, 4, 2.2f);
            Step(4.6f, 7, 1);
            Battle(2, 18, 0, 0, 0, 0);
            Memory(5, 2.3f);
            Guard(0);
            OuterGate = Edge;
            Step(1.9f, 14, 0);
            Briars(6.8f);
            Add(floor.Left + 5.2f, 3.2f, 1.9f, Surface.Perch);
            Step(2.35f, 4.2f, 1.15f);
            Step(2.6f, 3.5f, 2.2f, Surface.Crumbling);
            Battle(3.4f, 13, 1.65f, 0, 0);
            Step(2.9f, 3.7f, 0.7f, Surface.Crumbling);
            Step(3.6f, 4.3f, 0, Surface.Crumbling);
            Battle(2.3f, 15, 0, 0, 0);
            Step(2.5f, 9, 0);
            Briars(4);
            Step(3, 3.6f, 1.2f, Surface.Crumbling);
            Step(3, 3.6f, 0, Surface.Crumbling);
            Step(3, 3.6f, 1, Surface.Crumbling);
            Battle(2, 16, 0, 0, 0);
            Step(2.6f, 7, 1.2f);
            Step(4.7f, 8, 0.4f);
            Guard(0);
        }

        private void Cathedral()
        {
            Hint(8, "물 위에 뜬 석관을 따라 성당으로 건너가세요");
            Step(2, 4, 0, Surface.Floating);
            Step(2, 4, 0.5f, Surface.Floating);
            Battle(2.2f, 15, 0, 1);
            Hint(0, "조준선이 멈추면 뛰어올라 화살을 피하세요");
            Step(3, 6, 0.8f);
            Step(3, 4, 0.1f, Surface.Floating);
            Battle(2.5f, 16, 0, 0, 1);
            Memory(8, 2.2f);
            Guard(1);
            InnerGate = Edge;
            Step(2.4f, 9, 0.8f);
            Hint(0, "서로 다른 높이로 떠오르는 석관을 딛고 지하 예배당을 건너세요");
            Step(2.3f, 3.2f, 0.1f, Surface.Floating);
            Step(2.4f, 3.7f, 0.6f, Surface.Floating);
            Battle(2.5f, 13.5f, 1.2f, 1, 0);
            Add(floor.Left + 6.5f, 3.3f, 3.1f, Surface.Perch);
            Step(2.7f, 4, 1.9f, Surface.Crumbling);
            Step(3.6f, 4.7f, 0.6f, Surface.Floating);
            Step(3.2f, 4.1f, 0, Surface.Floating);
            Battle(2.2f, 17, 0.3f, 0, 1, 0);
            Step(2.5f, 3.4f, 0.3f, Surface.Floating);
            Step(3, 4, 1.1f, Surface.Floating);
            Step(2.4f, 7, 1.8f);
            Battle(3.2f, 18, 0, 1, 0, 1);
            Step(2.3f, 3.2f, 0, Surface.Crumbling);
            Step(2.3f, 4.6f, 0.5f, Surface.Floating);
            Step(3.4f, 5, 1);
            Step(2.2f, 5, 1.9f);
            Battle(4, 14, 0, 0, 1);
            Guard(1);
            Shrine(1);
            Step(2, 3.8f, 0, Surface.Floating);
            Step(2.8f, 3.8f, 1, Surface.Crumbling);
            Step(2.6f, 4.1f, 1, Surface.Floating);
            Battle(3, 18, 0, 1, 0, 1);
            Step(3, 8, 0.4f);
            Hint(0.4f, "넓은 틈에서는 공중 점프나 점프 정점의 대시를 써 보세요");
            Memory(2.8f, 2.4f);
            Step(4.8f, 6, 0);
            Battle(2, 15, 0.3f, 1, 1);
            Guard(1);
            OuterGate = Edge;
            Step(2.2f, 5, 1.15f);
            Step(2.25f, 3.9f, 1.9f, Surface.Crumbling);
            Step(2.9f, 6.2f, 2.55f);
            Battle(4.7f, 17.5f, 1.55f, 1, 0, 1);
            Step(2.8f, 3.8f, 0.3f, Surface.Floating);
            Step(3.1f, 4.5f, 0.6f, Surface.Floating);
            Step(2.3f, 3.3f, 1.25f, Surface.Crumbling);
            Battle(2.9f, 16, 0.75f, 0, 1);
            Add(floor.Left + 5.3f, 4, 2.65f, Surface.Perch);
            Step(2, 3, 0.4f, Surface.Floating);
            Step(2.1f, 3.7f, 0.9f, Surface.Floating);
            Step(2.6f, 3, 1.2f, Surface.Floating);
            Step(3.4f, 5, 0.4f);
            Battle(3, 18, 0, 0, 1, 0);
            Step(3, 4, 0.8f, Surface.Crumbling);
            Step(3.5f, 4, 1, Surface.Floating);
            Step(2.5f, 7.2f, 0);
            Guard(1);
        }

        private void Citadel()
        {
            Hint(8, "돌가루가 떨어지는 자리에는 잠시 뒤 낙석이 쏟아집니다");
            Step(2, 17, 0);
            Rocks(5);
            Rocks(11);
            Battle(2.4f, 16, 0.4f, 2);
            Hint(0, "근위병이 방패를 내리면 등 뒤를 노리세요");
            Step(2, 5, 1.3f);
            Step(2.5f, 3, 2.2f, Surface.Crumbling);
            Battle(3.5f, 18, 0, 2, 1);
            Memory(10, 2.6f);
            Guard(2);
            InnerGate = Edge;
            Step(2, 13, 0.8f);
            Rocks(4.3f);
            Rocks(10);
            Step(2.35f, 4.6f, 1.75f);
            Step(2.7f, 3.5f, 2.6f, Surface.Crumbling);
            Battle(3.5f, 16, 1.3f, 0, 2);
            Add(floor.Left + 7.1f, 4.3f, 3.25f, Surface.Perch);
            Step(2.6f, 9.5f, 0.55f);
            Briars(4.7f);
            Step(2.4f, 3.1f, 0, Surface.Crumbling);
            Battle(2.55f, 17, 0, 2, 1, 0);
            Step(2, 17, 0);
            Rocks(4.5f);
            Briars(8.7f);
            Rocks(13.5f);
            Battle(2, 16, 0, 0, 2);
            Step(2, 3.6f, 1, Surface.Crumbling);
            Step(2.5f, 3.5f, 1.6f, Surface.Crumbling);
            Step(3, 5, 2.5f);
            Step(4.4f, 6, 0);
            Battle(2.2f, 19, 0, 1, 2, 0);
            Guard(2);
            Shrine(1);
            Step(2, 14, 0);
            Rocks(5);
            Rocks(9.6f);
            Step(3, 5, 1.1f);
            Hint(-2, "공중에서 다시 뛰거나 가장 높이 올랐을 때 대시하세요");
            Step(4.9f, 8, 1.8f);
            Battle(3, 20, 0, 2, 1, 2);
            Guard(2);
            OuterGate = Edge;
            Step(2.1f, 13, 0.45f);
            Rocks(5.5f);
            Rocks(11);
            Step(2.55f, 3.8f, 1.55f);
            Step(2.6f, 3.7f, 2.65f, Surface.Crumbling);
            Battle(3.7f, 16, 1.4f, 2, 2);
            Step(2.55f, 4.2f, 0.3f, Surface.Crumbling);
            Step(3.3f, 4.1f, 0, Surface.Crumbling);
            Battle(2.25f, 19, 0, 1, 0, 2);
            Add(floor.Left + 6f, 4.5f, 2f, Surface.Perch);
            Step(3, 6, 0);
            Memory(1.5f, 2.8f);
            Step(2, 3.4f, 1, Surface.Crumbling);
            Step(2.5f, 3.4f, 1.75f, Surface.Crumbling);
            Step(3, 3.5f, 2.1f, Surface.Crumbling);
            Battle(3, 18, 0, 2, 0, 1);
            Step(2.5f, 17, 0.25f);
            Briars(4);
            Rocks(8);
            Briars(12.5f);
            Battle(3, 14, 0, 1, 2);
            Step(2.5f, 5, 1);
            Step(3.1f, 3, 2.3f, Surface.Crumbling);
            Step(3.6f, 6, 0);
            Guard(2);
        }
    }
}
