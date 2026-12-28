using TD.Entities;
using TD.Features;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TD.Presentation
{
    /// <summary>Keyboard and mouse of the hero turned into commands.</summary>
    public sealed class HeroInput
    {
        readonly MatchSim m;
        readonly HumanController control;
        readonly MatchView view;
        readonly CameraRig rig;
        bool overUi, clickUsed;

        /// <summary>Digits choose cards now, not towers.</summary>
        public bool DigitsTaken { get; set; }
        public int BuildSlot { get; private set; } = -1;
        public TowerState HoverTower { get; private set; }

        public HeroInput(MatchSim match, HumanController controller, MatchView matchView, CameraRig cameraRig)
        {
            m = match;
            control = controller;
            view = matchView;
            rig = cameraRig;
        }

        public void SelectTower(int slot) => BuildSlot = BuildSlot == slot ? -1 : slot;

        /// <summary>Every frame: key presses.</summary>
        public void Frame(bool pointerOverUi)
        {
            rig.Follow(view.HeroPos);
            if (!Pc.Ready) return;
            overUi = pointerOverUi;
            Vector2 floor = rig.FloorPoint(Pc.Mouse2D);
            Vector2Int cell = CellUnderCursor(floor);
            HoverTower = m.towers.Find(t => t.cell == cell && t.hp > 0);

            int digit = Pc.Digit();
            if (digit >= 0 && !DigitsTaken) SelectTower(digit);
            if (Pc.Left.wasReleasedThisFrame) clickUsed = false;
            if (BuildSlot >= 0 && !overUi)
            {
                if (Pc.Left.wasPressedThisFrame)
                {
                    control.Enqueue(Command.HeroBuild(BuildSlot, cell));
                    clickUsed = true;
                    if (!Pc.Held(Key.LeftShift) && m.building.CanBuild(BuildSlot, cell) == CommandResult.Ok) BuildSlot = -1;
                }
                else if (Pc.Right.wasPressedThisFrame) BuildSlot = -1;
            }
            if (overUi && Pc.Left.wasPressedThisFrame) clickUsed = true;
            view.ShowPreview(overUi ? -1 : BuildSlot, cell);

            if (Pc.Down(Key.Space))
            {
                Vector2 move = Pc.Move();
                control.Enqueue(Command.HeroDash(move != Vector2.zero ? move : m.hero.aim));
            }
            int skill = Pc.Skill();
            if (skill >= 0) control.Enqueue(Command.HeroSkill(skill, floor));
            if (Pc.Down(Key.Enter) && m.waves.InBreak) control.Enqueue(Command.Ready());
        }

        /// <summary>Every tick: held keys.</summary>
        public void BeforeTick()
        {
            if (!Pc.Ready) return;
            HeroState h = m.hero;
            control.Enqueue(Command.HeroMove(Pc.Move()));
            control.Enqueue(Command.HeroAim(rig.FloorPoint(Pc.Mouse2D, 0.8f) - h.pos));
            if (overUi || clickUsed || BuildSlot >= 0 || h.Dashing) return;
            if (Pc.Left.isPressed && h.meleeCd <= 0) control.Enqueue(Command.HeroAttack(false));
            else if (Pc.Right.isPressed && h.rangedCd <= 0) control.Enqueue(Command.HeroAttack(true));
        }

        /// <summary>The top of a shelf hides the floor behind it, so it is checked first.</summary>
        Vector2Int CellUnderCursor(Vector2 floor)
        {
            Vector2Int cap = StoreGrid.CellOf(rig.FloorPoint(Pc.Mouse2D, StoreView.PillarHeight));
            if (m.map.pillars.Contains(cap)) return cap;
            Vector2Int top = StoreGrid.CellOf(rig.FloorPoint(Pc.Mouse2D, StoreView.ShelfHeight));
            return m.Grid.Inside(top) && m.Grid.At(top) == CellType.Shelf ? top : StoreGrid.CellOf(floor);
        }
    }
}
