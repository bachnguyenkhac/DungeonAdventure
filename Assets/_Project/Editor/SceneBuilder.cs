using System;
using System.Collections.Generic;
using System.Linq;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.Items;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using static DungeonAdventure.EditorTools.ProjectAssets;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Dựng 5 Scene. Các màn hầm ngục được vẽ từ bản đồ chữ trong Editor/Maps:
    /// # tường, . sàn, P nhân vật, s/g/k/m/B quái, K chìa, D cửa khóa, X lối ra, ^ gai, &lt; &gt; bẫy tên,
    /// o thùng, I cột, 1-3 rương, A bàn thờ, S tinh thể lưu, T đuốc, h/n thuốc, $ vàng, r/b trang trí.
    /// </summary>
    internal static class SceneBuilder
    {
        /// <summary>Hệ số của quái ở tầng Boss, dùng chung cho cả Slime do Boss gọi ra.</summary>
        public const float MinionHealth = 1.7f;
        public const float MinionAttack = 2f;

        // health, attack: hệ số máu và sức đánh của quái thường trong tầng. Boss dùng thẳng chỉ số gốc.
        private static readonly Dictionary<string, (string next, string music, int gold, float health, float attack, Func<(ItemData, int)[][]> chests)> Levels =
            new Dictionary<string, (string, string, int, float, float, Func<(ItemData, int)[][]>)>
            {
                [SceneNames.Dungeon01] = (SceneNames.Dungeon02, "Dungeon", 8, 1f, 1f, () => new[]
                {
                    new[] { (DataBuilder.IronSword, 1), (DataBuilder.IronBow, 1) },
                    new[] { (DataBuilder.HealthPotion, 2) }
                }),
                [SceneNames.Dungeon02] = (SceneNames.DungeonBoss, "Dungeon", 12, 1.4f, 1.5f, () => new[]
                {
                    new[] { (DataBuilder.LeatherArmor, 1) },
                    new[] { (DataBuilder.VitalityRing, 1), (DataBuilder.ManaPotion, 1) }
                }),
                [SceneNames.DungeonBoss] = (string.Empty, "Boss", 15, MinionHealth, MinionAttack, () => new[]
                {
                    new[] { (DataBuilder.HealthPotion, 2), (DataBuilder.ManaPotion, 1) }
                })
            };

        public static void BuildAll()
        {
            BuildTiles();
            AssetDatabase.SaveAssets();
            BuildScene(SceneNames.Bootstrap, BuildBootstrap);
            BuildMainMenuScene();
            BuildDungeons(SceneNames.Dungeon01, SceneNames.Dungeon02, SceneNames.DungeonBoss);

            EditorBuildSettings.scenes = new[] { SceneNames.Bootstrap }.Concat(SceneNames.ContentScenes)
                .Select(name => new EditorBuildSettingsScene(ScenePath(name), true)).ToArray();
        }

        public static void BuildMainMenuScene() => BuildScene(SceneNames.MainMenu, BuildMainMenu);

        public static void BuildDungeons(params string[] names)
        {
            Dictionary<string, string> maps = ReadMaps();
            foreach (string name in names)
            {
                BuildScene(name, () => BuildDungeon(name, maps[name]));
            }
        }

        public static string ScenePath(string name) => $"{Root}Scenes/{name}.unity";

        private static void BuildScene(string name, Action fill)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            fill();
            EditorSceneManager.SaveScene(scene, ScenePath(name));
        }

        private static void BuildBootstrap()
        {
            var audio = new GameObject("AudioManager", typeof(AudioListener));
            var music = audio.AddComponent<AudioSource>();
            var sfx = audio.AddComponent<AudioSource>();
            music.playOnAwake = false;
            sfx.playOnAwake = false;
            Inspector.Set(audio.AddComponent<AudioManager>(), "musicSource", music, "sfxSource", sfx, "settings", DataBuilder.Settings,
                "musicRequested", Event<AudioClipEventChannel>("MusicRequested"), "sfxRequested", Event<AudioClipEventChannel>("SfxRequested"));

            Canvas canvas = UiFactory.CreateCanvas("FadeCanvas", 100);
            RectTransform black = UiFactory.Stretch("Black", canvas.transform);
            UiFactory.Image(black, "White", UiFactory.Background, true);
            var fader = black.gameObject.AddComponent<CanvasGroup>();

            var save = new GameObject("SaveManager").AddComponent<SaveManager>();
            Inspector.Set(save, "session", DataBuilder.Session, "saveRequested", Event<GameEventChannel>("SaveRequested"),
                "toastRequested", Event<StringEventChannel>("ToastRequested"));

            var managers = new GameObject("GameManager");
            var loader = managers.AddComponent<SceneLoader>();
            Inspector.Set(loader, "fader", fader);
            Inspector.Set(managers.AddComponent<GameManager>(), "sceneLoader", loader, "saveManager", save,
                "inputReader", DataBuilder.Input, "session", DataBuilder.Session, "leaderboard", DataBuilder.Leaderboard,
                "newGameRequested", Event<GameEventChannel>("NewGameRequested"), "continueRequested", Event<GameEventChannel>("ContinueRequested"),
                "mainMenuRequested", Event<GameEventChannel>("MainMenuRequested"), "quitRequested", Event<GameEventChannel>("QuitRequested"),
                "resumeRequested", Event<GameEventChannel>("ResumeRequested"), "pauseRequested", Event<GameEventChannel>("PauseToggleRequested"),
                "inventoryRequested", Event<GameEventChannel>("InventoryToggleRequested"), "upgradeRequested", Event<GameEventChannel>("UpgradeRequested"),
                "playerDied", Event<GameEventChannel>("PlayerDied"), "bossDied", Event<GameEventChannel>("BossDied"),
                "levelRequested", Event<StringEventChannel>("LevelRequested"), "stateChanged", Event<GameStateEventChannel>("GameStateChanged"),
                "sfxRequested", Event<AudioClipEventChannel>("SfxRequested"), "gameOverClip", Sfx("GameOver"), "victoryClip", Sfx("Victory"));

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static void BuildMainMenu()
        {
            CreateCamera();
            UiBuilder.BuildMainMenu();
            Inspector.Set(new GameObject("Music").AddComponent<MusicStarter>(), "music", Music("Menu"),
                "musicRequested", Event<AudioClipEventChannel>("MusicRequested"));
        }

        private static void BuildDungeon(string sceneName, string map)
        {
            string[] rows = map.TrimEnd('\n', '\r').Split('\n').Select(row => row.TrimEnd('\r')).ToArray();
            int height = rows.Length;
            int width = rows.Max(row => row.Length);
            char At(int x, int y) => y >= 0 && y < height && x >= 0 && x < rows[height - 1 - y].Length ? rows[height - 1 - y][x] : ' ';
            bool IsWall(char c) => c == '#' || c == 'T' || c == '<' || c == '>';

            var level = Levels[sceneName];
            (ItemData, int)[][] chests = level.chests();

            var grid = new GameObject("Grid", typeof(Grid)).transform;
            Tilemap floor = CreateTilemap("Floor", grid, -10);
            Tilemap decoration = CreateTilemap("Decoration", grid, -9);
            Tilemap walls = CreateTilemap("Walls", grid, -5);
            Tilemap obstacles = CreateTilemap("Obstacles", grid, 0);
            AddSolid(walls.gameObject, true);
            AddSolid(obstacles.gameObject, false);

            var navigation = new GameObject("NavigationGrid").AddComponent<NavigationGrid>();
            Inspector.Set(navigation, "floor", floor, "blockingTilemaps", new[] { walls, obstacles });

            Transform enemies = new GameObject("Enemies").transform;
            Transform items = new GameObject("Items").transform;
            Transform props = new GameObject("Props").transform;
            var savePoints = new List<SavePoint>();
            var visitedDoors = new HashSet<Vector2Int>();
            Transform spawn = null;
            var random = new System.Random(sceneName.Length * 31 + width);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char c = At(x, y);
                    if (c == ' ')
                    {
                        continue;
                    }

                    var cell = new Vector3Int(x, y, 0);
                    Vector3 center = new Vector3(x + 0.5f, y + 0.5f, 0f);
                    Vector3 feet = new Vector3(x + 0.5f, y + 0.25f, 0f);
                    string id = $"{sceneName}/{c}_{x}_{y}";

                    if (IsWall(c))
                    {
                        char below = At(x, y - 1);
                        bool isFront = below != ' ' && !IsWall(below);
                        walls.SetTile(cell, Tile(isFront ? "WallFront_" + (random.Next(6) == 0 ? 1 : 0) : "WallTop"));
                        if (c == 'T')
                        {
                            Place("Items/Torch", props, center);
                        }
                        else if (c != '#')
                        {
                            GameObject trap = Place("Items/ArrowTrap", props, center);
                            Inspector.Set(trap.GetComponent<ArrowTrap>(), "direction", c == '>' ? Vector2.right : Vector2.left,
                                "interval", 2f + random.Next(3) * 0.3f);
                        }

                        continue;
                    }

                    floor.SetTile(cell, Tile("Floor_" + random.Next(4)));
                    switch (c)
                    {
                        case 'P':
                            spawn = new GameObject("PlayerSpawn").transform;
                            spawn.position = feet;
                            break;
                        case 's': Enemy("Slime"); break;
                        case 'g': Enemy("Goblin"); break;
                        case 'k': Enemy("Skeleton"); break;
                        case 'm': Enemy("Mage"); break;
                        case 'B': Enemy("Boss"); break;
                        case 'K': Pickup(DataBuilder.Key, 0); break;
                        case 'h': Pickup(DataBuilder.HealthPotion, 0); break;
                        case 'n': Pickup(DataBuilder.ManaPotion, 0); break;
                        case '$': Pickup(null, level.gold); break;
                        case 'o': obstacles.SetTile(cell, Tile("Crate")); break;
                        case 'I': obstacles.SetTile(cell, Tile("Pillar")); break;
                        case 'r': decoration.SetTile(cell, Tile("Rubble")); break;
                        case 'b': decoration.SetTile(cell, Tile("Bones")); break;
                        case '^':
                            GameObject spike = Place("Items/SpikeTrap", props, center);
                            Inspector.Set(spike.GetComponent<SpikeTrap>(), "startOffset", (x + y) % 2 * 1.45f);
                            break;
                        case 'X':
                            GameObject exit = Place("Items/LevelExit", props, center);
                            Inspector.Set(exit.GetComponent<LevelExit>(), "nextScene", level.next);
                            break;
                        case 'A':
                            obstacles.SetTile(cell, Tile("Blocker"));
                            Place("Items/UpgradeAltar", props, center);
                            break;
                        case 'S':
                            obstacles.SetTile(cell, Tile("Blocker"));
                            savePoints.Add(Identify(Place("Items/SavePoint", props, center), id).GetComponent<SavePoint>());
                            break;
                        case '1':
                        case '2':
                        case '3':
                            obstacles.SetTile(cell, Tile("Blocker"));
                            GameObject chest = Identify(Place("Items/Chest", items, center), id);
                            Inspector.Set(chest.GetComponent<Chest>(), "contents", chests[c - '1']
                                .Select(content => new object[] { "item", content.Item1, "count", content.Item2 }).Cast<object>().ToArray());
                            break;
                        case 'D':
                            if (!visitedDoors.Contains(new Vector2Int(x, y)))
                            {
                                PlaceDoor(x, y, id);
                            }

                            break;
                    }

                    void Enemy(string type)
                    {
                        GameObject enemy = Identify(Place("Enemies/" + type, enemies, feet), id);
                        Inspector.Set(enemy.GetComponent<EnemyMovement>(), "navigation", navigation);
                        if (type != "Boss")
                        {
                            Inspector.Set(enemy.GetComponent<EnemyController>(), "healthMultiplier", level.health, "attackMultiplier", level.attack);
                        }
                    }

                    void Pickup(ItemData item, int gold)
                    {
                        GameObject pickup = Identify(Place("Items/ItemPickup", items, center), id);
                        var component = pickup.GetComponent<ItemPickup>();
                        if (item != null)
                        {
                            Inspector.Set(component, "item", item);
                            pickup.transform.Find("Icon").GetComponent<SpriteRenderer>().sprite = item.Icon;
                        }
                        else
                        {
                            Inspector.Set(component, "gold", gold);
                        }
                    }
                }
            }

            void PlaceDoor(int x, int y, string id)
            {
                int w = 1;
                int h = 1;
                while (At(x + w, y) == 'D') w++;
                while (At(x, y + h) == 'D') h++;
                for (int i = 0; i < w; i++)
                {
                    for (int j = 0; j < h; j++)
                    {
                        visitedDoors.Add(new Vector2Int(x + i, y + j));
                    }
                }

                var size = new Vector2(w, h);
                GameObject door = Identify(Place("Items/LockedDoor", props, new Vector3(x + w * 0.5f, y + h * 0.5f, 0f)), id);
                door.GetComponent<SpriteRenderer>().size = size;
                door.GetComponent<BoxCollider2D>().size = size;
                door.transform.Find("InteractArea").GetComponent<BoxCollider2D>().size = size;
                Inspector.Set(door.GetComponent<LockedDoor>(), "navigation", navigation);
            }

            BakeWallColliders(walls.gameObject);

            GameObject camera = CreateCamera();
            Inspector.Set(camera.AddComponent<CameraFollow>(), "target", DataBuilder.PlayerAnchor, "mapBounds", new Rect(0f, 0f, width, height));

            var globalLight = new GameObject("GlobalLight").AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.intensity = sceneName == SceneNames.DungeonBoss ? 0.5f : 0.6f;
            globalLight.color = new Color(0.72f, 0.74f, 1f);

            PrefabUtility.InstantiatePrefab(Load<GameObject>(Prefabs + "UI/GameUI.prefab"));

            Inspector.Set(new GameObject("LevelController").AddComponent<LevelController>(), "session", DataBuilder.Session,
                "playerPrefab", Prefab<PlayerCharacter>("Characters/Player"), "defaultSpawn", spawn, "savePoints", savePoints.ToArray(),
                "music", Music(level.music), "musicRequested", Event<AudioClipEventChannel>("MusicRequested"),
                "toastRequested", Event<StringEventChannel>("ToastRequested"));
        }

        private static GameObject Place(string prefab, Transform parent, Vector3 position)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"{Prefabs}{prefab}.prefab"), parent);
            instance.transform.position = position;
            return instance;
        }

        private static GameObject Identify(GameObject instance, string id)
        {
            Inspector.Set(instance.GetComponent<PersistentId>(), "id", id);
            instance.name += "_" + id.Substring(id.LastIndexOf('/') + 3);
            return instance;
        }

        private static Tilemap CreateTilemap(string name, Transform grid, int order)
        {
            var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(grid, false);
            var renderer = go.GetComponent<TilemapRenderer>();
            renderer.sortingOrder = order;
            renderer.mode = order == 0 ? TilemapRenderer.Mode.Individual : TilemapRenderer.Mode.Chunk;
            renderer.sharedMaterial = ProjectAssets.LitSpriteMaterial;
            return go.GetComponent<Tilemap>();
        }

        private static void AddSolid(GameObject tilemap, bool merge)
        {
            tilemap.layer = GameLayers.Obstacle;
            var collider = tilemap.AddComponent<TilemapCollider2D>();
            if (!merge)
            {
                return;
            }

            var body = tilemap.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            var composite = tilemap.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            collider.compositeOperation = Collider2D.CompositeOperation.Merge;
        }

        /// <summary>
        /// Composite Collider lưu sẵn hình va chạm trong Scene và không tự dựng lại khi chơi.
        /// Phải dựng ở đây, nếu không Scene được lưu với vùng va chạm rỗng và tường không chặn được gì.
        /// </summary>
        private static void BakeWallColliders(GameObject walls)
        {
            walls.GetComponent<TilemapCollider2D>().ProcessTilemapChanges();
            var composite = walls.GetComponent<CompositeCollider2D>();
            composite.GenerateGeometry();
            if (composite.pathCount == 0)
            {
                throw new InvalidOperationException("Tường không có vùng va chạm.");
            }
        }

        private static GameObject CreateCamera()
        {
            var go = new GameObject("Main Camera", typeof(Camera)) { tag = "MainCamera" };
            go.transform.position = new Vector3(0f, 0f, -10f);
            var camera = go.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = UiFactory.Background;
            return go;
        }

        private static void BuildTiles()
        {
            foreach (string name in new[] { "Floor_0", "Floor_1", "Floor_2", "Floor_3", "Rubble", "Bones" })
            {
                SetTile(name, Sprite("Environment/" + name), UnityEngine.Tilemaps.Tile.ColliderType.None);
            }

            foreach (string name in new[] { "WallFront_0", "WallFront_1", "WallTop", "Crate", "Pillar" })
            {
                SetTile(name, Sprite("Environment/" + name), UnityEngine.Tilemaps.Tile.ColliderType.Grid);
            }

            SetTile("Blocker", null, UnityEngine.Tilemaps.Tile.ColliderType.Grid);
        }

        private static Tile Tile(string name) => Asset<Tile>($"{Root}Tilemaps/{name}.asset");

        private static void SetTile(string name, Sprite sprite, Tile.ColliderType colliderType)
        {
            Tile tile = Tile(name);
            tile.sprite = sprite;
            tile.colliderType = colliderType;
            EditorUtility.SetDirty(tile);
        }
    }
}
