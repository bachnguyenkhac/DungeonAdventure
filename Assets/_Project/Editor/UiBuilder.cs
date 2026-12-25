using DungeonAdventure.Core;
using DungeonAdventure.Items;
using DungeonAdventure.Scoring;
using DungeonAdventure.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;
using static DungeonAdventure.EditorTools.ProjectAssets;
using static DungeonAdventure.EditorTools.UiFactory;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Dựng Prefab giao diện trong game và nội dung màn hình chính.</summary>
    internal static class UiBuilder
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);

        public static void BuildGameUi()
        {
            Canvas canvas = CreateCanvas("GameUI", 10);
            RectTransform safe = Stretch("SafeArea", canvas.transform);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            GameObject hud = BuildHud(safe);
            GameObject touch = BuildTouch(safe);
            GameObject inventory = BuildInventory(canvas.transform);
            GameObject upgrade = BuildUpgrade(canvas.transform);
            GameObject pause = BuildPause(canvas.transform);
            GameObject gameOver = BuildGameOver(canvas.transform);
            GameObject victory = BuildVictory(canvas.transform);
            BuildToast(canvas.transform);

            foreach (GameObject panel in new[] { touch, inventory, upgrade, pause, gameOver, victory })
            {
                panel.SetActive(false);
            }

            Inspector.Set(canvas.gameObject.AddComponent<UIManager>(), "stateChanged", Event<GameStateEventChannel>("GameStateChanged"),
                "hud", hud, "touchControls", touch, "inventoryPanel", inventory, "pausePanel", pause, "upgradePanel", upgrade,
                "gameOverPanel", gameOver, "victoryPanel", victory);
            SavePrefab(canvas.gameObject, "UI/GameUI");
        }

        public static void BuildMainMenu()
        {
            Canvas canvas = CreateCanvas("MainMenuCanvas", 0);
            Transform root = canvas.transform;
            UiFactory.Image(Stretch("Background", root), "White", Background);
            for (int i = 0; i < 2; i++)
            {
                RectTransform torch = Rect("Torch" + i, root, Center, new Vector2(i == 0 ? -620f : 620f, 120f), Vector2.one * 220f);
                var image = torch.gameObject.AddComponent<Image>();
                image.sprite = Sprite("Environment/Torch_1");
                image.raycastTarget = false;
            }

            RectTransform hero = Rect("Hero", root, Center, new Vector2(-620f, -230f), Vector2.one * 330f);
            hero.gameObject.AddComponent<Image>().sprite = Sprite("Characters/Player/Player_IdleSide_0");
            RectTransform boss = Rect("Boss", root, Center, new Vector2(620f, -200f), Vector2.one * 430f);
            var bossImage = boss.gameObject.AddComponent<Image>();
            bossImage.sprite = Sprite("Enemies/Boss/Boss_Idle_0");
            boss.localScale = new Vector3(-1f, 1f, 1f);

            Text(Rect("Title", root, Center, new Vector2(0f, 340f), new Vector2(1700f, 170f)), "DUNGEON ADVENTURE", 124f, Gold, TextAlignmentOptions.Center, true);
            Text(Rect("Subtitle", root, Center, new Vector2(0f, 238f), new Vector2(1200f, 60f)), "Xuống ba tầng hầm ngục, hạ gục Chúa Ngục", 38f, Parchment);
            TMP_Text highscore = Text(Rect("Highscore", root, TopRight, new Vector2(-44f, -22f), new Vector2(820f, 60f)),
                "Chưa có kỷ lục", 38f, Gold, TextAlignmentOptions.MidlineRight, true);

            var size = new Vector2(460f, 96f);
            Button newGame = UiFactory.Button("NewGameButton", root, Center, "Chơi mới", new Vector2(0f, 112f), size);
            Button resume = UiFactory.Button("ContinueButton", root, Center, "Tiếp tục", new Vector2(0f, 4f), size).Raises("ContinueRequested");
            Button leaderboard = UiFactory.Button("LeaderboardButton", root, Center, "Bảng xếp hạng", new Vector2(0f, -104f), size);
            Button settings = UiFactory.Button("SettingsButton", root, Center, "Cài đặt", new Vector2(0f, -212f), size);
            UiFactory.Button("QuitButton", root, Center, "Thoát", new Vector2(0f, -320f), size).Raises("QuitRequested");
            Text(Rect("Hint", root, Bottom, new Vector2(0f, 36f), new Vector2(1700f, 50f)),
                "WASD di chuyển   J đánh   1 kiếm   2 cung   Q chém xoáy   K máu   L mana   E tương tác   I túi đồ   Esc tạm dừng", 28f, new Color(0.94f, 0.9f, 0.82f, 0.75f)).gameObject.AddComponent<DesktopOnly>();

            GameObject settingsPanel = BuildSettings(root);
            settingsPanel.SetActive(false);
            GameObject leaderboardPanel = BuildLeaderboard(root);
            leaderboardPanel.SetActive(false);
            GameObject confirmPanel = BuildConfirmNewGame(root, out Button cancelNewGame);
            confirmPanel.SetActive(false);
            Inspector.Set(canvas.gameObject.AddComponent<MainMenuView>(), "session", DataBuilder.Session,
                "leaderboard", DataBuilder.Leaderboard, "highscoreLabel", highscore,
                "stateChanged", Event<GameStateEventChannel>("GameStateChanged"), "continueButton", resume,
                "settingsButton", settings, "leaderboardButton", leaderboard,
                "settingsPanel", settingsPanel, "leaderboardPanel", leaderboardPanel,
                "newGameRequested", Event<GameEventChannel>("NewGameRequested"), "newGameButton", newGame,
                "confirmNewGamePanel", confirmPanel, "cancelNewGameButton", cancelNewGame);
        }

        private static GameObject BuildConfirmNewGame(Transform parent, out Button cancel)
        {
            RectTransform window = Window("ConfirmNewGamePanel", parent, new Vector2(860f, 420f), "Chơi mới?", out GameObject root);
            Text(Rect("Note", window, Center, new Vector2(0f, 10f), new Vector2(740f, 110f)), "Bản lưu hiện tại sẽ bị ghi đè\nvà không lấy lại được.", 34f, Parchment);
            var size = new Vector2(300f, 92f);
            UiFactory.Button("ConfirmNewGameButton", window, Bottom, "Chơi mới", new Vector2(-170f, 48f), size).Raises("NewGameRequested");
            cancel = UiFactory.Button("CancelNewGameButton", window, Bottom, "Hủy", new Vector2(170f, 48f), size);
            return root;
        }

        private static GameObject BuildLeaderboard(Transform parent)
        {
            RectTransform window = Window("LeaderboardPanel", parent, new Vector2(1420f, 920f), "BẢNG XẾP HẠNG", out GameObject root);

            Text(Rect("NameCaption", window, TopLeft, new Vector2(60f, -114f), new Vector2(250f, 60f)), "Tên của bạn:", 32f, Parchment, TextAlignmentOptions.MidlineLeft);
            TMP_InputField nameInput = InputField("NameInput", window, new Vector2(315f, -118f), new Vector2(380f, 60f), "Nhập tên...");
            Text(Rect("NameHint", window, TopLeft, new Vector2(720f, -114f), new Vector2(640f, 60f)), "Tên được lưu cho các lượt chơi sau.", 26f, new Color(0.94f, 0.9f, 0.82f, 0.75f), TextAlignmentOptions.MidlineLeft);

            const float tableWidth = 1320f;
            RectTransform header = Rect("Header", window, TopLeft, new Vector2(50f, -190f), new Vector2(tableWidth, 42f));
            HeaderCell(header, "HẠNG", 10f, 90f, TextAlignmentOptions.Center);
            HeaderCell(header, "NGƯỜI CHƠI", 120f, 330f, TextAlignmentOptions.MidlineLeft);
            HeaderCell(header, "ĐIỂM", 460f, 190f, TextAlignmentOptions.MidlineRight);
            HeaderCell(header, "CẤP", 660f, 100f, TextAlignmentOptions.Center);
            HeaderCell(header, "THỜI GIAN", 770f, 150f, TextAlignmentOptions.Center);
            HeaderCell(header, "KẾT QUẢ", 930f, 190f, TextAlignmentOptions.Center);
            HeaderCell(header, "NGÀY", 1120f, 200f, TextAlignmentOptions.MidlineRight);

            var rows = new LeaderboardRowView[Leaderboard.Capacity];
            for (int i = 0; i < rows.Length; i++)
            {
                RectTransform row = Rect("Row" + i, window, TopLeft, new Vector2(50f, -238f - i * 54f), new Vector2(tableWidth, 50f));
                UiFactory.Image(row, "White", new Color(1f, 1f, 1f, i % 2 == 0 ? 0.055f : 0.02f));
                rows[i] = LeaderboardRow(row);
                rows[i].gameObject.SetActive(false);
            }

            TMP_Text empty = Text(Rect("EmptyLabel", window, Top, new Vector2(0f, -440f), new Vector2(1200f, 80f)),
                "Chưa có thành tích nào. Hãy là người đầu tiên chinh phục hầm ngục!", 36f, Parchment);
            Button close = UiFactory.Button("LeaderboardCloseButton", window, Bottom, "Đóng", new Vector2(0f, 36f), new Vector2(300f, 86f));
            Inspector.Set(root.AddComponent<LeaderboardView>(), "leaderboard", DataBuilder.Leaderboard, "session", DataBuilder.Session,
                "nameInput", nameInput, "rows", rows, "emptyLabel", empty.gameObject, "closeButton", close);
            return root;
        }

        private static void HeaderCell(RectTransform header, string text, float x, float width, TextAlignmentOptions alignment)
        {
            TMP_Text label = Text(Rect("Header_" + text, header, TopLeft, new Vector2(x, 0f), new Vector2(width, 42f)), text, 24f,
                new Color(0.94f, 0.9f, 0.82f, 0.7f), alignment, true);
            label.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private static LeaderboardRowView LeaderboardRow(RectTransform row)
        {
            TMP_Text rank = Text(Rect("Rank", row, TopLeft, new Vector2(10f, 0f), new Vector2(90f, 50f)), "", 32f, Parchment, TextAlignmentOptions.Center, true);
            TMP_Text name = Text(Rect("Name", row, TopLeft, new Vector2(120f, 0f), new Vector2(330f, 50f)), "", 30f, Parchment, TextAlignmentOptions.MidlineLeft, true);
            TMP_Text score = Text(Rect("Score", row, TopLeft, new Vector2(460f, 0f), new Vector2(190f, 50f)), "", 32f, Gold, TextAlignmentOptions.MidlineRight, true);
            TMP_Text level = Text(Rect("Level", row, TopLeft, new Vector2(660f, 0f), new Vector2(100f, 50f)), "", 28f, Parchment, TextAlignmentOptions.Center, true);
            TMP_Text time = Text(Rect("Time", row, TopLeft, new Vector2(770f, 0f), new Vector2(150f, 50f)), "", 28f, Parchment, TextAlignmentOptions.Center, true);
            TMP_Text result = Text(Rect("Result", row, TopLeft, new Vector2(930f, 0f), new Vector2(190f, 50f)), "", 26f, Parchment, TextAlignmentOptions.Center, true);
            TMP_Text date = Text(Rect("Date", row, TopLeft, new Vector2(1120f, 0f), new Vector2(200f, 50f)), "", 24f, Parchment, TextAlignmentOptions.MidlineRight);
            return Inspector.Set(row.gameObject.AddComponent<LeaderboardRowView>(), "rankLabel", rank, "nameLabel", name, "scoreLabel", score,
                "levelLabel", level, "timeLabel", time, "resultLabel", result, "dateLabel", date);
        }

        private static GameObject BuildHud(Transform parent)
        {
            RectTransform hud = Stretch("HUD", parent);
            Image health = Bar("HealthBar", hud, TopLeft, new Vector2(36f, -26f), new Vector2(430f, 42f), new Color32(0xD8, 0x43, 0x3B, 0xFF));
            TMP_Text healthLabel = Text(Stretch("Label", health.transform.parent), "100/100", 26f, Color.white, TextAlignmentOptions.Center, true);
            Image shield = Bar("ShieldBar", hud, TopLeft, new Vector2(36f, -72f), new Vector2(430f, 24f), new Color32(0x8B, 0x5C, 0xF6, 0xFF));
            TMP_Text shieldLabel = Text(Stretch("Label", shield.transform.parent), "Máu ảo 30/30", 19f, Color.white, TextAlignmentOptions.Center, true);
            GameObject shieldBar = shield.transform.parent.gameObject;
            Image mana = Bar("ManaBar", hud, TopLeft, new Vector2(36f, -100f), new Vector2(340f, 32f), new Color32(0x3B, 0x7F, 0xD8, 0xFF));
            TMP_Text manaLabel = Text(Stretch("Label", mana.transform.parent), "50/50", 21f, Color.white, TextAlignmentOptions.Center, true);
            Image experience = Bar("ExperienceBar", hud, TopLeft, new Vector2(36f, -136f), new Vector2(340f, 16f), Gold);
            TMP_Text level = Text(Rect("Level", hud, TopLeft, new Vector2(390f, -102f), new Vector2(160f, 52f)), "Cấp 1", 32f, Gold, TextAlignmentOptions.MidlineLeft, true);

            TMP_Text gold = Counter("Gold", hud, "Icon_Gold", new Vector2(-470f, -38f));
            TMP_Text key = Counter("Key", hud, "Icon_Key", new Vector2(-310f, -38f));
            TMP_Text highscore = Text(Rect("Highscore", hud, TopRight, new Vector2(-36f, -122f), new Vector2(380f, 42f)),
                "Kỷ lục: —", 26f, Gold, TextAlignmentOptions.MidlineRight, true);
            IconButton("BagButton", hud, TopRight, "Icon_Bag", new Vector2(-136f, -28f), 88f).Raises("InventoryToggleRequested");
            IconButton("PauseButton", hud, TopRight, "Icon_Pause", new Vector2(-32f, -28f), 88f).Raises("PauseToggleRequested");

            GameObject swordSelection = WeaponSlot("WeaponMelee", hud, "Icon_WoodSword", "1", -235f, out Image swordIcon);
            GameObject bowSelection = WeaponSlot("WeaponBow", hud, "Icon_WoodBow", "2", -125f, out Image bowIcon);
            TMP_Text healthPotion = QuickSlot("HealthPotion", hud, "Icon_HealthPotion", "K", 15f, out _);
            TMP_Text skill = QuickSlot("Skill", hud, "Icon_Spin", "Q", 125f, out Image cooldown);
            skill.gameObject.SetActive(false);
            ShowSkill(skill.transform.parent.gameObject);
            TMP_Text manaPotion = QuickSlot("ManaPotion", hud, "Icon_ManaPotion", "L", 235f, out _);

            Image bossFill = Bar("BossBar", hud, Top, new Vector2(0f, -120f), new Vector2(900f, 40f), new Color32(0xB0, 0x2E, 0x4A, 0xFF));
            GameObject bossBar = bossFill.transform.parent.gameObject;
            Text(Stretch("Label", bossBar.transform), "CHÚA NGỤC", 26f, Color.white, TextAlignmentOptions.Center, true);

            RectTransform prompt = Rect("Prompt", hud, Bottom, new Vector2(0f, 160f), new Vector2(360f, 64f));
            UiFactory.Image(prompt, "Panel", Color.white);
            TMP_Text promptLabel = Text(Stretch("Label", prompt), "Tương tác", 32f, Parchment);

            Inspector.Set(hud.gameObject.AddComponent<HudView>(), "session", DataBuilder.Session, "leaderboard", DataBuilder.Leaderboard,
                "healthPotion", DataBuilder.HealthPotion, "manaPotion", DataBuilder.ManaPotion, "keyItem", DataBuilder.Key,
                "highscoreLabel", highscore,
                "skillUsed", Event<FloatEventChannel>("SkillUsed"), "bossHealthChanged", Event<FloatEventChannel>("BossHealthChanged"),
                "promptChanged", Event<StringEventChannel>("PromptChanged"), "stateChanged", Event<GameStateEventChannel>("GameStateChanged"),
                "healthFill", health, "healthLabel", healthLabel, "shieldBar", shieldBar, "shieldFill", shield, "shieldLabel", shieldLabel,
                "manaFill", mana, "manaLabel", manaLabel, "experienceFill", experience,
                "levelLabel", level, "goldLabel", gold, "keyLabel", key, "healthPotionLabel", healthPotion, "manaPotionLabel", manaPotion,
                "swordIcon", swordIcon, "bowIcon", bowIcon, "defaultSword", swordIcon.sprite, "swordSelection", swordSelection, "bowSelection", bowSelection,
                "skillCooldownFill", cooldown, "bossBar", bossBar, "bossFill", bossFill, "promptBox", prompt.gameObject, "promptLabel", promptLabel);
            return hud.gameObject;
        }

        private static TMP_Text Counter(string name, Transform parent, string icon, Vector2 position)
        {
            RectTransform box = Rect(name, parent, TopRight, position, new Vector2(150f, 64f));
            UiFactory.Image(Rect("Icon", box, new Vector2(0f, 0.5f), Vector2.zero, Vector2.one * 60f), icon, Color.white);
            return Text(Rect("Label", box, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(84f, 60f)), "0", 38f, Parchment, TextAlignmentOptions.MidlineLeft, true);
        }

        private static TMP_Text QuickSlot(string name, Transform parent, string icon, string hotkey, float x, out Image cooldown)
        {
            RectTransform slot = Rect(name, parent, Bottom, new Vector2(x, 32f), Vector2.one * 100f);
            UiFactory.Image(slot, "Slot", Color.white);
            UiFactory.Image(Stretch("Icon", slot, 16f), icon, Color.white);
            cooldown = UiFactory.Image(Stretch("Cooldown", slot, 8f), "White", new Color(0f, 0f, 0f, 0.65f));
            cooldown.type = UnityEngine.UI.Image.Type.Filled;
            cooldown.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            cooldown.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            cooldown.fillClockwise = false;
            cooldown.fillAmount = 0f;
            Text(Rect("Hotkey", slot, TopLeft, new Vector2(10f, -4f), new Vector2(40f, 34f)), hotkey, 24f, Gold, TextAlignmentOptions.TopLeft, true).gameObject.AddComponent<DesktopOnly>();
            return Text(Rect("Count", slot, new Vector2(1f, 0f), new Vector2(-10f, 4f), new Vector2(60f, 38f)), "0", 30f, Color.white, TextAlignmentOptions.BottomRight, true);
        }

        /// <summary>Ô vũ khí giống ô nhanh nhưng không có số lượng, thêm khung vàng khi đang được chọn.</summary>
        private static GameObject WeaponSlot(string name, Transform parent, string icon, string hotkey, float x, out Image iconImage)
        {
            TMP_Text count = QuickSlot(name, parent, icon, hotkey, x, out _);
            count.gameObject.SetActive(false);
            Transform slot = count.transform.parent;
            iconImage = slot.Find("Icon").GetComponent<Image>();
            RectTransform selection = Stretch("Selection", slot);
            selection.SetAsFirstSibling();
            // Chỉ viền vàng, giữ nền tối để số phím và hình vũ khí vẫn rõ.
            UiFactory.Image(selection, "White", Gold);
            UiFactory.Image(Stretch("Inside", selection, 7f), "White", new Color32(0x3A, 0x33, 0x4F, 0xFF));
            selection.gameObject.SetActive(false);
            return selection.gameObject;
        }

        private static GameObject BuildTouch(Transform parent)
        {
            RectTransform root = Stretch("TouchControls", parent);
            RectTransform ring = Rect("Joystick", root, BottomLeft, new Vector2(70f, 60f), Vector2.one * 300f);
            UiFactory.Image(ring, "TouchRing", Color.white);
            RectTransform knob = Rect("Knob", ring, Center, Vector2.zero, Vector2.one * 140f);
            UiFactory.Image(knob, "TouchKnob", Color.white, true);

            // Vùng chạm lớn hơn núm để ngón tay không cần đặt chính xác.
            knob.GetComponent<Image>().raycastPadding = Vector4.one * -110f;
            var stick = knob.gameObject.AddComponent<OnScreenStick>();
            stick.controlPath = "<Gamepad>/leftStick";
            stick.movementRange = 90f;

            GameObject attack = TouchButton("Attack", root, "Icon_IronSword", new Vector2(-60f, 60f), 210f, "<Gamepad>/buttonWest");
            GameObject melee = TouchButton("SelectMelee", root, "Icon_IronSword", new Vector2(-190f, 445f), 110f, "<Gamepad>/dpad/left");
            GameObject bow = TouchButton("SelectBow", root, "Icon_WoodBow", new Vector2(-60f, 445f), 110f, "<Gamepad>/dpad/right");
            ShowWeapon(attack, SelectedWeaponIcon.Source.Selected);
            ShowWeapon(melee, SelectedWeaponIcon.Source.Melee);
            ShowWeapon(bow, SelectedWeaponIcon.Source.Bow);
            ShowSkill(TouchButton("Skill", root, "Icon_Spin", new Vector2(-290f, 60f), 150f, "<Gamepad>/buttonNorth"));
            TouchButton("HealthPotion", root, "Icon_HealthPotion", new Vector2(-250f, 235f), 130f, "<Gamepad>/leftShoulder");
            TouchButton("ManaPotion", root, "Icon_ManaPotion", new Vector2(-90f, 295f), 130f, "<Gamepad>/rightShoulder");
            // Đặt cao hơn hàng ô nhanh của HUD để không đè lên trên màn hình 4:3.
            GameObject interact = TouchButton("Interact", root, "Icon_Interact", new Vector2(-470f, 235f), 150f, "<Gamepad>/buttonSouth");

            Inspector.Set(root.gameObject.AddComponent<TouchControls>(), "promptChanged", Event<StringEventChannel>("PromptChanged"), "interactButton", interact, "joystickKnob", knob);
            return root.gameObject;
        }

        /// <summary>Để hình kỹ năng tự đổi theo vũ khí đang chọn.</summary>
        private static void ShowSkill(GameObject slot)
        {
            Inspector.Set(slot.transform.Find("Icon").gameObject.AddComponent<SkillIcon>(), "session", DataBuilder.Session,
                "swordSkill", Sprite("UI/Icon_Spin"), "bowSkill", Sprite("UI/Icon_Volley"));
        }

        /// <summary>Để hình trên nút tự đổi theo vũ khí đang mặc.</summary>
        private static void ShowWeapon(GameObject button, SelectedWeaponIcon.Source source)
        {
            Inspector.Set(button.transform.Find("Icon").gameObject.AddComponent<SelectedWeaponIcon>(), "session", DataBuilder.Session,
                "defaultSword", Sprite("UI/Icon_WoodSword"), "source", source);
        }

        private static GameObject BuildInventory(Transform parent)
        {
            RectTransform window = Window("InventoryPanel", parent, new Vector2(1320f, 800f), "Túi đồ", out GameObject root);
            var slots = new InventorySlotView[20];
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = Slot("Slot" + i, window, new Vector2(60f + i % 5 * 124f, -150f - i / 5 * 124f));
            }

            string[] names = { "Kiếm", "Cung", "Giáp", "Trang sức" };
            var worn = new InventorySlotView[names.Length];
            for (int i = 0; i < worn.Length; i++)
            {
                worn[i] = Slot("Worn" + i, window, new Vector2(744f + i * 130f, -150f));
                Text(Rect("WornLabel" + i, window, TopLeft, new Vector2(735f + i * 130f, -268f), new Vector2(130f, 40f)), names[i], 26f, Parchment);
            }

            TMP_Text title = Text(Rect("ItemName", window, TopLeft, new Vector2(740f, -330f), new Vector2(520f, 50f)), "", 38f, Gold, TextAlignmentOptions.MidlineLeft, true);
            TMP_Text description = Text(Rect("ItemDescription", window, TopLeft, new Vector2(740f, -384f), new Vector2(520f, 90f)), "", 30f, Parchment, TextAlignmentOptions.TopLeft);
            TMP_Text stats = Text(Rect("Stats", window, TopLeft, new Vector2(740f, -478f), new Vector2(520f, 158f)), "", 28f, Parchment, TextAlignmentOptions.TopLeft);
            Button use = UiFactory.Button("UseButton", window, TopLeft, "Dùng", new Vector2(740f, -650f), new Vector2(250f, 84f));
            UiFactory.Button("CloseButton", window, TopLeft, "Đóng", new Vector2(1010f, -650f), new Vector2(250f, 84f)).Raises("ResumeRequested");

            Inspector.Set(root.AddComponent<InventoryView>(), "session", DataBuilder.Session, "itemUseRequested", Event<ItemEventChannel>("ItemUseRequested"),
                "slots", slots, "weaponSlot", worn[0], "bowSlot", worn[1], "armorSlot", worn[2], "accessorySlot", worn[3], "nameLabel", title,
                "descriptionLabel", description, "statsLabel", stats, "useButton", use, "useLabel", use.GetComponentInChildren<TMP_Text>());
            return root;
        }

        private static InventorySlotView Slot(string name, Transform parent, Vector2 position)
        {
            RectTransform rect = Rect(name, parent, TopLeft, position, Vector2.one * 112f);
            MakeButton(rect, "Slot", Color.white);
            RectTransform selection = Stretch("Selection", rect);
            UiFactory.Image(selection, "White", new Color(0.91f, 0.73f, 0.29f, 0.35f));
            selection.gameObject.SetActive(false);
            Image icon = UiFactory.Image(Stretch("Icon", rect, 16f), "Icon_Gold", Color.white);
            TMP_Text count = Text(Rect("Count", rect, new Vector2(1f, 0f), new Vector2(-10f, 4f), new Vector2(60f, 38f)), "", 30f, Color.white, TextAlignmentOptions.BottomRight, true);
            var view = rect.gameObject.AddComponent<InventorySlotView>();
            return Inspector.Set(view, "icon", icon, "countLabel", count, "selection", selection.gameObject);
        }

        private static GameObject BuildUpgrade(Transform parent)
        {
            RectTransform window = Window("UpgradePanel", parent, new Vector2(980f, 640f), "Bàn thờ nâng cấp", out GameObject root);
            TMP_Text stats = Text(Rect("Stats", window, Top, new Vector2(0f, -130f), new Vector2(880f, 50f)), "", 32f, Parchment);
            TMP_Text cost = Text(Rect("Cost", window, Top, new Vector2(0f, -190f), new Vector2(880f, 50f)), "", 32f, Gold);
            var size = new Vector2(290f, 150f);
            Button health = UiFactory.Button("HealthButton", window, Center, "+10 máu", new Vector2(-305f, -20f), size);
            Button attack = UiFactory.Button("AttackButton", window, Center, "+2 tấn công", new Vector2(0f, -20f), size);
            Button defense = UiFactory.Button("DefenseButton", window, Center, "+1 phòng thủ", new Vector2(305f, -20f), size);
            UiFactory.Button("CloseButton", window, Bottom, "Đóng", new Vector2(0f, 46f), new Vector2(300f, 86f)).Raises("ResumeRequested");
            Inspector.Set(root.AddComponent<UpgradeView>(), "session", DataBuilder.Session, "healthButton", health, "attackButton", attack,
                "defenseButton", defense, "costLabel", cost, "statsLabel", stats,
                "sfxRequested", Event<AudioClipEventChannel>("SfxRequested"), "buyClip", Sfx("LevelUp"));
            return root;
        }

        private static GameObject BuildPause(Transform parent)
        {
            RectTransform window = Window("PausePanel", parent, new Vector2(640f, 620f), "Tạm dừng", out GameObject root);
            var size = new Vector2(420f, 92f);
            UiFactory.Button("ResumeButton", window, Center, "Tiếp tục", new Vector2(0f, 90f), size).Raises("ResumeRequested");
            Button settings = UiFactory.Button("SettingsButton", window, Center, "Cài đặt", new Vector2(0f, -20f), size);
            UiFactory.Button("MenuButton", window, Center, "Về menu chính", new Vector2(0f, -130f), size).Raises("MainMenuRequested");
            Text(Rect("Note", window, Bottom, new Vector2(0f, 34f), new Vector2(560f, 76f)), "Game tự lưu khi vào màn mới.\nMuốn lưu giữa màn, hãy dùng tinh thể.", 24f, new Color(0.94f, 0.9f, 0.82f, 0.75f));
            GameObject settingsPanel = BuildSettings(root.transform);
            settingsPanel.SetActive(false);
            Inspector.Set(root.AddComponent<PauseView>(), "settingsButton", settings, "settingsPanel", settingsPanel);
            return root;
        }

        private static GameObject BuildSettings(Transform parent)
        {
            RectTransform window = Window("SettingsPanel", parent, new Vector2(860f, 600f), "Cài đặt", out GameObject root);
            Slider music = UiFactory.Slider("MusicSlider", window, new Vector2(0f, 100f), "Nhạc nền");
            Slider sfx = UiFactory.Slider("SfxSlider", window, new Vector2(0f, 10f), "Hiệu ứng");
            Toggle fullscreen = UiFactory.Toggle("FullscreenToggle", window, new Vector2(0f, -85f), "Toàn màn hình");
            Button close = UiFactory.Button("CloseButton", window, Bottom, "Đóng", new Vector2(0f, 46f), new Vector2(300f, 86f));
            Inspector.Set(root.AddComponent<SettingsView>(), "settings", DataBuilder.Settings, "musicSlider", music, "sfxSlider", sfx,
                "fullscreenToggle", fullscreen, "closeButton", close);
            return root;
        }

        private static GameObject BuildGameOver(Transform parent)
        {
            RectTransform window = Window("GameOverPanel", parent, new Vector2(780f, 560f), "Bạn đã gục ngã", out GameObject root);
            Text(Rect("Note", window, Top, new Vector2(0f, -128f), new Vector2(700f, 50f)), "Hầm ngục vẫn còn đó. Thử lại nhé!", 32f, Parchment);
            TMP_Text score = Text(Rect("Score", window, Top, new Vector2(0f, -192f), new Vector2(700f, 56f)), "", 34f, Gold, TextAlignmentOptions.Center, true);
            var size = new Vector2(440f, 92f);
            Button retry = UiFactory.Button("RetryButton", window, Center, "Chơi lại", new Vector2(0f, -42f), size).Raises("ContinueRequested");
            UiFactory.Button("MenuButton", window, Center, "Về menu chính", new Vector2(0f, -154f), size).Raises("MainMenuRequested");
            Inspector.Set(root.AddComponent<GameOverView>(), "session", DataBuilder.Session, "leaderboard", DataBuilder.Leaderboard,
                "retryButton", retry, "scoreLabel", score);
            return root;
        }

        private static GameObject BuildVictory(Transform parent)
        {
            RectTransform window = Window("VictoryPanel", parent, new Vector2(1040f, 800f), "CHIẾN THẮNG!", out GameObject root);
            Text(Rect("Note", window, Top, new Vector2(0f, -122f), new Vector2(940f, 50f)), "Chúa Ngục đã bị đánh bại", 34f, Parchment);
            TMP_Text score = Text(Rect("Score", window, Top, new Vector2(0f, -186f), new Vector2(940f, 72f)), "", 56f, Gold, TextAlignmentOptions.Center, true);
            TMP_Text breakdown = Text(Rect("Breakdown", window, Top, new Vector2(0f, -268f), new Vector2(960f, 100f)), "", 28f, Parchment, TextAlignmentOptions.Top);
            TMP_Text rank = Text(Rect("Rank", window, Top, new Vector2(0f, -382f), new Vector2(940f, 60f)), "", 40f, Gold, TextAlignmentOptions.Center, true);
            TMP_Text summary = Text(Rect("Summary", window, Top, new Vector2(0f, -462f), new Vector2(940f, 150f)), "", 34f, Parchment, TextAlignmentOptions.Top);
            UiFactory.Button("MenuButton", window, Bottom, "Về menu chính", new Vector2(0f, 48f), new Vector2(440f, 92f)).Raises("MainMenuRequested");
            Inspector.Set(root.AddComponent<VictoryView>(), "session", DataBuilder.Session, "leaderboard", DataBuilder.Leaderboard,
                "summaryLabel", summary, "scoreLabel", score, "breakdownLabel", breakdown, "rankLabel", rank);
            return root;
        }

        private static void BuildToast(Transform parent)
        {
            RectTransform toast = Rect("Toast", parent, Top, new Vector2(0f, -26f), new Vector2(660f, 66f));
            UiFactory.Image(toast, "White", new Color(0.06f, 0.05f, 0.09f, 0.8f));
            var group = toast.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            TMP_Text label = Text(Stretch("Label", toast), "", 34f, Parchment);
            Inspector.Set(toast.gameObject.AddComponent<ToastView>(), "toastRequested", Event<StringEventChannel>("ToastRequested"), "group", group, "label", label);
        }
    }
}
