using System;

namespace RebornBoss
{
    public enum BossType
    {
        Lillian, Vivian, Eleanor
    }

    public enum MobType
    {
        Patrol, Familiar, Guardian, BloomWisp, ThornFairy, LotusImp, ReedArcher, PaperFamiliar, MoonSentinel
    }

    public sealed class StageDefinition
    {
        private static readonly StageDefinition[] Stages =
        {
            new StageDefinition("꽃빛 요정의 숲", "릴리안 블룸", "꽃잎과 꽃고리", "만개", BossType.Lillian, 1.4f,
                (96, MobType.Patrol), (208, MobType.BloomWisp), (384, MobType.Familiar),
                (320, MobType.ThornFairy), (240, MobType.Patrol), (368, MobType.BloomWisp),
                (240, MobType.Guardian), (112, MobType.ThornFairy), (96, MobType.Familiar),
                (384, MobType.Patrol)),
            new StageDefinition("안개 요괴의 호수", "비비안 미스트우드", "안개 기습", "거울 교차", BossType.Vivian, 1.25f,
                (96, MobType.Familiar), (224, MobType.LotusImp), (384, MobType.Familiar),
                (320, MobType.ReedArcher), (240, MobType.Patrol), (352, MobType.LotusImp),
                (144, MobType.Familiar), (128, MobType.ReedArcher), (336, MobType.Familiar),
                (240, MobType.Guardian)),
            new StageDefinition("월광의 결계 신전", "엘레노어 나이트베일", "월광 열주", "교차 결계", BossType.Eleanor, 1.1f,
                (96, MobType.Guardian), (224, MobType.PaperFamiliar), (384, MobType.Familiar),
                (320, MobType.MoonSentinel), (240, MobType.Patrol), (352, MobType.PaperFamiliar),
                (384, MobType.Guardian), (128, MobType.MoonSentinel), (96, MobType.Familiar),
                (240, MobType.Guardian))
        };

        private readonly (float X, MobType Type)[] spawns;

        public string Name { get; }
        public string BossName { get; }
        public string Pattern1 { get; }
        public string Pattern2 { get; }
        public BossType Boss { get; }
        public float SpawnInterval { get; }

        private StageDefinition(string name, string bossName, string pattern1, string pattern2,
            BossType boss, float interval, params (float X, MobType Type)[] spawns)
        {
            Name = name;
            BossName = bossName;
            Pattern1 = pattern1;
            Pattern2 = pattern2;
            Boss = boss;
            SpawnInterval = interval;
            this.spawns = spawns;
        }

        public static StageDefinition Get(int stage)
        {
            if (stage < 1 || stage > Stages.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(stage));
            }
            return Stages[stage - 1];
        }

        internal (float X, MobType Type) SpawnAt(int index)
        {
            return spawns[index % spawns.Length];
        }
    }
}
