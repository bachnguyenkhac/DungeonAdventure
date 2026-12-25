using System;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.InventorySystem;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static DungeonAdventure.EditorTools.ProjectAssets;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Dựng các Prefab của gameplay. Muốn thay hình, chỉ cần thay ảnh trong Art hoặc Sprite trong Prefab.</summary>
    internal static class PrefabBuilder
    {
        private static readonly LayerMask ObstacleMask = GameLayers.Mask(GameLayers.Obstacle);
        private static readonly LayerMask PlayerMask = GameLayers.Mask(GameLayers.Player);
        private static readonly LayerMask EnemyMask = GameLayers.Mask(GameLayers.Enemy);

        private static AudioClipEventChannel SfxChannel => Event<AudioClipEventChannel>("SfxRequested");
        private static StringEventChannel Toast => Event<StringEventChannel>("ToastRequested");

        public static void BuildAll()
        {
            BuildEffect("Hit", "VFX/Hit", 18f);
            BuildEffect("Slash", "VFX/Slash", 16f);
            BuildEffect("Spin", "VFX/Spin", 13f);
            BuildEffect("LevelUp", "VFX/LevelUp", 8f);
            BuildEffect("Puff", "VFX/Puff", 12f);
            BuildPopup();
            BuildProjectile("Arrow", new[] { Sprite("VFX/Arrow") }, 0.14f, GameLayers.Projectile, PlayerMask, Color.white, 4f);
            BuildProjectile("Fireball", Sprites("VFX/Fireball"), 0.2f, GameLayers.Projectile, PlayerMask, Color.white, 4f);
            BuildPickup();
            BuildProps();
            BuildPlayerParts();
            BuildEnemy("Slime", 0.32f, 1f, 3.5f, 0.6f);
            BuildEnemy("Goblin", 0.28f, 1f, 5f, 0.55f);
            BuildEnemy("Skeleton", 0.3f, 1.1f, 4f, 0.65f);
            BuildEnemy("Mage", 0.3f, 1.2f, 0f, 0f);
            BuildBoss();
        }

        /// <summary>Nhân vật và mũi tên của nhân vật, dựng lại được riêng mà không đụng tới quái và vật thể trong màn.</summary>
        public static void BuildPlayerParts()
        {
            // Nhuộm xanh nhạt để phân biệt với tên của bẫy. Bán kính nhỏ để đi sát tường vẫn bắn dọc tường được.
            BuildProjectile("PlayerArrow", new[] { Sprite("VFX/Arrow") }, 0.1f, GameLayers.PlayerProjectile, EnemyMask,
                new Color(0.75f, 0.95f, 1f), 0.75f);
            BuildEffect("WoodSlash", "VFX/WoodSlash", 16f);
            BuildPlayer();
        }

        // ---------- Hiệu ứng ----------

        private static void BuildEffect(string name, string frames, float fps)
        {
            SpriteRenderer renderer = Renderer(name + "Effect", null, Sprites(frames)[0], 50);
            var effect = renderer.gameObject.AddComponent<OneShotEffect>();
            Inspector.Set(effect, "pool", DataBuilder.Effect(name), "frames", Sprites(frames), "framesPerSecond", fps);
            GameObject prefab = SavePrefab(renderer.gameObject, $"VFX/{name}Effect");
            Inspector.Set(DataBuilder.Effect(name), "prefab", prefab.GetComponent<OneShotEffect>());
        }

        private static void BuildPopup()
        {
            var go = new GameObject("DamagePopup");
            var text = go.AddComponent<TextMeshPro>();
            text.font = FontBuilder.GameFont;
            text.fontSize = 5f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(3f, 1f);
            text.sortingOrder = 100;
            var popup = go.AddComponent<DamagePopup>();
            Inspector.Set(popup, "pool", DataBuilder.Popups, "label", text);
            GameObject prefab = SavePrefab(go, "VFX/DamagePopup");
            Inspector.Set(DataBuilder.Popups, "prefab", prefab.GetComponent<DamagePopup>());
        }

        private static void BuildProjectile(string name, Sprite[] frames, float radius, int layer, LayerMask targets, Color tint, float lifetime)
        {
            SpriteRenderer renderer = Renderer(name, null, frames[0], 40);
            renderer.color = tint;
            GameObject go = renderer.gameObject;
            go.layer = layer;
            Rigidbody2D body = AddBody(go);
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = go.AddComponent<CircleCollider2D>();
            collider.radius = radius;
            collider.isTrigger = true;
            if (frames.Length > 1)
            {
                Inspector.Set(go.AddComponent<SpriteLoop>(), "frames", frames, "framesPerSecond", 10f);
                AddLight(go, new Color(1f, 0.55f, 0.25f), 0.9f, 2.2f);
            }

            var projectile = go.AddComponent<Projectile>();
            Inspector.Set(projectile, "pool", DataBuilder.Projectile(name), "impactEffect", DataBuilder.Effect("Hit"),
                "targetLayers", targets, "obstacleLayers", ObstacleMask, "lifetime", lifetime);
            GameObject prefab = SavePrefab(go, $"Projectiles/{name}");
            Inspector.Set(DataBuilder.Projectile(name), "prefab", prefab.GetComponent<Projectile>());
        }

        // ---------- Vật thể trong màn ----------

        private static void BuildPickup()
        {
            var go = new GameObject("ItemPickup") { layer = GameLayers.Pickup };
            Rigidbody2D body = AddBody(go);
            body.bodyType = RigidbodyType2D.Static;
            var collider = go.AddComponent<CircleCollider2D>();
            collider.radius = 0.45f;
            collider.isTrigger = true;
            SpriteRenderer icon = Renderer("Icon", go.transform, Sprite("UI/Icon_Gold"), 0);
            icon.transform.localScale = Vector3.one * 0.8f;
            AddShadow(go.transform, 0.7f);
            var pickup = go.AddComponent<ItemPickup>();
            Inspector.Set(pickup, "session", DataBuilder.Session, "iconRenderer", icon,
                "persistentId", go.AddComponent<PersistentId>(), "toastRequested", Toast, "sfxRequested", SfxChannel,
                "itemClip", Sfx("Pickup"), "goldClip", Sfx("Gold"), "goldSprite", Sprite("UI/Icon_Gold"));
            SavePrefab(go, "Items/ItemPickup");
        }

        private static void BuildProps()
        {
            // Rương
            SpriteRenderer chest = Renderer("Chest", null, Sprite("Environment/Chest_Closed"), 0);
            AddInteractArea(chest.gameObject, Vector2.one);
            Inspector.Set(chest.gameObject.AddComponent<Chest>(), "session", DataBuilder.Session,
                "persistentId", chest.gameObject.AddComponent<PersistentId>(), "spriteRenderer", chest,
                "openedSprite", Sprite("Environment/Chest_Open"), "pickupPrefab", Prefab<ItemPickup>("Items/ItemPickup"),
                "toastRequested", Toast, "sfxRequested", SfxChannel, "openClip", Sfx("Chest"));
            SavePrefab(chest.gameObject, "Items/Chest");

            // Cửa khóa (kích thước được chỉnh theo từng chỗ đặt)
            SpriteRenderer door = Renderer("LockedDoor", null, Sprite("Environment/Door"), -1);
            door.drawMode = SpriteDrawMode.Tiled;
            door.size = new Vector2(2f, 1f);
            door.gameObject.layer = GameLayers.Obstacle;
            var blocker = door.gameObject.AddComponent<BoxCollider2D>();
            blocker.size = door.size;
            Renderer("Lock", door.transform, Sprite("Environment/Lock"), 1);
            AddInteractArea(door.gameObject, door.size);
            Inspector.Set(door.gameObject.AddComponent<LockedDoor>(), "session", DataBuilder.Session,
                "persistentId", door.gameObject.AddComponent<PersistentId>(), "keyItem", DataBuilder.Key, "blocker", blocker,
                "toastRequested", Toast, "sfxRequested", SfxChannel, "openClip", Sfx("Door"), "denyClip", Sfx("Deny"));
            SavePrefab(door.gameObject, "Items/LockedDoor");

            // Bàn thờ nâng cấp
            SpriteRenderer altar = Renderer("UpgradeAltar", null, Sprite("Environment/Altar"), 0);
            AddInteractArea(altar.gameObject, Vector2.one);
            AddLight(altar.gameObject, new Color(1f, 0.85f, 0.4f), 0.9f, 3f);
            Inspector.Set(altar.gameObject.AddComponent<UpgradeAltar>(), "upgradeRequested", Event<GameEventChannel>("UpgradeRequested"));
            SavePrefab(altar.gameObject, "Items/UpgradeAltar");

            // Tinh thể lưu
            SpriteRenderer crystal = Renderer("SavePoint", null, Sprite("Environment/SaveCrystal_0"), 0);
            AddInteractArea(crystal.gameObject, Vector2.one);
            AddLight(crystal.gameObject, new Color(0.4f, 0.85f, 1f), 0.8f, 3f);
            var spawn = new GameObject("SpawnPoint").transform;
            spawn.SetParent(crystal.transform, false);
            spawn.localPosition = new Vector3(0f, -1.2f, 0f);
            Inspector.Set(crystal.gameObject.AddComponent<SavePoint>(), "session", DataBuilder.Session,
                "persistentId", crystal.gameObject.AddComponent<PersistentId>(), "spriteRenderer", crystal,
                "activeSprite", Sprite("Environment/SaveCrystal_1"), "spawnPoint", spawn,
                "saveRequested", Event<GameEventChannel>("SaveRequested"),
                "sfxRequested", SfxChannel, "saveClip", Sfx("Save"));
            SavePrefab(crystal.gameObject, "Items/SavePoint");

            // Lối ra
            SpriteRenderer exit = Renderer("LevelExit", null, Sprite("Environment/Exit"), -8);
            exit.gameObject.layer = GameLayers.Pickup;
            var exitArea = exit.gameObject.AddComponent<BoxCollider2D>();
            exitArea.isTrigger = true;
            exitArea.size = Vector2.one * 0.6f;
            AddLight(exit.gameObject, new Color(0.7f, 0.8f, 1f), 0.7f, 2.5f);
            Inspector.Set(exit.gameObject.AddComponent<LevelExit>(), "levelRequested", Event<StringEventChannel>("LevelRequested"));
            SavePrefab(exit.gameObject, "Items/LevelExit");

            // Bẫy gai
            SpriteRenderer spike = Renderer("SpikeTrap", null, Sprite("Environment/Spike_0"), -8);
            Inspector.Set(spike.gameObject.AddComponent<SpikeTrap>(), "spriteRenderer", spike,
                "frames", Sprites("Environment/Spike"), "targetLayers", PlayerMask);
            SavePrefab(spike.gameObject, "Items/SpikeTrap");

            // Bẫy bắn tên
            SpriteRenderer arrow = Renderer("ArrowTrap", null, Sprite("Environment/ArrowTrap"), -3);
            Inspector.Set(arrow.gameObject.AddComponent<ArrowTrap>(), "arrowPool", DataBuilder.Projectile("Arrow"),
                "playerAnchor", DataBuilder.PlayerAnchor, "sfxRequested", SfxChannel, "shootClip", Sfx("Shoot"));
            SavePrefab(arrow.gameObject, "Items/ArrowTrap");

            // Đuốc
            SpriteRenderer torch = Renderer("Torch", null, Sprite("Environment/Torch_0"), -3);
            Inspector.Set(torch.gameObject.AddComponent<SpriteLoop>(), "frames", Sprites("Environment/Torch"), "framesPerSecond", 7f);
            AddLight(torch.gameObject, new Color(1f, 0.68f, 0.36f), 1.1f, 5.5f);
            SavePrefab(torch.gameObject, "Items/Torch");
        }

        // ---------- Nhân vật ----------

        private static void BuildPlayer()
        {
            GameObject go = CreateActor("Player", GameLayers.Player, "Characters/Player/Player_IdleDown_0", "Player", 0.3f, 0.28f,
                0.8f, out SpriteRenderer visual, out Animator animator, out CircleCollider2D body);
            body.sharedMaterial = SlipperyMaterial();
            go.tag = "Player";
            AddLight(go, new Color(1f, 0.9f, 0.75f), 0.55f, 5f);

            PlayerConfig config = DataBuilder.Config;
            var health = go.AddComponent<Health>();
            Inspector.Set(health, "invulnerableSeconds", 0.6f);
            AddHitFlash(go, visual, new Color(1f, 0.45f, 0.4f), "PlayerHurt", 0.6f);
            MeleeHitbox hitbox = AddHitbox(go, EnemyMask);

            var movement = go.AddComponent<PlayerMovement>();
            Inspector.Set(movement, "input", DataBuilder.Input);
            var playerAnimator = go.AddComponent<PlayerAnimator>();
            Inspector.Set(playerAnimator, "animator", animator, "spriteRenderer", visual, "movement", movement);
            var stats = go.AddComponent<PlayerStats>();
            Inspector.Set(stats, "session", DataBuilder.Session, "movement", movement);
            var mana = go.AddComponent<PlayerMana>();
            Inspector.Set(mana, "session", DataBuilder.Session, "config", config);

            SpriteRenderer bowRenderer = Renderer("Bow", go.transform, Sprite("VFX/Bow"), 1);
            bowRenderer.enabled = false;
            var bow = go.AddComponent<PlayerBow>();
            Inspector.Set(bow, "session", DataBuilder.Session, "config", config, "stats", stats, "arrowPool", DataBuilder.Projectile("PlayerArrow"), "bowRenderer", bowRenderer,
                "blockingLayers", (LayerMask)(ObstacleMask | EnemyMask), "sfxRequested", SfxChannel, "shootClip", Sfx("Shoot"));

            var combat = go.AddComponent<PlayerCombat>();
            Inspector.Set(combat, "session", DataBuilder.Session, "bow", bow, "input", DataBuilder.Input, "config", config, "movement", movement, "playerAnimator", playerAnimator,
                "stats", stats, "hitbox", hitbox, "slashEffect", DataBuilder.Effect("Slash"), "woodSlashEffect", DataBuilder.Effect("WoodSlash"), "sfxRequested", SfxChannel, "swingClip", Sfx("Swing"));

            var skill = go.AddComponent<PlayerSkill>();
            Inspector.Set(skill, "session", DataBuilder.Session, "movement", movement, "bow", bow, "input", DataBuilder.Input, "config", config, "combat", combat, "mana", mana, "stats", stats,
                "playerAnimator", playerAnimator, "hitbox", hitbox, "spinEffect", DataBuilder.Effect("Spin"), "sfxRequested", SfxChannel,
                "spinClip", Sfx("Spin"), "denyClip", Sfx("Deny"), "skillUsed", Event<FloatEventChannel>("SkillUsed"), "toastRequested", Toast);

            var level = go.AddComponent<PlayerLevel>();
            Inspector.Set(level, "session", DataBuilder.Session, "health", health, "mana", mana, "enemyKilled", Event<IntEventChannel>("EnemyKilled"),
                "toastRequested", Toast, "levelUpEffect", DataBuilder.Effect("LevelUp"), "sfxRequested", SfxChannel, "levelUpClip", Sfx("LevelUp"));

            var interactor = go.AddComponent<PlayerInteractor>();
            Inspector.Set(interactor, "input", DataBuilder.Input, "interactableLayers", GameLayers.Mask(GameLayers.Interactable),
                "promptChanged", Event<StringEventChannel>("PromptChanged"));

            var itemUser = go.AddComponent<ItemUser>();
            Inspector.Set(itemUser, "session", DataBuilder.Session, "input", DataBuilder.Input, "health", health, "mana", mana,
                "healthPotion", DataBuilder.HealthPotion, "manaPotion", DataBuilder.ManaPotion,
                "itemUseRequested", Event<ItemEventChannel>("ItemUseRequested"), "toastRequested", Toast, "sfxRequested", SfxChannel,
                "potionClip", Sfx("Potion"), "equipClip", Sfx("Pickup"));

            var character = go.AddComponent<PlayerCharacter>();
            Inspector.Set(character, "session", DataBuilder.Session, "playerAnchor", DataBuilder.PlayerAnchor,
                "playerDied", Event<GameEventChannel>("PlayerDied"), "movement", movement, "playerAnimator", playerAnimator,
                "combat", combat, "disabledOnDeath", new Behaviour[] { combat, bow, skill, mana, interactor, itemUser });
            SavePrefab(go, "Characters/Player");
        }

        // ---------- Quái ----------

        private static void BuildEnemy(string name, float radius, float shadow, float lunge, float hitRadius)
        {
            GameObject go = CreateEnemy(name, $"Enemies/{name}/{name}_Idle_0", radius, radius * 0.9f, shadow,
                out EnemyMovement movement, out EnemyAnimator enemyAnimator, out EnemySensor sensor);

            if (name == "Mage")
            {
                Inspector.Set(go.AddComponent<RangedAttack>(), "movement", movement, "enemyAnimator", enemyAnimator, "sensor", sensor,
                    "projectilePool", DataBuilder.Projectile("Fireball"), "sfxRequested", SfxChannel, "shootClip", Sfx("Shoot"));
            }
            else
            {
                Inspector.Set(go.AddComponent<MeleeAttack>(), "movement", movement, "enemyAnimator", enemyAnimator,
                    "hitbox", AddHitbox(go, PlayerMask), "sfxRequested", SfxChannel, "swingClip", Sfx("Swing"),
                    "lungeSpeed", lunge, "hitRadius", hitRadius);
            }

            SavePrefab(go, $"Enemies/{name}");
        }

        public static void BuildBoss()
        {
            GameObject go = CreateEnemy("Boss", "Enemies/Boss/Boss_Idle_0", 0.75f, 0.6f, 2.4f,
                out EnemyMovement _, out EnemyAnimator _, out EnemySensor _);
            AddLight(go, new Color(1f, 0.4f, 0.25f), 0.7f, 4.5f);

            // Nặng hẳn hơn quái thường để không bị xô lệch khỏi vòng cảnh báo giữa lúc ra chiêu.
            go.GetComponent<Rigidbody2D>().mass = 500f;

            SpriteRenderer circle = Renderer("CircleWarning", go.transform, Sprite("VFX/WarnCircle"), -7);
            SpriteRenderer line = Renderer("LineWarning", go.transform, Sprite("VFX/WarnRect"), -7);
            line.drawMode = SpriteDrawMode.Sliced;
            line.size = new Vector2(6f, 1.8f);

            MeleeHitbox hitbox = AddHitbox(go, PlayerMask);
            var warnings = new SpriteRenderer[5];
            var rocks = new SpriteRenderer[warnings.Length];
            for (int i = 0; i < warnings.Length; i++)
            {
                warnings[i] = Renderer("RockWarning_" + i, go.transform, Sprite("VFX/WarnCircle"), -7);
                rocks[i] = Renderer("Rock_" + i, go.transform, Sprite("VFX/Rock"), 50);
                rocks[i].transform.localScale = Vector3.one * 1.5f;
            }

            var rockfall = go.AddComponent<RockfallAttack>();
            Inspector.Set(rockfall, "hitbox", hitbox, "landEffect", DataBuilder.Effect("Puff"), "sfxRequested", SfxChannel,
                "landClip", Sfx("Slam"), "warnings", warnings, "rocks", rocks);

            Inspector.Set(go.AddComponent<BossController>(), "enemy", go.GetComponent<EnemyController>(), "hitbox", hitbox, "rockfall", rockfall,
                "projectilePool", DataBuilder.Projectile("Fireball"), "minionPrefab", Prefab<EnemyController>("Enemies/Slime"),
                "minionHealthMultiplier", SceneBuilder.MinionHealth, "minionAttackMultiplier", SceneBuilder.MinionAttack,
                "circleWarning", circle, "lineWarning", line, "bossHealthChanged", Event<FloatEventChannel>("BossHealthChanged"),
                "bossDied", Event<GameEventChannel>("BossDied"), "toastRequested", Toast, "sfxRequested", SfxChannel,
                "roarClip", Sfx("BossRoar"), "slamClip", Sfx("Slam"), "castClip", Sfx("Shoot"));
            SavePrefab(go, "Enemies/Boss");
        }

        private static GameObject CreateEnemy(string name, string sprite, float radius, float offsetY, float shadow,
            out EnemyMovement movement, out EnemyAnimator enemyAnimator, out EnemySensor sensor)
        {
            GameObject go = CreateActor(name, GameLayers.Enemy, sprite, name, radius, offsetY, shadow,
                out SpriteRenderer visual, out Animator animator, out CircleCollider2D collider);
            go.AddComponent<Health>();
            AddHitFlash(go, visual, Color.white, "Hit", name == "Boss" ? 1.4f : 0.55f);

            movement = go.AddComponent<EnemyMovement>();
            Inspector.Set(movement, "obstacleLayers", ObstacleMask, "spriteRenderer", visual, "bodyRadius", radius);
            enemyAnimator = go.AddComponent<EnemyAnimator>();
            Inspector.Set(enemyAnimator, "animator", animator);
            sensor = go.AddComponent<EnemySensor>();
            Inspector.Set(sensor, "playerAnchor", DataBuilder.PlayerAnchor, "obstacleLayers", ObstacleMask);
            var loot = go.AddComponent<LootDropper>();
            Inspector.Set(loot, "pickupPrefab", Prefab<ItemPickup>("Items/ItemPickup"), "obstacleLayers", ObstacleMask);

            Inspector.Set(go.AddComponent<EnemyController>(), "data", DataBuilder.Enemy(name), "session", DataBuilder.Session,
                "persistentId", go.AddComponent<PersistentId>(), "movement", movement, "sensor", sensor, "enemyAnimator", enemyAnimator,
                "lootDropper", loot, "bodyCollider", collider, "enemyKilled", Event<IntEventChannel>("EnemyKilled"),
                "sfxRequested", SfxChannel, "deathClip", Sfx("EnemyDie"));
            return go;
        }

        // ---------- Mảnh ghép dùng chung ----------

        /// <summary>Không ma sát, để đi chéo ép vào tường thì trượt dọc tường chứ không bị ghì lại.</summary>
        private static PhysicsMaterial2D SlipperyMaterial()
        {
            const string path = Root + "Settings/Slippery.physicsMaterial2D";
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (material == null)
            {
                material = new PhysicsMaterial2D("Slippery");
                AssetDatabase.CreateAsset(material, path);
            }

            material.friction = 0f;
            material.bounciness = 0f;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject CreateActor(string name, int layer, string sprite, string controller, float radius, float offsetY,
            float shadow, out SpriteRenderer visual, out Animator animator, out CircleCollider2D collider)
        {
            var go = new GameObject(name) { layer = layer };
            AddBody(go);
            collider = go.AddComponent<CircleCollider2D>();
            collider.radius = radius;
            collider.offset = new Vector2(0f, offsetY);
            collider.sharedMaterial = null;
            visual = Renderer("Visual", go.transform, Sprite(sprite), 0);
            animator = visual.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = AnimationBuilder.Controller(controller);
            AddShadow(go.transform, shadow);
            return go;
        }

        private static Rigidbody2D AddBody(GameObject go)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            return body;
        }

        private static MeleeHitbox AddHitbox(GameObject go, LayerMask targets)
        {
            return Inspector.Set(go.AddComponent<MeleeHitbox>(), "targetLayers", targets, "obstacleLayers", ObstacleMask);
        }

        private static void AddHitFlash(GameObject go, SpriteRenderer visual, Color popupColor, string clip, float height)
        {
            Inspector.Set(go.AddComponent<HitFlash>(), "spriteRenderer", visual, "popupColor", popupColor,
                "hitEffect", DataBuilder.Effect("Hit"), "popupPool", DataBuilder.Popups, "sfxRequested", SfxChannel,
                "hitClip", Sfx(clip), "heightOffset", height);
        }

        private static void AddShadow(Transform parent, float scale)
        {
            SpriteRenderer shadow = Renderer("Shadow", parent, Sprite("VFX/Shadow"), -6);
            shadow.transform.localScale = Vector3.one * scale;
            shadow.transform.localPosition = new Vector3(0f, parent.gameObject.layer == GameLayers.Pickup ? -0.35f : 0.02f, 0f);
        }

        private static void AddInteractArea(GameObject parent, Vector2 size)
        {
            var area = new GameObject("InteractArea") { layer = GameLayers.Interactable };
            area.transform.SetParent(parent.transform, false);
            var collider = area.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = size;
        }

        private static void AddLight(GameObject parent, Color color, float intensity, float radius)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = radius * 0.15f;
        }

        public static SpriteRenderer Renderer(string name, Transform parent, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
                go.layer = parent.gameObject.layer;
            }

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            renderer.sharedMaterial = ProjectAssets.LitSpriteMaterial;
            return renderer;
        }
    }
}
