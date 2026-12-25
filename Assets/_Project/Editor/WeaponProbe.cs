using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.Items;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Kiểm thử vũ khí và thuốc bằng một bàn phím ảo, đồng thời chụp ảnh từng tình huống để người xem lại bằng mắt.
    /// Công cụ có dịch chuyển nhân vật, tắt AI của quái và làm chậm thời gian để chụp đúng khoảnh khắc.
    /// </summary>
    internal static class WeaponProbe
    {
        private const string Report = "weapons";
        private const double Timeout = 150d;
        private const float SlowMotion = 0.1f;

        private static IEnumerator<double> steps;
        private static Keyboard keyboard;
        private static double resumeAt;
        private static double startedAt;
        private static int failures;
        private static int shots;
        private static int swings;
        private static int spins;
        private static int savedHealth;
        private static readonly List<string> Toasts = new List<string>();
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditorBehavior;

        private static GameSession Session => DataBuilder.Session;
        private static GameState State => One<GameManager>() is GameManager manager ? manager.State : GameState.Booting;
        private static PlayerCharacter Player => One<PlayerCharacter>();
        private static PlayerBow Bow => Player.GetComponent<PlayerBow>();

        [MenuItem("Dungeon Adventure/Test/Weapons and potions")]
        private static void Run()
        {
            if (!SaveFileGuard.TryStash())
            {
                return;
            }

            EditorReport.Begin(Report);

            failures = shots = swings = spins = 0;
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
            ProjectAssets.Event<AudioClipEventChannel>("SfxRequested").Raised -= CountSound;
            ProjectAssets.Event<StringEventChannel>("ToastRequested").Raised -= Toasts.Add;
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

        private static void CountSound(AudioClip clip)
        {
            shots += clip.name == "Shoot" ? 1 : 0;
            swings += clip.name == "Swing" ? 1 : 0;
            spins += clip.name == "Spin" ? 1 : 0;
        }

        private static IEnumerator<double> Scenario()
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("ProbeKeyboard");
            ProjectAssets.Event<AudioClipEventChannel>("SfxRequested").Raised += CountSound;
            ProjectAssets.Event<StringEventChannel>("ToastRequested").Raised += Toasts.Add;

            while (State != GameState.MainMenu)
            {
                yield return 0.2d;
            }

            yield return 0.5d;
            Click("NewGameButton");
            while (State != GameState.Playing || Player == null)
            {
                yield return 0.2d;
            }

            Check(true, "không có bản lưu: Chơi mới vào game ngay");

            // Đợi thông báo tên tầng biến mất để không che ảnh.
            yield return 2.5d;
            foreach (Func<IEnumerable<double>> part in new Func<IEnumerable<double>>[] { FourDirections, DiagonalMove, ManaRegeneration, Damage, PointBlank, Walls, SwitchingMidShot, HudAndPotions, SwordChest, BowSkill, SavingAndPrompt, DeathMidShot, RetryAndConfirm })
            {
                foreach (double wait in part())
                {
                    yield return wait;
                }
            }
        }

        // ---------- Các tình huống ----------

        private static IEnumerable<double> FourDirections()
        {
            EnemyController[] enemies = UnityEngine.Object.FindObjectsByType<EnemyController>();
            foreach (EnemyController enemy in enemies)
            {
                enemy.enabled = false;
                enemy.Movement.Stop();
            }

            foreach (double wait in Tap(Key.Digit2)) yield return wait;
            Check(Session.Profile.SelectedWeapon == WeaponSlot.Bow, "phím 2 chọn cung");

            Vector2 home = Player.transform.position;
            var directions = new (Key key, Vector2 facing, string name)[]
            {
                (Key.D, Vector2.right, "right"), (Key.A, Vector2.left, "left"), (Key.W, Vector2.up, "up"), (Key.S, Vector2.down, "down")
            };
            foreach ((Key key, Vector2 facing, string name) in directions)
            {
                Place(Player.GetComponent<Rigidbody2D>(), home);
                foreach (double wait in Tap(key)) yield return wait;
                yield return 0.8d;

                Time.timeScale = SlowMotion;
                foreach (double wait in Tap(Key.J)) yield return wait;
                foreach (double wait in Until(() => Bow.IsDrawn)) yield return wait;
                bool drawnBeforeArrow = Bow.IsDrawn && Arrows().Length == 0;
                foreach (double wait in Until(() => Arrows().Length > 0)) yield return wait;
                yield return 0.3d;

                Projectile[] arrows = Arrows();
                bool aligned = arrows.Length == 1 && Vector2.Dot(arrows[0].GetComponent<Rigidbody2D>().linearVelocity.normalized, facing) > 0.99f;
                Check(drawnBeforeArrow && Bow.IsDrawn && aligned, $"bắn {name}: giương cung rồi 1 mũi tên bay đúng hướng (số tên {arrows.Length})");
                Shot("weapon-1-" + name);
                yield return 0.3d;
                Time.timeScale = 1f;
                yield return 1d;
                Check(!Bow.IsDrawn && Arrows().Length == 0, $"bắn {name}: cất cung, tên tự biến mất");
            }

            Place(Player.GetComponent<Rigidbody2D>(), home);
        }

        private static IEnumerable<double> DiagonalMove()
        {
            var body = Player.GetComponent<Rigidbody2D>();
            var movement = Player.GetComponent<PlayerMovement>();
            Vector2 home = Player.transform.position;
            foreach (double wait in Tap(Key.D)) yield return wait;
            foreach ((Key first, Key second, Vector2 direction, Vector2 facing) in new[]
                     {
                         (Key.D, Key.W, new Vector2(1f, 1f), Vector2.right), (Key.W, Key.A, new Vector2(-1f, 1f), Vector2.up),
                         (Key.A, Key.S, new Vector2(-1f, -1f), Vector2.left), (Key.S, Key.D, new Vector2(1f, -1f), Vector2.down)
                     })
            {
                Place(body, home);
                Hold(first);
                yield return 0.15d;
                Hold(first, second);
                yield return 0.2d;
                Vector2 velocity = body.linearVelocity;
                Check(Vector2.Dot(velocity.normalized, direction.normalized) > 0.99f && Mathf.Abs(velocity.magnitude - movement.Speed) < 0.1f,
                    $"giữ {first}+{second} thì đi chéo, nhanh bằng đi thẳng: vận tốc {velocity}");
                Check(movement.Facing == facing, $"đi chéo vẫn quay mặt theo hướng bấm trước: {movement.Facing}");
                if (first == Key.D)
                {
                    Shot("move-1-diagonal");
                    yield return 0.1d;
                }

                Hold();
                yield return 0.15d;
            }

            // Ép chéo vào tường dưới của phòng thì phải trượt dọc tường, không đứng khựng.
            Place(body, home);
            Hold(Key.S);
            yield return 1.6d;
            Hold(Key.S, Key.A);
            yield return 0.1d;
            float from = body.position.x;
            float since = Time.time;
            yield return 0.4d;
            float slide = (from - body.position.x) / (Time.time - since);
            Hold();
            Check(slide > 2.4f, $"đi chéo vào tường thì trượt dọc tường: {slide:0.0} ô mỗi giây");
            yield return 0.2d;
            Place(body, home);
        }

        private static IEnumerable<double> ManaRegeneration()
        {
            var mana = Player.GetComponent<PlayerMana>();
            int max = Session.Stats.MaxMana;
            mana.Restore(max);
            mana.TrySpend(20);
            int before = Session.Profile.Mana;
            float since = Time.time;
            yield return 5.5d;
            float seconds = Time.time - since;
            int gained = Session.Profile.Mana - before;
            Check(Mathf.Abs(gained - seconds) <= 1.1f, $"mana tự hồi 1 điểm mỗi giây: {gained} điểm sau {seconds:0.0} giây");

            Click("PauseButton");
            yield return 0.3d;
            before = Session.Profile.Mana;
            yield return 2.5d;
            Check(Session.Profile.Mana == before, $"tạm dừng thì mana không hồi: {before} thành {Session.Profile.Mana}");
            ProjectAssets.Event<GameEventChannel>("ResumeRequested").Raise();
            yield return 0.4d;

            mana.Restore(max);
            yield return 1.5d;
            Check(Session.Profile.Mana == max, $"đầy rồi thì không hồi quá: {Session.Profile.Mana}/{max}");
        }

        private static IEnumerable<double> Damage()
        {
            EnemyController slime = Slime();
            var health = slime.GetComponent<Health>();
            Vector2 home = Player.transform.position;
            foreach (double wait in Tap(Key.D)) yield return wait;

            int before = health.Current;
            Place(slime.GetComponent<Rigidbody2D>(), (Vector2)Player.transform.position + Vector2.right * 5f);
            yield return 0.3d;
            foreach (double wait in Tap(Key.J)) yield return wait;
            foreach (double wait in Until(() => health.Current < before)) yield return wait;
            Shot("weapon-2-hit");
            yield return 0.8d;
            Check(before - health.Current == 18, $"tên trúng Slime cách 5 ô: {before} còn {health.Current}");

            health.Heal(100);
            before = health.Current;
            Place(slime.GetComponent<Rigidbody2D>(), (Vector2)Player.transform.position + Vector2.right * 0.5f);
            yield return 0.3d;
            foreach (double wait in Tap(Key.J)) yield return wait;
            yield return 0.8d;
            Check(before - health.Current == 18, $"tên trúng Slime áp sát: {before} còn {health.Current}");
            health.Heal(100);
            Place(slime.GetComponent<Rigidbody2D>(), home + Vector2.right * 40f);
        }

        private static IEnumerable<double> PointBlank()
        {
            // Quái không va chạm với nhân vật nên lúc lao vào đánh có thể đứng chồng lên nhau.
            EnemyController slime = Slime();
            var health = slime.GetComponent<Health>();
            Vector2 home = Player.transform.position;
            foreach ((Key key, Vector2 facing) in new[] { (Key.D, Vector2.right), (Key.A, Vector2.left), (Key.W, Vector2.up), (Key.S, Vector2.down) })
            {
                Place(Player.GetComponent<Rigidbody2D>(), home);
                foreach (double wait in Tap(key)) yield return wait;
                foreach (float distance in new[] { 0.05f, 0.3f })
                {
                    health.Heal(100);
                    int before = health.Current;
                    Place(slime.GetComponent<Rigidbody2D>(), (Vector2)Player.transform.position + facing * distance);
                    yield return 0.1d;
                    foreach (double wait in Tap(Key.J)) yield return wait;
                    yield return 0.75d;
                    Check(before - health.Current == 18, $"tên trúng Slime cách {distance} ô, hướng {facing}: {before} còn {health.Current}");
                }
            }

            health.Heal(100);
            Place(slime.GetComponent<Rigidbody2D>(), home + Vector2.right * 40f);
            Place(Player.GetComponent<Rigidbody2D>(), home);
        }

        private static IEnumerable<double> Walls()
        {
            NavigationGrid grid = One<NavigationGrid>();
            Vector2 home = Player.transform.position;
            Vector2Int cell = grid.WorldToCell(home + Vector2.up * 0.28f);
            while (grid.IsWalkable(cell + Vector2Int.up))
            {
                cell += Vector2Int.up;
            }

            // Đẩy nhân vật áp sát hẳn vào tường phía trên.
            Place(Player.GetComponent<Rigidbody2D>(), grid.CellCenter(cell) - Vector2.up * 0.28f);
            Hold(Key.W);
            yield return 0.4d;
            Hold();
            yield return 0.2d;

            EnemyController slime = Slime();
            var health = slime.GetComponent<Health>();
            int before = health.Current;
            Place(slime.GetComponent<Rigidbody2D>(), grid.CellCenter(cell + Vector2Int.up * 2) - Vector2.up * 0.28f);
            yield return 0.3d;
            int fired = shots;
            foreach (double wait in Tap(Key.J)) yield return wait;
            yield return 0.15d;
            Shot("weapon-3-wall");
            yield return 0.8d;
            Check(shots == fired + 1 && health.Current == before, $"tên không xuyên tường: Slime sau tường {before} còn {health.Current}");
            Place(slime.GetComponent<Rigidbody2D>(), home + Vector2.right * 40f);

            foreach (double wait in Tap(Key.D)) yield return wait;
            yield return 0.2d;
            float startX = Player.transform.position.x;
            foreach (double wait in Tap(Key.J)) yield return wait;
            foreach (double wait in Until(() => Arrows().Length > 0)) yield return wait;
            yield return 0.2d;
            float travelled = Arrows().Length > 0 ? Arrows()[0].transform.position.x - startX : 0f;
            Check(travelled > 2f, $"đứng sát tường trên vẫn bắn dọc tường được: tên đi {travelled:0.0} ô");
            Place(Player.GetComponent<Rigidbody2D>(), home);
            yield return 1d;
        }

        private static IEnumerable<double> SwitchingMidShot()
        {
            int firedBefore = shots;
            int swungBefore = swings;
            Time.timeScale = SlowMotion;
            foreach (double wait in Tap(Key.J)) yield return wait;
            foreach (double wait in Until(() => Bow.IsDrawn)) yield return wait;
            foreach (double wait in Tap(Key.Digit1)) yield return wait;
            Time.timeScale = 1f;
            yield return 1d;
            var movement = Player.GetComponent<PlayerMovement>();
            Check(shots == firedBefore + 1 && swings == swungBefore && movement.CanMove && !Player.GetComponent<PlayerCombat>().IsBusy,
                "đổi sang kiếm lúc giương cung: tên vẫn bắn, nhân vật không kẹt");
            Check(Session.Profile.SelectedWeapon == WeaponSlot.Melee, "phím 1 chọn kiếm");

            Time.timeScale = SlowMotion;
            foreach (double wait in Tap(Key.J)) yield return wait;
            foreach (double wait in Until(() => SlashEffects().Length > 0)) yield return wait;
            yield return 0.8d;
            Check(SlashEffects() == "WoodSlashEffect", $"kiếm gỗ có vệt chém riêng: {SlashEffects()}");
            Shot("weapon-4-sword");
            yield return 0.3d;
            Time.timeScale = 1f;
            yield return 1d;
            Check(shots == firedBefore + 1 && swings == swungBefore + 1, "đòn tiếp theo là chém kiếm");

            foreach (double wait in Tap(Key.Digit2)) yield return wait;
            firedBefore = shots;
            double end = EditorApplication.timeSinceStartup + 1d;
            for (int press = 0; press < 10; press++)
            {
                foreach (double wait in Tap(Key.J, 0.04d)) yield return wait;
                yield return Math.Max(0d, end - EditorApplication.timeSinceStartup) / (10 - press);
            }

            yield return 0.5d;
            Check(shots - firedBefore >= 1 && shots - firedBefore <= 2, $"bấm J 10 lần trong 1 giây chỉ bắn {shots - firedBefore} mũi tên");
            yield return 0.8d;
        }

        private static IEnumerable<double> HudAndPotions()
        {
            Time.timeScale = 1f;
            foreach (double wait in Tap(Key.Digit1)) yield return wait;
            yield return 0.2d;
            Check(IsMarked("WeaponMelee") && !IsMarked("WeaponBow"), "HUD: phím 1 chỉ đánh dấu ô kiếm");
            Shot("weapon-6-hud-sword");
            yield return 0.3d;
            foreach (double wait in Tap(Key.Digit2)) yield return wait;
            yield return 0.2d;
            Check(!IsMarked("WeaponMelee") && IsMarked("WeaponBow"), "HUD: phím 2 chỉ đánh dấu ô cung");
            Shot("weapon-6-hud-bow");
            yield return 0.3d;

            Session.Profile.Inventory.TryAdd(DataBuilder.HealthPotion, 3);
            Session.Profile.Inventory.TryAdd(DataBuilder.ManaPotion, 3);
            string full = Loadout();
            foreach (double wait in Tap(Key.K)) yield return wait;
            foreach (double wait in Tap(Key.L)) yield return wait;
            yield return 0.2d;
            Check(Loadout() == full, $"K, L khi đã đầy không mất thuốc: {full} thành {Loadout()}");

            var health = Player.GetComponent<Health>();
            health.TakeDamage(new DamageInfo(62, Player.transform.position));
            Player.GetComponent<PlayerMana>().TrySpend(30);
            yield return 1.2d;
            int healthBefore = health.Current;
            int manaBefore = Session.Profile.Mana;
            foreach (double wait in Tap(Key.K)) yield return wait;
            yield return 0.2d;
            Check(health.Current == healthBefore + 40 && Potions(DataBuilder.HealthPotion) == 2 && Regenerated(manaBefore),
                $"K hồi máu: {healthBefore} lên {health.Current}, còn {Potions(DataBuilder.HealthPotion)} bình");
            foreach (double wait in Tap(Key.L)) yield return wait;
            yield return 0.2d;
            Check(Regenerated(manaBefore + 25) && Potions(DataBuilder.ManaPotion) == 2,
                $"L hồi mana: {manaBefore} lên {Session.Profile.Mana}, còn {Potions(DataBuilder.ManaPotion)} bình");

            // Máu và mana vẫn chưa đầy, nên nếu phím lọt qua bảng thì chắc chắn sẽ thấy khác.
            foreach ((string open, GameState state, string name) in new[] { ("BagButton", GameState.Inventory, "túi đồ"), ("PauseButton", GameState.Paused, "tạm dừng") })
            {
                string before = Loadout();
                Click(open);
                yield return 0.3d;
                foreach (Key key in new[] { Key.Digit1, Key.K, Key.L, Key.J })
                {
                    foreach (double wait in Tap(key)) yield return wait;
                }

                yield return 0.2d;
                Check(State == state && Loadout() == before, $"đang mở {name} thì 1, K, L không có tác dụng: {before} thành {Loadout()}");
                if (state == GameState.Inventory)
                {
                    Shot("weapon-7-bag");
                    yield return 0.3d;
                }

                ProjectAssets.Event<GameEventChannel>("ResumeRequested").Raise();
                yield return 0.5d;
                Check(State == GameState.Playing && Loadout() == before, $"đóng {name} xong vẫn giữ nguyên");
            }
        }

        private static IEnumerable<double> SwordChest()
        {
            Chest chest = UnityEngine.Object.FindObjectsByType<Chest>().First(item => item.GetComponent<PersistentId>().Value.StartsWith("Dungeon_01/1_"));
            Toasts.Clear();
            chest.Interact();
            yield return 0.6d;
            EquipmentData sword = Session.Profile.Equipment.Get(EquipmentSlotType.Weapon);
            EquipmentData bow = Session.Profile.Equipment.Get(EquipmentSlotType.Ranged);
            Check(sword == DataBuilder.IronSword && bow == DataBuilder.IronBow, $"rương Kiếm sắt cho cả hai và mặc luôn: {(sword != null ? sword.DisplayName : "không có kiếm")}, {bow.DisplayName}");
            Check(Toasts.Count > 0 && Toasts.All(text => text.Contains("Kiếm sắt") && text.Contains("Cung sắt")), $"thông báo nêu đủ hai món: {string.Join(" | ", Toasts)}");
            Check(SlotIcon("WeaponMelee") == "Icon_IronSword" && SlotIcon("WeaponBow") == "Icon_IronBow", $"HUD hiện hai món mới: {SlotIcon("WeaponMelee")}, {SlotIcon("WeaponBow")}");
            Shot("skill-1-chest");
            yield return 0.5d;

            foreach (double wait in Tap(Key.Digit1)) yield return wait;
            Time.timeScale = SlowMotion;
            foreach (double wait in Tap(Key.J)) yield return wait;
            foreach (double wait in Until(() => SlashEffects().Length > 0)) yield return wait;
            yield return 0.8d;
            Check(SlashEffects() == "SlashEffect", $"kiếm sắt giữ vệt chém trắng: {SlashEffects()}");
            Shot("skill-1-iron-slash");
            yield return 0.3d;
            Time.timeScale = 1f;
            yield return 0.8d;
        }

        private static IEnumerable<double> BowSkill()
        {
            var mana = Player.GetComponent<PlayerMana>();
            mana.Restore(100);
            Vector2 home = Player.transform.position;
            EnemyController slime = Slime();
            var health = slime.GetComponent<Health>();
            health.Initialize(1000, 1000, 0);

            foreach (double wait in Tap(Key.Digit2)) yield return wait;
            foreach (double wait in Tap(Key.D)) yield return wait;
            yield return 0.3d;
            Check(SlotIcon("Skill") == "Icon_Volley", $"cầm cung thì ô Q hiện skill của cung: {SlotIcon("Skill")}");
            Place(slime.GetComponent<Rigidbody2D>(), (Vector2)Player.transform.position + Vector2.right * 5f);
            yield return 0.2d;
            int manaBefore = Session.Profile.Mana;
            int healthBefore = health.Current;
            int spinsBefore = spins;
            int most = 0;
            float[] angles = new float[0];
            Time.timeScale = SlowMotion;
            foreach (double wait in Tap(Key.Q)) yield return wait;
            foreach (double wait in Until(() => Arrows().Length > 0)) yield return wait;
            yield return 0.6d;
            most = Arrows().Length;
            angles = Arrows().Select(arrow => arrow.GetComponent<Rigidbody2D>().linearVelocity).Select(v => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg).OrderBy(angle => angle).ToArray();
            Shot("skill-2-volley");
            yield return 0.3d;
            Time.timeScale = 1f;
            yield return 1d;
            bool fanned = angles.Length == 3 && Mathf.Abs(angles[1]) < 0.5f && Mathf.Abs(angles[0] + angles[2]) < 0.5f && angles[2] > 5f;
            Check(most == 3 && fanned, $"Q khi cầm cung bắn 3 mũi tên xòe ra: {most} mũi, góc {string.Join(" ", angles.Select(angle => angle.ToString("0")))}");
            Check(spins == spinsBefore, "Q khi cầm cung không còn ra Chém xoáy");
            Check(Regenerated(manaBefore - 15), $"skill cung tốn 15 mana: {manaBefore} còn {Session.Profile.Mana}");
            Check(healthBefore - health.Current == 72, $"Loạt tên trúng Slime cách 5 ô gây x3 phát thường (24): {healthBefore} còn {health.Current}");
            Check(Player.GetComponent<PlayerMovement>().CanMove && !Player.GetComponent<PlayerCombat>().IsBusy && !Bow.IsDrawn, "bắn xong thì cất cung và đi lại được");

            // Hai skill dùng chung hồi chiêu nên đổi vũ khí không được dùng liền.
            foreach (double wait in Tap(Key.Digit1)) yield return wait;
            manaBefore = Session.Profile.Mana;
            foreach (double wait in Tap(Key.Q)) yield return wait;
            yield return 0.2d;
            Check(SlotIcon("Skill") == "Icon_Spin", $"cầm kiếm thì ô Q hiện Chém xoáy: {SlotIcon("Skill")}");
            Check(Session.Profile.Mana >= manaBefore && spins == spinsBefore, "đang hồi chiêu thì đổi sang kiếm cũng chưa dùng được skill");
            yield return 3.5d;
            foreach (double wait in Tap(Key.Q)) yield return wait;
            yield return 0.2d;
            Check(spins == spinsBefore + 1 && Arrows().Length == 0, "cầm kiếm bấm Q vẫn là Chém xoáy");
            Shot("skill-3-spin");
            yield return 4.2d;

            // Áp sát thì cả ba mũi cùng chạm, nhưng một con chỉ được ăn x3 một lần.
            foreach (double wait in Tap(Key.Digit2)) yield return wait;
            healthBefore = health.Current;
            Place(slime.GetComponent<Rigidbody2D>(), (Vector2)Player.transform.position + Vector2.right * 0.5f);
            yield return 0.2d;
            foreach (double wait in Tap(Key.Q)) yield return wait;
            yield return 1d;
            Check(healthBefore - health.Current == 72, $"Loạt tên trúng Slime áp sát vẫn đúng x3, không thành x9: {healthBefore} còn {health.Current}");

            Place(slime.GetComponent<Rigidbody2D>(), home + Vector2.right * 40f);
            foreach (double wait in Tap(Key.Digit2)) yield return wait;
        }

        private static IEnumerable<double> SavingAndPrompt()
        {
            // Rút máu xuống thấp để bản lưu ở đây dùng tiếp cho phần "Chơi lại" và "Tiếp tục".
            yield return 1.2d;
            var health = Player.GetComponent<Health>();
            health.TakeDamage(new DamageInfo(health.Current - 8, Player.transform.position));
            yield return 0.3d;
            savedHealth = health.Current;

            SavePoint crystal = One<SavePoint>();
            Toasts.Clear();
            using (new FileStream(SaveFileGuard.SavePath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                crystal.Interact();
            }

            Check(Toasts.SequenceEqual(new[] { "Không lưu được game" }), $"lưu thất bại chỉ báo lỗi: {string.Join(" | ", Toasts)}");
            Toasts.Clear();
            Place(Player.GetComponent<Rigidbody2D>(), crystal.SpawnPosition);
            yield return 0.5d;
            Check(IsPromptVisible(), "đứng cạnh tinh thể thì hiện gợi ý");
            crystal.Interact();
            Check(Toasts.SequenceEqual(new[] { "Đã lưu game" }), $"lưu bằng tinh thể báo đúng một lần: {string.Join(" | ", Toasts)}");

            Click("PauseButton");
            yield return 0.3d;
            Check(State == GameState.Paused && !IsPromptVisible(), "tạm dừng thì ẩn gợi ý");
            Shot("fix-2-pause");
            yield return 0.3d;
            Click("ResumeButton");
            yield return 0.3d;
            Check(State == GameState.Playing && IsPromptVisible(), "chơi tiếp thì hiện lại gợi ý");
        }

        private static IEnumerable<double> DeathMidShot()
        {
            Time.timeScale = SlowMotion;
            foreach (double wait in Tap(Key.J)) yield return wait;
            foreach (double wait in Until(() => Bow.IsDrawn)) yield return wait;
            bool wasDrawn = Bow.IsDrawn;
            Player.GetComponent<Health>().TakeDamage(new DamageInfo(100000, Player.transform.position));
            yield return 0.2d;
            Check(wasDrawn && !Bow.IsDrawn, "chết lúc giương cung thì cất cung");

            // Giả lập mũi tên đang bay hạ Boss ngay sau khi nhân vật gục.
            ProjectAssets.Event<GameEventChannel>("BossDied").Raise();
            Time.timeScale = 1f;
            yield return 0.6d;
            Shot("weapon-5-death");
            yield return 2.5d;
            Check(State == GameState.GameOver, $"gục trước rồi Boss mới chết thì vẫn là thua (trạng thái {State})");
        }

        private static IEnumerable<double> RetryAndConfirm()
        {
            Click("RetryButton");

            // Ra menu ngay khi màn vừa mở, lúc màn hình còn đang sáng dần: từng làm game kẹt màn đen.
            foreach (double wait in Until(() => State == GameState.Playing, 8d)) yield return wait;
            Check(Session.Profile.Health == 50, $"bản lưu còn {savedHealth} máu, chơi lại sau khi gục được {Session.Profile.Health}");

            // Lưu lại lúc ít máu rồi ra menu: "Tiếp tục" không được tặng thêm máu.
            Session.Profile.Health = savedHealth;
            ProjectAssets.Event<GameEventChannel>("SaveRequested").Raise();
            foreach (double wait in OpenMenu()) yield return wait;

            string before = File.ReadAllText(SaveFileGuard.SavePath);
            Click("NewGameButton");
            yield return 0.5d;
            Check(State == GameState.MainMenu && HasButton("ConfirmNewGameButton") && File.ReadAllText(SaveFileGuard.SavePath) == before,
                "đang có bản lưu: Chơi mới phải hỏi lại, bản lưu còn nguyên");
            Shot("fix-1-confirm");
            yield return 0.3d;
            Click("CancelNewGameButton");
            yield return 0.2d;
            Check(State == GameState.MainMenu && !HasButton("ConfirmNewGameButton"), "bấm Hủy thì đóng bảng");

            Click("ContinueButton");
            foreach (double wait in Until(() => State == GameState.Playing, 8d)) yield return wait;
            Check(Session.Profile.Health == savedHealth, $"Tiếp tục từ menu giữ nguyên {Session.Profile.Health} máu");

            foreach (double wait in OpenMenu()) yield return wait;
            Click("NewGameButton");
            yield return 0.2d;
            Click("ConfirmNewGameButton");
            foreach (double wait in Until(() => State == GameState.Playing, 8d)) yield return wait;
            Check(State == GameState.Playing && Session.Profile.Health == 100, "xác nhận thì bắt đầu lượt mới");
        }

        private static IEnumerable<double> OpenMenu()
        {
            ProjectAssets.Event<GameEventChannel>("MainMenuRequested").Raise();
            foreach (double wait in Until(() => State == GameState.MainMenu, 8d)) yield return wait;
            yield return 0.3d;
        }

        // ---------- Công cụ ----------

        private static void Check(bool passed, string what)
        {
            EditorReport.Line(Report, (passed ? "PASS " : "FAILED ") + what);
            failures += passed ? 0 : 1;
        }

        /// <summary>Ô vũ khí trên HUD có đang được đánh dấu là đang chọn không.</summary>
        private static bool IsMarked(string slot)
        {
            Transform mark = One<HudView>().transform.Find(slot + "/Selection");
            return mark != null && mark.gameObject.activeInHierarchy;
        }

        /// <summary>Tên các vệt chém đang hiện trên màn hình.</summary>
        private static string SlashEffects() => string.Join(", ", UnityEngine.Object.FindObjectsByType<OneShotEffect>()
            .Select(effect => effect.name.Replace("(Clone)", string.Empty)).Where(name => name.Contains("Slash")));

        private static string SlotIcon(string slot) => One<HudView>().transform.Find(slot + "/Icon").GetComponent<Image>().sprite.name;

        private static bool IsPromptVisible() => One<HudView>().transform.Find("Prompt").gameObject.activeInHierarchy;

        private static bool HasButton(string name) => UnityEngine.Object.FindObjectsByType<Button>().Any(button => button.name == name);

        private static int Potions(ItemData potion) => Session.Profile.Inventory.CountOf(potion);

        /// <summary>Mana tự hồi trong lúc chờ nên được phép nhỉnh hơn vài điểm.</summary>
        private static bool Regenerated(int expected) => Session.Profile.Mana >= expected && Session.Profile.Mana <= expected + 3;

        private static string Loadout() =>
            $"{Session.Profile.SelectedWeapon}, {Potions(DataBuilder.HealthPotion)} máu, {Potions(DataBuilder.ManaPotion)} mana";

        private static void Hold(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static IEnumerable<double> Tap(Key key, double seconds = 0.08d)
        {
            Hold(key);
            yield return seconds;
            Hold();
            yield return 0.05d;
        }

        /// <summary>Chờ tới khi đúng điều kiện, tối đa vài giây; phần kiểm tra phía sau sẽ báo nếu không đạt.</summary>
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

        private static Projectile[] Arrows() =>
            UnityEngine.Object.FindObjectsByType<Projectile>().Where(item => item.gameObject.layer == GameLayers.PlayerProjectile).ToArray();

        private static EnemyController Slime()
        {
            EnemyController slime = UnityEngine.Object.FindObjectsByType<EnemyController>().First(enemy => enemy.name.StartsWith("Slime"));
            slime.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            return slime;
        }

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
