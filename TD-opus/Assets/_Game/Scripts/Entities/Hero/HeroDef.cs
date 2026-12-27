using UnityEngine;

namespace TD.Entities
{
    [CreateAssetMenu(menuName = "TD/Hero")]
    public sealed class HeroDef : ScriptableObject
    {
        public string id;
        public string displayName;
        public float maxHp = 100;
        public float speed = 4.6f;
        public float radius = 0.32f;
        public float dashDistance = 3.4f;
        public float dashSeconds = 0.2f;
        public float dashCooldown = 2.5f;
        public float rubbleSpeed = 0.5f;
        public SkillDef[] skills = new SkillDef[3];
        public TowerDef[] towers = new TowerDef[4];
    }
}
