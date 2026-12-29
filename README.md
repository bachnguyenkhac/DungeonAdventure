# Dungeon Adventure

Game 2D top-down dungeon crawler làm bằng **Unity 6 (6000.6.12f1)** và **C#**, chạy trên **Windows** và **Android**. Đây là bài tập lớn cuối kì của nhóm.

## Thông tin nhóm

| Thành viên | Mã số sinh viên |
| --- | --- |
| Trần Vinh Trí | BIT230407 |
| Bùi Việt Anh | BIT230496 |
| Nguyễn Khắc Tuấn Bách | BIT230047 |

- **Lớp:** 23IT5

## Giới thiệu

Người chơi nhập vai một mạo hiểm giả đi xuống ba tầng hầm ngục, chiến đấu với quái vật, mở rương lấy trang bị, nâng cấp sức mạnh bằng vàng rồi đánh bại Boss **Chúa Ngục** ở tầng cuối để giành chiến thắng.

Game được xây dựng hoàn toàn bằng code: dữ liệu cân bằng, Prefab, giao diện, Scene, hình ảnh pixel và âm thanh đều được tạo bằng công cụ trong dự án.

## Tính năng nổi bật

- **3 tầng hầm ngục** với địa hình riêng, 5 Scene (`Bootstrap`, `MainMenu`, `Dungeon_01`, `Dungeon_02`, `Dungeon_Boss`).
- **4 loại quái thường** (Slime, Goblin, Skeleton, Mage) và **Boss Chúa Ngục 2 giai đoạn**.
- **Chiến đấu real-time**: chém kiếm hoặc bắn cung (đổi nhanh bằng phím 1, 2), kỹ năng riêng cho từng vũ khí (Chém xoáy, Loạt tên), đẩy lùi, bất tử ngắn sau khi trúng đòn, hiệu ứng trúng đòn và số sát thương bay lên.
- **Lên cấp và học kỹ năng**: kinh nghiệm từ quái, tối đa cấp 10.
- **Trang bị và túi đồ**: 20 ô đồ, 4 ô trang bị (Kiếm, Cung, Giáp, Trang sức), tự động mặc trang bị khi nhặt.
- **Máu ảo**: thanh khiên riêng do Giáp da tạo ra, hấp thụ sát thương trước khi trừ máu thật.
- **Nâng cấp ở bàn thờ**: mua thêm máu, tấn công, phòng thủ bằng vàng; giá tăng dần.
- **Khám phá hầm ngục**: rương báu, chìa khóa, cửa khóa, bẫy gai, bẫy tên, tinh thể lưu game, cổng qua tầng.
- **Giao diện đầy đủ**: HUD, menu chính, cài đặt, tạm dừng, túi đồ, bàn thờ nâng cấp, thua cuộc, chiến thắng, thông báo (toast).
- **Hỗ trợ Windows và Android**: bàn phím + chuột, gamepad, và bộ điều khiển cảm ứng (joystick ảo, nút bấm trên màn hình) có tự canh Safe Area.
- **Lưu tiến trình** vào file JSON, tự động lưu khi vào tầng mới, lưu thủ công tại tinh thể lưu; **lưu cài đặt** bằng `PlayerPrefs`.
- **Điểm số, kỷ lục và bảng xếp hạng**: mỗi lượt chơi được tính điểm theo cấp độ, vàng, nâng cấp, trang bị, thưởng hạ Boss và thưởng thời gian; lưu **top 10** vào `leaderboard.json`; hiển thị kỷ lục trên HUD/menu chính và bảng xếp hạng kèm ô đổi tên người chơi.

## Điều khiển

| Hành động | Bàn phím / chuột | Gamepad | Trên màn hình cảm ứng |
| --- | --- | --- | --- |
| Di chuyển 8 hướng (giữ hai phím để đi chéo) | W A S D, phím mũi tên | Cần trái | Joystick ảo bên trái |
| Tấn công bằng vũ khí đang chọn | J, chuột trái | Nút West (X) | Nút đánh (hình vũ khí đang chọn) |
| Chọn kiếm | 1 | D-pad trái | Nút kiếm |
| Chọn cung | 2 | D-pad phải | Nút cung |
| Kỹ năng của vũ khí đang cầm (tốn 15 mana) | Q | Nút North (Y) | Nút kỹ năng |
| Dùng thuốc hồi máu | K | LB | Nút bình máu |
| Dùng thuốc hồi mana | L | RB | Nút bình mana |
| Tương tác (rương, cửa, bàn thờ, tinh thể lưu…) | E | Nút South (A) | Nút tương tác |
| Mở / đóng túi đồ | I, Tab | Select | Nút túi đồ |
| Tạm dừng / tiếp tục | Esc | Start | Nút tạm dừng |

Trong túi đồ và bàn thờ, chọn vật phẩm / nút nâng cấp bằng chuột hoặc chạm trực tiếp. Khi ứng dụng mất tiêu điểm trên điện thoại, game tự tạm dừng.

## Luồng game

```
Bootstrap (giữ GameManager, SaveManager, nhân vật xuyên màn)
   └── MainMenu
         ├── Chơi mới  ──────────────► Dungeon_01 (Tầng 1)
         └── Tiếp tục (nếu có bản lưu)      │
                                            ▼
                                      Dungeon_02 (Tầng 2)
                                            │
                                            ▼
                                      Dungeon_Boss (Tầng 3) ── hạ Chúa Ngục ──► Victory
                                                                                   (xóa bản lưu)
Player chết ──► Game Over ──► Thử lại (từ bản lưu gần nhất) hoặc về Main Menu
```

- Khi thắng Boss hoặc thua cuộc, điểm của lượt chơi được ghi vào bảng xếp hạng trước khi hiện màn hình kết quả. Thắng thì bản lưu bị xóa; thua thì giữ bản lưu để **Thử lại** hoặc **Tiếp tục**.
- Menu chính có thêm **Bảng xếp hạng** và dòng **Kỷ lục** (điểm cao nhất hiện có); HUD trong màn chơi cũng hiện kỷ lục hiện tại.

## Hướng dẫn chạy và build

### 1. Mở project trong Unity

1. Cài **Unity 6000.6.12f1** qua Unity Hub, kèm module **Android Build Support** (nếu cần build Android).
2. Trong Unity Hub chọn **Add → Add project from disk**, trỏ tới thư mục dự án.
3. Mở Scene `Assets/_Project/Scenes/Bootstrap.unity` rồi bấm **Play**. Cũng có thể bấm Play từ `MainMenu` hoặc bất kỳ tầng nào: khi chạy trong Editor, `BootstrapLoader` sẽ tự nạp thêm Scene `Bootstrap` để các Manager luôn có mặt.
4. Unit test nằm ở `Window → General → Test Runner → EditMode → Run All`.

### 2. Build bản chạy

Dùng menu **Dungeon Adventure** trên thanh menu của Unity Editor:

| Lệnh menu | Kết quả |
| --- | --- |
| **Dungeon Adventure → Build Windows** | `Builds/Windows/DungeonAdventure.exe` (Windows 64-bit) |
| **Dungeon Adventure → Build Android APK** | `Builds/Android/DungeonAdventure.apk` (Android, ARM64) |
| **Dungeon Adventure → Rebuild all content** | Dựng lại Layer, Font, Animation, dữ liệu, Prefab, UI, Scene từ code |

Kết quả build được ghi vào `Logs/DungeonAdventure/build-windows.txt` và `build-android.txt`. Thư mục `Builds/` và `Logs/` không đưa lên Git.

### 3. Cài bản Android

- File `Builds/Android/DungeonAdventure.apk` cần **Android 8.0 trở lên**, máy **64-bit (ARM64)**.
- Cài bằng cách chép APK vào máy (hoặc kéo thả vào cửa sổ trình giả lập BlueStacks/LDPlayer…), hoặc dùng lệnh:
  ```bash
  adb install -r Builds/Android/DungeonAdventure.apk
  ```
- Game chạy ở chế độ xoay ngang (landscape) và hiển thị bộ điều khiển cảm ứng khi chơi trên thiết bị di động.

## Hệ thống gameplay

### Chỉ số nhân vật

Chỉ số gốc nằm trong `Assets/_Project/ScriptableObjects/Player/PlayerConfig.asset`:

| Chỉ số | Giá trị gốc | Tăng theo cấp / nâng cấp |
| --- | --- | --- |
| Máu tối đa | 100 | +10 mỗi cấp, +10 mỗi lần nâng cấp ở bàn thờ, cộng thêm từ trang bị |
| Mana tối đa | 50 | Cố định (tự hồi 1 mana mỗi giây, hồi đầy khi lên cấp, uống thuốc mana) |
| Tấn công | 12 | +2 mỗi cấp, +2 mỗi lần nâng cấp, cộng thêm từ trang bị |
| Phòng thủ | 2 | +1 mỗi 2 cấp, +1 mỗi lần nâng cấp, cộng thêm từ trang bị |
| Tốc độ di chuyển | 4 (đi chéo cũng vậy) | – |
| Cấp tối đa | 10 | Kinh nghiệm cần để lên cấp: `cấp hiện tại × 50` |

**Công thức chiến đấu**

- Sát thương nhận vào = `max(1, tấn công − phòng thủ)`.
- **Kiếm**: hồi chiêu 0,45 giây, tầm với 0,85, có thời gian lấy đòn 0,08 giây, đẩy lùi 5. Kiếm gỗ để lại vệt chém nâu có dăm gỗ, Kiếm sắt để lại vệt trắng.
- **Cung**: hồi chiêu 0,7 giây, giương cung 0,15 giây, tầm khoảng 9 ô, không giới hạn số tên. Tên bay theo 4 hướng nhân vật đang nhìn, trúng quái đầu tiên và không xuyên tường. Sát thương tính từ tấn công gốc cộng chỉ số của cây cung đang mặc, không hưởng +12 của Kiếm sắt. Có đủ Kiếm sắt và Cung sắt thì mỗi phát tên mạnh bằng một nhát chém, nhưng cung bắn chậm hơn nên sát thương theo thời gian bằng khoảng 64% kiếm.
- Hai vũ khí dùng chung thời gian hồi nên đổi liên tục không giúp đánh nhanh hơn.
- **Kỹ năng theo vũ khí đang cầm**: tốn 15 mana, hồi chiêu 4 giây, dùng chung cho cả hai nên đổi vũ khí không dùng được liền. Hình trên ô Q và nút cảm ứng đổi theo vũ khí.
  - **Chém xoáy** (kiếm): sát thương `150% tấn công` lên mọi quái trong bán kính 1,9, đẩy lùi mạnh hơn.
  - **Loạt tên** (cung gỗ hoặc cung sắt): bắn cùng lúc 3 mũi tên xòe ra 15 độ, quái trúng loạt tên chịu sát thương gấp 3 một phát bắn thường (mỗi con chỉ trúng một lần mỗi loạt).
- Sau khi trúng đòn, nhân vật có 0,6 giây bất tử ngắn để không bị trừ máu liên tục mỗi khung hình.
- **Máu ảo** hấp thụ sát thương trước: nếu máu ảo còn 30 và nhận 12 sát thương thì máu ảo còn 18, máu thật không đổi; khi máu ảo về 0 mới trừ máu thật.

### Trang bị và vật phẩm

| Vật phẩm | Loại | Hiệu ứng | Xếp chồng |
| --- | --- | --- | --- |
| Thuốc hồi máu | Tiêu hao | Hồi 40 máu | Tối đa 9 |
| Thuốc hồi mana | Tiêu hao | Hồi 25 mana | Tối đa 9 |
| Chìa khóa | Chìa khóa | Mở một cửa khóa rồi biến mất | Tối đa 9 |
| Kiếm sắt | Kiếm | **+12 tấn công** | 1 |
| Cung gỗ | Cung | **+6 tấn công khi bắn**; có sẵn từ đầu game | 1 |
| Cung sắt | Cung | **+12 tấn công khi bắn**; nằm cùng rương với Kiếm sắt ở Tầng 1 | 1 |
| Giáp da | Giáp | **+2 phòng thủ, +40 máu tối đa, +30 máu ảo** | 1 |
| Nhẫn sinh lực | Trang sức | **+20 máu tối đa** | 1 |

- **Tự động mặc khi nhặt**: khi mở rương hoặc nhặt trang bị rơi dưới sàn, món đó được mặc ngay vào ô tương ứng; món cũ cùng ô (nếu có) tự động cất lại vào túi.
- **Máu ảo**: chỉ số cộng thêm từ trang bị (Giáp da cho 30). Máu ảo được nạp đầy khi vào tầng mới hoặc khi vừa mặc trang bị tạo máu ảo; không hiển thị thanh máu ảo khi chỉ số này bằng 0; không lưu vào file save (mỗi tầng vào lại được nạp đầy).
- Túi đồ có 20 ô. Thêm đồ theo kiểu "được tất cả hoặc không thêm gì": nếu không đủ chỗ, vật phẩm không bị mất.
- Trang bị có thể thay đổi trong túi đồ: chọn trang bị đang có trong túi rồi bấm **Dùng** để mặc; món đang mặc ở ô đó được trả lại túi.

### Quái và Boss

| Quái | Máu | Tấn công | Phòng thủ | Tốc độ | Kinh nghiệm | Vàng | Rơi đồ |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Slime | 30 | 6 | 0 | 1,5 | 10 | 5 | Thuốc hồi máu (5%) |
| Goblin | 35 | 8 | 0 | 3,5 | 15 | 12 | Thuốc hồi máu (8%) |
| Skeleton | 50 | 10 | 2 | 2,2 | 20 | 10 | Thuốc hồi máu (10%) |
| Mage | 40 | 12 | 0 | 2,0 | 25 | 15 | Thuốc hồi mana (20%) |
| Chúa Ngục (Boss) | 900 | 30 | 4 | 2,5 | 200 | 100 | – |

Bảng trên là chỉ số gốc. Quái thường mạnh dần theo tầng, vàng và kinh nghiệm giữ nguyên; Boss dùng thẳng chỉ số gốc:

| Tầng | Máu quái | Sức đánh quái |
| --- | --- | --- |
| Tầng 1 | ×1 | ×1 |
| Tầng 2 | ×1,4 | ×1,5 |
| Tầng 3 (kể cả Slime do Boss gọi) | ×1,7 | ×2 |

- Quái dùng máy trạng thái **Idle → Patrol → Chase → Attack → Hurt → Death**, tìm đường bằng A* trên lưới ô của từng tầng, có tầm phát hiện và tầm đánh riêng. Slime/Goblin/Skeleton đánh cận chiến, Mage bắn cầu lửa, quái rơi vàng và vật phẩm theo tỉ lệ.
- **Boss Chúa Ngục** có các chiêu: đập đất diện rộng (hiện vòng cảnh báo), lao tới (hiện vạch cảnh báo), **Đá rơi** (tối đa 5 vòng đỏ quanh người chơi, 0,9 giây sau đá rơi xuống; dùng nhiều hơn khi người chơi đứng xa) và khi **máu còn ≤ 50%** thì **nổi giận**: tăng tốc 1,2 lần, hồi chiêu nhanh hơn, thả đá nhiều hơn, gọi thêm 2 quái nhỏ và có thể bắn 12 đạn tỏa tròn. Boss miễn nhiễm hiệu ứng choáng và thanh máu Boss hiện trên HUD khi xuất hiện.

### Các tầng hầm ngục

| Tầng | Scene | Nội dung chính |
| --- | --- | --- |
| Tầng 1 – Lối vào hầm ngục | `Dungeon_01` | Rương **Kiếm sắt + Cung sắt**, rương Thuốc hồi máu ×2, chìa khóa, cửa khóa, bẫy gai, tinh thể lưu, cổng sang Tầng 2 |
| Tầng 2 – Hành lang cạm bẫy | `Dungeon_02` | Rương **Giáp da**, rương **Nhẫn sinh lực + Thuốc hồi mana**, bàn thờ nâng cấp, 2 tinh thể lưu, bẫy gai, bẫy tên, chìa khóa, cửa khóa, cổng sang Tầng 3 |
| Tầng 3 – Sảnh Chúa Ngục | `Dungeon_Boss` | Tinh thể lưu, rương Thuốc hồi máu ×2 + Thuốc hồi mana, Boss **Chúa Ngục**; hạ Boss để thắng |

Bản đồ từng tầng được lưu dưới dạng văn bản trong `Assets/_Project/Editor/Maps/` và được `SceneBuilder` dựng thành Scene, Tilemap, Collider, quái, vật phẩm. Mỗi tầng một hình dạng: Tầng 1 hình chữ thập quanh một sảnh tròn, Tầng 2 là ba hành lang nối nhau như rắn bò, tầng Boss là đấu trường tròn.

### Bàn thờ nâng cấp

Đứng gần bàn thờ và tương tác để mở bảng nâng cấp:

| Nâng cấp | Hiệu ứng | Giá |
| --- | --- | --- |
| Máu | +10 máu tối đa (máu hiện tại tăng theo) | `50 × (tổng số lần đã mua + 1)` vàng |
| Tấn công | +2 tấn công | `50 × (tổng số lần đã mua + 1)` vàng |
| Phòng thủ | +1 phòng thủ | `50 × (tổng số lần đã mua + 1)` vàng |

Không đủ vàng thì nút tương ứng bị khóa; giá của mọi loại nâng cấp cùng tăng sau mỗi lần mua.

### Rương, chìa khóa, bẫy và lưu game

- **Rương** chỉ mở được một lần (trạng thái được ghi vào `completedObjects` nên mở lại game vẫn giữ nguyên). Nếu túi đầy, vật phẩm rơi xuống sàn cạnh rương thay vì mất.
- **Cửa khóa** cần chìa khóa trong túi; mở cửa sẽ tiêu một chìa.
- **Bẫy gai** trồi lên theo chu kỳ, có khung hình báo trước rồi mới gây sát thương (12); **bẫy tên** bắn tên bay ngang qua hành lang khi nhân vật ở gần (12 sát thương, mỗi 2,2 giây).
- **Tinh thể lưu**: tương tác để lưu game và đặt điểm hồi sinh tại chỗ. Khi quay lại bằng **Tiếp tục**, nhân vật xuất hiện tại tinh thể đã lưu gần nhất.
- **Chơi lại** sau khi gục ngã cho ít nhất 50% máu tối đa, để bản lưu lúc gần chết không bị kẹt. **Tiếp tục** từ menu giữ nguyên máu đã lưu.
- **Tự động lưu** khi bắt đầu vào mỗi tầng mới. **Chiến thắng** sẽ xóa file lưu để lần sau bắt đầu lại từ đầu.

## Lưu game và cài đặt

### File lưu tiến trình

- Đường dẫn: `Application.persistentDataPath/save.json` (trên Windows: `%USERPROFILE%\AppData\LocalLow\...`; trên Android: thư mục dữ liệu riêng của ứng dụng).
- Ghi/đọc bằng `JsonUtility`, kiểm tra lỗi an toàn: file hỏng hoặc thiếu thì bỏ qua, không làm treo game.
- Nội dung chính: phiên bản, mã lượt chơi (`runId`), Scene hiện tại, điểm hồi sinh, thời gian chơi, cấp, kinh nghiệm, máu, mana, vàng, số lần nâng cấp máu/tấn công/phòng thủ, danh sách vật phẩm trong túi (theo `id` và số lượng), danh sách trang bị đang mặc, vũ khí đang chọn, danh sách đối tượng đã hoàn thành (rương đã mở, cửa đã mở…).
- Bản lưu cũ chưa có `runId` vẫn đọc được bình thường; khi nạp, game tự sinh mã lượt mới cho lần chơi đó. Bản lưu đã có Kiếm sắt nhưng chưa có Cung sắt thì được tặng Cung sắt khi nạp. Bản lưu cũ chưa có cung cũng đọc được: game tự thêm Cung gỗ và chọn kiếm.
- Bấm **Chơi mới** khi đang có bản lưu thì game hỏi lại trước khi ghi đè.

Ví dụ rút gọn:

```json
{
  "version": 1,
  "runId": "9f2c1a7d4b8e4c6fa1d2e3f4a5b6c7d8",
  "scene": "Dungeon_02",
  "spawnPoint": "",
  "level": 3,
  "experience": 20,
  "health": 120,
  "mana": 50,
  "gold": 126,
  "healthUpgrades": 0,
  "attackUpgrades": 0,
  "defenseUpgrades": 0,
  "inventory": [{ "id": "health_potion", "count": 7 }],
  "equipment": ["iron_sword", "leather_armor"],
  "completedObjects": ["Dungeon_01/1_24_21"]
}
```

- Nút **Tiếp tục** ở menu chính và nút **Thử lại** ở màn hình Game Over chỉ bật khi có file lưu hợp lệ.
- Sau khi thắng Boss, file lưu bị xóa và nút Tiếp tục bị tắt.

### Cài đặt người chơi

- Âm lượng nhạc nền (mặc định 0,6) và âm lượng hiệu ứng (mặc định 0,8) lưu bằng `PlayerPrefs` với khóa `audio.music`, `audio.sfx`; có trong menu chính và bảng tạm dừng.
- Tùy chọn toàn màn hình chỉ hiển thị trên máy tính.
- Màn hình Chiến thắng hiển thị thống kê: thời gian chơi, cấp độ, vàng.

### Điểm số, kỷ lục và bảng xếp hạng

- **Công thức điểm** (tính khi lượt chơi kết thúc):
  `Điểm = Cấp × 200 + Vàng + Số lần nâng cấp × 150 + Số trang bị đang mặc × 100 + Thưởng hạ Boss + Thưởng thời gian`
  - **Cấp**: cấp độ nhân vật (tối đa 10).
  - **Vàng**: số vàng đang có khi kết thúc.
  - **Số lần nâng cấp**: tổng số lần đã mua ở bàn thờ (máu + tấn công + phòng thủ).
  - **Số trang bị đang mặc**: đếm các món trong 3 ô Kiếm / Giáp / Trang sức. Cung không tính vì ai cũng có sẵn.
  - **Thưởng hạ Boss**: `+5000` khi thắng; `0` khi thua.
  - **Thưởng thời gian** (chỉ khi thắng): `max(0, 1800 − thời gian chơi tính bằng giây)`; khi thua không có thưởng thời gian.
- **Bảng xếp hạng** lưu tối đa **10 thành tích** trong `Application.persistentDataPath/leaderboard.json`, sắp xếp điểm giảm dần. Hòa điểm thì ưu tiên lượt thắng, rồi thời gian chơi ngắn hơn, rồi lượt lập sớm hơn.
- **Mỗi lượt chơi (`runId`) chỉ chiếm một dòng**: chơi lại từ bản lưu sau khi chết rồi đạt điểm cao hơn sẽ thay dòng cũ; nếu thấp hơn thì giữ thành tích cũ.
- **Kỷ lục mới** khi lượt chơi đứng hạng 1 với điểm cao hơn kỷ lục trước đó.
- **Giao diện**:
  - Menu chính: hiện kỷ lục ở góc trên phải; nút **Bảng xếp hạng** mở bảng top 10 (Hạng, Người chơi, Điểm, Cấp, Thời gian, Kết quả, Ngày) và ô nhập tên người chơi. Tên được lưu bằng `PlayerPrefs` khóa `leaderboard.playerName`, mặc định **Mạo hiểm giả**, tối đa 16 ký tự.
  - Màn hình **Chiến thắng**: hiện điểm, cách tính điểm chi tiết, hạng hoặc thông báo kỷ lục mới, kèm thống kê thời gian/cấp/vàng.
  - Màn hình **Game Over**: hiện điểm, hạng hoặc kỷ lục mới.
  - **HUD**: hiện kỷ lục hiện tại dưới bộ đếm vàng/chìa khóa.
- File hỏng hoặc thiếu trường `entries` bị bỏ qua an toàn; ghi ra file tạm rồi thay thế để tránh hỏng khi bị ngắt giữa chừng.
- Các lớp xử lý nằm ở `Assets/_Project/Scripts/Scoring/`: `ScoreRules`, `ScoreBreakdown`, `ScoreEntry`, `Leaderboard`, `LeaderboardData`, `LeaderboardStorage`, `LeaderboardService`.

## Kiến trúc và cấu trúc dự án

### Cấu trúc thư mục

```
Assets/
├── _Project/
│   ├── Animations/         Animator Controller, Animation Clip cho Player, quái và Boss
│   ├── Art/                Sprite, nhân vật, quái, ô tile, VFX, icon
│   ├── Audio/              Nhạc nền và hiệu ứng âm thanh
│   ├── Editor/             Công cụ Editor: dựng dữ liệu, Prefab, UI, Scene, bot, build
│   │   └── Maps/           Bản đồ văn bản của 3 tầng hầm ngục
│   ├── Prefabs/            Prefab nhân vật, quái, vật phẩm, đạn, VFX, UI
│   ├── Scenes/             Bootstrap, MainMenu, Dungeon_01, Dungeon_02, Dungeon_Boss
│   ├── ScriptableObjects/  Dữ liệu: vật phẩm, quái, nhân vật, sự kiện, pool
│   ├── Scripts/            Mã nguồn runtime
│   ├── Settings/           Input Actions (DungeonInputActions.inputactions)
│   ├── Tests/EditMode/     Unit test
│   └── Tilemaps/           Tilemap và tile asset
├── Settings/               Cấu hình URP, Build Profiles
└── TextMesh Pro/           Tài nguyên TextMesh Pro
Packages/                   Gói phụ thuộc Unity
ProjectSettings/            Thiết lập project
README.md, CREDITS.md, HANDOFF.md
```

### Các thư mục mã nguồn (`Assets/_Project/Scripts`)

| Thư mục | Nội dung |
| --- | --- |
| `Core` | Các kênh sự kiện (`EventChannel`, `StringEventChannel`, `AudioClipEventChannel`, `GameStateEventChannel`…), `GameSettings`, `GameState`, `SceneNames`, `ComponentPool`, `PersistentId`, `SpriteLoop` |
| `Player` | `PlayerProfile`, `ProgressionRules`, `StatBlock`, `PlayerStats`, `PlayerCombat`, `PlayerBow`, `WeaponSlot`, `PlayerMovement`, `PlayerSkill`, `PlayerLevel`, `PlayerMana`, `ManaRegeneration`, `MoveDirection`, `PlayerInteractor`, `InputReader`, `PlayerAnimator`, `PlayerCharacter`, `PlayerConfig` |
| `Enemy` | `EnemyController`, `EnemyStateMachine` và các trạng thái `Idle/Patrol/Chase/Attack/Hurt/Death`, `EnemySensor`, `EnemyMovement`, `EnemyData`, `MeleeAttack`, `RangedAttack`, `BossController`, `BossMoves`, `RockfallAttack`, `RockfallPattern`, `EnemyStrength`, `NavigationGrid`, `GridPathfinder`, `LootDropper` |
| `Combat` | `Health`, `DamageCalculator`, `DamageInfo`, `MeleeHitbox`, `Projectile`, `ProjectilePool`, `EffectPool`, `DamagePopup`, `DamagePopupPool`, `HitFlash` |
| `Items` | `ItemData`, `ConsumableData`, `EquipmentData`, `ItemDatabase`, `ItemPickup`, `Chest`, `LockedDoor`, `SavePoint`, `UpgradeAltar`, `LevelExit`, `SpikeTrap`, `ArrowTrap` |
| `Inventory` | `Inventory`, `InventorySlot`, `EquipmentSlots`, `Wallet`, `ItemUser` |
| `Managers` | `GameManager` (luồng game, trạng thái, tạm dừng), `SceneLoader`, `AudioManager`, `CameraFollow`, `LevelController`, `MusicStarter`, `BootstrapLoader` |
| `SaveSystem` | `GameSession`, `PlayerProfile` được lưu/khôi phục qua `SaveData` (kèm `runId`), `JsonFileStorage`, `SaveManager` |
| `Scoring` | `ScoreRules`, `ScoreBreakdown`, `ScoreEntry`, `Leaderboard`, `LeaderboardData`, `LeaderboardStorage`, `LeaderboardService` |
| `UI` | `HudView`, `MainMenuView`, `SettingsView`, `PauseView`, `InventoryView`, `InventorySlotView`, `UpgradeView`, `GameOverView`, `VictoryView`, `LeaderboardView`, `LeaderboardRowView`, `ToastView`, `SelectedWeaponIcon`, `SkillIcon`, `TouchControls`, `SafeAreaFitter`, `UIManager`, `RaiseEventButton`, `ButtonSound` |

### Scene

| Scene | Vai trò |
| --- | --- |
| `Bootstrap` | Scene gốc luôn tồn tại: chứa `GameManager`, `SaveManager`, `AudioManager`, `SceneLoader`, nhân vật và các kênh sự kiện dùng chung |
| `MainMenu` | Menu chính (Chơi mới, Tiếp tục, Bảng xếp hạng, Cài đặt, Thoát) |
| `Dungeon_01` | Tầng 1 – Lối vào hầm ngục |
| `Dungeon_02` | Tầng 2 – Hành lang cạm bẫy |
| `Dungeon_Boss` | Tầng 3 – Sảnh Chúa Ngục |

Các Scene nội dung được nạp chồng (additive) lên `Bootstrap` và thay thế nhau khi chuyển màn. `Bootstrap` cũng nạp `MainMenu` khi khởi động.

### Kiến trúc mã nguồn

- **Kênh sự kiện bằng ScriptableObject**: các hệ thống không tham chiếu trực tiếp lẫn nhau mà phát/nhận qua `GameEventChannel`, `StringEventChannel`, `IntEventChannel`, `FloatEventChannel`, `AudioClipEventChannel`, `GameStateEventChannel`… Nhờ đó có thể thay UI, âm thanh hay logic mà không sửa nơi phát sự kiện.
- **Không dùng Singleton**: các dịch vụ dùng chung (`GameSession`, `GameSettings`, `PlayerConfig`, `InputReader`, `LeaderboardService`…) là ScriptableObject được gán qua Inspector; thành phần cảnh sống trong `Bootstrap`.
- **Tách logic thuần C# khỏi MonoBehaviour**: `PlayerProfile`, `Inventory`, `EquipmentSlots`, `Wallet`, `ProgressionRules`, `StatBlock`, `DamageCalculator`, `SaveData`, `GameSession`, `ScoreRules`, `Leaderboard`… xử lý bằng C# thuần nên viết unit test trực tiếp, không cần vào Play Mode.
- **Dữ liệu hướng cấu hình**: toàn bộ chỉ số cân bằng (vật phẩm, quái, nhân vật) nằm trong asset ScriptableObject ở `Assets/_Project/ScriptableObjects/`, dễ chỉnh sửa hoặc dựng lại từ code bằng `DataBuilder`.
- **Máy trạng thái cho quái**: mỗi trạng thái là một lớp riêng cài `IEnemyState`, chuyển trạng thái qua `EnemyStateMachine`.
- **Object Pool**: đạn, hiệu ứng, số sát thương dùng `ComponentPool` / `ProjectilePool` / `EffectPool` để tái sử dụng Prefab thay vì liên tục khởi tạo/hủy.
- **Tìm đường trên lưới**: `NavigationGrid` dựng từ Tilemap, `GridPathfinder` dùng thuật toán A*; quái bám đường và né tường/vật cản.
- **Camera**: `CameraFollow` bám nhân vật, giới hạn trong phạm vi tầng.
- **Sinh nội dung bằng code**: `ContentBuilder` và các Builder trong `Assets/_Project/Editor/` dựng lại toàn bộ dữ liệu/Prefab/Scene/UI từ code, giúp tái tạo project nhất quán.

## Các phần đã thực hiện theo đề bài

- **Sprites & Animations:** sprite renderer, sprite sheet pixel art và các clip hoạt ảnh cho Player, Slime, Goblin, Skeleton, Mage, Boss (đi, đánh, trúng đòn, chết…); Animator Controller có tham số và chuyển trạng thái; hiệu ứng VFX một lần và số sát thương bay lên.
- **UI:** HUD hiển thị máu, máu ảo, mana, thanh kinh nghiệm, cấp độ, vàng, chìa khóa, kỷ lục, vũ khí đang chọn, số lượng thuốc, thời gian hồi kỹ năng, thanh máu Boss, gợi ý tương tác và thông báo; menu chính, cài đặt, tạm dừng, túi đồ, bàn thờ nâng cấp, Game Over, Victory; bảng xếp hạng top 10 kèm ô đổi tên người chơi; bộ nút cảm ứng và `SafeAreaFitter`.
- **Prefabs:** Prefab cho nhân vật, 5 loại quái, đạn (Arrow, PlayerArrow, Fireball), vật phẩm và rương, bẫy, tinh thể lưu, bàn thờ, cổng ra, VFX và UI. Quái được sinh ra bằng `Instantiate` từ Prefab; đạn và hiệu ứng được tái sử dụng qua pool.
- **Lưu trữ:** `PlayerPrefs` lưu cài đặt âm thanh và tên người chơi; `SaveData` kết hợp `JsonUtility` và file `save.json` trong `Application.persistentDataPath` để lưu/tải tiến trình chơi; `leaderboard.json` lưu top 10 thành tích (điểm, tên, cấp, vàng, thời gian, kết quả, ngày).

## Kiểm thử và công cụ Editor

Trong menu **Dungeon Adventure** của Unity Editor:

| Lệnh menu | Chức năng | Kết quả |
| --- | --- | --- |
| **Test → Unit tests and full playthrough** | Chạy toàn bộ unit test EditMode, sau đó một bot dùng gamepad ảo chơi từ menu tới khi thắng, mở bảng xếp hạng và kiểm tra kỷ lục/thứ hạng | `Logs/DungeonAdventure/playthrough.txt` và ảnh chụp từng mốc (`1-mainmenu.png`, `5-upgrade.png`, `7-boss.png`, `8-victory.png`, `9-leaderboard.png`…) |
| **Test → Wall collisions** | Đẩy nhân vật vào mọi mặt tường và vật cản ở cả 3 màn, cho quái lao và bắn đạn vào tường | `Logs/DungeonAdventure/walls.txt` |
| **Test → Touch controls** | Dùng ngón tay ảo chạm thử joystick và mọi nút cảm ứng ở tỉ lệ màn hình 20:9, kiểm tra bố cục ở 20:9 và 4:3 | `Logs/DungeonAdventure/touch.txt` |
| **Test → Weapons and potions** | Dùng bàn phím ảo thử cung, kiếm, kỹ năng của từng vũ khí, rương Kiếm sắt, thuốc K/L, lưu game, chơi lại và hỏi trước khi ghi đè, chụp ảnh từng tình huống | `Logs/DungeonAdventure/weapons.txt`, ảnh `weapon-*.png`, `fix-*.png` |
| **Test → Boss fight** | Kiểm tra chiêu Đá rơi (cảnh báo, trúng, né, Boss chết giữa chiêu) rồi đánh Boss chỉ bằng cung | `Logs/DungeonAdventure/boss.txt`, ảnh `boss-*.png` |
| **Test → Delete save file** | Xóa file lưu và bảng xếp hạng hiện tại | – |
| **Build Windows**, **Build Android APK** | Xuất bản Windows / APK Android | `Logs/DungeonAdventure/build-*.txt` |
| **Rebuild all content** | Dựng lại toàn bộ Prefab, dữ liệu, UI và Scene từ code | `Logs/DungeonAdventure/build-content.txt` |
| **Rebuild player, HUD and main menu** | Chỉ dựng lại dữ liệu, nhân vật, giao diện và menu chính, không đụng tới ba màn hầm ngục | `Logs/DungeonAdventure/build-player.txt` |
| **Rebuild boss and floors** | Dựng lại dữ liệu, Boss và cả ba tầng sau khi chỉnh độ khó hoặc đồ trong rương | `Logs/DungeonAdventure/build-floors.txt` |

**104 unit test EditMode** (`Assets/_Project/Tests/EditMode`, chạy bằng Test Runner hoặc qua bot):

- `CombatTests`: công thức sát thương, chết một lần, hồi máu tối đa, máu ảo hấp thụ sát thương trước máu thật, nạp máu ảo khi mặc giáp, di chuyển 8 hướng và nhìn 4 hướng, mana tự hồi.
- `ProgressionTests`: kinh nghiệm lên cấp, chỉ số theo cấp, giới hạn cấp tối đa, giá nâng cấp, trang bị thay thế món cũ, tự mặc từ túi, xếp chồng túi đồ, chỉ số với Kiếm sắt + Giáp da (+12 tấn công, +2 phòng thủ, +40 máu tối đa, +30 máu ảo), cung và kiếm không cộng sát thương cho nhau, Cung sắt yếu hơn kiếm và thay Cung gỗ đúng cách.
- `DungeonBalanceTests`: hệ số quái từng tầng, số nhát hạ quái và máu mất ở Tầng 2, rương Tầng 1 và Tầng 2, mã lưu không trùng.
- `BossTests`: chỉ số Boss, tỉ lệ chọn chiêu, chỗ đá rơi và luôn có đường né ở mọi ô của tầng Boss.
- `SaveTests`: lưu rồi đọc lại giữ nguyên tiến trình, file hỏng bị từ chối an toàn, file không tồn tại trả về thất bại, bản lưu cũ không có `runId` vẫn đọc được, `runId` được giữ nguyên sau khi lưu/đọc, bản lưu nhớ vũ khí đang chọn, chơi lại có ít nhất 50% máu.
- `LeaderboardTests`: công thức điểm khi thắng/thua, giới hạn thưởng thời gian, đếm trang bị đang mặc, sắp xếp top 10, hòa điểm ưu tiên thắng/thời gian/ngày, ghi đè cùng `runId` chỉ khi tốt hơn, nhận diện kỷ lục mới, định dạng số/thời gian, đọc/ghi `leaderboard.json` và từ chối file hỏng/thiếu `entries`.
- `EventChannelTests`: phát sự kiện, hủy đăng ký, không có listener không lỗi.
- `PathfinderTests`: tìm đường vòng qua tường với đường đi ngắn nhất, ô bị chặn trả về thất bại.
- `ProjectSetupTests`: Input Actions có binding bàn phím + gamepad, phím không trùng nhau và đúng thiết kế (1, 2, K, L, Q), mũi tên của người chơi chỉ trúng quái và tường, ba màn còn liên kết đúng Prefab nhân vật, tường có collider ở mọi ô, danh sách Scene build bắt đầu bằng `Bootstrap` và có đủ các Scene nội dung.

> Lưu ý: **Rebuild all content** ghi đè mọi chỉnh sửa tay trong Prefab, ScriptableObject và Scene do công cụ quản lý. Nếu sửa tay trong Unity, đừng chạy lại lệnh này trừ khi muốn dựng lại từ code.
>
> Khi chạy bot kiểm thử, file lưu và bảng xếp hạng của người chơi được cất tạm và trả lại sau khi chạy xong.

## Hình ảnh và âm thanh

- Hình ảnh pixel (`Assets/_Project/Art`) và âm thanh (`Assets/_Project/Audio`) do nhóm tự tạo bằng script Python cho dự án, không lấy từ nguồn ngoài.
- Font **Liberation Sans** đi kèm TextMesh Pro, giấy phép SIL Open Font License (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`).
- Xem thêm `CREDITS.md`.

## Ghi chú

- Thư mục `Builds/` và `Logs/` không được đưa lên Git (xem `.gitignore`).
- Bản APK xuất từ Unity là bản **ARM64**, dùng được trên điện thoại 64-bit và trình giả lập Android 64-bit.
- Cấu hình chất lượng đồ họa dùng URP 2D; game giới hạn 60 FPS trong lúc chơi (`Application.targetFrameRate = 60`).
- Mã nguồn viết cho Unity 6.6 (6000.6.12f1); dùng phiên bản Unity cũ hơn có thể phát sinh khác biệt khi mở project.
