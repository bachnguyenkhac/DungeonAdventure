# HANDOFF – Dungeon Adventure

> **Tài liệu bàn giao dự án** · Cập nhật: 29/12/2026
> Dành cho người tiếp nhận (thành viên nhóm hoặc lập trình viên tiếp theo) để nắm nhanh dự án, chức năng và tiến độ hiện tại.

---

## 1. Giới thiệu dự án

**Dungeon Adventure** là game **2D top-down dungeon crawler** xây dựng bằng **Unity 6 (6000.6.12f1)** và **C#**, chạy trên **Windows** và **Android**. Đây là bài tập lớn cuối kì của nhóm lớp **23IT5** (thành viên và mã số sinh viên xem `README.md`).

Người chơi vào vai một mạo hiểm giả đi xuống **3 tầng hầm ngục**:

1. **Tầng 1 – Lối vào hầm ngục** (`Dungeon_01`)
2. **Tầng 2 – Hành lang cạm bẫy** (`Dungeon_02`)
3. **Tầng 3 – Sảnh Chúa Ngục** (`Dungeon_Boss`)

Trên đường đi, người chơi chiến đấu với quái, mở rương lấy trang bị, thu thập vàng, nâng cấp sức mạnh ở bàn thờ, vượt bẫy và cửa khóa, rồi đánh bại **Boss Chúa Ngục** ở tầng cuối để chiến thắng.

Game được xây dựng hoàn toàn bằng code: dữ liệu cân bằng, Prefab, giao diện, Scene, hình ảnh pixel và âm thanh đều do công cụ trong dự án tạo ra.

### Thông tin kỹ thuật nhanh

| Hạng mục | Giá trị |
| --- | --- |
| Engine | Unity 6000.6.12f1 (URP 2D) |
| Ngôn ngữ | C# |
| Nền tảng | Windows 64-bit, Android ARM64 (Android 8.0+) |
| Application ID | `com.bachnguyenkhac.dungeonadventure` |
| Tên hiển thị | `Dungeon Adventure` |
| Thư mục dự án (ví dụ trong tài liệu) | `%USERPROFILE%\DungeonAdventure` |
| Nhánh Git | `main` |
| Commit mới nhất | Xem bằng `git log -1` |

---

## 2. Tiến độ hiện tại (tóm tắt)

### Đã hoàn thành và đã kiểm chứng

- **Gameplay hoàn chỉnh** từ menu → 3 tầng → Boss → Chiến thắng/Thua cuộc → chơi lại.
- **3 tầng hầm ngục, mỗi tầng một hình dạng**: Tầng 1 hình chữ thập quanh sảnh tròn, Tầng 2 là ba hành lang nối nhau như rắn bò, tầng Boss là đấu trường tròn. 5 Scene: `Bootstrap`, `MainMenu`, `Dungeon_01`, `Dungeon_02`, `Dungeon_Boss`.
- **4 loại quái thường** (Slime, Goblin, Skeleton, Mage) mạnh dần theo tầng và **Boss Chúa Ngục 2 giai đoạn** có chiêu Đá rơi.
- **Hai vũ khí**: kiếm và cung, đổi bằng phím 1 và 2. Mỗi vũ khí có kỹ năng riêng: **Chém xoáy** (kiếm) và **Loạt tên** (cung, sát thương gấp 3).
- **Di chuyển 8 hướng**, nhìn và đánh theo 4 hướng.
- **Mana tự hồi** 1 điểm mỗi giây.
- **Lên cấp** (tối đa cấp 10) và **nâng cấp ở bàn thờ** bằng vàng.
- **Trang bị, túi đồ 20 ô, 4 ô trang bị** (Kiếm / Cung / Giáp / Trang sức), **tự động mặc khi nhặt**, **máu ảo** (thanh khiên hấp thụ sát thương trước máu thật).
- **Khám phá**: rương báu, chìa khóa, cửa khóa, bẫy gai, bẫy tên, tinh thể lưu, cổng qua tầng.
- **Lưu tiến trình** vào `save.json`, tự động lưu khi vào tầng mới, lưu thủ công tại tinh thể lưu; xóa bản lưu khi thắng.
- **Cài đặt** âm lượng nhạc/hiệu ứng và toàn màn hình (Windows), lưu bằng `PlayerPrefs`.
- **Điều khiển** bàn phím + chuột, gamepad và cảm ứng (joystick ảo, nút bấm, `SafeAreaFitter`).
- **Giao diện**: HUD, menu chính, cài đặt, tạm dừng, túi đồ, bàn thờ nâng cấp, Game Over, Victory, Toast, bảng xếp hạng; hỏi lại trước khi **Chơi mới** ghi đè bản lưu.
- **Highscore / Bảng xếp hạng**: tính điểm khi kết thúc lượt chơi, lưu top 10 vào `leaderboard.json`, hiển thị kỷ lục trên HUD/menu và bảng xếp hạng đầy đủ kèm đổi tên người chơi.

### Kiểm thử đã đạt (25/12/2026)

| Hạng mục | Kết quả |
| --- | --- |
| Unit test EditMode | **104/104 đạt** |
| Bot chơi từ menu tới khi thắng Boss | **Đạt**, không chết lần nào, khoảng 5 phút trong game |
| Bot đâm tường ở cả 3 tầng | **Đạt**, nhân vật, quái và đạn không xuyên tường |
| Bot cảm ứng (tỉ lệ 20:9 và 4:3) | **Đạt** |
| Bot vũ khí, kỹ năng, thuốc, đi chéo, mana | **Đạt** |
| Bot đánh Boss (né Đá rơi, đánh chỉ bằng cung) | **Đạt** |
| Build Windows và Android | **Thành công**, 0 lỗi; APK có chữ ký hợp lệ |

### Bản build

| Bản build | Đường dẫn | Ghi chú |
| --- | --- | --- |
| Windows | `Builds/Windows/DungeonAdventure.exe` | Build 25/12/2026, đã mở thử tới menu. Phải giữ nguyên cả thư mục `Windows`, chỉ có file `.exe` thì không chạy được |
| Android | `Builds/Android/DungeonAdventure.apk` | Build 25/12/2026, khoảng 32 MB, đã cài và mở tới menu trên giả lập BlueStacks |

`Builds/` không đưa lên Git, nên người tiếp nhận tự build theo mục 4.2.

### Chưa kiểm chứng

- **Điện thoại Android thật**: chưa ghi nhận kiểm thử với bản mới nhất, mới chạy trên giả lập.
- **Chơi trong màn trên Android với bản mới nhất**: mới mở tới menu. Các nút cảm ứng đã được bot thử trong Unity Editor.
- **Thắng Boss trên Android**: chưa thử; luồng này đã được bot kiểm chứng trong Unity Editor.

---

## 3. Danh sách chức năng chi tiết

### 3.1 Gameplay

- **Chiến đấu real-time**
  - **Kiếm**: hồi chiêu 0,45 giây, tầm với 0,85, thời gian lấy đòn 0,08 giây, đẩy lùi 5. Kiếm gỗ (chưa có Kiếm sắt) để lại vệt chém nâu có dăm gỗ, Kiếm sắt để lại vệt trắng.
  - **Cung**: hồi chiêu 0,7 giây, giương cung 0,15 giây, tầm khoảng 9 ô, không giới hạn số tên, không xuyên tường.
  - Hai vũ khí dùng chung thời gian hồi, nên đổi liên tục không đánh nhanh hơn. Sát thương kiếm không cộng cho cung và ngược lại.
  - **Kỹ năng theo vũ khí đang cầm**: tốn 15 mana, hồi chiêu 4 giây dùng chung.
    - **Chém xoáy** (kiếm): `150% tấn công` lên mọi quái trong bán kính 1,9, đẩy lùi mạnh.
    - **Loạt tên** (cung): 3 mũi tên xòe 15 độ, quái trúng chịu sát thương gấp 3 một phát bắn thường. Mỗi con chỉ trúng một lần mỗi loạt, các mũi còn lại bay tiếp.
  - Sát thương nhận vào = `max(1, tấn công − phòng thủ)`.
  - Bất tử ngắn 0,6 giây sau khi trúng đòn.
- **Di chuyển**: 8 hướng, đi chéo nhanh bằng đi thẳng, ép chéo vào tường thì trượt dọc tường (nhân vật dùng `Settings/Slippery.physicsMaterial2D` không ma sát). Hướng nhìn và hướng đánh luôn là 4 hướng vì hình chỉ vẽ 4 hướng.
- **Chỉ số nhân vật** (cấu hình trong `PlayerConfig.asset`):
  - Máu tối đa 100 (+10 mỗi cấp, +10 mỗi lần nâng cấp, cộng thêm trang bị).
  - Mana tối đa 50, tự hồi 1 điểm mỗi giây (`manaPerSecond`), không hồi khi tạm dừng; Tấn công 12 (+2 mỗi cấp, +2 mỗi lần nâng cấp); Phòng thủ 2 (+1 mỗi 2 cấp, +1 mỗi lần nâng cấp).
  - Tốc độ di chuyển 4; cấp tối đa 10; kinh nghiệm lên cấp = `cấp hiện tại × 50`.
- **Trang bị và vật phẩm**

| Vật phẩm | Loại | Hiệu ứng |
| --- | --- | --- |
| Thuốc hồi máu | Tiêu hao | Hồi 40 máu (tối đa 9) |
| Thuốc hồi mana | Tiêu hao | Hồi 25 mana (tối đa 9) |
| Chìa khóa | Chìa khóa | Mở cửa khóa (tối đa 9) |
| Kiếm sắt | Kiếm | +12 tấn công |
| Cung gỗ | Cung | +6 tấn công khi bắn; có sẵn từ đầu game |
| Cung sắt | Cung | +12 tấn công khi bắn; cùng rương với Kiếm sắt ở Tầng 1 |
| Giáp da | Giáp | +2 phòng thủ, +40 máu tối đa, +30 máu ảo |
| Nhẫn sinh lực | Trang sức | +20 máu tối đa |

  - Túi đồ 20 ô; 4 ô trang bị (Kiếm / Cung / Giáp / Trang sức).
  - **Tự động mặc khi nhặt** từ rương hoặc vật phẩm rơi; món cũ cùng ô tự về túi.
  - **Máu ảo**: hấp thụ sát thương trước máu thật; nạp đầy khi vào tầng mới hoặc khi vừa mặc trang bị tạo máu ảo; không lưu vào `save.json`.
- **Quái và Boss**

| Quái | Máu | Tấn công | Phòng thủ | Tốc độ | Kinh nghiệm | Vàng | Rơi đồ |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Slime | 30 | 6 | 0 | 1,5 | 10 | 5 | Thuốc hồi máu (5%) |
| Goblin | 35 | 8 | 0 | 3,5 | 15 | 12 | Thuốc hồi máu (8%) |
| Skeleton | 50 | 10 | 2 | 2,2 | 20 | 10 | Thuốc hồi máu (10%) |
| Mage | 40 | 12 | 0 | 2,0 | 25 | 15 | Thuốc hồi mana (20%) |
| Chúa Ngục (Boss) | 900 | 30 | 4 | 2,5 | 200 | 100 | – |

  - Hệ số quái thường theo tầng (máu / sức đánh): Tầng 1 ×1 / ×1, Tầng 2 ×1,4 / ×1,5, Tầng 3 ×1,7 / ×2 (kể cả Slime do Boss gọi). Vàng và kinh nghiệm giữ nguyên.
  - Quái dùng máy trạng thái `Idle → Patrol → Chase → Attack → Hurt → Death`, tìm đường A* trên lưới ô (`NavigationGrid` + `GridPathfinder`).
  - Boss Chúa Ngục có các chiêu: đập đất diện rộng, lao tới, **Đá rơi** (tối đa 5 vòng đỏ, 0,9 giây sau đá rơi xuống). Khi máu ≤ 50% thì nổi giận: tăng tốc 1,2 lần, hồi chiêu nhanh hơn, thả đá nhiều hơn, gọi thêm 2 quái nhỏ và có thể bắn 12 đạn tỏa tròn. Boss miễn nhiễm choáng; thanh máu Boss hiện trên HUD.
- **Bàn thờ nâng cấp**: mua +10 máu tối đa, +2 tấn công hoặc +1 phòng thủ; giá `50 × (tổng số lần đã mua + 1)` vàng; không đủ vàng thì khóa nút.
- **Rương, khóa, bẫy, lưu game**
  - Rương chỉ mở một lần; trạng thái lưu trong `completedObjects`; túi đầy thì đồ rơi xuống sàn thay vì mất.
  - Cửa khóa tiêu 1 chìa khóa trong túi.
  - Bẫy gai gây 12 sát thương theo chu kỳ; bẫy tên bắn tên bay ngang khi lại gần (12 sát thương, mỗi 2,2 giây).
  - Tinh thể lưu: lưu game và đặt điểm hồi sinh tại chỗ.
  - Tự động lưu khi bắt đầu vào tầng mới; chiến thắng xóa bản lưu.

### 3.2 Lưu game và cài đặt

- **File lưu tiến trình**: `Application.persistentDataPath/save.json`
  - Trên Windows: `%USERPROFILE%\AppData\LocalLow\bachnguyenkhac\Dungeon Adventure\save.json`
  - Trên Android (BlueStacks): `/storage/emulated/0/Android/data/com.bachnguyenkhac.dungeonadventure/files/save.json`
  - Nội dung: `version`, `runId`, `scene`, `spawnPoint`, `playTime`, `level`, `experience`, `health`, `mana`, `gold`, `healthUpgrades`, `attackUpgrades`, `defenseUpgrades`, `selectedWeapon`, `inventory`, `equipment`, `completedObjects`.
  - Bản lưu cũ vẫn đọc được: thiếu `runId` thì sinh mã mới, thiếu cung thì được thêm Cung gỗ, có Kiếm sắt mà chưa có Cung sắt thì được tặng Cung sắt.
  - Mã trong `completedObjects` lấy theo vị trí trên bản đồ. **Đổi bản đồ một tầng thì quái, rương và cửa của tầng đó xuất hiện lại** trong bản lưu cũ.
  - **Thử lại** sau khi gục cho ít nhất 50% máu tối đa; **Tiếp tục** từ menu giữ nguyên máu đã lưu.
  - File hỏng/thiếu bị bỏ qua an toàn; chỉ bật **Tiếp tục** / **Thử lại** khi có bản lưu hợp lệ.
- **Cài đặt**: `PlayerPrefs` khóa `audio.music`, `audio.sfx`, `leaderboard.playerName`; toàn màn hình chỉ có trên máy tính.

### 3.3 Highscore, kỷ lục và bảng xếp hạng

- **Công thức điểm** (tính khi lượt chơi kết thúc):

  ```text
  Điểm = Cấp × 200 + Vàng + Số lần nâng cấp × 150 + Số trang bị đang mặc × 100
        + Thưởng hạ Boss + Thưởng thời gian
  ```

  - **Cấp**: cấp độ nhân vật (tối đa 10).
  - **Vàng**: số vàng đang có khi kết thúc.
  - **Số lần nâng cấp**: tổng số lần đã mua ở bàn thờ (máu + tấn công + phòng thủ).
  - **Số trang bị đang mặc**: số món trong 3 ô Kiếm / Giáp / Trang sức. Cung không tính vì ai cũng có sẵn.
  - **Thưởng hạ Boss**: `+5000` khi thắng; `0` khi thua.
  - **Thưởng thời gian** (chỉ khi thắng): `max(0, 1800 − thời gian chơi tính bằng giây)`.

- **Lưu trữ**: `Application.persistentDataPath/leaderboard.json`
  - Trên Windows: `%USERPROFILE%\AppData\LocalLow\bachnguyenkhac\Dungeon Adventure\leaderboard.json`
  - Trên Android: `/storage/emulated/0/Android/data/com.bachnguyenkhac.dungeonadventure/files/leaderboard.json`
  - Cấu trúc: `{ "version": 1, "entries": [ { runId, playerName, score, level, gold, playTime, victory, dateUtcTicks } ] }`.
  - **Top 10**, sắp xếp điểm giảm dần; hòa điểm ưu tiên lượt thắng → thời gian chơi ngắn hơn → lượt lập sớm hơn.
  - Ghi ra file tạm `.tmp` rồi thay thế file thật để tránh hỏng khi bị ngắt giữa chừng.
  - File hỏng, sai `version` hoặc thiếu `entries` bị bỏ qua an toàn.
- **Mỗi lượt chơi (`runId`) chỉ chiếm một dòng**: chơi lại từ bản lưu sau khi chết mà đạt điểm cao hơn thì thay dòng cũ; thấp hơn thì giữ thành tích cũ.
- **Kỷ lục mới**: khi lượt chơi đứng hạng 1 với điểm cao hơn kỷ lục trước đó.
- **Tên người chơi**: lưu `PlayerPrefs` khóa `leaderboard.playerName`, mặc định **Mạo hiểm giả**, tối đa 16 ký tự.
- **Thời điểm ghi**: khi thắng Boss hoặc khi nhân vật chết, `GameManager` gọi `LeaderboardService.Record(session, victory)` **trước khi hiện màn hình kết quả** (và trước khi xóa save nếu thắng).
- **Hiển thị trong game**:
  - **Menu chính**: dòng “Kỷ lục: … · tên” ở góc trên phải; nút **Bảng xếp hạng** mở panel top 10 (Hạng, Người chơi, Điểm, Cấp, Thời gian, Kết quả, Ngày) kèm ô đổi tên.
  - **HUD khi đang chơi**: dòng “Kỷ lục: …” dưới bộ đếm vàng/chìa khóa.
  - **Màn Chiến thắng**: điểm, chi tiết cách tính (cấp, vàng, nâng cấp, trang bị, thưởng Boss, thưởng thời gian), hạng hoặc “KỶ LỤC MỚI! – Hạng #1”.
  - **Màn Game Over**: điểm, hạng hoặc thông báo kỷ lục mới.
- **Mã nguồn chính**:
  - `Assets/_Project/Scripts/Scoring/ScoreRules.cs` – công thức điểm, định dạng số/thời gian.
  - `Assets/_Project/Scripts/Scoring/ScoreBreakdown.cs` – các thành phần điểm.
  - `Assets/_Project/Scripts/Scoring/ScoreEntry.cs`, `ScorePlacement.cs` – dữ liệu một dòng và kết quả xếp hạng.
  - `Assets/_Project/Scripts/Scoring/Leaderboard.cs`, `LeaderboardData.cs` – danh sách top 10 và dữ liệu lưu file.
  - `Assets/_Project/Scripts/Scoring/LeaderboardStorage.cs` – đọc/ghi `leaderboard.json` an toàn.
  - `Assets/_Project/Scripts/Scoring/LeaderboardService.cs` – ScriptableObject điều phối, event `Changed`, lưu tên người chơi.
  - Asset: `Assets/_Project/ScriptableObjects/Player/Leaderboard.asset`.
  - UI: `Assets/_Project/Scripts/UI/LeaderboardView.cs`, `LeaderboardRowView.cs`, cùng `MainMenuView.cs`, `HudView.cs`, `VictoryView.cs`, `GameOverView.cs`.
  - Test: `Assets/_Project/Tests/EditMode/LeaderboardTests.cs`.

### 3.4 Giao diện và điều khiển

- **Màn hình/UI**: HUD, menu chính, cài đặt, tạm dừng, túi đồ, bàn thờ nâng cấp, Game Over, Victory, Toast, bảng xếp hạng.
- **Điều khiển**:
  - Bàn phím + chuột: WASD/phím mũi tên di chuyển (giữ hai phím để đi chéo); J/chuột trái tấn công; 1 chọn kiếm, 2 chọn cung; Q kỹ năng; K thuốc máu, L thuốc mana; E tương tác; I/Tab mở túi; Esc tạm dừng.
  - Gamepad: cần trái di chuyển, X đánh, Y kỹ năng, A tương tác, D-pad trái/phải chọn kiếm/cung, LB/RB thuốc máu/mana, Start tạm dừng, Select mở túi.
  - Cảm ứng: joystick ảo + nút bấm trên màn hình, tự canh Safe Area; landscape.
- Game tự tạm dừng khi ứng dụng mất tiêu điểm trên điện thoại.

### 3.5 Kiến trúc và tổ chức mã nguồn

- **Kênh sự kiện bằng ScriptableObject** (`EventChannel`, `StringEventChannel`, `AudioClipEventChannel`, `GameStateEventChannel`…): các hệ thống giao tiếp qua sự kiện thay vì tham chiếu trực tiếp.
- **Không dùng Singleton**: các dịch vụ dùng chung (`GameSession`, `GameSettings`, `PlayerConfig`, `InputReader`, `LeaderboardService`…) là ScriptableObject gán qua Inspector; thành phần cảnh sống trong `Bootstrap`.
- **Tách logic thuần C# khỏi MonoBehaviour**: `PlayerProfile`, `Inventory`, `EquipmentSlots`, `Wallet`, `ProgressionRules`, `StatBlock`, `DamageCalculator`, `SaveData`, `GameSession`, `ScoreRules`, `Leaderboard`… viết unit test trực tiếp, không cần vào Play Mode.
- **Dữ liệu hướng cấu hình**: chỉ số cân bằng nằm trong ScriptableObject ở `Assets/_Project/ScriptableObjects/`, dựng lại được bằng `DataBuilder`.
- **Object Pool** cho đạn, hiệu ứng, số sát thương (`ComponentPool`, `ProjectilePool`, `EffectPool`, `DamagePopupPool`).
- **Tìm đường A*** trên lưới Tilemap (`NavigationGrid`, `GridPathfinder`).
- **Sinh nội dung bằng code**: `DataBuilder`, `UiBuilder`, `SceneBuilder`, `FontBuilder`, `UiFactory`… dựng lại Prefab/Dữ liệu/UI/Scene.

Cấu trúc thư mục chính (chi tiết xem `README.md`):

```text
Assets/
├── _Project/
│   ├── Animations/         Animator Controller, Animation Clip
│   ├── Art/                Sprite nhân vật, quái, tile, VFX, icon, font UI
│   ├── Audio/              Nhạc nền và hiệu ứng
│   ├── Editor/             Công cụ dựng dữ liệu, Prefab, UI, Scene, bot kiểm thử, build
│   │   └── Maps/           Bản đồ văn bản của 3 tầng
│   ├── Prefabs/            Prefab nhân vật, quái, vật phẩm, đạn, VFX, UI
│   ├── Scenes/             Bootstrap, MainMenu, Dungeon_01, Dungeon_02, Dungeon_Boss
│   ├── ScriptableObjects/  Dữ liệu vật phẩm, quái, nhân vật, sự kiện, pool, Leaderboard...
│   ├── Scripts/            Mã nguồn runtime (Core, Player, Enemy, Combat, Items, Inventory, Managers, SaveSystem, Scoring, UI)
│   ├── Settings/           Input Actions, vật liệu không ma sát của nhân vật
│   ├── Tests/EditMode/     Unit test
│   └── Tilemaps/           Tilemap và tile asset
├── Settings/               URP, Build Profiles
└── TextMesh Pro/           Tài nguyên TextMesh Pro
Packages/                   Gói phụ thuộc Unity
ProjectSettings/            Thiết lập project
README.md, CREDITS.md, HANDOFF.md
```

- Luồng Scene: `Bootstrap` (giữ `GameManager`, `SaveManager`, nhân vật xuyên màn) → nạp chồng `MainMenu` → `Dungeon_01` → `Dungeon_02` → `Dungeon_Boss` → Victory/Game Over. Khi chạy trong Editor từ Scene khác, `BootstrapLoader` tự nạp thêm `Bootstrap`.
- Hình ảnh pixel và âm thanh do nhóm tự tạo bằng script cho dự án, không lấy từ nguồn ngoài; font **Liberation Sans** theo giấy phép SIL OFL.

---

## 4. Hướng dẫn chạy, build và kiểm thử

### 4.1 Mở và chạy trong Unity

1. Cài **Unity 6000.6.12f1** (Unity Hub), kèm module **Android Build Support** nếu build Android.
2. Mở thư mục dự án vừa clone về (các ví dụ dưới đây dùng `%USERPROFILE%\DungeonAdventure`).
3. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi bấm **Play**. Có thể bấm Play từ `MainMenu` hoặc Scene tầng bất kỳ; `BootstrapLoader` sẽ tự nạp `Bootstrap`.
4. Unit test: **Window → General → Test Runner → EditMode → Run All**.

### 4.2 Menu công cụ trong Unity Editor

Trên thanh menu **Dungeon Adventure**:

| Lệnh menu | Chức năng | Kết quả |
| --- | --- | --- |
| **Build Windows** | Build bản Windows 64-bit | `Builds/Windows/DungeonAdventure.exe`, log `Logs/DungeonAdventure/build-windows.txt` |
| **Build Android APK** | Build APK Android ARM64 | `Builds/Android/DungeonAdventure.apk`, log `Logs/DungeonAdventure/build-android.txt` |
| **Rebuild all content** | Dựng lại Layer, Font, Animation, dữ liệu, Prefab, UI, Scene từ code | `Logs/DungeonAdventure/build-content.txt` |
| **Rebuild player, HUD and main menu** | Chỉ dựng lại dữ liệu, nhân vật, giao diện và menu chính | `Logs/DungeonAdventure/build-player.txt` |
| **Rebuild boss and floors** | Dựng lại dữ liệu, Boss và cả ba tầng sau khi sửa bản đồ, độ khó hoặc đồ trong rương | `Logs/DungeonAdventure/build-floors.txt` |
| **Test → Unit tests and full playthrough** | Chạy unit test EditMode + bot gamepad ảo chơi từ menu tới khi thắng, mở bảng xếp hạng và kiểm tra kỷ lục/thứ hạng | `Logs/DungeonAdventure/playthrough.txt` + ảnh chụp |
| **Test → Wall collisions** | Kiểm tra va chạm tường/vật cản ở 3 màn và quái bắn đạn vào tường | `Logs/DungeonAdventure/walls.txt` |
| **Test → Touch controls** | Chạm thử joystick và mọi nút cảm ứng ở tỉ lệ 20:9, kiểm tra bố cục ở 20:9 và 4:3 | `Logs/DungeonAdventure/touch.txt` |
| **Test → Weapons and potions** | Thử kiếm, cung, kỹ năng, đi chéo, mana tự hồi, rương Kiếm sắt, thuốc, lưu game và chơi lại | `Logs/DungeonAdventure/weapons.txt` + ảnh chụp |
| **Test → Boss fight** | Thử chiêu Đá rơi rồi đánh Boss chỉ bằng cung | `Logs/DungeonAdventure/boss.txt` + ảnh chụp |
| **Test → Delete save file** | Xóa file lưu và bảng xếp hạng hiện tại | – |

> **Lưu ý:** **Rebuild all content** ghi đè mọi chỉnh sửa tay trong Prefab, ScriptableObject và Scene do công cụ đang quản lý. Nếu sửa trực tiếp trong Unity, đừng chạy lệnh này trừ khi muốn dựng lại toàn bộ từ code.

### 4.3 Cài APK Android

- Yêu cầu Android 8.0 trở lên, máy 64-bit (ARM64).
- Cài đè bằng ADB:

```bash
adb install -r Builds/Android/DungeonAdventure.apk
```

- Trên BlueStacks có thể dùng `HD-Adb.exe` (xem mục 6) hoặc kéo thả APK vào cửa sổ giả lập.

### 4.4 Kết quả kiểm thử nằm ở đâu

Mỗi công cụ ghi kết quả vào `Logs/DungeonAdventure/`: `playthrough.txt`, `walls.txt`, `touch.txt`, `weapons.txt`, `boss.txt` và `build-*.txt`, kèm ảnh chụp từng tình huống. Dòng cuối `DONE` cho biết đã chạy xong; dòng `FAILED` là mục không đạt.

`Logs/` và `Builds/` không được đưa lên Git; chỉ nằm trên máy phát triển.

### 4.5 104 unit test EditMode

Nằm trong `Assets/_Project/Tests/EditMode/`:

- `CombatTests`: công thức sát thương, chết một lần, hồi máu tối đa, máu ảo hấp thụ sát thương trước máu thật, nạp máu ảo khi mặc giáp, di chuyển 8 hướng và nhìn 4 hướng, mana tự hồi.
- `ProgressionTests`: kinh nghiệm lên cấp, chỉ số theo cấp, giới hạn cấp tối đa, giá nâng cấp, trang bị thay thế món cũ, tự mặc từ túi, xếp chồng túi đồ, chỉ số với Kiếm sắt + Giáp da (+12 tấn công, +2 phòng thủ, +40 máu tối đa, +30 máu ảo), cung và kiếm không cộng sát thương cho nhau, Cung sắt yếu hơn kiếm và thay Cung gỗ đúng cách.
- `DungeonBalanceTests`: hệ số quái từng tầng, số nhát hạ quái và máu mất ở Tầng 2, rương Tầng 1 và Tầng 2, mã lưu không trùng.
- `BossTests`: chỉ số Boss, tỉ lệ chọn chiêu, chỗ đá rơi và luôn có đường né ở mọi ô của tầng Boss.
- `SaveTests`: lưu rồi đọc lại giữ nguyên tiến trình, file hỏng bị từ chối an toàn, file không tồn tại trả về thất bại, bản lưu cũ không có `runId` vẫn đọc được, `runId` được giữ nguyên sau khi lưu/đọc, bản lưu nhớ vũ khí đang chọn, chơi lại có ít nhất 50% máu.
- `LeaderboardTests`: công thức điểm khi thắng/thua, giới hạn thưởng thời gian, đếm trang bị đang mặc, sắp xếp top 10, hòa điểm ưu tiên thắng/thời gian/ngày, ghi đè cùng `runId` chỉ khi tốt hơn, nhận diện kỷ lục mới, định dạng số/thời gian, đọc/ghi `leaderboard.json` và từ chối file hỏng/thiếu `entries`.
- `EventChannelTests`: phát sự kiện, hủy đăng ký, không có listener không lỗi.
- `PathfinderTests`: tìm đường vòng qua tường với đường đi ngắn nhất, ô bị chặn trả về thất bại.
- `ProjectSetupTests`: Input Actions có binding bàn phím + gamepad, phím không trùng nhau và đúng thiết kế (1, 2, K, L, Q), mũi tên của người chơi chỉ trúng quái và tường, ba màn còn liên kết đúng Prefab nhân vật, tường có collider ở mọi ô, danh sách Scene build bắt đầu bằng `Bootstrap` và có đủ các Scene nội dung.

> Khi bot chạy kiểm thử, `SaveFileGuard` cất tạm `save.json` và `leaderboard.json` của người chơi rồi trả lại sau khi chạy xong (không xóa nhầm dữ liệu thật).

---

## 5. Vị trí dữ liệu và cấu hình người chơi

| Dữ liệu | Windows / Editor | Android (theo đường dẫn trên BlueStacks) |
| --- | --- | --- |
| Bản lưu tiến trình | `%USERPROFILE%\AppData\LocalLow\bachnguyenkhac\Dungeon Adventure\save.json` | `/storage/emulated/0/Android/data/com.bachnguyenkhac.dungeonadventure/files/save.json` |
| Bảng xếp hạng / kỷ lục | `%USERPROFILE%\AppData\LocalLow\bachnguyenkhac\Dungeon Adventure\leaderboard.json` | `/storage/emulated/0/Android/data/com.bachnguyenkhac.dungeonadventure/files/leaderboard.json` |
| Tên người chơi | `PlayerPrefs` khóa `leaderboard.playerName` (Windows: registry `HKCU\Software\bachnguyenkhac\Dungeon Adventure`) | `PlayerPrefs` trong `/data/data/com.bachnguyenkhac.dungeonadventure/shared_prefs/` |
| Âm lượng | `PlayerPrefs` khóa `audio.music`, `audio.sfx` | tương tự |

- Xóa dữ liệu test: dùng menu **Test → Delete save file** trong Editor (xóa cả `save.json` và `leaderboard.json`), hoặc xóa thủ công hai file trong thư mục dữ liệu ứng dụng.
- Trên BlueStacks, `pm clear com.bachnguyenkhac.dungeonadventure` sẽ xóa **cả** `PlayerPrefs` (tên người chơi, âm lượng) và toàn bộ dữ liệu app; chỉ dùng khi chủ đích và nên sao lưu trước.

---

## 6. Cách kiểm chứng trên giả lập Android (BlueStacks)

Môi trường đã dùng để kiểm chứng:

- Giả lập **BlueStacks Rvc64** (Android 64-bit), độ phân giải 1600×900.
- Đường dẫn cài đặt BlueStacks: `C:\Program Files\BlueStacks_nxt\`.

### Khởi động giả lập và ADB

```powershell
# Giữ tiến trình BlueStacks chạy nền (không để shell kết thúc làm tắt HD-Player)
Start-Process -FilePath "C:\Program Files\BlueStacks_nxt\HD-Player.exe" -ArgumentList "--instance","Rvc64"

# Dùng HD-Adb.exe của BlueStacks để tránh lệch phiên bản với adb của Unity (HD-Adb v41, adb Unity v36)
$hadb = "C:\Program Files\BlueStacks_nxt\HD-Adb.exe"
& $hadb connect 127.0.0.1:5555
& $hadb devices
# Kỳ vọng: 127.0.0.1:5555   device
```

- Chờ `sys.boot_completed = 1` rồi mới thao tác:

```powershell
& $hadb -s 127.0.0.1:5555 shell getprop sys.boot_completed
& $hadb -s 127.0.0.1:5555 shell wm size
```

### Cài đặt và chạy ứng dụng

```powershell
$d = "127.0.0.1:5555"
$pkg = "com.bachnguyenkhac.dungeonadventure"
$dir = "/storage/emulated/0/Android/data/com.bachnguyenkhac.dungeonadventure/files"

# Sao lưu dữ liệu người chơi trước khi test
& $hadb -s $d shell "ls -la $dir"
& $hadb -s $d pull "$dir/save.json" ".\backup\save.json"

# Cài đè APK mới
& $hadb -s $d install -r "$env:USERPROFILE\DungeonAdventure\Builds\Android\DungeonAdventure.apk"

# Khởi động lại app
& $hadb -s $d shell am force-stop $pkg
& $hadb -s $d shell monkey -p $pkg -c android.intent.category.LAUNCHER 1
```

### Thao tác và chụp màn hình

```powershell
# Chụp màn hình
& $hadb -s $d shell "screencap -p /sdcard/da-menu.png"
& $hadb -s $d pull /sdcard/da-menu.png ".\da-menu.png"

# Chạm / vuốt / nhập text (tọa độ theo màn 1600×900)
& $hadb -s $d shell input tap 800 538
& $hadb -s $d shell input swipe 192 716 310 716 2500
& $hadb -s $d shell "input keyevent 123; for i in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16; do input keyevent 67; done; input text Android"

# Đọc dữ liệu game
& $hadb -s $d shell "ls -la $dir; cat $dir/leaderboard.json"
```

### Lưu ý khi test Android

- Luôn **sao lưu `save.json` (và `leaderboard.json` nếu có)** trước khi cài/test; khôi phục lại sau khi test xong.
- Khi thay file thủ công: `am force-stop` app trước, dùng `cat /sdcard/... > $dir/save.json` (không dùng `run-as` vì bản release không debuggable), rồi mới khởi động lại app.
- Có thể dùng `adb logcat` lọc `Unity`, `AndroidRuntime`, `FATAL EXCEPTION`, `com.bachnguyenkhac.dungeonadventure` để kiểm tra lỗi.
- Khi dùng phiên bản ADB của Unity (`platform-tools\adb.exe`) có thể bị xung đột server với HD-Adb; ưu tiên `HD-Adb.exe` khi làm việc với BlueStacks.
- Nếu khởi động `HD-Player.exe` từ shell thường, tiến trình có thể bị dọn khi shell kết thúc; nên chạy trong nền/giữ shell mở cho tới khi giả lập boot xong.

---

## 7. Tồn đọng, giới hạn và lưu ý kỹ thuật

### 7.1 Giới hạn hiện tại

- Các mục chưa kiểm chứng trên Android: xem mục 2.
- Lưỡi kiếm trong hoạt ảnh tấn công được vẽ sẵn màu bạc, nên khi cầm kiếm gỗ chỉ vệt chém và biểu tượng là khác.
- Bảng xếp hạng chỉ mở được từ menu chính, chưa có nút trong màn tạm dừng.
- Chưa tự động lưu khi tạm dừng; chỉ lưu khi vào tầng mới hoặc dùng tinh thể lưu.

### 7.2 Các lỗi từng ghi nhận

| Vấn đề | Tình trạng |
| --- | --- |
| `NullReferenceException` trong `EnemyController` khi quái đã bị dọn | Không gặp lại trong các lượt bot gần nhất |
| Toast hiện trùng nhau | Đã bỏ qua thông báo trùng với dòng đang hiện (`ToastView`) |
| Bấm đánh khi chưa hồi chiêu thì lệnh bị bỏ, không để dành | Còn nguyên: `PlayerCombat.Update()` không lưu lệnh chờ |
| `GameManager.ContinueGame()` không kiểm tra tên Scene trong bản lưu | Còn nguyên: bản lưu bị sửa tay trỏ tới Scene không tồn tại sẽ lỗi |

### 7.3 Lưu ý kỹ thuật khi tiếp tục phát triển

- **Không sửa tay nội dung được sinh tự động** nếu vẫn muốn dùng **Rebuild all content**; công cụ sẽ ghi đè.
- **Sửa bản đồ**: sửa file văn bản trong `Assets/_Project/Editor/Maps/` rồi chạy **Rebuild boss and floors**. Ý nghĩa từng ký tự ghi ở đầu `SceneBuilder.cs`. Mỗi tầng phải có đủ chìa cho số cửa, và chìa phải lấy được trước khi qua cửa.
- **Sửa cân bằng**: chỉ số gốc của nhân vật nằm trong `PlayerConfig`; hệ số quái và đồ trong rương từng tầng nằm trong bảng `Levels` của `SceneBuilder.cs`.
- **Font**: `FontBuilder.Build` chỉ tạo lại `Assets/_Project/Art/UI/GameFont.asset` khi file này chưa tồn tại. Nếu sửa bộ ký tự trong `FontBuilder.cs`, cần xóa `GameFont.asset` (giữ lại `.meta` để giữ GUID) rồi chạy **Rebuild all content**.
- **TMP Settings**: khi mở Unity, `Assets/TextMesh Pro/Resources/TMP Settings.asset` có thể bị Unity tự đổi `m_defaultSpriteAsset` thành `{fileID: 0}`. Đợt trước đã revert thay đổi này; luôn xem `git diff` trước khi commit để tránh đưa thay đổi ngoài ý muốn.
- Các file `.asset`, `.unity`, `.prefab` của Unity có thể sinh cảnh báo *trailing whitespace* khi chạy `git diff --check`; đây là định dạng YAML bình thường, không phải lỗi cú pháp.
- Không commit `Builds/`, `Logs/`, `Assets/Settings/Build Profiles/`, `Assets/Settings/Build Profiles.meta` và các file tạm trong `Temp/`.
- Khi Unity Editor đang mở: lưu Scene trước khi đóng. Log của Editor nằm tại `Logs/Editor.log`.
- Chỉ một công cụ kiểm thử chạy được mỗi lần. Đừng sửa file trong `Assets/` khi bot đang chơi.

---

## 8. Việc tiếp theo đề xuất

- [ ] Cài APK lên một điện thoại Android thật, chơi từ đầu tới khi thắng Boss, tắt mở lại app và kiểm tra kỷ lục vẫn còn.
- [ ] (Tùy chọn) Vẽ thêm bộ hoạt ảnh tấn công cho kiếm gỗ.
- [ ] (Tùy chọn) Thêm nút **Bảng xếp hạng** trong màn tạm dừng (`PauseView`).
- [ ] (Tùy chọn) Xử lý hai vấn đề còn nguyên ở mục 7.2.
- [ ] Mỗi lần đổi hành vi game: cập nhật `README.md` và `HANDOFF.md`, chạy lại đủ 104 test.

---

## 9. Liên hệ / tham khảo

- Mô tả chi tiết gameplay, cân bằng số liệu, điều khiển, kiến trúc và hướng dẫn build: **`README.md`**.
- Nguồn gốc hình ảnh, âm thanh, font: **`CREDITS.md`**.
- Nhóm thực hiện: 3 thành viên lớp 23IT5 (xem bảng ở đầu `README.md`).
