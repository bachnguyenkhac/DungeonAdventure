using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.Items;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using DungeonAdventure.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Kiểm thử nút cảm ứng bằng một màn hình cảm ứng ảo: ngón tay chạm vào đúng tọa độ nút trên màn hình
    /// tỉ lệ điện thoại, đi qua EventSystem như trên máy thật. Công cụ có dịch chuyển nhân vật tới cạnh rương
    /// và tắt quái để kết quả ổn định; phần chơi trọn game nằm ở <see cref="PlaythroughBot"/>.
    /// </summary>
    internal static class TouchControlsProbe
    {
        private const string Report = "touch";
        private const double Timeout = 120d;
        private const int Rounds = 12;

        private static IEnumerator<double> steps;
        private static Touchscreen screen;
        private static Mouse mouse;
        private static double resumeAt;
        private static int resumeFrame;
        private static double startedAt;
        private static int attacks;
        private static int shots;
        private static string playerView;
        private static int failures;
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditorBehavior;

        [MenuItem("Dungeon Adventure/Test/Touch controls")]
        private static void Run()
        {
            if (!SaveFileGuard.TryStash())
            {
                return;
            }

            EditorReport.Begin(Report);

            failures = attacks = 0;
            resumeFrame = 0;
            oldEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            PlayModeWindow.SetCustomRenderingResolution(2400, 1080, "Dien thoai 20:9");
            EditorSceneManager.OpenScene(SceneBuilder.ScenePath(SceneNames.Bootstrap));
            steps = Scenario();
            startedAt = EditorApplication.timeSinceStartup;
            resumeAt = startedAt + 1d;
            EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < resumeAt || Time.frameCount < resumeFrame)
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

                    // Máy khựng thì chạm và nhấc tay có thể rơi vào cùng một khung hình, khác hẳn ngón tay thật.
                    resumeFrame = Time.frameCount + 3;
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
            InputSystem.onAfterUpdate -= RecordPlayerView;
            DataBuilder.Input.AttackPressed -= CountAttack;
            ProjectAssets.Event<AudioClipEventChannel>("SfxRequested").Raised -= CountSound;
            if (screen != null)
            {
                InputSystem.RemoveDevice(screen);
                screen = null;
            }

            if (mouse != null)
            {
                InputSystem.EnableDevice(mouse);
                mouse = null;
            }

            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEditorBehavior;
            EditorApplication.ExitPlaymode();
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Full HD");
            SaveFileGuard.Restore();
        }

        /// <summary>Ghi lại điều game thật sự nhận được, vì Editor giữ một bản trạng thái thiết bị riêng.</summary>
        private static void RecordPlayerView()
        {
            if (screen != null && InputState.currentUpdateType == InputUpdateType.Dynamic)
            {
                playerView = string.Join(" ", screen.touches.Where(touch => touch.touchId.ReadValue() != 0)
                    .Select(touch => $"ngón {touch.touchId.ReadValue()}={touch.phase.ReadValue()}"));
            }
        }

        private static void CountAttack() => attacks++;

        private static void CountSound(AudioClip clip) => shots += clip.name == "Shoot" ? 1 : 0;

        /// <summary>Nút tương tác không được đè ô nào của HUD, hai nút chọn vũ khí không được đè nút nào khác.</summary>
        private static void CheckLayout(string aspect)
        {
            Transform touch = One<TouchControls>().transform;
            Transform hud = One<HudView>().transform;
            Transform[] slots = new[] { "WeaponMelee", "WeaponBow", "HealthPotion", "Skill", "ManaPotion", "Prompt" }.Select(name => hud.Find(name)).ToArray();
            Transform[] buttons = touch.Cast<Transform>().ToArray();
            Transform[] weapons = buttons.Where(button => button.name.StartsWith("Select")).ToArray();
            bool complete = weapons.Length == 2 && slots.All(slot => slot != null);
            string[] clashes = !complete ? new string[0] : slots.Select(slot => (first: touch.Find("Interact"), second: slot))
                .Concat(weapons.SelectMany(weapon => buttons.Concat(slots).Where(other => other != weapon).Select(other => (first: weapon, second: other))))
                .Where(pair => ScreenRect(pair.first).Overlaps(ScreenRect(pair.second)))
                .Select(pair => pair.first.name + " đè " + pair.second.name).ToArray();
            Check(complete && clashes.Length == 0, $"bố cục {aspect}: đủ nút và không đè nhau {string.Join(", ", clashes)}");
        }

        private static Rect ScreenRect(Transform target)
        {
            var corners = new Vector3[4];
            ((RectTransform)target).GetWorldCorners(corners);
            return new Rect(corners[0], corners[2] - corners[0]);
        }

        private static IEnumerator<double> Scenario()
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            screen = InputSystem.AddDevice<Touchscreen>("ProbeTouchscreen");
            InputSystem.onAfterUpdate += RecordPlayerView;
            mouse = Mouse.current;
            if (mouse != null)
            {
                // Chuột thật nhúc nhích sẽ làm EventSystem bỏ ngón tay ảo đang giữ.
                InputSystem.DisableDevice(mouse);
            }

            while (State != GameState.MainMenu)
            {
                yield return 0.2d;
            }

            yield return 1d;
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-1-menu.png"));
            yield return 0.5d;
            foreach (double wait in Tap("NewGameButton"))
            {
                yield return wait;
            }

            while (State != GameState.Playing || One<PlayerCharacter>() == null)
            {
                yield return 0.2d;
            }

            yield return 1d;
            foreach (EnemyController enemy in UnityEngine.Object.FindObjectsByType<EnemyController>())
            {
                enemy.gameObject.SetActive(false);
            }

            // Trên điện thoại giá trị này được bật trong Awake; ở Editor phải bật tay rồi qua một lần tạm dừng.
            typeof(UIManager).GetField("usesTouch", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(One<UIManager>(), true);
            foreach (double wait in Tap("PauseButton"))
            {
                yield return wait;
            }

            Check(State == GameState.Paused, "chạm nút Tạm dừng");
            foreach (double wait in Tap("ResumeButton"))
            {
                yield return wait;
            }

            Check(State == GameState.Playing, "chạm nút Tiếp tục");
            var controls = One<TouchControls>();
            Check(controls != null, "cụm nút cảm ứng hiện khi chơi");

            PlayerCharacter player = One<PlayerCharacter>();
            InputReader input = DataBuilder.Input;
            input.AttackPressed += CountAttack;
            ProjectAssets.Event<AudioClipEventChannel>("SfxRequested").Raised += CountSound;
            var knob = (RectTransform)Named("Knob");
            Vector2 center = ScreenPoint(knob);
            float reach = 80f * knob.lossyScale.x;
            foreach (Vector2 direction in new[] { Vector2.right, Vector2.up, Vector2.left, Vector2.down })
            {
                // Đo quãng đường thật vì giá trị Input System đọc từ vòng lặp của Editor không phải của game.
                Vector2 before = player.transform.position;
                Touch(1, TouchPhase.Began, center);
                yield return 0.1d;
                Touch(1, TouchPhase.Moved, center + direction * reach);
                yield return 0.4d;
                Touch(1, TouchPhase.Ended, center + direction * reach);
                yield return 0.2d;
                Vector2 stopped = player.transform.position;
                yield return 0.2d;
                Vector2 travel = stopped - before;
                bool still = Vector2.Distance(stopped, player.transform.position) < 0.01f;
                Check(Vector2.Dot(travel, direction) > 0.5f && still && KnobCentered(knob), $"joystick hướng {direction}: đi {travel}, thả tay thì dừng (trôi {Vector2.Distance(stopped, player.transform.position):0.000}, núm {knob.anchoredPosition}, {playerView})");
            }

            // Hai ngón cùng lúc: tay trái giữ joystick, tay phải đánh. Lặp nhiều lần vì lỗi kẹt joystick chỉ thỉnh thoảng mới gặp.
            for (int round = 1; round <= Rounds; round++)
            {
                Vector2 side = round % 2 == 0 ? Vector2.left : Vector2.right;
                Touch(1, TouchPhase.Began, center);
                yield return 0.1d;
                Touch(1, TouchPhase.Moved, center + side * reach);
                yield return 0.15d;
                attacks = 0;
                foreach (double wait in Tap("Attack", 2))
                {
                    yield return wait;
                }

                Check(attacks == 1 && !KnobCentered(knob), $"lần {round}: vừa giữ joystick vừa đánh (số lần đánh {attacks}) | {playerView}");
                if (round == 1)
                {
                    ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-2-move.png"));
                    yield return 0.3d;
                }

                Touch(1, TouchPhase.Ended, center + side * reach);
                yield return 0.3d;
                Check(KnobCentered(knob), $"lần {round}: thả tay thì joystick về giữa | {playerView}");
            }

            // Chuột chen vào khi đang giữ joystick: EventSystem bỏ ngón tay mà không báo nhấc tay.
            Mouse intruder = InputSystem.AddDevice<Mouse>("ProbeMouse");
            Touch(1, TouchPhase.Began, center);
            yield return 0.1d;
            Touch(1, TouchPhase.Moved, center + Vector2.right * reach);
            yield return 0.2d;
            for (int i = 0; i < 4; i++)
            {
                InputSystem.QueueStateEvent(intruder, new MouseState { position = new Vector2(900f + i * 15f, 500f), delta = new Vector2(15f, 0f) });
                yield return 0.05d;
            }

            Touch(1, TouchPhase.Ended, center + Vector2.right * reach);
            yield return 0.3d;
            Check(KnobCentered(knob), $"chuột chen vào khi giữ joystick, thả tay vẫn về giữa | {playerView}");
            InputSystem.RemoveDevice(intruder);
            yield return 0.2d;

            // Mở túi đồ khi ngón tay còn giữ joystick: quay lại thì nhân vật phải đứng yên.
            Touch(1, TouchPhase.Began, center);
            yield return 0.1d;
            Touch(1, TouchPhase.Moved, center + Vector2.left * reach);
            yield return 0.2d;
            foreach (double wait in Tap("BagButton", 2))
            {
                yield return wait;
            }

            Check(State == GameState.Inventory, "mở túi đồ khi đang giữ joystick");
            Touch(1, TouchPhase.Ended, center + Vector2.left * reach);
            yield return 0.2d;
            foreach (double wait in Tap("CloseButton"))
            {
                yield return wait;
            }

            Vector2 resting = player.transform.position;
            yield return 0.5d;
            Check(KnobCentered(knob) && Vector2.Distance(resting, player.transform.position) < 0.01f, "đóng túi đồ thì joystick về giữa, nhân vật đứng yên");

            var profile = DataBuilder.Session.Profile;
            int manaBefore = profile.Mana;
            foreach (double wait in Tap("Skill"))
            {
                yield return wait;
            }

            Check(profile.Mana < manaBefore, $"nút kỹ năng, mana {manaBefore} còn {profile.Mana}");
            yield return 1d;

            profile.Inventory.TryAdd(DataBuilder.HealthPotion, 1);
            profile.Inventory.TryAdd(DataBuilder.ManaPotion, 1);
            var health = player.GetComponent<Health>();
            health.TakeDamage(new DamageInfo(40, player.transform.position));
            yield return 1.2d;
            int healthBefore = health.Current;
            foreach (double wait in Tap("HealthPotion"))
            {
                yield return wait;
            }

            Check(health.Current > healthBefore, $"nút bình máu, {healthBefore} lên {health.Current}");
            manaBefore = profile.Mana;
            foreach (double wait in Tap("ManaPotion"))
            {
                yield return wait;
            }

            Check(profile.Mana > manaBefore, $"nút bình mana, {manaBefore} lên {profile.Mana}");

            CheckLayout("20:9");
            foreach (double wait in Tap("SelectBow"))
            {
                yield return wait;
            }

            shots = 0;
            foreach (double wait in Tap("Attack"))
            {
                yield return wait;
            }

            Check(profile.SelectedWeapon == WeaponSlot.Bow && shots == 1, $"chạm nút cung rồi nút đánh: bắn {shots} mũi tên");
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-6-bow.png"));
            yield return 4.2d;
            shots = 0;
            string icon = Named("Skill").transform.Find("Icon").GetComponent<Image>().sprite.name;
            manaBefore = profile.Mana;
            Time.timeScale = 0.2f;
            foreach (double wait in Tap("Skill"))
            {
                yield return wait;
            }

            yield return 1.2d;
            int volley = UnityEngine.Object.FindObjectsByType<Projectile>().Count(item => item.gameObject.layer == GameLayers.PlayerProjectile);
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-8-volley.png"));
            yield return 0.3d;
            Time.timeScale = 1f;
            Check(icon == "Icon_Volley" && volley == 3 && shots == 1 && manaBefore - profile.Mana >= 12 && manaBefore - profile.Mana <= 15, $"cầm cung chạm nút kỹ năng: hình {icon}, {volley} mũi tên, mana {manaBefore} còn {profile.Mana}");
            shots = 1;
            yield return 1d;
            foreach (double wait in Tap("SelectMelee"))
            {
                yield return wait;
            }

            foreach (double wait in Tap("Attack"))
            {
                yield return wait;
            }

            Check(profile.SelectedWeapon == WeaponSlot.Melee && shots == 1, "chạm nút kiếm rồi nút đánh: chém, không bắn thêm");

            icon = Named("Skill").transform.Find("Icon").GetComponent<Image>().sprite.name;
            Check(icon == "Icon_Spin", $"cầm kiếm thì nút kỹ năng là Chém xoáy: {icon}");
            CheckWeaponButtons(profile, "đồ ban đầu");
            foreach (EquipmentData item in new[] { DataBuilder.IronBow, DataBuilder.IronSword })
            {
                profile.Inventory.TryAdd(item);
                profile.EquipFromInventory(item);
            }

            yield return 0.2d;
            CheckWeaponButtons(profile, "Cung sắt và Kiếm sắt");
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-7-steel.png"));
            yield return 0.5d;

            Check(Named("Interact") == null, "nút tương tác ẩn khi không có gì ở gần");
            Chest chest = UnityEngine.Object.FindObjectsByType<Chest>().First(item => item.CanInteract);
            Teleport(player, chest);
            yield return 0.6d;
            Check(Named("Interact") != null, "nút tương tác hiện khi đứng cạnh rương");
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-3-interact.png"));
            yield return 0.4d;
            foreach (double wait in Tap("Interact"))
            {
                yield return wait;
            }

            Check(!chest.CanInteract && State == GameState.Playing, "nút tương tác mở rương");
            foreach (double wait in Tap("BagButton"))
            {
                yield return wait;
            }

            Check(State == GameState.Inventory, "chạm nút túi đồ");
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-4-bag.png"));
            yield return 0.4d;
            foreach (double wait in Tap("CloseButton"))
            {
                yield return wait;
            }

            Check(State == GameState.Playing, "chạm nút Đóng");

            PlayModeWindow.SetCustomRenderingResolution(1600, 1200, "May tinh bang 4:3");
            yield return 1d;
            ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "touch-5-tablet.png"));
            CheckLayout("4:3");
            yield return 0.5d;
        }

        private static GameState State => One<GameManager>() is GameManager manager ? manager.State : GameState.Booting;

        private static T One<T>() where T : Component => UnityEngine.Object.FindObjectsByType<T>().FirstOrDefault();

        /// <summary>Hai nút chọn vũ khí phải vẽ đúng món đang mặc.</summary>
        private static void CheckWeaponButtons(PlayerProfile profile, string when)
        {
            EquipmentData sword = profile.Equipment.Get(EquipmentSlotType.Weapon);
            Sprite melee = Named("SelectMelee").transform.Find("Icon").GetComponent<Image>().sprite;
            Sprite bow = Named("SelectBow").transform.Find("Icon").GetComponent<Image>().sprite;
            Check(melee.name == (sword != null ? sword.Icon.name : "Icon_WoodSword") && bow == profile.Equipment.Get(EquipmentSlotType.Ranged).Icon,
                $"nút chọn vũ khí đúng hình ({when}): {melee.name}, {bow.name}");
        }

        private static void Check(bool passed, string what)
        {
            EditorReport.Line(Report, (passed ? "PASS " : "FAILED ") + what);
            failures += passed ? 0 : 1;
        }

        private static Transform Named(string name)
        {
            // Ô phím tắt trên HUD trùng tên với nút cảm ứng, nên ưu tiên cụm nút cảm ứng.
            TouchControls touch = One<TouchControls>();
            Transform button = touch != null ? touch.GetComponentsInChildren<Graphic>().Select(graphic => graphic.transform).FirstOrDefault(item => item.name == name) : null;
            return button != null
                ? button
                : UnityEngine.Object.FindObjectsByType<Button>().Select(candidate => candidate.transform).FirstOrDefault(item => item.name == name);
        }

        private static bool KnobCentered(RectTransform knob) => knob.anchoredPosition.magnitude < 1f;

        private static Vector2 ScreenPoint(RectTransform target) => target.TransformPoint(target.rect.center);

        private static IEnumerable<double> Tap(string name, int finger = 1)
        {
            Transform target = Named(name);
            if (target == null)
            {
                throw new InvalidOperationException($"Không thấy nút {name}");
            }

            Vector2 point = ScreenPoint((RectTransform)target);
            Touch(finger, TouchPhase.Began, point);
            yield return 0.12d;
            Touch(finger, TouchPhase.Ended, point);
            yield return 0.4d;
        }

        private static void Touch(int id, TouchPhase phase, Vector2 position)
        {
            InputSystem.QueueStateEvent(screen, new TouchState { touchId = id, phase = phase, position = position, pressure = 1f });
        }

        private static void Teleport(PlayerCharacter player, Component target)
        {
            NavigationGrid grid = One<NavigationGrid>();
            Vector2Int cell = grid.WorldToCell(target.transform.position);
            foreach (Vector2Int side in new[] { Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.up, new Vector2Int(0, -2) })
            {
                if (grid.IsWalkable(cell + side))
                {
                    Vector2 position = grid.CellCenter(cell + side) - Vector2.up * 0.28f;
                    player.transform.position = position;
                    player.GetComponent<Rigidbody2D>().position = position;
                    return;
                }
            }

            throw new InvalidOperationException("Không có ô trống cạnh rương");
        }
    }
}
