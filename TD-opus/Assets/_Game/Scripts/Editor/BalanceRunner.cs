using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEditor;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>
    /// Bot against bot without graphics. The fastest way to see what a number change does.
    /// The full report goes to BalanceReports/last.md, targets and history are in Docs/balance.md.
    /// </summary>
    public static class BalanceRunner
    {
        const float MaxSeconds = 1200;
        const string ReportPath = "BalanceReports/last.md";

        static readonly string[] HarmNames =
        {
            "ходок", "бегун", "громила", "проводник", "директор",
            "ходок: навык", "бегун: навык", "громила: навык", "проводник: навык", "директор: навык",
            "яд", "стеллаж", "захваченная башня", "шипы мутации", "блэкаут", "время вышло"
        };
        static readonly string[] EndTargets = { "0%", "до 3%", "5-10%", "10-20%", "остальные" };
        static readonly string[] LostTargets = { "10-20%", "20-35%", "35-50%", "50-70%", "-" };

        sealed class Tally
        {
            public int matches, wins;
            public void Add(bool win) { matches++; if (win) wins++; }
        }

        [MenuItem("TD/Balance: 100 Bot Matches")]
        static void Menu() => Debug.Log(Run(100, 1, 100));

        public static MatchSim Play(GameDatabase db, int seed, int points)
        {
            MatchSim m = MatchFactory.Create(db, new MatchConfig
            {
                seed = seed,
                hero = ControllerKind.Bot,
                zombie = ControllerKind.Bot,
                heroLoadout = BotLoadouts.Hero(db, points, seed * 7 + 1),
                hordeLoadout = BotLoadouts.Horde(db, points, seed * 7 + 2)
            });
            while (!m.Ended && m.Time < MaxSeconds) m.Tick();
            return m;
        }

        /// <summary>Returns the short summary and writes the full report.</summary>
        public static string Run(int matches, int firstSeed, int points)
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DefaultContentBuilder.DatabasePath);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            // A match has no shared state, so every core plays its own.
            var all = new MatchSim[matches];
            Parallel.For(0, matches, i => all[i] = Play(db, firstSeed + i, points));

            string head = $"матчей {matches}, карты с {firstSeed}, очков силы {points}";
            var text = new StringBuilder($"# Отчёт баланса: {head}\n\n");
            string summary = Summary(all);
            text.Append(summary + "\n\n");
            Waves(text, all);
            text.AppendLine("\nВыпуск у прошедших волну: матчей, по таймеру, орд не начато (сумма), в начатых осталось (сумма), средние: вышло, последний выход (с), конец (с), живых, запчастей, навыков. Исходы всех дошедших.");
            for (int i = 0; i < db.waves.waves.Length; i++)
            {
                var passed = all.Where(m => m.waves.Index > i || HeroWon(m)).Select(m => m.log.waves[i]).ToArray();
                var ends = all.Where(m => m.waves.Index == i).GroupBy(m => m.Ended ? m.result.reason.ToString() : "Unfinished")
                    .Select(g => FormattableString.Invariant($"{g.Key}:{g.Count()}@{g.Average(m => m.log.waves[i].seconds):F1}с"));
                if (passed.Length == 0)
                {
                    text.AppendLine($"W{i+1} 0 — {string.Join(" ", ends)}  ");
                    continue;
                }
                text.AppendLine(FormattableString.Invariant($"W{i+1} {passed.Length} {passed.Count(s => s.timedOut)} {passed.Sum(s => s.parties-s.started)} {passed.Sum(s => s.scheduled-s.released)} {passed.Average(s => s.released):F2} {passed.Average(s => s.lastRelease):F2} {passed.Average(s => s.seconds):F2} {passed.Average(s => s.remaining):F2} {passed.Average(s => s.parts):F2} {passed.Average(s => s.skills):F2} {string.Join(" ", ends)}  "));
            }
            Harms(text, all);
            Deaths(text, all);
            Picks(text, db, all);
            text.AppendLine($"\nРаздачи: выборов за уровень {db.balance.cardsPerLevel}, вес звезды {db.balance.starWeight}. Всего / звезда доступна / предложена / взята.");
            foreach (var side in new[] { Side.Hero, Side.Zombie })
            {
                var runs = all.Select(m => m.Progress(side)).ToArray();
                text.AppendLine($"Stars {side} {runs.Sum(p => p.Offers)} {runs.Sum(p => p.StarEligible)} {runs.Sum(p => p.StarOffers)} {runs.Sum(p => p.StarsTaken)}  ");
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, text.ToString());
            return $"{head}. {summary} | {watch.ElapsedMilliseconds} мс";
        }

        static bool HeroWon(MatchSim m) => m.Ended && m.result.winner == Side.Hero;
        static string Percent(float share) => Mathf.RoundToInt(share * 100) + "%";
        static string Percent(int part, int of) => of == 0 ? "-" : Percent((float)part / of);

        static string Summary(MatchSim[] all)
        {
            int count = all[0].log.waves.Length;
            var ends = new int[count];
            foreach (MatchSim m in all) if (!HeroWon(m)) ends[m.waves.Index]++;
            string reasons = string.Join(", ", all.Where(m => m.Ended).GroupBy(m => m.result.reason).Select(g => g.Key + " " + g.Count()));
            return $"Побед героя {Percent(all.Count(HeroWon), all.Length)}, поражения по волнам {string.Join("/", ends)}, {reasons}, " +
                $"не закончено {all.Count(m => !m.Ended)}, в среднем {all.Average(m => m.Time):0} с, башен в конце {all.Average(m => m.towers.Count):0.0}, " +
                $"сила героя {all.Average(m => m.config.heroLoadout.Power(m.db)):0}, орды {all.Average(m => m.config.hordeLoadout.Power(m.db)):0}";
        }

        // ---- Waves

        static void Waves(StringBuilder text, MatchSim[] all)
        {
            text.Append("## Волны\n\nЗдоровье в долях полного. «Потеря» это весь полученный урон, лечение не вычтено. «Дно» это самое низкое здоровье за волну в среднем.\n\n");
            text.Append("| Волна | Дошли | Поражений здесь | Цель | Погиб герой | Погиб генератор | Прошли волну | Герой: потеря | Цель | Дно | Генератор: потеря | Башен потеряно | Убито | Секунд |\n");
            text.Append("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
            for (int w = 0; w < all[0].log.waves.Length; w++)
            {
                List<MatchSim> here = all.Where(m => m.waves.Index >= w).ToList();
                if (here.Count == 0) continue;
                List<MatchSim> lost = here.Where(m => m.waves.Index == w && !HeroWon(m)).ToList();
                float Mean(Func<WaveStats, float> f) => here.Average(m => f(m.log.waves[w]));
                text.Append($"| {w + 1} | {here.Count} | {Percent(lost.Count, all.Length)} | {EndTargets[w]} | {lost.Count(m => !m.hero.Alive)} | {lost.Count(m => m.hero.Alive)} | {Percent(here.Count - lost.Count, here.Count)} ");
                text.Append($"| {Percent(Mean(s => s.heroLost))} | {LostTargets[w]} | {Percent(Mean(s => s.heroLowest))} | {Percent(Mean(s => s.generatorLost))} ");
                text.Append($"| {Mean(s => s.towersLost):0.0} из {Mean(s => s.towersStart):0.0} | {Mean(s => s.kills):0} | {Mean(s => s.seconds):0} |\n");
            }
        }

        static void Harms(StringBuilder text, MatchSim[] all)
        {
            text.Append("\n## Кто наносит урон\n\nДоля в уроне за волну.\n\n| Волна | Герою | Генератору |\n|---|---|---|\n");
            for (int w = 0; w < all[0].log.waves.Length; w++)
                text.Append($"| {w + 1} | {Shares(all, m => m.log.waves[w].heroBy)} | {Shares(all, m => m.log.waves[w].generatorBy)} |\n");
        }

        static string Shares(MatchSim[] all, Func<MatchSim, float[]> by)
        {
            var sum = new float[WaveStats.HarmCount];
            foreach (MatchSim m in all) for (int i = 0; i < sum.Length; i++) sum[i] += by(m)[i];
            float total = Mathf.Max(0.0001f, sum.Sum());
            return string.Join(", ", Enumerable.Range(0, sum.Length).Where(i => sum[i] / total >= 0.03f).OrderByDescending(i => sum[i]).Select(i => $"{HarmNames[i]} {Percent(sum[i] / total)}"));
        }

        static void Deaths(StringBuilder text, MatchSim[] all)
        {
            text.Append("\n## Гибель героя\n\n| Волна | Последний удар | Зомби рядом | До генератора, м |\n|---|---|---|---|\n");
            foreach (var g in all.Where(m => !m.hero.Alive).GroupBy(m => m.waves.Index).OrderBy(g => g.Key))
            {
                string killers = string.Join(", ", g.GroupBy(m => m.log.LastHarm).OrderByDescending(k => k.Count()).Select(k => HarmNames[(int)k.Key] + " " + k.Count()));
                text.Append($"| {g.Key + 1} | {killers} | {g.Average(m => m.zombies.Count(z => z.Alive && Vector2.Distance(z.pos, m.hero.pos) < 3.2f)):0.0} | {g.Average(m => Vector2.Distance(m.hero.pos, m.generator.pos)):0} |\n");
            }
        }

        // ---- What was taken

        static void Picks(StringBuilder text, GameDatabase db, MatchSim[] all)
        {
            text.Append("\n## Набор до матча\n\nПобеды героя, когда предмет в наборе. ± это случайный разброс (два отклонения): отличие внутри него ничего не значит.\n");
            text.Append($"\n**Набор героя** (в среднем {Percent(all.Count(HeroWon), all.Length)})\n");
            var hero = new Dictionary<string, Tally>();
            var horde = new Dictionary<string, Tally>();
            foreach (MatchSim m in all)
            {
                HeroLoadout h = m.config.heroLoadout;
                bool win = HeroWon(m);
                Count(hero, db.Weapon(h.melee).displayName, win);
                Count(hero, db.Weapon(h.ranged).displayName, win);
                Count(hero, db.Gear(h.gear)?.displayName ?? "без одежды", win);
                for (int i = 0; i < h.skillCaps.Length; i++) Count(hero, $"{db.hero.skills[i].displayName}: предел {h.skillCaps[i]}★", win);
                HordeLoadout z = m.config.hordeLoadout;
                for (int i = 0; i < HordeLoadout.TypeCount; i++)
                {
                    Count(horde, db.Mutation(z.mutations[i])?.displayName ?? db.zombies[i].displayName + " без мутации", win);
                    Count(horde, $"{db.zombies[i].displayName}: предел {z.typeCaps[i]}★", win);
                }
                ZombieDef boss = db.Zombie(ZombieType.Boss);
                for (int i = 0; i < z.bossCaps.Length; i++) Count(horde, $"Директор, {boss.abilities[i].displayName}: предел {z.bossCaps[i]}★", win);
            }
            int rare = all.Length / 20;
            Table(text, hero, rare);
            text.Append("\n**Набор орды** (тоже победы героя: чем меньше, тем сильнее предмет орды)\n");
            Table(text, horde, rare);

            // Whoever lives longer gets more cards, so only the matches with all picks can be compared.
            MatchSim[] full = all.Where(m => m.waves.Final).ToArray();
            text.Append($"\n## Карты в матче\n\nТолько матчи, дошедшие до последней волны: {full.Length}, побед героя {Percent(full.Count(HeroWon), full.Length)}.\n");
            Cards(text, "Карты героя", full, m => m.heroProgress);
            Cards(text, "Карты орды", full, m => m.hordeProgress);
        }

        static void Cards(StringBuilder text, string title, MatchSim[] full, Func<MatchSim, RunProgress> side)
        {
            var taken = new Dictionary<string, Tally>();
            foreach (MatchSim m in full)
                foreach (RunCard c in side(m).cards)
                {
                    if (c.level <= (c.kind == CardKind.Star ? 1 : 0)) continue;
                    string name = c.skill != null ? c.skill.displayName : c.zombie != null ? c.zombie.displayName : c.passive.displayName;
                    Count(taken, name + (c.kind == CardKind.Star ? $" {c.level}★" : c.kind == CardKind.Learn ? ": выучен" : c.kind == CardKind.Tune ? ": доработка " + c.tune.stat : ""), HeroWon(m));
                }
            text.Append($"\n**{title}** (победы героя, когда карта взята)\n");
            Table(text, taken, full.Length / 20);
        }

        static void Count(Dictionary<string, Tally> to, string key, bool win)
        {
            if (!to.TryGetValue(key, out Tally t)) to[key] = t = new Tally();
            t.Add(win);
        }

        static void Table(StringBuilder text, Dictionary<string, Tally> from, int rare)
        {
            text.Append("\n| Что | Матчей | Побед героя | ± |\n|---|---|---|---|\n");
            // Rare things say nothing, only their count is shown.
            foreach (var p in from.Where(p => p.Value.matches >= rare).OrderByDescending(p => (float)p.Value.wins / p.Value.matches))
                text.Append($"| {p.Key} | {p.Value.matches} | {Percent(p.Value.wins, p.Value.matches)} | {Percent(1 / Mathf.Sqrt(p.Value.matches))} |\n");
            int hidden = from.Values.Count(t => t.matches < rare);
            if (hidden > 0) text.Append($"\nСкрыто редких: {hidden} (меньше {rare} матчей).\n");
        }
    }
}
