using Antlr4.Runtime;

using System;
using System.Collections.Generic;
using System.Text.Json;

using static Antlr4.Runtime.Atn.SemanticContext;

namespace SatiLang
{
    // ============================
    // 1. 상태 정의
    // ============================

    public enum SatiState
    {
        Calm,
        Focused,
        Distracted,
        HindranceActive,
        Insight
    }

    public class SatiContext
    {
        public int Focus { get; set; } = 50;
        public int Calmness { get; set; } = 50;
        public int HindranceLevel { get; set; } = 0;
        public int Mindfulness { get; set; } = 50;
        public int InsightLevel { get; set; } = 0;

        public SatiState State { get; set; } = SatiState.Calm;

        // ★ 칠각지 상태 저장소 추가
        public Dictionary<string, int> BojjhangaLevels { get; set; } = new()
    {
        { "sati", 0 },
        { "dhamma_vicaya", 0 },
        { "viriya", 0 },
        { "piti", 0 },
        { "passaddhi", 0 },
        { "samadhi", 0 },
        { "upekkha", 0 }
    };

        public void Clamp()
        {
            Focus = Math.Clamp(Focus, 0, 100);
            Calmness = Math.Clamp(Calmness, 0, 100);
            HindranceLevel = Math.Clamp(HindranceLevel, 0, 100);
            Mindfulness = Math.Clamp(Mindfulness, 0, 100);
            InsightLevel = Math.Clamp(InsightLevel, 0, 100);
            var rnd = new Random();
            // 칠각지도 0~100 범위로 제한
            foreach (var key in BojjhangaLevels.Keys.ToList())
                //  BojjhangaLevels[key] = Math.Clamp(BojjhangaLevels[key], 0, 100);
                BojjhangaLevels[key] += rnd.Next(0, 2); // 자연 증가
        }

        public SatiContext Clone()
        {
            return new SatiContext
            {
                Focus = this.Focus,
                Calmness = this.Calmness,
                HindranceLevel = this.HindranceLevel,
                Mindfulness = this.Mindfulness,
                InsightLevel = this.InsightLevel,
                State = this.State,
                BojjhangaLevels = new Dictionary<string, int>(this.BojjhangaLevels)
            };
        }
    }

    // ============================
    // 2. 수행 로그
    // ============================

    public class PracticeLog
    {
        public DateTime Timestamp { get; set; }
        public string Practice { get; set; } = "";
        public SatiContext Before { get; set; } = new();
        public SatiContext After { get; set; } = new();
    }

    public static class SatiEffect
    {

        public static double CalculateEffect(SatiContext before, SatiContext after)
        {
            // 기존 상태 변화량
            double focusGain = after.Focus - before.Focus;
            double calmGain = after.Calmness - before.Calmness;
            double hindranceDrop = before.HindranceLevel - after.HindranceLevel;
            double insightGain = after.InsightLevel - before.InsightLevel;

            // ★ 칠각지 변화량 반영
            double bojjhangaGain = 0;

            foreach (var key in before.BojjhangaLevels.Keys)
            {
                int diff = after.BojjhangaLevels[key] - before.BojjhangaLevels[key];

                // 칠각지별 가중치 (수행 이론 기반)
                bojjhangaGain += key switch
                {
                    "sati" => diff * 0.5,  // 알아차림 증가
                    "dhamma_vicaya" => diff * 0.7,  // 진리 조사 증가
                    "viriya" => diff * 0.6,  // 정진 증가
                    "piti" => diff * 0.4,  // 희열 증가
                    "passaddhi" => diff * 0.5,  // 경안 증가
                    "samadhi" => diff * 1.0,  // 집중 증가
                    "upekkha" => diff * 1.2,  // 평정 증가
                    _ => 0
                };
            }

            // ★ 전체 효과 점수 계산
            return
                focusGain * 0.4 +
                calmGain * 0.3 +
                hindranceDrop * 0.2 +
                insightGain * 0.1 +
                bojjhangaGain;
        }
    }

    // ============================
    // 3. 규칙 기반 추천 엔진
    // ============================

    public class SatiRecommendationEngine
    {
        public string Recommend(SatiContext ctx)
        {
            var b = ctx.BojjhangaLevels;
            // -------------------------
            // 1. 장애가 아주 높을 때: 긴급 처리
            // -------------------------
            if (ctx.HindranceLevel > 80)
                return "arise craving -> apply sati -> result extinguish";

            // -------------------------
            // 2. 장애가 중간일 때: 경안(passaddhi)로 장애를 줄이는 방향
            // -------------------------
            if (ctx.HindranceLevel > 50)
            {
                // 경안각지가 낮으면 먼저 올려서 장애를 부드럽게 낮춘다
                if (b["passaddhi"] < 40)
                    return "awaken passaddhi";

                // 그 다음 분노/불만을 다루는 수행
                return "arise anger -> apply sati -> result calm";
            }

            // -------------------------
            // 2. 칠각지 기반 추천
            // -------------------------
      
            // -------------------------
            // 3. 장애가 낮을 때: 칠각지 활성화 중심
            // -------------------------
            // 염(sati)이 낮으면 가장 먼저 올린다
            if (b["sati"] < 30)
                return "arise sati";

            // 진리 조사(dhamma_vicaya)가 낮으면 통찰 기반 수행으로 연결
            if (b["dhamma_vicaya"] < 30)
                return "awaken dhamma_vicaya";

            // 정진(viriya)이 낮으면 에너지 올리기
            if (b["viriya"] < 30)
                return "awaken viriya";

            // 희(piti)가 낮으면 수행을 즐거움과 연결
            if (b["piti"] < 30)
                return "awaken piti";

            // 경안(passaddhi)가 낮으면 몸·마음의 가벼움
            if (b["passaddhi"] < 30)
                return "awaken passaddhi";

            // 삼매(samadhi)가 낮으면 집중 강화
            if (b["samadhi"] < 30)
                return "awaken samadhi";

            // 사(upekkha)가 낮으면 평정과 바라봄
            if (b["upekkha"] < 30)
                return "awaken upekkha";

            // -------------------------
            // 3. 집중/평온 기반
            // -------------------------
            if (ctx.Focus < 30)
                return "inhale long";

            if (ctx.Focus < 60)
                return "observe body sensation";

            if (ctx.Calmness < 30)
                return "exhale refined";

            if (ctx.Calmness < 60)
                return "observe feeling neutrality";

            // -------------------------
            // 4. 통찰 기반
            // -------------------------
            if (ctx.InsightLevel > 70)
                return "observe dhamma nonself";

            if (ctx.InsightLevel > 40)
                return "observe dhamma impermanence";

            // -------------------------
            // 5. 기본 추천
            // -------------------------
            return "observe mind clarity";
        }
    }

    // ============================
    // 4. 학습 기반 추천 엔진
    // ============================

    public class SatiLearningRecommender
    {
        private readonly List<PracticeLog> _logs;

        public SatiLearningRecommender(List<PracticeLog> logs)
        {
            _logs = logs;
        }

        public string Recommend(SatiContext current)
        {
            if (_logs.Count == 0)
                return "observe mind clarity";

            // 1. 현재 상태와 비슷한 로그 찾기
            var similarLogs = _logs
                .Select(log => new
                {
                    Log = log,
                    Distance = StateDistance(current, log.Before)
                })
                .OrderBy(x => x.Distance)
                .Take(20)
                .ToList();

            // 2. 수행별 평균 효과 계산
            var grouped = similarLogs
                .GroupBy(x => x.Log.Practice)
                .Select(g => new
                {
                    Practice = g.Key,
                    AvgEffect = g.Average(x => SatiEffect.CalculateEffect(x.Log.Before, x.Log.After))
                })
                .OrderByDescending(x => x.AvgEffect)
                .ToList();

            return grouped.First().Practice;
        }

        //private double CalculateEffect(SatiContext before, SatiContext after)
        //{
        //    double focusGain = after.Focus - before.Focus;
        //    double calmGain = after.Calmness - before.Calmness;
        //    double hindranceDrop = before.HindranceLevel - after.HindranceLevel;
        //    double insightGain = after.InsightLevel - before.InsightLevel;

        //    // ★ 칠각지 변화량 반영
        //    double bojjhangaGain = 0;
        //    foreach (var key in before.BojjhangaLevels.Keys)
        //    {
        //        int diff = after.BojjhangaLevels[key] - before.BojjhangaLevels[key];

        //        // 각 요소별 가중치
        //        bojjhangaGain += key switch
        //        {
        //            "sati" => diff * 0.5,
        //            "dhamma_vicaya" => diff * 0.7,
        //            "viriya" => diff * 0.6,
        //            "piti" => diff * 0.4,
        //            "passaddhi" => diff * 0.5,
        //            "samadhi" => diff * 1.0,
        //            "upekkha" => diff * 1.2,
        //            _ => 0
        //        };
        //    }

        //    return
        //        focusGain * 0.4 +
        //        calmGain * 0.3 +
        //        hindranceDrop * 0.2 +
        //        insightGain * 0.1 +
        //        bojjhangaGain;
        //}

        private double StateDistance(SatiContext a, SatiContext b)
        {
            double baseDist =
                Math.Pow(a.Focus - b.Focus, 2) +
                Math.Pow(a.Calmness - b.Calmness, 2) +
                Math.Pow(a.HindranceLevel - b.HindranceLevel, 2) +
                Math.Pow(a.Mindfulness - b.Mindfulness, 2) +
                Math.Pow(a.InsightLevel - b.InsightLevel, 2);

            // ★ 칠각지 거리 반영
            double bojjhangaDist = 0;
            foreach (var key in a.BojjhangaLevels.Keys)
            {
                bojjhangaDist += Math.Pow(a.BojjhangaLevels[key] - b.BojjhangaLevels[key], 2);
            }

            return Math.Sqrt(baseDist + bojjhangaDist);
        }
    }

    // ============================
    // 5. Sati 인터프리터 (ANTLR Visitor)
    // ============================

    public class SatiInterpreter : SatiBaseVisitor<object>
    {
        private readonly SatiContext _ctx = new();
        private readonly List<PracticeLog> _logs = new();

        private readonly SatiRecommendationEngine _ruleRecommender = new();
        private SatiLearningRecommender _learningRecommender;

        public SatiInterpreter()
        {
            _learningRecommender = new SatiLearningRecommender(_logs);
        }

        public override object VisitPracticeSession(SatiParser.PracticeSessionContext ctx)
        {
            foreach (var p in ctx.practice())
            {
                var before = _ctx.Clone();

                Visit(p);

                _ctx.Clamp();
                var after = _ctx.Clone();

                var practiceText = p.GetText();

                _logs.Add(new PracticeLog
                {
                    Timestamp = DateTime.Now,
                    Practice = practiceText,
                    Before = before,
                    After = after
                });

                PrintState();

                var ruleNext = _ruleRecommender.Recommend(_ctx);
                var learnedNext = _learningRecommender.Recommend(_ctx);

                Console.WriteLine($" → Rule-based Next: {ruleNext}");
                Console.WriteLine($" → Learned Next:    {learnedNext}");
                Console.WriteLine();
            }

            return null;
        }

        private void PrintState()
        {
            Console.WriteLine(
                $" → State={_ctx.State}, " +
                $"Focus={_ctx.Focus}, Calm={_ctx.Calmness}, " +
                $"Mind={_ctx.Mindfulness}, Hindrance={_ctx.HindranceLevel}, " +
                $"Insight={_ctx.InsightLevel}"
            );

            Console.WriteLine("   Bojjhanga: " +
                $"sati={_ctx.BojjhangaLevels["sati"]}, " +
                $"dhamma_vicaya={_ctx.BojjhangaLevels["dhamma_vicaya"]}, " +
                $"viriya={_ctx.BojjhangaLevels["viriya"]}, " +
                $"piti={_ctx.BojjhangaLevels["piti"]}, " +
                $"passaddhi={_ctx.BojjhangaLevels["passaddhi"]}, " +
                $"samadhi={_ctx.BojjhangaLevels["samadhi"]}, " +
                $"upekkha={_ctx.BojjhangaLevels["upekkha"]}"
            );
        }

        // ---------- 1. 호흡 관찰 ----------

        public override object VisitAnapanasatiStmt(SatiParser.AnapanasatiStmtContext ctx)
        {
            var action = ctx.BREATH_ACTION().GetText();
            var length = ctx.breathLength().GetText();

            Console.WriteLine($"[Anapanasati] {action} ({length})");

            if (length.Contains("long") || length.Contains("길게"))
            {
                _ctx.Focus += 10;
                _ctx.Calmness += 5;
                _ctx.Mindfulness += 5;
            }
            else if (length.Contains("short") || length.Contains("짧게"))
            {
                _ctx.Focus -= 5;
                _ctx.Calmness -= 5;
            }
            else if (length.Contains("refined") || length.Contains("미세하게"))
            {
                _ctx.Calmness += 10;
                _ctx.InsightLevel += 5;
                _ctx.HindranceLevel -= 10;
            }

            UpdateState();
            return null;
        }

        // ---------- 2. 위빳사나 관찰 ----------

        public override object VisitVipassanaStmt(SatiParser.VipassanaStmtContext ctx)
        {
            var domain = ctx.domain().GetText();
            var obj = ctx.objectState().GetText();

            Console.WriteLine($"[Vipassana] observe {domain} → {obj}");

            if (ctx.objectState().HINDRANCE_TYPE() != null)
            {
                _ctx.HindranceLevel += 20;
                _ctx.Mindfulness += 5;
            }
            else
            {
                _ctx.Mindfulness += 10;
                _ctx.Focus += 5;
            }

            UpdateState();
            return null;
        }

        // ---------- 3. 장애 제어 ----------

        public override object VisitHindranceControl(SatiParser.HindranceControlContext ctx)
        {
            var hindrance = ctx.HINDRANCE_TYPE().GetText();
            var result = ctx.controlResult().GetText();

            Console.WriteLine($"[Hindrance] arise {hindrance} → apply sati → result {result}");

            if (result.Contains("extinguish") || result.Contains("소멸"))
            {
                _ctx.HindranceLevel = 0;
                _ctx.Calmness += 20;
                _ctx.Mindfulness += 10;
            }
            else if (result.Contains("calm") || result.Contains("평온"))
            {
                _ctx.HindranceLevel -= 20;
                _ctx.Calmness += 15;
            }
            else if (result.Contains("drop") || result.Contains("흘려보냄"))
            {
                _ctx.HindranceLevel -= 10;
                _ctx.InsightLevel += 15;
            }

            UpdateState();
            return null;
        }
        public override object VisitBojjhangaStmt(SatiParser.BojjhangaStmtContext ctx)
        {
            // 첫 번째 arise factor
            var first = ctx.bojjhangaFactor(0).GetText();
            ActivateBojjhanga(first, isArise: true);

            // 이후 awaken factor들
            for (int i = 1; i < ctx.bojjhangaFactor().Length; i++)
            {
                var factor = ctx.bojjhangaFactor(i).GetText();
                ActivateBojjhanga(factor, isArise: false);
            }

            return null;
        }

        private void ActivateBojjhanga(string factor, bool isArise)
        {
            factor = factor.ToLower();

            // 기본 증가량
            int amount = isArise ? 10 : 8;

            if (_ctx.BojjhangaLevels.ContainsKey(factor))
                _ctx.BojjhangaLevels[factor] += amount;

            // 칠각지별 효과
            switch (factor)
            {
                case "sati":
                    _ctx.Mindfulness += 10;
                    _ctx.Calmness += 5;
                    break;

                case "dhamma_vicaya":
                    _ctx.InsightLevel += 10;
                    break;

                case "viriya":
                    _ctx.Focus += 10;
                    break;

                case "piti":
                    _ctx.Calmness += 10;
                    break;

                case "passaddhi":
                    _ctx.HindranceLevel -= 10;
                    break;

                case "samadhi":
                    _ctx.Focus += 20;
                    break;

                case "upekkha":
                    _ctx.Calmness += 20;
                    _ctx.InsightLevel += 20;
                    break;
            }

            _ctx.Clamp();
        }
        private void UpdateState()
        {
            if (_ctx.HindranceLevel > 50)
                _ctx.State = SatiState.HindranceActive;
            else if (_ctx.InsightLevel > 60)
                _ctx.State = SatiState.Insight;
            else if (_ctx.Focus > 70)
                _ctx.State = SatiState.Focused;
            else if (_ctx.Calmness > 70)
                _ctx.State = SatiState.Calm;
            else
                _ctx.State = SatiState.Distracted;
        }
    }
    public class SatiSimulator
    {
        private readonly SatiContext _ctx = new();
        private readonly SatiRecommendationEngine _rule = new();
        private readonly List<PracticeLog> _logs = new();
        private readonly Random _rnd = new();

        public void Run(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                var before = _ctx.Clone();

                // 1. 환경 노이즈 (완화된 장애 증가)
                RandomTick();

                // 2. 추천 수행 선택
                var practice = _rule.Recommend(_ctx);

                // 3. 수행 적용
                ApplyPractice(practice);

                _ctx.Clamp();
                var after = _ctx.Clone();

                _logs.Add(new PracticeLog
                {
                    Timestamp = DateTime.Now,
                    Practice = practice,
                    Before = before,
                    After = after
                });

                PrintState(i, practice);
            }

            // 4. JSON 저장 (그래프용)
            File.WriteAllText("sati_simulation.json",
                JsonSerializer.Serialize(_logs, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void RandomTick()
        {
            // 장애 증가 완화
            _ctx.HindranceLevel += _rnd.Next(-3, 4);

            // 집중/평온 자연 변화
            _ctx.Focus += _rnd.Next(-2, 3);
            _ctx.Calmness += _rnd.Next(-2, 3);

            // 칠각지 자연 증가 (수행 중 자연스럽게 성장)
            foreach (var key in _ctx.BojjhangaLevels.Keys)
                _ctx.BojjhangaLevels[key] += _rnd.Next(0, 2);
        }

        private void ApplyPractice(string practice)
        {
            if (practice.StartsWith("inhale"))
            {
                _ctx.Focus += 10;
                _ctx.Calmness += 5;
            }
            else if (practice.StartsWith("exhale"))
            {
                _ctx.Calmness += 10;
                _ctx.InsightLevel += 5;
            }
            else if (practice.Contains("arise sati"))
            {
                _ctx.BojjhangaLevels["sati"] += 10;
                _ctx.Mindfulness += 10;
            }
            else if (practice.Contains("awaken samadhi"))
            {
                _ctx.BojjhangaLevels["samadhi"] += 10;
                _ctx.Focus += 20;
            }
            else if (practice.Contains("awaken upekkha"))
            {
                _ctx.BojjhangaLevels["upekkha"] += 10;
                _ctx.Calmness += 20;
                _ctx.InsightLevel += 20;
            }
            else if (practice.Contains("awaken passaddhi"))
            {
                _ctx.BojjhangaLevels["passaddhi"] += 10;
                _ctx.HindranceLevel -= 10;
            }
            else if (practice.Contains("awaken viriya"))
            {
                _ctx.BojjhangaLevels["viriya"] += 10;
                _ctx.Focus += 10;
            }
            else if (practice.Contains("awaken piti"))
            {
                _ctx.BojjhangaLevels["piti"] += 10;
                _ctx.Calmness += 10;
            }
            else if (practice.Contains("awaken dhamma_vicaya"))
            {
                _ctx.BojjhangaLevels["dhamma_vicaya"] += 10;
                _ctx.InsightLevel += 10;
            }
            else if (practice.Contains("extinguish"))
            {
                _ctx.HindranceLevel = 0;
                _ctx.Calmness += 20;
            }
            else if (practice.Contains("calm"))
            {
                _ctx.HindranceLevel -= 20;
                _ctx.Calmness += 15;
            }
            else if (practice.Contains("drop"))
            {
                _ctx.HindranceLevel -= 10;
                _ctx.InsightLevel += 15;
            }
        }

        private void PrintState(int step, string practice)
        {
            Console.WriteLine(
                $"[Step {step}] Practice={practice}, " +
                $"Focus={_ctx.Focus}, Calm={_ctx.Calmness}, Hindrance={_ctx.HindranceLevel}, " +
                $"sati={_ctx.BojjhangaLevels["sati"]}, " +
                $"samadhi={_ctx.BojjhangaLevels["samadhi"]}, " +
                $"upekkha={_ctx.BojjhangaLevels["upekkha"]}"
            );
        }
    }

    // ============================
    // 6. 실행 엔트리 포인트
    // ============================

    class Program
    {
        static void Main()
        {
            var code = @"
                inhale long
                observe mind craving
                arise craving -> apply sati -> result extinguish
                exhale refined
            ";

            var input = new AntlrInputStream(code);
            var lexer = new SatiLexer(input);
            var tokens = new CommonTokenStream(lexer);
            var parser = new SatiParser(tokens);

            var tree = parser.practiceSession();

            var interpreter = new SatiInterpreter();
            interpreter.Visit(tree);
            var sim = new SatiSimulator();
            sim.Run(50);
            Console.WriteLine("Sati session finished.");
        }
    }
}
