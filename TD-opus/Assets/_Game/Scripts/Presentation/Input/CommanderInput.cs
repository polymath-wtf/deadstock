using TD.Entities;
using TD.Features;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TD.Presentation
{
    /// <summary>Two modes: the commander above the store and one possessed zombie.</summary>
    public sealed class CommanderInput
    {
        const float DoubleClick = 0.32f, PickRadius = 1.4f, EntranceRadius = 2.4f;

        readonly MatchSim m;
        readonly HumanController control;
        readonly MatchView view;
        readonly CameraRig rig;
        bool overUi, clickUsed, wasBreak = true;
        int lastClicked = -1;
        float lastClickAt = -1;

        /// <summary>Digits take run cards now, not cards of the deck.</summary>
        public bool DigitsTaken { get; set; }
        public int Card { get; private set; } = -1;
        /// <summary>Order for the next deployed card.</summary>
        public PackOrder Order { get; private set; } = PackOrder.Hunt;
        public int HoverEntrance { get; private set; } = -1;

        public CommanderInput(MatchSim match, HumanController controller, MatchView matchView, CameraRig cameraRig)
        {
            m = match;
            control = controller;
            view = matchView;
            rig = cameraRig;
        }

        public void SelectCard(int card) => Card = Card == card ? -1 : card;

        public void SetOrder(PackOrder order)
        {
            Order = order;
            if (Card < 0 && m.horde.Pack(view.SelectedPack) != null) control.Enqueue(Command.Order(view.SelectedPack, order));
        }

        public void CancelPlan(int index) => control.Enqueue(Command.CancelDeploy(index));

        public void ResetLayout()
        {
            Card = HoverEntrance = view.SelectedPack = lastClicked = -1;
            control.Enqueue(Command.ResetLayout());
        }

        public void Frame(float dt, bool pointerOverUi)
        {
            if (!Pc.Ready) return;
            overUi = pointerOverUi;
            if (Pc.Left.wasReleasedThisFrame) clickUsed = false;
            if (Pc.Down(Key.Enter) && m.waves.InBreak) control.Enqueue(Command.Ready());
            // A card left in hand after the break would turn a click on a pack into a deploy.
            if (wasBreak && !m.waves.InBreak) Card = -1;
            wasBreak = m.waves.InBreak;
            ZombieState body = m.possession.Body;
            if (body != null) FrameBody(body);
            else FrameCommander(dt);
        }

        void FrameBody(ZombieState body)
        {
            HoverEntrance = -1;
            view.SelectedPack = body.packId;
            rig.Follow(view.PosOf(body));
            int skill = Pc.Skill();
            if (skill >= 0 && skill < body.def.abilities.Length && !body.def.abilities[skill].Passive)
                control.Enqueue(Command.BodySkill(skill, rig.FloorPoint(Pc.Mouse2D)));
            if (Pc.Down(Key.Tab)) control.Enqueue(Command.Release());
        }

        void FrameCommander(float dt)
        {
            Pc.Fly(rig, dt, overUi);
            Vector2 floor = rig.FloorPoint(Pc.Mouse2D);
            int card = Pc.Digit(), order = Pc.Order();
            if (card >= 0 && !DigitsTaken) SelectCard(card);
            if (order >= 0) SetOrder((PackOrder)order);

            HoverEntrance = Card >= 0 && !overUi ? EntranceAt(floor) : -1;
            if (Pc.Down(Key.Tab))
            {
                ZombieState z = ZombieNear(floor, 1000, view.SelectedPack) ?? ZombieNear(floor, 1000, -1);
                if (z != null) Possess(z);
            }
            if (overUi) return;
            if (Pc.Right.wasPressedThisFrame)
            {
                if (Card >= 0) Card = -1;
                else if (m.horde.Pack(view.SelectedPack) != null) control.Enqueue(Command.Order(view.SelectedPack, m.horde.Pack(view.SelectedPack).order, floor));
            }
            if (!Pc.Left.wasPressedThisFrame) return;
            if (Card >= 0)
            {
                if (HoverEntrance < 0) return;
                control.Enqueue(Command.Deploy(Card, HoverEntrance, Order));
                if (m.horde.cardUses[Card] + 1 >= m.horde.CardLimit || m.horde.PacksLeft <= 1) Card = -1;
                return;
            }
            ZombieState hit = ZombieNear(floor, PickRadius, -1);
            view.SelectedPack = hit != null ? hit.packId : -1;
            if (hit == null) return;
            if (hit.id == lastClicked && Time.unscaledTime - lastClickAt < DoubleClick) Possess(hit);
            lastClicked = hit.id;
            lastClickAt = Time.unscaledTime;
        }

        void Possess(ZombieState z)
        {
            clickUsed = true;
            control.Enqueue(Command.Possess(z.id));
        }

        public void BeforeTick()
        {
            ZombieState z = m.possession.Body;
            if (z == null || !Pc.Ready) return;
            control.Enqueue(Command.BodyMove(Pc.Move()));
            control.Enqueue(Command.BodyAim(rig.FloorPoint(Pc.Mouse2D, 0.8f) - z.pos));
            if (Pc.Left.isPressed && !overUi && !clickUsed && z.attackCd <= 0 && z.windupLeft <= 0) control.Enqueue(Command.BodyAttack());
        }

        int EntranceAt(Vector2 p)
        {
            int best = -1;
            float bestD = EntranceRadius;
            foreach (EntranceState e in m.map.entrances)
            {
                float d = Vector2.Distance(e.pos, p);
                if (!e.open || d > bestD) continue;
                best = e.id;
                bestD = d;
            }
            return best;
        }

        ZombieState ZombieNear(Vector2 p, float radius, int pack)
        {
            ZombieState best = null;
            float bestD = radius;
            foreach (ZombieState z in m.zombies)
            {
                float d = Vector2.Distance(z.pos, p);
                if (!z.Alive || d > bestD || (pack >= 0 && z.packId != pack)) continue;
                best = z;
                bestD = d;
            }
            return best;
        }
    }
}
