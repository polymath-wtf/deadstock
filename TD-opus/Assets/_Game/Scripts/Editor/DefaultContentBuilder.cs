using System.Collections.Generic;
using System.IO;
using TD.Entities;
using TD.Features;
using TD.Shared;
using UnityEditor;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>Creates the data assets with starting numbers. Existing assets keep their GUID, but their values are reset.</summary>
    public static class DefaultContentBuilder
    {
        public const string Root = "Assets/_Game/Data";
        public const string DatabasePath = Root + "/GameDatabase.asset";

        [MenuItem("TD/Reset Data To Defaults")]
        static void Menu()
        {
            if (EditorUtility.DisplayDialog("Reset data", "All numbers in Assets/_Game/Data return to defaults.", "Reset", "Cancel")) Build();
        }

        public static GameDatabase Build()
        {
            var db = Asset<GameDatabase>("GameDatabase");
            db.balance = Asset<BalanceDef>("Balance");
            db.waves = Waves();
            db.level = Level();
            db.items = Items();
            db.weapons = Weapons();
            db.gear = Gears();
            db.hero = Hero();
            db.zombies = Zombies();
            db.mutations = Mutations();
            db.passives = Passives();
            db.recipes = Recipes(db);
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            return db;
        }

        static T Asset<T>(string path) where T : ScriptableObject
        {
            string full = Root + "/" + path + ".asset";
            var fresh = ScriptableObject.CreateInstance<T>();
            fresh.name = Path.GetFileNameWithoutExtension(full);
            var old = AssetDatabase.LoadAssetAtPath<T>(full);
            if (old != null)
            {
                EditorUtility.CopySerialized(fresh, old);
                Object.DestroyImmediate(fresh);
                EditorUtility.SetDirty(old);
                return old;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            AssetDatabase.CreateAsset(fresh, full);
            EditorUtility.SetDirty(fresh);
            return fresh;
        }

        static WaveSetDef Waves()
        {
            var w = Asset<WaveSetDef>("Waves/MainWaves");
            w.waves = new[]
            {
                new WaveEntry(55, 8, 2, 0.55f, 0.95f),
                new WaveEntry(75, 12, 3, 0.62f, 1.08f),
                new WaveEntry(95, 16, 5, 0.7f, 1.18f),
                new WaveEntry(115, 20, 7, 0.65f, 1.34f),
                new WaveEntry(135, 24, 9, 0.5f, 1.23f)
            };
            return w;
        }

        static LevelGenDef Level()
        {
            var l = Asset<LevelGenDef>("Level/Supermarket");
            l.stashes = new[]
            {
                new StashDef(StashKind.CashRegister, "Касса", 1.2f, 10, 16, 8),
                new StashDef(StashKind.CeilingTile, "Тайник за потолочной плиткой", 1.6f, 14, 22, 2),
                new StashDef(StashKind.FreezerBottom, "Двойное дно морозилки", 1.4f, 12, 18, 3),
                new StashDef(StashKind.VendingMachine, "Торговый автомат", 2f, 18, 26, 12),
                new StashDef(StashKind.ClawMachine, "Автомат с игрушками", 2.2f, 20, 28, 12),
                new StashDef(StashKind.Mannequin, "Полый манекен", 1f, 9, 14, 2),
                new StashDef(StashKind.LostAndFound, "Бюро находок", 1.2f, 10, 18, 2),
                new StashDef(StashKind.PetFoodSack, "Мешок собачьего корма", 0.9f, 8, 12, 1),
                new StashDef(StashKind.StaffLocker, "Шкафчик персонала", 1.5f, 13, 20, 5),
                new StashDef(StashKind.FakePlant, "Кадка с пластиковой пальмой", 0.8f, 7, 11, 1),
                new StashDef(StashKind.PiggyBank, "Гигантская свинья-копилка", 1.1f, 14, 20, 14),
                new StashDef(StashKind.BrokenDrone, "Разбитый дрон доставки", 1.3f, 12, 18, 4)
            };
            return l;
        }

        static ItemDef[] Items() => new[]
        {
            Item("bat", "Бейсбольная бита", ItemKind.Rare),
            Item("guitar", "Электрогитара", ItemKind.Rare),
            Item("fire_axe", "Пожарный топор", ItemKind.Rare),
            Item("stun_gun", "Электрошокер", ItemKind.Rare),
            Item("steel_spring", "Стальная рессора", ItemKind.Rare),
            Item("boxing_gloves", "Боксёрские перчатки", ItemKind.Rare),
            Item("car_battery", "Автоаккумулятор", ItemKind.Rare),
            Item("chainsaw_motor", "Мотор бензопилы", ItemKind.Rare),
            Item("boomerang", "Сувенирный бумеранг", ItemKind.Rare),
            Item("dynamite", "Связка динамита", ItemKind.Rare),
            Item("vinyl", "Коллекция винила", ItemKind.Rare),
            Item("leather_jacket", "Кожаная куртка", ItemKind.Rare),
            Item("new_skates", "Ролики из витрины", ItemKind.Rare),
            Item("delivery_bag", "Короб доставки", ItemKind.Rare),
            Item("iron_lid", "Чугунная крышка", ItemKind.Rare),

            Item("riot_shield", "Щит охранника", ItemKind.Trophy),
            Item("roller_skates", "Роликовые коньки", ItemKind.Trophy),
            Item("road_sign", "Дорожный знак", ItemKind.Trophy),
            Item("alarm_siren", "Сирена охраны", ItemKind.Trophy),
            Item("cardboard_box", "Большая коробка", ItemKind.Trophy),
            Item("hard_hat", "Строительная каска", ItemKind.Trophy),
            Item("toxic_barrel", "Канистра химии", ItemKind.Trophy),
            Item("barbed_wire", "Колючая проволока", ItemKind.Trophy),
            Item("garden_claws", "Садовые когти", ItemKind.Trophy),
            Item("forklift_battery", "Батарея погрузчика", ItemKind.Trophy)
        };

        static ItemDef Item(string id, string name, ItemKind kind)
        {
            var i = Asset<ItemDef>("Items/" + id);
            i.id = id;
            i.displayName = name;
            i.kind = kind;
            return i;
        }

        static WeaponDef[] Weapons()
        {
            WeaponDef katana = Weapon("katana", "Катана", "Быстрая и тихая. Режет кабели.", 18, 29, 0.42f, 2f, 1.5f, 3);
            katana.ownedFromStart = true;
            WeaponDef glove = Weapon("knife_glove", "Перчатка с ножами", "Град ударов вплотную.", 20, 17, 0.2f, 1.6f, 0.6f, 2);
            glove.arcDegrees = 90;
            WeaponDef bat = Weapon("spiked_bat", "Бита с шипами", "Отбрасывает и глушит толпу.", 32, 37, 0.7f, 2.1f, 8, 5);
            bat.arcDegrees = 150;
            bat.stunSeconds = 0.35f;
            WeaponDef hv = Weapon("hv_katana", "Высоковольтная катана", "Искра прыгает ещё на двух зомби.", 36, 30, 0.45f, 2.1f, 1.5f, 5);
            hv.chain = 2;
            WeaponDef saw = Weapon("chainsaw", "Бензопила", "Пилит без остановки, но её слышит весь магазин.", 34, 16, 0.11f, 1.9f, 0.4f, 12);
            saw.arcDegrees = 80;
            WeaponDef axe = Weapon("guitar_axe", "Гитара-топор", "Сносит всё вокруг и громко играет.", 38, 62, 0.8f, 2.5f, 5, 13);
            axe.arcDegrees = 200;

            WeaponDef bow = Shooter("bow", "Лук", "Тихий, пробивает двоих.", 18, 30, 0.75f, 13, 2, 4, 20);
            bow.ownedFromStart = true;
            bow.pierce = 1;
            WeaponDef crossbow = Shooter("crossbow", "Арбалет", "Болт проходит сквозь толпу.", 26, 44, 1, 15, 3, 4, 26);
            crossbow.pierce = 3;
            WeaponDef boomerang = Shooter("boomerang_axe", "Топор-бумеранг", "Бьёт по дороге туда и обратно.", 28, 30, 1, 8, 3, 4, 13);
            boomerang.pierce = 6;
            boomerang.returns = true;
            WeaponDef vinyl = Shooter("vinyl_launcher", "Винил-мёт", "Пластинки рикошетят от стен и стеллажей.", 30, 22, 0.55f, 22, 1.5f, 8, 16);
            vinyl.bounces = 3;
            vinyl.pierce = 1;
            WeaponDef tesla = Shooter("tesla_gun", "Тесла-пушка", "Молния бьёт сразу и цепляет троих.", 36, 24, 0.7f, 7.5f, 0.5f, 9, 0);
            tesla.chain = 3;
            tesla.stunSeconds = 0.15f;
            WeaponDef tnt = Shooter("tnt_crossbow", "TNT-арбалет", "Взрыв роняет стеллаж. Очень громко.", 38, 60, 1.8f, 12, 7, 18, 17);
            tnt.blastRadius = 2.4f;
            tnt.stunSeconds = 0.4f;
            WeaponDef armature = Shooter("armature_crossbow", "Арматурный арбалет", "Один выстрел: один труп. Долгая перезарядка.", 40, 170, 2.6f, 18, 9, 7, 34);
            armature.pierce = 2;
            return new[] { katana, glove, bat, hv, saw, axe, bow, crossbow, boomerang, vinyl, tesla, tnt, armature };
        }

        static WeaponDef Shooter(string id, string name, string text, int power, float damage, float cooldown, float range, float knock, float noise, float speed)
        {
            WeaponDef w = Weapon(id, name, text, power, damage, cooldown, range, knock, noise);
            w.ranged = true;
            w.projectileSpeed = speed;
            return w;
        }

        static GearDef[] Gears()
        {
            GearDef jacket = Gear("moto_jacket", "Мотокуртка", "Больше здоровья, чуть тяжелее шаг.", 14);
            jacket.hpMult = 1.25f;
            jacket.speedMult = 0.97f;
            GearDef skates = Gear("hero_skates", "Ролики", "Быстрее бег, длиннее и чаще рывок.", 14);
            skates.speedMult = 1.1f;
            skates.dashDistanceMult = 1.25f;
            skates.dashCooldownMult = 0.8f;
            GearDef pack = Gear("courier_pack", "Рюкзак курьера", "Больше запчастей с тайников и запас на старте.", 12);
            pack.lootMult = 1.25f;
            pack.startParts = 30;
            GearDef lid = Gear("lid_shield", "Щит-крышка", "Держит удары спереди. Стой к врагу лицом.", 14);
            lid.frontArmor = 0.35f;
            lid.speedMult = 0.95f;
            return new[] { jacket, skates, pack, lid };
        }

        static GearDef Gear(string id, string name, string text, int power)
        {
            var g = Asset<GearDef>("Gear/" + id);
            g.id = id;
            g.displayName = name;
            g.description = text;
            g.powerCost = power;
            return g;
        }

        static WeaponDef Weapon(string id, string name, string text, int power, float damage, float cooldown, float range, float knock, float noise)
        {
            var w = Asset<WeaponDef>("Weapons/" + id);
            w.id = id;
            w.displayName = name;
            w.description = text;
            w.powerCost = power;
            w.damage = damage;
            w.cooldown = cooldown;
            w.range = range;
            w.knockback = knock;
            w.noise = noise;
            return w;
        }

        static SkillDef Skill(string id, string name, string text, SkillKind kind, SkillTune[] tunes, SkillStar a, SkillStar b, SkillStar c)
        {
            var s = Asset<SkillDef>("Skills/" + id);
            s.id = id;
            s.displayName = name;
            s.description = text;
            s.kind = kind;
            s.stars = new[] { a, b, c };
            s.tunes = tunes;
            s.starTexts = new string[0];
            s.learnText = "";
            return s;
        }

        // Skills with their own stars say what the second and the third one add.
        static SkillDef Rules(SkillDef s, string second, string third)
        {
            s.starTexts = new[] { second, third };
            return s;
        }

        // Skills that the horde learns during the run say what every zombie of the type starts to do.
        static SkillDef Learn(SkillDef s, string text)
        {
            s.learnText = text;
            return s;
        }

        static SkillTune[] Tunes(params SkillTune[] tunes) => tunes;

        static SkillTune Power(string name, float perLevel) => new SkillTune(SkillStat.Power, name, perLevel);
        static SkillTune Radius(string name, float perLevel) => new SkillTune(SkillStat.Radius, name, perLevel);
        static SkillTune Duration(string name, float perLevel) => new SkillTune(SkillStat.Duration, name, perLevel);
        static SkillTune Faster(float perLevel = 0.2f) => new SkillTune(SkillStat.Cooldown, "Быстрая перезарядка", perLevel);

        static SkillTune Plus(SkillStat stat, string name, float perLevel) => new SkillTune(stat, name, perLevel, true);

        static HeroDef Hero()
        {
            var h = Asset<HeroDef>("Hero/survivor");
            h.id = "survivor";
            h.displayName = "Выживший";
            h.skills = new[]
            {
                Rules(Skill("whirl", "Вихрь", "Бьёт всех вокруг, срывает щиты. Герой неуязвим.", SkillKind.Whirl,
                    Tunes(Faster(), Plus(SkillStat.Radius, "Длинный клинок", 0.4f), Plus(SkillStat.Duration, "Второе дыхание", 1), Power("Острый клинок", 0.25f)),
                    new SkillStar(14, 0, 2, 12), new SkillStar(18, 0.3f, 2, 11), new SkillStar(23, 0.6f, 2, 10)),
                    "Воронка: клинок затягивает зомби к себе.", "Последний взмах раскидывает и оглушает всех рядом."),
                Rules(Skill("rocket_cart", "Ракетная тележка", "Собирает зомби и взрывается на остановке. Герой неуязвим. Директора не везёт.", SkillKind.RocketCart,
                    Tunes(Faster(), Radius("Большой взрыв", 0.2f)),
                    new SkillStar(35, 2.4f, 0.8f, 16), new SkillStar(48, 2.7f, 0.9f, 15), new SkillStar(62, 3, 1, 14)),
                    "За тележкой остаётся огонь: зомби горят на нём.", "После взрыва есть 3 секунды, чтобы поехать ещё раз."),
                Rules(Skill("repair", "Ремонт", "Чинит башни и генератор, выдёргивает чужие кабели.", SkillKind.Repair,
                    Tunes(Faster(), Power("Запасные детали", 0.25f)),
                    new SkillStar(40, 0, 0, 22), new SkillStar(50, 0, 0, 20), new SkillStar(60, 0, 8, 18)),
                    "Ещё и лечит героя, снимает яд.", "Ещё и разгоняет башни: они стреляют чаще.")
            };
            h.towers = new[]
            {
                Tower("nailgun", "Гвоздемёт", "Быстро бьёт по одному. С полки стреляет поверх рядов, и когти до него не достают.", TowerKind.Nailgun, MountKind.Any, 30,
                    new TowerLevel(0, 90, 9, 5.5f, 0.55f, 0), new TowerLevel(30, 130, 14, 6.2f, 0.5f, 0), new TowerLevel(90, 190, 22, 7, 0.42f, 0)),
                Tower("tesla", "СВЧ-тесла", "Молния скачет между зомби. Ставится на пол или на полку.", TowerKind.Tesla, MountKind.Any, 45,
                    new TowerLevel(0, 110, 16, 4.2f, 1.5f, 3), new TowerLevel(30, 160, 24, 4.6f, 1.4f, 4), new TowerLevel(90, 230, 36, 5, 1.25f, 6)),
                Tower("spikes", "Шипы", "Только на пол. Колют всех, кто наступит, и стираются от этого. Током и когтями их не сломать.", TowerKind.Spikes, MountKind.Floor, 25,
                    new TowerLevel(0, 100, 22, 0.55f, 1.2f, 2.5f), new TowerLevel(30, 150, 36, 0.6f, 1.1f, 2.5f), new TowerLevel(90, 220, 56, 0.65f, 1, 2.5f)),
                Tower("freezer", "Морозилка", "Замедляет всех рядом и учится на тех, кто погиб в её холоде.", TowerKind.Freezer, MountKind.Any, 30,
                    new TowerLevel(0, 130, 3, 3, 1, 0.35f), new TowerLevel(30, 180, 5, 3.4f, 1, 0.45f), new TowerLevel(90, 250, 8, 3.8f, 1, 0.55f))
            };
            return h;
        }

        static TowerDef Tower(string id, string name, string text, TowerKind kind, MountKind mount, int cost, params TowerLevel[] levels)
        {
            var t = Asset<TowerDef>("Towers/" + id);
            t.id = id;
            t.displayName = name;
            t.description = text;
            t.kind = kind;
            t.mount = mount;
            t.cost = cost;
            t.levels = levels;
            return t;
        }

        static ZombieDef[] Zombies()
        {
            ZombieDef walker = Zombie("walking", "Ходок", "Медленный, но их много. Берут числом.", ZombieType.Walking, 48, 2.3f, 8, 7, 5, 4);
            walker.starTexts = new[] { "Упав, один раз встаёт на руки и ползёт дальше.", "В толпе прикрывают друг друга: меньше урона, пока рядом трое своих." };
            walker.abilities = new[]
            {
                Skill("shield_wall", "Живой щит", "Сцепляются и терпят урон, прикрывая тех, кто сзади.", SkillKind.ShieldWall,
                    Tunes(Faster(), Duration("Крепкая сцепка", 0.25f)),
                    new SkillStar(0.4f, 4, 4, 12), new SkillStar(0.55f, 4, 4.5f, 12), new SkillStar(0.65f, 4, 5, 12)),
                Learn(Skill("grab", "Захват", "Хватает героя за ноги. Рывок освобождает.", SkillKind.Grab,
                    Tunes(Duration("Мёртвая хватка", 0.25f), Radius("Длинные руки", 0.15f)),
                    new SkillStar(5, 1.6f, 1.5f, 8), new SkillStar(7, 1.7f, 1.7f, 8), new SkillStar(9, 1.8f, 2, 8)),
                    "Все ходоки начинают хватать героя за ноги, если он рядом. Рывок освобождает."),
                Learn(Skill("toxic_death", "Токсичная смерть", "Оставляет ядовитое облако. Стой подальше.", SkillKind.ToxicDeath,
                    Tunes(Radius("Большое облако", 0.2f), Duration("Стойкий газ", 0.25f)),
                    new SkillStar(6, 1.5f, 4, 0), new SkillStar(9, 1.7f, 4.5f, 0), new SkillStar(12, 1.9f, 5, 0)),
                    "Каждый убитый ходок оставляет ядовитое облако. Герой теряет в нём здоровье.")
            };

            ZombieDef runner = Zombie("runner", "Бегун", "Лезет через стеллажи и бьёт с фланга.", ZombieType.Runner, 30, 4.1f, 7, 5, 7, 6);
            runner.radius = 0.3f;
            runner.attackCooldown = 0.9f;
            runner.attackWindup = 0.25f;
            runner.vision = 12;
            runner.starTexts = new[] { "Прыжок сбивает герою шаг: он ненадолго замедлен.", "Если промахнулся, сразу прыгает второй раз." };
            runner.abilities = new[]
            {
                Skill("pounce", "Прыжок", "Лезет через стеллажи и прыгает на героя.", SkillKind.Pounce,
                    Tunes(Faster(), Radius("Дальний прыжок", 0.15f)),
                    new SkillStar(12, 4.5f, 0, 6), new SkillStar(17, 5, 1.5f, 6, 0.45f), new SkillStar(22, 5.5f, 2, 6, 0.45f)),
                Learn(Skill("evade", "Уворот", "Отскакивает от выстрела. Ближний бой и стеллажи достают всегда.", SkillKind.Evade,
                    Tunes(Faster(), Power("Дальний отскок", 0.2f)),
                    new SkillStar(7, 0, 0, 5), new SkillStar(8, 0, 0, 4.5f), new SkillStar(9, 0, 0, 4)),
                    "Все бегуны начинают отскакивать от выстрелов героя и башен. Ближний бой достаёт всегда."),
                Learn(Skill("screech", "Визг", "Ускоряет всех зомби рядом.", SkillKind.Screech,
                    Tunes(Radius("Эхо", 0.2f), Duration("Долгий крик", 0.25f)),
                    new SkillStar(0.3f, 5, 4, 12), new SkillStar(0.35f, 5.5f, 4.5f, 12), new SkillStar(0.4f, 6, 5, 12)),
                    "Все бегуны начинают визжать: зомби рядом бегут быстрее.")
            };

            ZombieDef tank = Zombie("tank", "Громила", "Ломает доски, стеллажи и башни.", ZombieType.Tank, 230, 1.75f, 20, 2, 12, 20);
            tank.radius = 0.46f;
            tank.attackCooldown = 1.6f;
            tank.attackWindup = 0.5f;
            tank.attackRange = 1.1f;
            tank.structureDamage = 1.25f;
            tank.knockbackTaken = 0.25f;
            tank.starTexts = new[] { "Таран пробивает стеллаж насквозь и едет дальше.", "Конец тарана гасит башни рядом. О стену он по-прежнему глушит себя." };
            tank.abilities = new[]
            {
                Skill("ram", "Таран", "Разбег: роняет стеллажи и ломает доски. О стену оглушает себя.", SkillKind.Ram,
                    Tunes(Faster(), Radius("Длинный разбег", 0.2f)),
                    new SkillStar(22, 8, 0.7f, 9), new SkillStar(32, 9, 0.65f, 9), new SkillStar(42, 10, 0.6f, 9)),
                Learn(Skill("throw", "Бросок обломка", "Кидает кусок полки в героя или башню.", SkillKind.Throw,
                    Tunes(Faster(), Radius("Крепкая рука", 0.2f)),
                    new SkillStar(17, 9, 0, 8), new SkillStar(24, 9.5f, 0, 8), new SkillStar(31, 10, 0, 8)),
                    "Все громилы начинают кидать куски полок в героя и башни издалека."),
                Learn(Skill("stone_skin", "Каменная кожа", "Раненый громила каменеет. Роняй на него стеллажи.", SkillKind.StoneSkin,
                    Tunes(Faster(), Duration("Долгий панцирь", 0.25f)),
                    new SkillStar(0.5f, 0, 4, 14), new SkillStar(0.55f, 0, 4.5f, 14), new SkillStar(0.6f, 0, 5, 14)),
                    "Раненые громилы каменеют и держат почти любой удар. Упавший стеллаж пробивает камень.")
            };

            ZombieDef special = Zombie("special", "Проводник", "Дружит с током: крадёт и гасит башни.", ZombieType.Special, 70, 2.6f, 8, 3, 12, 12);
            special.starTexts = new[] { "Кабель перескакивает на соседнюю башню, если его не срезать.", "После кабеля башня гаснет на 3 секунды." };
            special.abilities = new[]
            {
                Skill("hijack", "Перехват", "Втыкает кабель в башню, и она стреляет по герою.", SkillKind.Hijack,
                    Tunes(Duration("Прочный кабель", 0.25f), Radius("Длинный кабель", 0.2f)),
                    new SkillStar(0.5f, 7, 8, 14), new SkillStar(0.75f, 7.5f, 9, 14), new SkillStar(1, 8, 10, 14)),
                Learn(Skill("zap", "Разряд", "Искра летит медленно, но замедляет героя.", SkillKind.Zap,
                    Tunes(Faster(), new SkillTune(SkillStat.Slow, "Сильный ток", 0.2f)),
                    new SkillStar(10, 8, 1.2f, 5, 0.45f), new SkillStar(14, 8.5f, 1.4f, 5, 0.5f), new SkillStar(18, 9, 1.6f, 5, 0.55f)),
                    "Все проводники начинают кидать искру. Она летит медленно, но замедляет героя."),
                Learn(Skill("emp", "ЭМИ", "После замаха гасит башни рядом. Оглушение срывает.", SkillKind.Emp,
                    Tunes(Radius("Широкая волна", 0.2f), Duration("Долгая тьма", 0.25f)),
                    new SkillStar(0, 4.5f, 4, 16), new SkillStar(0, 5, 4.5f, 16), new SkillStar(0, 5.5f, 5, 16)),
                    "Все проводники начинают гасить башни вокруг себя. Оглушение срывает замах.")
            };

            ZombieDef boss = Zombie("boss", "Директор", "Хозяин магазина. Вырывает предохранитель.", ZombieType.Boss, 1500, 2.2f, 20, 1, 0, 60);
            boss.radius = 0.48f;
            boss.attackCooldown = 1.5f;
            boss.attackWindup = 0.45f;
            boss.attackRange = 1.3f;
            boss.structureDamage = 1;
            boss.knockbackTaken = 0.08f;
            boss.vision = 14;
            boss.abilities = new[]
            {
                Rules(Skill("slam", "Удар", "Бьёт по полу вокруг себя.", SkillKind.Slam,
                    Tunes(Faster(), Radius("Ударная волна", 0.15f)),
                    new SkillStar(19, 3, 0, 8), new SkillStar(23, 3.3f, 0, 8), new SkillStar(27, 3.6f, 0, 8)),
                    "Следом по полу идёт вторая волна, шире первой.", "Волны гасят башни, которые задели."),
                Rules(Skill("cart_throw", "Тележка", "Кидает тележку, она роняет стеллаж.", SkillKind.CartThrow,
                    Tunes(Faster(), Power("Гружёная тележка", 0.25f)),
                    new SkillStar(17, 12, 0, 7), new SkillStar(20, 12, 0, 7), new SkillStar(23, 12, 0, 7)),
                    "Из тележки вылезают ходоки.", "Кидает три тележки веером."),
                Rules(Skill("devour", "Пожирание", "Съедает своего, лечится и впадает в ярость.", SkillKind.Devour,
                    Tunes(Faster(), Duration("Долгая ярость", 0.25f)),
                    new SkillStar(80, 4, 3, 12), new SkillStar(110, 4, 3.5f, 12), new SkillStar(150, 4, 4, 12)),
                    "В ярости его не замедлить и не оттолкнуть.", "Рёв поднимает погибших зомби. Сжигай тела заранее.")
            };
            foreach (SkillDef s in boss.abilities) s.track.powerCost = new[] { 0, 4, 6 };
            return new[] { walker, runner, tank, special, boss };
        }

        static ZombieDef Zombie(string id, string name, string text, ZombieType type, float hp, float speed, float damage, int pack, int power, int xp)
        {
            var z = Asset<ZombieDef>("Zombies/" + id);
            z.id = id;
            z.displayName = name;
            z.description = text;
            z.type = type;
            z.maxHp = hp;
            z.speed = speed;
            z.damage = damage;
            z.packSize = pack;
            z.cardPower = power;
            z.xp = xp;
            z.stars = new[] { new ZombieStar(1, 1, 1), new ZombieStar(1.15f, 1.03f, 1.1f), new ZombieStar(1.35f, 1.06f, 1.25f) };
            return z;
        }

        static MutationDef[] Mutations()
        {
            mutations.Clear();
            MutationDef riot = Mutation("riot_walker", "Ходок-охранник", "Щит держит удары спереди. Обходи, роняй стеллажи, срывай вихрем.", MutationGroup.Armor, ZombieType.Walking, MutationBehaviour.FrontPlate, 0.55f);
            riot.speedMult = 0.9f;
            MutationDef hat = Mutation("helmet_walker", "Ходок-строитель", "Каска держит стрелы и башни. Бей вблизи.", MutationGroup.Armor, ZombieType.Walking, MutationBehaviour.Helmet, 0.5f);
            hat.powerCost = 10;
            hat.hpMult = 1.05f;
            MutationDef toxic = Mutation("toxic_walker", "Ядовитый ходок", "Укус травит ещё четыре секунды.", MutationGroup.Attack, ZombieType.Walking, MutationBehaviour.ToxicBite, 6);
            toxic.hpMult = 1.15f;
            toxic.damageMult = 1.1f;
            MutationDef roller = Mutation("rollerblade_runner", "Бегун на роликах", "Разгоняется на прямых, но теряет скорость в поворотах.", MutationGroup.Mutation, ZombieType.Runner, MutationBehaviour.Momentum, 0.6f);
            roller.hpMult = 1.08f;
            roller.damageMult = 1.15f;
            MutationDef claws = Mutation("claws_runner", "Бегун с когтями", "Бьёт намного больнее, но чуть хлипкий.", MutationGroup.Attack, ZombieType.Runner, MutationBehaviour.None, 0);
            claws.damageMult = 1.7f;
            claws.hpMult = 0.94f;
            MutationDef sign = Mutation("sign_tank", "Громила со знаком", "Дорожный знак вместо щита. Заходи со спины.", MutationGroup.Armor, ZombieType.Tank, MutationBehaviour.FrontPlate, 0.7f);
            sign.powerCost = 14;
            sign.speedMult = 0.92f;
            MutationDef spiked = Mutation("spiked_tank", "Колючий громила", "Ранит того, кто бьёт вблизи. Стреляй издалека.", MutationGroup.Attack, ZombieType.Tank, MutationBehaviour.Spikes, 7);
            spiked.hpMult = 1.1f;
            spiked.damageMult = 1.1f;
            MutationDef siren = Mutation("siren_special", "Проводник-сирена", "Пока сирена воет, все рядом бегут быстрее. Убей первым.", MutationGroup.Mutation, ZombieType.Special, MutationBehaviour.Siren, 0.37f);
            siren.hpMult = 1.2f;
            MutationDef box = Mutation("box_special", "Проводник в коробке", "Башни не видят коробку, пока её не ударят.", MutationGroup.Mutation, ZombieType.Special, MutationBehaviour.Stealth, 1);
            box.hpMult = 1.3f;
            box.damageMult = 1.2f;
            MutationDef battery = Mutation("battery_special", "Проводник-батарея", "Смерть гасит башни рядом. Убивай подальше от них.", MutationGroup.Mutation, ZombieType.Special, MutationBehaviour.Battery, 8);
            battery.hpMult = 1.2f;
            battery.damageMult = 1.1f;
            return mutations.ToArray();
        }

        static readonly List<MutationDef> mutations = new List<MutationDef>();

        static MutationDef Mutation(string id, string name, string text, MutationGroup group, ZombieType target, MutationBehaviour behaviour, float power)
        {
            var m = Asset<MutationDef>("Mutations/" + id);
            m.id = id;
            m.displayName = name;
            m.description = text;
            m.group = group;
            m.target = target;
            m.behaviour = behaviour;
            m.behaviourPower = power;
            mutations.Add(m);
            return m;
        }

        static PassiveDef[] Passives() => new[]
        {
            Passive("hero_hp", "Крепкие нервы", "Больше здоровья. Прибавка сразу лечит.", Side.Hero, StatKind.MaxHp, "", 50, 50, 100),
            Passive("hero_damage", "Тяжёлая рука", "Урон оружия.", Side.Hero, StatKind.Damage, "Каждый четвёртый удар оглушает.", 0.15f, 0.15f, 0.15f),
            Passive("hero_speed", "Лёгкий шаг", "Скорость бега.", Side.Hero, StatKind.Speed, "Второй рывок в запасе.", 0.06f, 0.06f, 0.06f),
            Passive("hero_towers", "Монтажник", "Урон башен.", Side.Hero, StatKind.TowerDamage, "Новые башни сразу 2 уровня.", 0.15f, 0.15f, 0.15f),
            Passive("hero_cooldown", "Энергетик", "Навыки заряжаются быстрее.", Side.Hero, StatKind.SkillCooldown, "Каждое убийство сокращает перезарядку.", 0.15f, 0.15f, 0.15f),
            Passive("hero_loot", "Глаз мародёра", "Запчасти с тайников.", Side.Hero, StatKind.Loot, "Обыск вдвое быстрее.", 0.15f, 0.15f, 0.15f),
            Passive("hero_regen", "Аптечка", "Здоровье восстанавливается само.", Side.Hero, StatKind.Regen, "", 1, 1, 1),
            Passive("horde_hp", "Толстая шкура", "Здоровье орды.", Side.Zombie, StatKind.MaxHp, "Первый удар по каждому зомби вдвое слабее.", 0.15f, 0.15f, 0.15f),
            Passive("horde_damage", "Злоба", "Урон орды.", Side.Zombie, StatKind.Damage, "Укус на 4 секунды останавливает лечение героя.", 0.15f, 0.15f, 0.15f),
            Passive("horde_speed", "Голод", "Скорость орды.", Side.Zombie, StatKind.Speed, "Когда герой сильно ранен, орда бежит ещё быстрее.", 0.06f, 0.06f, 0.06f),
            Passive("horde_structure", "Вандализм", "Урон по постройкам.", Side.Zombie, StatKind.Structure, "Сломанная башня ранит соседние.", 0.2f, 0.2f, 0.2f),
            Passive("horde_attack", "Бешенство", "Скорость ударов орды.", Side.Zombie, StatKind.AttackSpeed, "Раненые зомби бьют ещё чаще.", 0.1f, 0.1f, 0.1f),
            Passive("horde_pack", "Пополнение", "Больше орд на каждую волну.", Side.Zombie, StatKind.Parties, "", 1, 1, 1)
        };

        static PassiveDef Passive(string id, string name, string text, Side side, StatKind stat, string perk, params float[] steps)
        {
            var p = Asset<PassiveDef>("Passives/" + id);
            p.id = id;
            p.displayName = name;
            p.description = text;
            p.side = side;
            p.stat = stat;
            p.perk = perk;
            p.steps = steps;
            return p;
        }

        static RecipeDef[] Recipes(GameDatabase db)
        {
            RecipeDef Weapon(string id, int scrap, int level, params string[] items) { RecipeDef r = Recipe(db, id, Side.Hero, scrap, level, items); r.weapon = db.Weapon(id); return r; }
            RecipeDef Gear(string id, int scrap, int level, params string[] items) { RecipeDef r = Recipe(db, id, Side.Hero, scrap, level, items); r.gear = db.Gear(id); return r; }
            RecipeDef Mutant(string id, int brains, int level, params string[] items) { RecipeDef r = Recipe(db, id, Side.Zombie, brains, level, items); r.mutation = db.Mutation(id); return r; }
            return new[]
            {
                Weapon("spiked_bat", 50, 1, "bat"),
                Weapon("knife_glove", 40, 1, "boxing_gloves"),
                Weapon("crossbow", 60, 1, "steel_spring"),
                Weapon("boomerang_axe", 70, 1, "fire_axe", "boomerang"),
                Weapon("vinyl_launcher", 80, 2, "vinyl"),
                Weapon("hv_katana", 90, 2, "stun_gun"),
                Weapon("chainsaw", 110, 2, "chainsaw_motor"),
                Weapon("guitar_axe", 120, 2, "guitar", "fire_axe"),
                Weapon("tesla_gun", 130, 3, "stun_gun", "car_battery"),
                Weapon("tnt_crossbow", 150, 3, "steel_spring", "dynamite"),
                Weapon("armature_crossbow", 170, 4, "steel_spring", "steel_spring", "car_battery"),
                Gear("moto_jacket", 50, 1, "leather_jacket"),
                Gear("courier_pack", 50, 1, "delivery_bag"),
                Gear("hero_skates", 80, 2, "new_skates"),
                Gear("lid_shield", 80, 2, "iron_lid"),
                Mutant("riot_walker", 50, 1, "riot_shield"),
                Mutant("helmet_walker", 40, 1, "hard_hat"),
                Mutant("toxic_walker", 70, 2, "toxic_barrel"),
                Mutant("rollerblade_runner", 60, 1, "roller_skates"),
                Mutant("claws_runner", 60, 2, "garden_claws"),
                Mutant("sign_tank", 80, 2, "road_sign"),
                Mutant("spiked_tank", 90, 3, "barbed_wire", "road_sign"),
                Mutant("box_special", 50, 1, "cardboard_box"),
                Mutant("siren_special", 90, 2, "alarm_siren"),
                Mutant("battery_special", 110, 3, "forklift_battery", "toxic_barrel")
            };
        }

        static RecipeDef Recipe(GameDatabase db, string id, Side side, int currency, int level, string[] items)
        {
            var r = Asset<RecipeDef>("Recipes/" + id);
            r.id = id;
            r.side = side;
            r.currency = currency;
            r.accountLevel = level;
            var list = new List<ItemCount>();
            foreach (string item in items)
            {
                int same = list.FindIndex(i => i.item.id == item);
                if (same < 0) list.Add(new ItemCount { item = db.Item(item), count = 1 });
                else list[same] = new ItemCount { item = list[same].item, count = list[same].count + 1 };
            }
            r.items = list.ToArray();
            return r;
        }
    }
}
