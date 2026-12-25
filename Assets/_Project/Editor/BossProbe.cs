using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.InventorySystem;
using DungeonAdventure.Items;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Kiểm thử trận Boss bằng bàn phím ảo: chiêu Đá rơi (cảnh báo, trúng, né, Boss chết giữa chiêu)
    /// rồi đánh trọn trận chỉ bằng cung. Công cụ cho sẵn đồ như lúc vừa xong Tầng 2 và đi thẳng tới tầng Boss.
    /// </summary>
    internal static class BossProbe
    {
        private const string Report = "boss";
        private const double Timeout = 170d;
        private const double BowFightSeconds = 90d;

        private static IEnumerator<double> steps;
        private static Keyboard keyboard;
        private static double resumeAt;
        private static double startedAt;
        private static int failures;
        private static readonly Dictionary<string, int> Decisions = new Dictionary<string, int>();
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditorBehavior;

        private static GameSession Session => DataBuilder.Session;
        private static GameState State => One<GameManager>() is GameManager manager ? manager.State : GameState.Booting;
        private static PlayerCharacter Player => One<PlayerCharacter>();
        private static BossController Boss => One<BossController>();
        private static Vector2 Center => (Vector2)Player.transform.position + Vector2.up * 0.28f;

        [MenuItem("Dungeon Adventure/Test/Boss fight")]
        private static void Run()
        {
            if (!SaveFileGuard.TryStash())
            {
                return;
            }

            EditorReport.Begin(Report);
            failures = 0;
            oldEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Full HD");
            EditorSceneManager.OpenScene(SceneBuilder.ScenePath(SceneNames.Bootstrap));
            steps = Scenario();
            startedAt = EditorApplication.timeSinceStartup;
            resumeAt = startedAt + 1d;
            EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < resumeAt)
            {
                return;
            }

            try
            {
                if (EditorApplication.timeSinceStartup - startedAt > Timeout)
                {
                    throw new TimeoutException("quá thời gian");
                }

                if (steps.MoveNext())
                {
                    resumeAt = EditorApplication.timeSinceStartup + steps.Current;
                    return;
                }

                Finish(failures == 0 ? "DONE tất cả đạt" : $"DONE {failures} mục lỗi");
            }
            catch (Exception exception)
            {
                Finish("FAILED: " + exception);
            }
        }

        private static void Finish(string result)
        {
            EditorReport.Line(Report, result);
            EditorApplication.update -= Tick;
            if (keyboard != null)
            {
                InputSystem.RemoveDevice(keyboard);
                keyboard = null;
            }

            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEditorBehavior;
            EditorApplication.ExitPlaymode();
            SaveFileGuard.Restore();
        }

        private static IEnumerator<double> Scenario()
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("ProbeKeyboard");

            foreach (Func<IEnumerable<double>> part in new Func<IEnumerable<double>>[] { EnterBossFloor, RocksHitOnce, RocksCanBeDodged, SlimeCannotPushBoss, BossDiesMidCast, BackToMenu, EnterBossFloor, BowOnlyFight })
            {
                foreach (double wait in part())
                {
                    yield return wait;
                }
            }
        }

        // ---------- Các tình huống ----------

        private static IEnumerable<double> EnterBossFloor()
        {
            foreach (double wait in Until(() => State == GameState.MainMenu, 10d)) yield return wait;
            yield return 0.3d;
            Click("NewGameButton");
            foreach (double wait in Until(() => State == GameState.Playing && Player != null, 10d)) yield return wait;

            // Cấp 4 và đủ đồ của hai tầng đầu, không mua nâng cấp.
            PlayerProfile profile = Session.Profile;
            profile.AddExperience(300, Session.Config);
            foreach (ItemData item in new[] { DataBuilder.IronSword, DataBuilder.LeatherArmor, DataBuilder.IronBow, DataBuilder.VitalityRing })
            {
                profile.Inventory.TryAdd(item);
                profile.EquipFromInventory((EquipmentData)item);
            }

            profile.Inventory.TryAdd(DataBuilder.HealthPotion, 3);
            profile.Health = Session.Stats.MaxHealth;
            yield return 0.3d;
            ProjectAssets.Event<StringEventChannel>("LevelRequested").Raise(SceneNames.DungeonBoss);
            foreach (double wait in Until(() => State == GameState.Playing && Boss != null && Player != null, 10d)) yield return wait;
            yield return 0.5d;
            StatBlock stats = Session.Stats;
            Check(profile.Level == 4 && stats.Attack == stats.BowAttack && Boss.GetComponent<Health>().Max == 900,
                $"vào tầng Boss: cấp {profile.Level}, kiếm {stats.Attack}, cung {stats.BowAttack}, phòng thủ {stats.Defense}, {stats.MaxHealth} máu + {stats.MaxShield} máu ảo");

            // Bỏ quái canh cửa để chỉ còn trận Boss; Slime do Boss gọi ra vẫn đánh bình thường.
            foreach (EnemyController enemy in UnityEngine.Object.FindObjectsByType<EnemyController>().Where(item => item.GetComponent<BossController>() == null))
            {
                enemy.gameObject.SetActive(false);
            }
        }

        private static IEnumerable<double> RocksHitOnce()
        {
            foreach (double wait in WaitForRocks()) yield return wait;
            float warnedAt = Time.time;
            int before = Vitality();
            SpriteRenderer[] warnings = Visible("RockWarning");
            bool onPlayer = warnings.Any(item => Vector2.Distance(item.transform.position, Center) < 0.4f);
            Check(warnings.Length == 5 && onPlayer, $"Đá rơi hiện {warnings.Length} vòng cảnh báo, có một vòng ngay chỗ người chơi");
            yield return 0.3d;
            Shot("boss-1-warning");
            yield return 0.1d;
            Check(Vitality() == before, "lúc còn cảnh báo thì chưa mất máu");

            foreach (double wait in Until(() => Visible("Rock_").Length > 0)) yield return wait;
            Time.timeScale = 0.1f;
            yield return 1.2d;
            Shot("boss-2-falling");
            yield return 0.3d;
            foreach (double wait in Until(() => Visible("RockWarning").Length == 0, 6d)) yield return wait;
            float warned = Time.time - warnedAt;
            yield return 0.4d;
            Shot("boss-3-landed");
            yield return 0.3d;
            Time.timeScale = 1f;
            yield return 0.3d;
            Check(before - Vitality() == 15, $"đứng yên thì mất đúng 15 máu một lần: {before} còn {Vitality()}");
            Check(warned > 0.8f && warned < 1.1f, $"cảnh báo kéo dài {warned:0.00} giây");
        }

        private static IEnumerable<double> RocksCanBeDodged()
        {
            for (int round = 1; round <= 3; round++)
            {
                foreach (double wait in WaitForRocks()) yield return wait;

                // Chậm 0,25 giây mới phản ứng, như người chơi thật.
                yield return 0.25d;
                int before = Vitality();
                while (Visible("RockWarning").Length > 0)
                {
                    Hold(BossDodge.TryGetDirection(Boss, One<NavigationGrid>(), Center, out Vector2 direction) ? KeyFor(direction) : Key.None);
                    yield return 0.02d;
                }

                Hold(Key.None);
                yield return 0.1d;
                Check(Vitality() == before, $"né lần {round}: {before} còn {Vitality()}");
            }
        }

        /// <summary>Slime chen vào lúc Boss đang ra chiêu: Boss mà bị xô thì vòng cảnh báo lệch khỏi chỗ gây sát thương.</summary>
        private static IEnumerable<double> SlimeCannotPushBoss()
        {
            foreach (double wait in WaitForRocks()) yield return wait;
            Vector2 before = Visible("RockWarning")[0].transform.position;
            Vector2 boss = Boss.transform.position;
            Vector2 behind = (boss - (Vector2)Player.transform.position).normalized;
            EnemyController slime = UnityEngine.Object.Instantiate(ProjectAssets.Prefab<EnemyController>("Enemies/Slime"), boss + behind * 1.1f, Quaternion.identity);
            slime.Movement.SetNavigation(One<NavigationGrid>());
            Vector2 last = before;
            while (Visible("RockWarning").Length > 0)
            {
                // Ép Slime húc thẳng vào Boss suốt lúc cảnh báo.
                slime.Sensor.Alert();
                slime.Movement.ApplyKnockback(-behind * 3f);
                last = Visible("RockWarning")[0].transform.position;
                yield return 0.01d;
            }

            UnityEngine.Object.Destroy(slime.gameObject);
            Check(Vector2.Distance(before, last) < 0.05f, $"Slime húc vào thì vòng cảnh báo không trôi: lệch {Vector2.Distance(before, last):0.00} ô");
        }

        private static IEnumerable<double> BossDiesMidCast()
        {
            foreach (double wait in WaitForRocks()) yield return wait;
            foreach (double wait in Until(() => Visible("Rock_").Length > 0)) yield return wait;
            int before = Vitality();
            Boss.GetComponent<Health>().TakeDamage(new DamageInfo(100000, Player.transform.position));
            yield return 0.05d;
            Check(Visible("Rock").Length == 0, "Boss chết giữa chiêu thì vòng và đá biến mất");
            foreach (double wait in Until(() => State == GameState.Victory, 6d)) yield return wait;
            Check(State == GameState.Victory && Vitality() >= before, $"thắng và không mất thêm máu (lên cấp nên được hồi): {before} còn {Vitality()}");
        }

        private static IEnumerable<double> BackToMenu()
        {
            yield return 0.5d;
            Click("MenuButton");
            foreach (double wait in Until(() => State == GameState.MainMenu, 8d)) yield return wait;
        }

        private static IEnumerable<double> BowOnlyFight()
        {
            Session.Profile.SelectedWeapon = WeaponSlot.Bow;
            var health = Player.GetComponent<Health>();
            var bossHealth = Boss.GetComponent<Health>();
            NavigationGrid grid = One<NavigationGrid>();
            Place(Player.GetComponent<Rigidbody2D>(), FarFromBoss(7f));
            float gameStart = Time.time;
            double limit = EditorApplication.timeSinceStartup + BowFightSeconds;
            int potionsAtStart = Session.Profile.Inventory.CountOf(DataBuilder.HealthPotion);
            bool shotTaken = false;
            bool bowChecked = false;
            float nextLog = Time.time + 10f;
            Decisions.Clear();
            Time.timeScale = 2f;
            while (State == GameState.Playing && !bossHealth.IsDead && !health.IsDead && EditorApplication.timeSinceStartup < limit)
            {
                if (!shotTaken && bossHealth.Current < bossHealth.Max / 2)
                {
                    shotTaken = true;
                    Shot("boss-4-bow-rage");
                }

                if (health.Current < health.Max * 0.4f && Session.Profile.Inventory.CountOf(DataBuilder.HealthPotion) > 0)
                {
                    Hold(Key.K);
                    yield return 0.06d;
                    Hold(Key.None);
                    yield return 0.03d;
                    continue;
                }

                if (!bowChecked && Player.GetComponent<PlayerBow>().IsDrawn)
                {
                    bowChecked = true;
                    Sprite held = Player.transform.Find("Bow").GetComponent<SpriteRenderer>().sprite;
                    Check(held == DataBuilder.IronBow.Icon, $"cung trên tay đúng hình cung đang mặc: {held.name}");
                    Shot("boss-5-steel-bow");
                }

                Key next = ChooseBowKey(grid, out string why);
                Decisions[why] = Decisions.TryGetValue(why, out int count) ? count + 1 : 1;
                Hold(next);
                if (Time.time >= nextLog)
                {
                    nextLog = Time.time + 10f;
                    EditorReport.Line(Report, $"  {Time.time - gameStart:0}s Boss {bossHealth.Current} tại {(Vector2)Boss.transform.position}, mình {health.Current} tại {Center}: " +
                                              string.Join(", ", Decisions.Select(item => $"{item.Key} {item.Value}")));
                    Decisions.Clear();
                }

                yield return 0.03d;
            }

            Hold(Key.None);
            Time.timeScale = 1f;
            Check(bossHealth.IsDead && !health.IsDead,
                $"đánh Boss chỉ bằng cung: Boss còn {bossHealth.Current}/{bossHealth.Max}, mình còn {health.Current}/{health.Max}, " +
                $"dùng {potionsAtStart - Session.Profile.Inventory.CountOf(DataBuilder.HealthPotion)} thuốc, {Time.time - gameStart:0} giây trong game");
        }

        private static Key ChooseBowKey(NavigationGrid grid, out string why)
        {
            why = "né";
            Vector2 position = Center;
            if (BossDodge.TryGetDirection(Boss, grid, position, out Vector2 dodge))
            {
                return KeyFor(dodge);
            }

            EnemyController target = UnityEngine.Object.FindObjectsByType<EnemyController>().Where(enemy => !enemy.Health.IsDead)
                .OrderBy(enemy => Vector2.Distance(enemy.Movement.Position, position) + (enemy.Data.immuneToStagger ? 3f : 0f)).First();
            Vector2 delta = target.Movement.Position + Vector2.up * 0.3f - position;
            bool horizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y);
            float across = horizontal ? delta.y : delta.x;
            float tooClose = target.Data.immuneToStagger ? 1.6f : 1.2f;
            why = "lùi";
            if (delta.magnitude < tooClose)
            {
                Vector2 away = BossDodge.Cardinal(-delta);
                foreach (Vector2 option in new[] { away, new Vector2(away.y, away.x), new Vector2(-away.y, -away.x) })
                {
                    if (grid.IsWalkable(grid.WorldToCell(position + option)))
                    {
                        return KeyFor(option);
                    }
                }
            }

            why = "canh hàng";
            if (Mathf.Abs(across) > 0.35f)
            {
                return KeyFor(horizontal ? new Vector2(0f, across) : new Vector2(across, 0f));
            }

            Vector2 facing = BossDodge.Cardinal(delta);
            why = "quay mặt";
            if (Vector2.Dot(Player.GetComponent<PlayerMovement>().Facing, facing) < 0.9f || delta.magnitude > 8f)
            {
                return KeyFor(facing);
            }

            why = "bắn";
            return Time.frameCount % 4 < 2 ? Key.J : Key.None;
        }

        // ---------- Công cụ ----------

        /// <summary>Đứng ngoài tầm lao để Boss chắc chắn thả đá, rồi chờ vòng cảnh báo hiện ra.</summary>
        private static IEnumerable<double> WaitForRocks()
        {
            foreach (double wait in Until(() => !Boss.IsBusy, 4d)) yield return wait;
            Place(Player.GetComponent<Rigidbody2D>(), FarFromBoss(9.3f));
            foreach (double wait in Until(() => Visible("RockWarning").Length > 0, 8d))
            {
                if (!Boss.IsBusy && Vector2.Distance(Player.transform.position, Boss.transform.position) < 8.6f)
                {
                    Place(Player.GetComponent<Rigidbody2D>(), FarFromBoss(9.3f));
                }

                yield return wait;
            }
        }

        /// <summary>Chỗ trống rộng, cách Boss đúng khoảng và không bị tường che.</summary>
        private static Vector2 FarFromBoss(float distance)
        {
            NavigationGrid grid = One<NavigationGrid>();
            Vector2 boss = Boss.transform.position;
            var spots = new List<Vector2>();
            Vector2Int center = grid.WorldToCell(boss);
            for (int x = -12; x <= 12; x++)
            {
                for (int y = -12; y <= 12; y++)
                {
                    Vector2 spot = grid.CellCenter(center + new Vector2Int(x, y));
                    if (Mathf.Abs(Vector2.Distance(spot, boss) - distance) < 0.7f && IsOpen(grid, spot) &&
                        !Physics2D.Linecast(boss + Vector2.up * 0.3f, spot, GameLayers.Mask(GameLayers.Obstacle)))
                    {
                        spots.Add(spot);
                    }
                }
            }

            return spots.OrderBy(spot => Vector2.Distance(spot, Player.transform.position)).First() - Vector2.up * 0.28f;
        }

        private static bool IsOpen(NavigationGrid grid, Vector2 spot)
        {
            Vector2Int cell = grid.WorldToCell(spot);
            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    if (!grid.IsWalkable(cell + new Vector2Int(x, y)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static int Vitality() => Player.GetComponent<Health>().Current + Player.GetComponent<Health>().Shield;

        private static SpriteRenderer[] Visible(string prefix) =>
            Boss == null ? new SpriteRenderer[0] : Boss.GetComponentsInChildren<SpriteRenderer>().Where(item => item.enabled && item.name.StartsWith(prefix)).ToArray();

        private static Key KeyFor(Vector2 direction)
        {
            direction = BossDodge.Cardinal(direction);
            return direction.x > 0.5f ? Key.D : direction.x < -0.5f ? Key.A : direction.y > 0f ? Key.W : Key.S;
        }

        private static void Hold(Key key) => InputSystem.QueueStateEvent(keyboard, key == Key.None ? new KeyboardState() : new KeyboardState(key));

        private static void Check(bool passed, string what)
        {
            EditorReport.Line(Report, (passed ? "PASS " : "FAILED ") + what);
            failures += passed ? 0 : 1;
        }

        private static IEnumerable<double> Until(Func<bool> condition, double seconds = 3d)
        {
            double limit = EditorApplication.timeSinceStartup + seconds;
            while (!condition() && EditorApplication.timeSinceStartup < limit)
            {
                yield return 0.01d;
            }
        }

        private static void Shot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, name + ".png"));

        private static T One<T>() where T : Component => UnityEngine.Object.FindObjectsByType<T>().FirstOrDefault();

        private static void Place(Rigidbody2D body, Vector2 position)
        {
            body.transform.position = position;
            body.position = position;
            body.linearVelocity = Vector2.zero;
        }

        private static void Click(string name)
        {
            UnityEngine.Object.FindObjectsByType<Button>().First(button => button.name == name).onClick.Invoke();
        }
    }
}
