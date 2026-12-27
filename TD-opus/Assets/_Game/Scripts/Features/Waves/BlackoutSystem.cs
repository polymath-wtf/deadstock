using TD.Entities;
using TD.Shared;
using UnityEngine;

namespace TD.Features
{
    /// <summary>
    /// Second part of the final wave. The core is torn out of the generator: lights die and towers work only near it.
    /// The hero carries it home. The horde carries it out of the store.
    /// </summary>
    public sealed class BlackoutSystem
    {
        readonly MatchSim m;
        float ripAt = -1;
        public bool Happened { get; private set; }

        public BlackoutSystem(MatchSim match) { m = match; }

        public void Tick(float dt)
        {
            if (!m.waves.Final || m.waves.InBreak) return;
            CoreState core = m.core;
            ZombieState boss = m.waves.Boss;
            if (!Happened)
            {
                if (boss != null && (boss.hp < boss.maxHp * m.balance.blackoutBossHpShare || m.waves.WaveTime > m.balance.blackoutLatestSecond)) Rip(boss);
                return;
            }
            if (!core.Out)
            {
                if (boss != null && m.Time >= ripAt && Vector2.Distance(boss.pos, m.generator.pos) < 3.2f) Rip(boss);
                return;
            }
            m.combat.HurtGenerator(m.generator.maxHp * m.balance.coreDrainPerSecond * dt, Harm.Blackout, true);
            switch (core.place)
            {
                case CorePlace.Hero: core.pos = m.hero.pos; break;
                case CorePlace.Zombie: TickCarrier(); break;
                case CorePlace.Ground:
                    core.onGroundFor += dt;
                    if (core.onGroundFor > m.balance.coreGrabDelay) TryZombieGrab();
                    break;
            }
        }

        void Rip(ZombieState boss)
        {
            Happened = true;
            Vector2 dir = Geometry.SafeNormalize(boss.pos - m.generator.pos, Vector2.up);
            Drop(m.generator.pos + dir * 3.5f);
            m.Emit(MatchEventType.BlackoutStarted, 0, m.generator.pos);
            m.Emit(MatchEventType.CoreRipped, 0, m.generator.pos, m.core.pos);
        }

        void Drop(Vector2 at)
        {
            m.core.place = CorePlace.Ground;
            m.core.pos = m.Grid.NearestFree(at, PassMask.Free);
            m.core.carrierId = -1;
            m.core.onGroundFor = 0;
        }

        void TryZombieGrab()
        {
            foreach (ZombieState z in m.zombies)
            {
                if (!z.Alive || z.Type == ZombieType.Boss || z.Stunned || z.action != ZombieAction.None || Vector2.Distance(z.pos, m.core.pos) > 1.1f) continue;
                z.carriesCore = true;
                m.core.place = CorePlace.Zombie;
                m.core.carrierId = z.id;
                m.Emit(MatchEventType.CoreTaken, z.id, z.pos);
                return;
            }
        }

        void TickCarrier()
        {
            ZombieState z = m.FindZombie(m.core.carrierId);
            if (z == null) { Drop(m.core.pos); return; }
            m.core.pos = z.pos;
            if (m.horde.ExitAt(z.pos) != null) m.Finish(Side.Zombie, EndReason.CoreStolen);
        }

        public void OnZombieDied(ZombieState z)
        {
            if (!z.carriesCore) return;
            z.carriesCore = false;
            Drop(z.pos);
            m.Emit(MatchEventType.CoreDropped, z.id, z.pos);
        }

        public void HeroTakes()
        {
            if (m.core.place != CorePlace.Ground) return;
            m.core.place = CorePlace.Hero;
            m.hero.carriesCore = true;
            m.Emit(MatchEventType.CoreTaken, 0, m.hero.pos);
        }

        public void Restore()
        {
            if (m.core.place != CorePlace.Hero) return;
            m.hero.carriesCore = false;
            m.core.place = CorePlace.InGenerator;
            m.core.pos = m.generator.pos;
            ripAt = m.Time + m.balance.coreRipCooldown;
            m.combat.HurtZombiesAround(m.generator.pos, m.balance.pulseRadius, 10, DamageSource.Tower, 6, m.balance.pulseStun);
            m.Emit(MatchEventType.CoreRestored, 0, m.generator.pos, value: m.balance.pulseRadius);
        }
    }
}
