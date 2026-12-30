using System.Collections.Generic;
using TD.Entities;
using TD.Features;
using UnityEngine;
using UnityEngine.UIElements;

namespace TD.Presentation
{
    /// <summary>
    /// Labels pinned to the store: entrances, packs, the core, what the hero works on. Important ones stick to the screen edge,
    /// and a red arrow shows the hero the door that opens next or breaks right now.
    /// Numbers of damage fly here too.
    /// </summary>
    public sealed class WorldMarks
    {
        sealed class Mark
        {
            public VisualElement root, box, pic, packs, arrow;
            public Label text;
            public UiBar bar;
            /// <summary>How far the edge of the screen has pushed the label from its point.</summary>
            public float pushed;
            /// <summary>Direction from the label to its point, clockwise from the right side of the screen.</summary>
            public float angle;
        }

        /// <summary>Damage of one target. Fast hits are added to the same number.</summary>
        sealed class Hit
        {
            public Label text;
            public int target;
            public float amount, born = -10, side, tilt;
            public Vector3 at;
        }

        const int MaxHits = 26;
        const int LineShown = 6;
        const float HitFrames = 16;
        const float HitSeconds = 0.75f, HitMerge = 0.22f, ClockHalf = 360, BossPushed = 110, NewDoorSeconds = 8, DoorAlarmSeconds = 3.5f;
        static readonly Color warm = new Color(1, 0.86f, 0.4f), cold = new Color(0.45f, 0.95f, 1), alarm = new Color(1, 0.45f, 0.36f), calm = new Color(0.72f, 0.74f, 0.78f);

        readonly MatchSim m;
        readonly MatchView view;
        readonly CameraRig rig;
        readonly VisualElement layer;
        VisualElement level;
        readonly HeroInput heroInput;
        readonly CommanderInput commander;
        readonly List<Mark> marks = new List<Mark>();
        readonly List<Hit> hits = new List<Hit>();
        /// <summary>When the boards of a door were hit last.</summary>
        readonly float[] doorHitAt;
        int used;

        public WorldMarks(VisualElement parent, MatchSim match, MatchView matchView, CameraRig cameraRig, HeroInput hero, CommanderInput horde)
        {
            m = match;
            view = matchView;
            rig = cameraRig;
            heroInput = hero;
            commander = horde;
            layer = Ui.Area(parent, "fill");
            doorHitAt = new float[m.map.entrances.Count];
            for (int i = 0; i < doorHitAt.Length; i++) doorHitAt[i] = -100;
            for (int i = 0; i < MaxHits; i++) hits.Add(new Hit { text = Ui.Text(layer, "", "hit") });
        }

        public void Frame()
        {
            used = 0;
            if (view.View != Viewpoint.Hero) Commander();
            if (view.View != Viewpoint.Commander) Hero();
            Shared();
            for (int i = used; i < marks.Count; i++) marks[i].root.Show(false);
            foreach (Hit h in hits) Fly(h);
        }

        // ---- Damage numbers

        public void OnEvent(in MatchEvent e)
        {
            if (e.type == MatchEventType.ZombieHurt)
            {
                AddHit(e.id, BlockFactory.At(e.from, 1.7f), e.value, e.value >= 40 ? warm : Color.white);
            }
            else if (e.type == MatchEventType.BoardsHurt || e.type == MatchEventType.BoardsBroken) doorHitAt[e.id] = m.Time;
            else if (e.type == MatchEventType.HeroHurt && view.HeroVisible) AddHit(-1, BlockFactory.At(m.hero.pos, 2), e.value, alarm);
        }

        void AddHit(int target, Vector3 at, float amount, Color color)
        {
            Hit oldest = hits[0];
            float now = Time.unscaledTime;
            foreach (Hit h in hits)
            {
                if (h.target == target && now - h.born < HitMerge) { oldest = h; amount += h.amount; break; }
                if (h.born < oldest.born) oldest = h;
            }
            if (amount < 0.5f) return;
            oldest.target = target;
            oldest.amount = amount;
            oldest.at = at;
            oldest.born = now;
            oldest.side = Random.Range(-26f, 26f);
            oldest.text.text = amount.ToString("0");
            oldest.tilt = Random.Range(-13f, 13f);
            oldest.text.style.color = color;
            oldest.text.style.fontSize = Mathf.Clamp(14 + amount * 0.3f, 15, 38);
            if (amount >= 40) oldest.text.text += "!";
        }

        void Fly(Hit h)
        {
            float k = (Time.unscaledTime - h.born) / HitSeconds;
            h.text.Show(k < 1);
            if (k >= 1) return;
            Vector2 s = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, h.at, rig.Camera);
            // Moves by drawn frames, like the blow itself.
            k = Mathf.Floor(k * HitFrames) / HitFrames;
            float up = 1 - (1 - k) * (1 - k);
            h.text.style.translate = new Translate(s.x + h.side * up - 12, s.y - 46 * up - 12);
            h.text.style.rotate = new Rotate(Angle.Degrees(h.tilt));
            h.text.style.scale = new Scale(Vector3.one * (k < 0.06f ? 1.8f : k < 0.12f ? 0.85f : k < 0.8f ? 1 : 0.6f));
        }

        // ---- What is marked

        void Shared()
        {
            CoreState c = m.core;
            if (c.Out)
            {
                Mark fuse = Put(c.place == CorePlace.Hero ? m.hero.pos : c.pos, 1.6f, "ui/core", "Предохранитель", cold, true);
                Mark home = Put(m.generator.pos, 2, "ui/generator", view.View == Viewpoint.Commander ? "Генератор" : "Верни предохранитель сюда", cold, true);
                var a = fuse.root.style.translate.value;
                var b = home.root.style.translate.value;
                if (Mathf.Abs(a.x.value - b.x.value) < 220 && Mathf.Abs(a.y.value - b.y.value) < 40)
                    home.root.style.translate = new Translate(b.x, a.y.value + (a.y.value > layer.layout.height / 2 ? -42 : 42));
            }
            if (m.waves.Boss == null) return;
            // In sight he needs no name: the label would only cover his face.
            Mark boss = Put(m.waves.Boss.pos, 3.4f, "ui/skull", m.waves.Boss.def.displayName, alarm, true);
            boss.root.Show(boss.pushed > BossPushed);
        }

        void Hero()
        {
            foreach (EntranceState e in m.map.entrances) Door(e);
            HeroState h = m.hero;
            if (h.interactKind != InteractKind.None && h.Alive)
            {
                Mark mark = Put(view.HeroPos, 2.7f, null, Texts.Interact(m), Color.white);
                if (h.interactNeeded > 0) Bar(mark, h.interactProgress / h.interactNeeded);
            }
            TowerState t = heroInput?.HoverTower;
            if (t == null) return;
            Mark tower = Put(t.pos, t.onPillar ? StoreView.PillarHeight + 1.4f : t.Flat ? 1.2f : 2.8f, $"tower/{t.def.kind}/{t.level}", t.MaxLevel ? Lang.F($"{t.def.displayName}: лучшая версия") : Lang.F($"{t.def.displayName}: уровень {t.level}"), warm);
            if (!t.MaxLevel) Bar(tower, t.xp / t.XpNeeded);
        }

        void Door(EntranceState e)
        {
            if (!e.open) return;
            bool attacked = m.Time - doorHitAt[e.id] < DoorAlarmSeconds;
            bool fresh = m.waves.JustOpened(e) && (m.waves.InBreak || m.waves.WaveTime < NewDoorSeconds);
            if (!attacked && !fresh && !m.waves.InBreak) return;
            string name = Texts.Entrance(e.kind);
            bool urgent = attacked || fresh;
            Mark mark = Put(e.pos, 1.8f, "ui/skull", attacked ? e.boards > 0 ? Lang.F($"{name}: ломают!") : Lang.F($"{name}: прорвались!") : fresh ? Lang.F($"Откроется: {name}") : name, urgent ? alarm : calm, urgent);
            if (attacked && e.boards > 0) Bar(mark, e.boards / e.maxBoards);
            if (!urgent || mark.pushed < 30) return;
            mark.arrow.Show(true);
            mark.arrow.style.rotate = new Rotate(Angle.Degrees(mark.angle));
            mark.arrow.style.scale = new Scale(Vector3.one * (1 + 0.18f * Mathf.Sin(Time.unscaledTime * (attacked ? 14 : 6))));
        }

        void Commander()
        {
            for (int i = 0; i < m.map.entrances.Count; i++)
            {
                EntranceState e = m.map.entrances[i];
                if (!e.open) continue;
                bool hover = commander != null && commander.HoverEntrance == i, holding = commander != null && commander.Card >= 0;
                Mark mark = Put(e.pos, 1.8f, null, hover ? "Поставить сюда" : Texts.Entrance(e.kind), hover ? warm : holding ? Color.white : calm, holding);
                int k = 0, line = 0;
                foreach (PlannedPack p in m.horde.planned)
                {
                    if (p.entranceId != i || ++line > LineShown) continue;
                    if (k == mark.packs.childCount) Ui.Icon(mark.packs, null, "i32");
                    mark.packs[k].Show(true);
                    mark.packs[k++].Pic("zombie/" + m.db.Zombie(m.horde.Deck[p.card]).id);
                }
                for (; k < mark.packs.childCount; k++) mark.packs[k].Show(false);
                mark.packs.Show(true);
                if (line > LineShown) mark.text.Set(Lang.F($"{Texts.Entrance(e.kind)} · {Texts.Hordes(line)}"));
                if (line > 0 && !m.waves.InBreak) Bar(mark, 1 - m.horde.DoorCooldown(i) / m.horde.DoorInterval);
            }
            foreach (PackState p in m.horde.packs)
            {
                if (p.members.Count == 0 || p.type == ZombieType.Boss) continue;
                Put(p.center, 3, "order/" + p.order, $"×{p.members.Count}", p.id == view.SelectedPack ? new Color(1, 0.5f, 0.9f) : Color.Lerp(ZombieView.ColorOf(p.type), Color.white, 0.55f));
            }
        }

        // ---- Pool

        Mark Put(Vector2 p, float height, string icon, string text, Color color, bool clamp = false)
        {
            if (used == marks.Count) marks.Add(Create());
            Mark mark = marks[used++];
            mark.text.Set(text);
            mark.text.style.color = color;
            mark.pic.Show(icon != null);
            if (icon != null) mark.pic.Pic(icon);
            mark.packs.Show(false);
            mark.arrow.Show(false);
            mark.bar.root.Show(false);
            Vector3 world = BlockFactory.At(p, height);
            Vector2 s = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, world, rig.Camera);
            Vector2 point = s;
            Rect area = layer.layout;
            if (clamp)
            {
                // A point behind the camera is mirrored, so it always goes to the lower edge.
                if (rig.Camera.WorldToViewportPoint(world).z < 0) point = s = new Vector2(area.width - s.x, area.height * 2);
                float half = mark.text.parent.layout.width / 2 + 8, edge = half > 90 ? half : 90;
                float x = Mathf.Clamp(s.x, edge, area.width - edge);
                // The clock and the bars take the middle of the upper edge.
                float top = Mathf.Abs(x - area.width / 2) < ClockHalf ? 265 : 150;
                if (heroInput != null && x < 400)
                {
                    level ??= layer.parent.Q(className: "level");
                    if (level != null && !float.IsNaN(level.layout.yMax))
                        top = Mathf.Max(top, level.layout.yMax + 12);
                }
                s = new Vector2(x, Mathf.Clamp(s.y, top, area.height - 215));
            }
            mark.pushed = (s - point).magnitude;
            mark.angle = Mathf.Atan2(point.y - s.y, point.x - s.x) * Mathf.Rad2Deg;
            mark.root.Show(true);
            mark.root.style.translate = new Translate(s.x, s.y);
            return mark;
        }

        static void DrawArrow(MeshGenerationContext c)
        {
            float w = c.visualElement.layout.width, h = c.visualElement.layout.height;
            Painter2D p = c.painter2D;
            Shape(new Color(0.06f, 0.06f, 0.09f, 0.9f), 0);
            Shape(new Color(1, 0.22f, 0.16f), 5);

            void Shape(Color color, float inset)
            {
                p.fillColor = color;
                p.BeginPath();
                p.MoveTo(new Vector2(w - inset * 1.6f, h / 2));
                p.LineTo(new Vector2(inset, h - inset * 1.5f));
                p.LineTo(new Vector2(w * 0.3f, h / 2));
                p.LineTo(new Vector2(inset, inset * 1.5f));
                p.ClosePath();
                p.Fill();
            }
        }

        static void Bar(Mark mark, float share)
        {
            mark.bar.root.Show(true);
            mark.bar.Set(share);
        }

        Mark Create()
        {
            var mark = new Mark { root = Ui.Area(layer, "mark") };
            // The label is centered on the point.
            mark.root.style.width = 300;
            mark.root.style.marginLeft = -150;
            mark.arrow = Ui.Area(mark.root, "mark-arrow");
            mark.arrow.generateVisualContent += DrawArrow;
            mark.packs = Ui.Area(mark.root, "row");
            mark.box = Ui.Area(mark.root, "mark-box");
            mark.pic = Ui.Icon(mark.box, null, "mark-pic");
            mark.text = Ui.Text(mark.box, "", "mark-text");
            mark.bar = new UiBar(mark.root, new Color(1, 0.82f, 0.29f), "mark-bar");
            return mark;
        }
    }
}
