using System;
using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>
    /// First steps, one at a time, in a real match. A step ends when the player does the thing, never by a timer.
    /// Shown once for each side.
    /// </summary>
    public sealed class Tutorial
    {
        sealed class Step
        {
            public string key, title, text;
            public Func<bool> done;
        }

        const float DoneSeconds = 0.7f;

        readonly MatchSim m;
        readonly string saveKey;
        readonly List<Step> steps = new List<Step>();
        readonly VisualElement root;
        readonly Label key, title, text, count;
        readonly Vector2 start;
        readonly int filled;
        int index = -1;
        float nextAt = -1;

        public static bool Seen(Side side) => PlayerPrefs.GetInt(Name(side), 0) == 1;
        public static void Forget()
        {
            PlayerPrefs.DeleteKey(Name(Side.Hero));
            PlayerPrefs.DeleteKey(Name(Side.Zombie));
        }

        static string Name(Side side) => "tutorial_" + side;

        public Tutorial(VisualElement parent, MatchSim match, Side side, HeroInput hero, CommanderInput commander)
        {
            m = match;
            saveKey = Name(side);
            start = m.hero.pos;
            filled = Filled();
            if (side == Side.Hero) HeroSteps(hero);
            else HordeSteps(commander);
            root = Ui.Plate(parent, "lesson lit");
            VisualElement head = Ui.Area(root, "row between");
            count = Ui.Text(head, "", "small dim");
            Ui.Button(head, "Пропустить обучение", Finish, "bare");
            VisualElement line = Ui.Area(root, "row");
            key = Ui.Text(line, "", "key lesson-key");
            title = Ui.Text(line, "", "lesson-title");
            text = Ui.Text(root, "", "lesson-text");
            if (Seen(side)) index = steps.Count;
            else Next();
            root.Show(index < steps.Count);
        }

        void HeroSteps(HeroInput input)
        {
            Add("WASD", "Осмотрись", "Это твой магазин. Орда придёт через отмеченные входы.", () => Vector2.Distance(m.hero.pos, start) > 3);
            Add("WASD", "Обыщи тайник", "Постой в жёлтом круге у кассы, ящика или холодильника, пока не заполнится полоска. Внутри запчасти.", () => Filled() < filled);
            Add("1-4", "Поставь башню", "Выбери башню и нажми на клетку. На полке она стреляет поверх рядов, и когти до неё не достают.", () => m.towers.Count > 0);
            Add("Enter", "Начни волну", "Подготовка кончится сама, но можно и не ждать.", () => !m.waves.InBreak);
            Add("ЛКМ ПКМ", "Дерись", "Левая кнопка бьёт вблизи, правая стреляет. Пробел уводит от удара.", () => m.result.kills > 0);
            Add("Q E R", "Навыки", "Вихрь рубит всех вокруг, Тележка пробивает дорогу, Ремонт чинит башни. Башни растут сами от убитых.", () => Array.Exists(m.hero.skillCd, cd => cd > 0));
            Add("1-3", "Возьми карту", "После каждой волны обе стороны берут две карты. Выбирай из навыков и пассивок.", () => m.heroProgress.cards.Exists(c => c.level > (c.kind == CardKind.Star ? 1 : 0)));
        }

        void HordeSteps(CommanderInput input)
        {
            Add("1 2 3 4", "Возьми карту", "Карта выпускает орду зомби одного типа. Число на карте: сколько раз её можно сыграть за волну.", () => input.Card >= 0 || m.horde.planned.Count > 0);
            Add("ЛКМ", "Выбери вход", "Нажми на отмеченный вход. Орды одного входа выходят по очереди, а разные входы работают одновременно.", () => m.horde.planned.Count > 0 || !m.waves.InBreak);
            Add("Enter", "Начни волну", "Расстановка останется и на следующую волну. Запас можно выставлять прямо в бою, а через 15 секунд он выйдет сам.", () => !m.waves.InBreak);
            Add("Q E", "Отдай приказ", "Выбери орду кликом. Охота ищет инженера, Разрушение ломает башни и генератор. Приёмы зомби включают сами.", () => m.horde.packs.Exists(p => p.order != PackOrder.Hunt));
            Add("Tab", "Вселись в зомби", "В теле ты управляешь им сам: удар мышью, приёмы на Q E R.", () => m.possession.Body != null);
            Add("1-3", "Возьми карту", "После каждой волны обе стороны берут две карты. Это твои.", () => m.hordeProgress.cards.Exists(c => c.level > (c.kind == CardKind.Star ? 1 : 0)));
        }

        int Filled()
        {
            int n = 0;
            foreach (StashState s in m.map.stashes) if (s.Filled) n++;
            return n;
        }

        void Add(string k, string name, string about, Func<bool> done) => steps.Add(new Step { key = k, title = name, text = about, done = done });

        void Next()
        {
            index++;
            nextAt = -1;
            root.RemoveFromClassList("done");
            if (index >= steps.Count) { Finish(); return; }
            Step s = steps[index];
            key.text = s.key;
            title.text = s.title;
            text.text = s.text;
            count.text = $"Обучение {index + 1} / {steps.Count}";
            root.Play("in");
        }

        void Finish()
        {
            index = steps.Count;
            PlayerPrefs.SetInt(saveKey, 1);
            root.Show(false);
        }

        public void Refresh()
        {
            if (index >= steps.Count) return;
            if (nextAt >= 0)
            {
                if (Time.unscaledTime >= nextAt) Next();
                return;
            }
            if (!steps[index].done()) return;
            nextAt = Time.unscaledTime + DoneSeconds;
            root.AddToClassList("done");
            root.RemoveFromClassList("in");
            GameSound.Play("ui/good", 0.5f);
        }
    }
}
