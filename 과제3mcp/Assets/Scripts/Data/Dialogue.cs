using System;

namespace RebornBoss
{
    internal sealed class Dialogue
    {
        public readonly Art Portrait;
        public readonly string Name;
        public readonly string First;
        public readonly string Second;

        private Dialogue(Art portrait, string first, string second)
        {
            Portrait = portrait;
            Name = portrait switch
            {
                Art.LeonPortrait => "레온 애쉬포드",
                Art.LillianPortrait => "릴리안 블룸",
                Art.VivianPortrait => "비비안 미스트우드",
                Art.EleanorPortrait => "엘레노어 나이트베일",
                _ => throw new ArgumentOutOfRangeException(nameof(portrait))
            };
            First = first;
            Second = second;
        }

        public static Dialogue[] Lines(StagePhase phase, int stage)
        {
            return phase switch
            {
                StagePhase.Intro => Intro[stage - 1],
                StagePhase.BossIntro => Boss[stage - 1],
                StagePhase.ClearDialogue => Clear[stage - 1],
                StagePhase.Ending => Ending,
                _ => Array.Empty<Dialogue>()
            };
        }

        private static readonly Dialogue[][] Intro =
        {
            new Dialogue[]
            {
                new Dialogue(Art.LeonPortrait, "분명 내 방에서 잠들었는데...", "눈을 뜨니 숲이라니. 전생인가?"),
                new Dialogue(Art.LeonPortrait, "보라색 망토에 붉은 마력 문양.", "누가 봐도 최종 보스의 차림이군!"),
                new Dialogue(Art.LeonPortrait, "좋아. 이 숲을 내 영지로 삼겠다.", "큰 나무 밑에 성을 짓고 낮잠을..."),
                new Dialogue(Art.LillianPortrait, "거기, 망토 입은 분!", "발밑의 꽃부터 피해서 걸어요!"),
                new Dialogue(Art.LeonPortrait, "오, 벌써 내 등장을 알아봤나?", "숲의 지배자를 맞이할 준비는..."),
                new Dialogue(Art.LillianPortrait, "침입자를 알아본 거예요.", "그쪽 길은 요정들이 지키고 있어요."),
                new Dialogue(Art.LeonPortrait, "첫 영지에는 시련도 따르는 법!", "길만 비켜 주면 서로 편할 텐데."),
                new Dialogue(Art.LillianPortrait, "편한 건 그쪽뿐이잖아요.", "꽃 한 송이도 밟지 말고 와 봐요!"),
            },
            new Dialogue[]
            {
                new Dialogue(Art.LeonPortrait, "숲 다음은 호수인가. 훌륭하군!", "여름 별장에 어울리는 경치다."),
                new Dialogue(Art.VivianPortrait, "별장 주인은 안개 속에서도 잘 보이네.", "그 뻔뻔한 망토 덕분인가?"),
                new Dialogue(Art.LeonPortrait, "레온 애쉬포드다. 이름을 기억해 둬라.", "호수를 차지하면 배도 한 척..."),
                new Dialogue(Art.VivianPortrait, "배보다 길 찾는 법부터 배우지?", "안개 속에선 같은 자리만 돌 텐데."),
                new Dialogue(Art.LeonPortrait, "최종 보스에게 길을 잃는다는 말은 없다.", "새 영지를 꼼꼼히 둘러보는 거다!"),
                new Dialogue(Art.VivianPortrait, "좋아, 그럼 우리 사역마들을 따라와.", "다들 길 안내에는 소질이 없지만."),
                new Dialogue(Art.LeonPortrait, "괜찮다. 마력 구슬은 잘 줍고 있으니.", "이쪽이 영지 조사에 더 도움이 된다."),
                new Dialogue(Art.VivianPortrait, "그 구슬 따라 물에 빠지진 말고.", "호수에 손님 하나 더 건지고 싶진 않아."),
            },
            new Dialogue[]
            {
                new Dialogue(Art.LeonPortrait, "숲과 호수를 지나 드디어 신전이다!", "저 안에 내 왕좌가 있겠지?"),
                new Dialogue(Art.EleanorPortrait, "발을 멈춰라, 레온 애쉬포드.", "이곳은 루미나리아의 마지막 결계다."),
                new Dialogue(Art.LeonPortrait, "벌써 내 이름이 알려졌나?", "역시 지배자는 등장부터 남다르군."),
                new Dialogue(Art.EleanorPortrait, "꽃을 밟고 호수를 시끄럽게 만든 자라더군.", "네가 지나온 곳에서 연락을 받았다."),
                new Dialogue(Art.LeonPortrait, "소문은 늘 과장되는 법이지.", "나는 조용히 살 땅을 찾을 뿐이다."),
                new Dialogue(Art.EleanorPortrait, "그 땅에는 이미 살아가는 이들이 있다.", "그들의 평온도 생각해 보았나?"),
                new Dialogue(Art.LeonPortrait, "내가 지배하면 모두 편해질 것이다!", "아마도. 우선 왕좌부터 확인하고..."),
                new Dialogue(Art.EleanorPortrait, "그 대답이라면 길을 열 수 없다.", "결계의 흐름을 읽어야 나를 만날 것이다."),
            },
        };

        private static readonly Dialogue[][] Boss =
        {
            new Dialogue[]
            {
                new Dialogue(Art.LeonPortrait, "드디어 이 숲의 책임자를 찾았군!", "오늘부터 이곳은 내 영지다!"),
                new Dialogue(Art.LillianPortrait, "남의 집에 들어오자마자 무슨 소리예요?", "저는 이 숲을 지키는 릴리안이에요."),
                new Dialogue(Art.LeonPortrait, "레온 애쉬포드. 곧 이세계의 최종 보스.", "통치에 앞서 나무 그늘부터..."),
                new Dialogue(Art.LillianPortrait, "그 통치라는 게 설마 낮잠인가요?", "요정들이 일하는 동안 혼자만요?"),
                new Dialogue(Art.LeonPortrait, "최종 보스에게도 휴식은 필요하다.", "싸우지 않고 영지를 얻을 방법은..."),
                new Dialogue(Art.LillianPortrait, "있죠. 정복하겠다는 말부터 거둬요.", "그러면 손님용 그늘은 빌려줄게요."),
                new Dialogue(Art.LeonPortrait, "빌리는 건 최종 보스답지 않다!", "초록 구슬쯤은 주워 줄 수도 있다만."),
                new Dialogue(Art.LillianPortrait, "흘린 마력을 치워 주면 좋긴 하죠.", "그걸로 주인이 되는 건 아니에요."),
                new Dialogue(Art.LeonPortrait, "P 문양의 마력까지 모으면...", "내 마법도 훨씬 넓게 퍼질 테지!"),
                new Dialogue(Art.LillianPortrait, "힘을 모을 생각만 가득하네요.", "꽃을 피할 생각도 좀 해 줘요."),
                new Dialogue(Art.LeonPortrait, "꽃만 피하면 길을 열어 주겠나?", "나도 품위 없는 정복은 사양이지."),
                new Dialogue(Art.LillianPortrait, "우리 숲을 빼앗으려는 동안은 안 돼요.", "요정들 대신 제가 상대할게요."),
                new Dialogue(Art.LeonPortrait, "좋다! 최종 보스의 첫 무대를 열겠다!", "레온 애쉬포드, 영지 확보를 개시한다!"),
                new Dialogue(Art.LillianPortrait, "첫 무대부터 남의 집이라니...", "꽃잎 사이로 잘 피해 보세요!"),
            },
            new Dialogue[]
            {
                new Dialogue(Art.VivianPortrait, "안개를 뚫고 왔네. 제법인데?", "신발은 아직 마른 편이야?"),
                new Dialogue(Art.LeonPortrait, "위대한 정복자에게 그 정도는 문제없다!", "망토 끝이 좀 무거워졌을 뿐이다."),
                new Dialogue(Art.VivianPortrait, "호수 주인이 되겠다는 사람이 물을 싫어해?", "관리하기 힘들겠는걸."),
                new Dialogue(Art.LeonPortrait, "관리는 유능한 부하에게 맡기면 된다.", "나는 경치와 낮잠을 담당하지."),
                new Dialogue(Art.VivianPortrait, "직책 배분은 빠르네. 동의는 받았고?", "여기 주민들은 제법 까다로워."),
                new Dialogue(Art.LeonPortrait, "그대가 대표라면 이야기하자.", "햇볕 좋은 물가만 내주면..."),
                new Dialogue(Art.VivianPortrait, "여긴 안개가 자주 끼는데.", "장소부터 잘못 골랐구나."),
                new Dialogue(Art.LeonPortrait, "그럼 안개도 내 영지의 장식으로 삼겠다!", "신비로운 최종 보스에게 어울리지."),
                new Dialogue(Art.VivianPortrait, "말은 잘하네. 발도 그만큼 빠를까?", "내 마법은 네가 있던 자리를 기억해."),
                new Dialogue(Art.LeonPortrait, "나를 계속 따라오는 마법인가?", "사생활은 지켜 줬으면 하는데."),
                new Dialogue(Art.VivianPortrait, "쏘고 나면 따라가지 않아.", "거기 서 있지만 않으면 되지."),
                new Dialogue(Art.LeonPortrait, "친절한 설명이군. 이미 내 편이 된 건가?", "그럼 전투는 생략해도..."),
                new Dialogue(Art.VivianPortrait, "네가 호수를 포기하면 생략해 줄게.", "아니면 양쪽 안개를 잘 봐."),
                new Dialogue(Art.LeonPortrait, "좋다! 젖은 망토의 원한을 보여 주겠다!", "호수 영지 확보, 지금 시작이다!"),
            },
            new Dialogue[]
            {
                new Dialogue(Art.EleanorPortrait, "마지막 결계 앞까지 왔구나.", "돌아가겠다면 지금도 늦지 않았다."),
                new Dialogue(Art.LeonPortrait, "여기까지 왔는데 돌아갈 수는 없지!", "왕좌에서 쉬기 직전이란 말이다."),
                new Dialogue(Art.EleanorPortrait, "이 결계는 누군가의 휴식을 위해 세운 게 아니다.", "숲과 호수, 그곳의 삶을 지키고 있다."),
                new Dialogue(Art.LeonPortrait, "그렇다면 내가 지켜 주면 되지 않나?", "아주 강한 최종 보스가 말이다."),
                new Dialogue(Art.EleanorPortrait, "지킨다는 말에는 책임이 따른다.", "귀찮아지면 잠들어 버릴 생각인가?"),
                new Dialogue(Art.LeonPortrait, "중요한 일에는 일어나겠다.", "낮잠 시간만 조금 피해 준다면..."),
                new Dialogue(Art.EleanorPortrait, "그 정도 각오로 이곳을 맡길 수는 없다.", "월광의 흐름이 네 답을 시험할 것이다."),
                new Dialogue(Art.LeonPortrait, "시험이라니. 전생해서도 시험인가!", "정복 계획에 없던 항목인데."),
                new Dialogue(Art.EleanorPortrait, "힘만으로는 결계의 길을 읽지 못한다.", "움직이는 빛과 남겨 둔 틈을 보아라."),
                new Dialogue(Art.LeonPortrait, "틈을 남겼다는 건 통과하라는 뜻 아닌가?", "그렇다면 정정당당하게 지나가겠다!"),
                new Dialogue(Art.EleanorPortrait, "지나갈 길은 있다. 빼앗을 권리는 없다.", "그 차이를 기억해 두어라."),
                new Dialogue(Art.LeonPortrait, "왕좌에 앉으면 천천히 생각해 보지.", "지금은 망토를 펴는 게 먼저다!"),
                new Dialogue(Art.EleanorPortrait, "좋다. 루미나리아의 마지막 수호자로서,", "네가 짊어지려는 무게를 보여 주겠다."),
                new Dialogue(Art.LeonPortrait, "레온 애쉬포드, 마지막 결계에 도전한다!", "오늘 안에는 꼭 낮잠을 자고 말겠다!"),
            },
        };

        private static readonly Dialogue[][] Clear =
        {
            new Dialogue[]
            {
                new Dialogue(Art.LeonPortrait, "보았나! 이 숲은 이제 내 영지다!", "가장 넓은 나무 그늘로 안내해라!"),
                new Dialogue(Art.LillianPortrait, "꽃부터 다치지 않았는지 볼 거예요.", "그 망토로 꺾인 가지나 받쳐 줘요."),
                new Dialogue(Art.LeonPortrait, "정복자에게 정원 일을 시키는 건가?", "아직 승리 선언도 끝나지 않았는데!"),
                new Dialogue(Art.LillianPortrait, "주인이라면서요. 돌보는 것도 해야죠.", "호수 쪽에는 비비안이 기다리고 있어요."),
                new Dialogue(Art.LeonPortrait, "호수라면 더 좋은 낮잠 자리가 있겠군.", "숲 관리는 잠시 맡기겠다!"),
                new Dialogue(Art.LillianPortrait, "정말 듣고 싶은 말만 듣네요.", "나중에 꽃밭 수리하러 꼭 돌아와요!"),
            },
            new Dialogue[]
            {
                new Dialogue(Art.LeonPortrait, "이제 숲과 호수까지 내 영지다!", "물가에 의자부터 놓아야겠군."),
                new Dialogue(Art.VivianPortrait, "좋아. 의자는 네가 옮겨.", "안개 걷는 일과 물길 청소도 있고."),
                new Dialogue(Art.LeonPortrait, "잠깐. 영지가 늘면 쉬는 곳도 늘어야지,", "왜 할 일부터 늘어나는 거지?"),
                new Dialogue(Art.VivianPortrait, "주인 노릇이란 게 대개 그래.", "신전에 가면 더 자세히 배울 거야."),
                new Dialogue(Art.LeonPortrait, "마지막 결계만 넘으면 왕좌가 기다린다!", "그때야말로 아무 일도 하지 않겠다!"),
                new Dialogue(Art.VivianPortrait, "엘레노어가 그 말을 좋아하겠네.", "가 봐. 젖은 망토는 네가 말리고."),
            },
            new Dialogue[]
            {
                new Dialogue(Art.EleanorPortrait, "결계가 네 힘을 인정했구나.", "하지만 이곳의 삶까지 네 것이 된 건 아니다."),
                new Dialogue(Art.LeonPortrait, "나는 약속을 지킨다. 주민들은 건드리지 않겠다.", "그저 편히 쉴 왕좌가 필요했을 뿐이다."),
                new Dialogue(Art.EleanorPortrait, "그렇다면 네 힘으로 지켜야 할 것도 알겠지.", "숲과 호수에서 온 이들을 만나 보아라."),
                new Dialogue(Art.LillianPortrait, "새 주인님께 드릴 일이 잔뜩 있어요!", "꽃밭 수리부터 잊지 않으셨죠?"),
                new Dialogue(Art.VivianPortrait, "호수 청소 명단에도 이름 올려 뒀어.", "왕좌는 우리가 준비했으니 걱정 마."),
                new Dialogue(Art.LeonPortrait, "왕좌! 드디어 정복의 결실이로군!", "설마 거기까지 일이 따라오진 않겠지?"),
            },
        };

        private static readonly Dialogue[] Ending =
        {
            new Dialogue(Art.LeonPortrait, "드디어 루미나리아의 지배자가 되었다!", "이 왕좌에서 영원한 낮잠을... 어?"),
            new Dialogue(Art.LillianPortrait, "앉으면 꽃이 피는 의자예요!", "요정들이 축하 선물로 꾸몄어요."),
            new Dialogue(Art.LeonPortrait, "꽃가루 때문에 재채기가 멈추질 않는데!", "위엄 있는 즉위식은 어디로 간 거지?"),
            new Dialogue(Art.VivianPortrait, "의자 밑에는 호수 안개도 조금 넣었어.", "덕분에 신전 바닥이 촉촉하겠지?"),
            new Dialogue(Art.EleanorPortrait, "바닥을 닦은 뒤에는 주민들의 이야기를 들어라.", "새 지배자를 기다리는 이들이 많다."),
            new Dialogue(Art.LillianPortrait, "꽃밭 수리요!", "그리고 숲길에 망토 끌고 다니지 마세요!"),
            new Dialogue(Art.VivianPortrait, "호수 물길 청소도 내일 아침이야.", "늦잠 자면 깨우러 올 테니까."),
            new Dialogue(Art.LeonPortrait, "세계를 정복했는데 왜 할 일이 더 많아진 거지?", "내 낮잠 계획부터 다시 세워야겠군..."),
        };
    }
}
