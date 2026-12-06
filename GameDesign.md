# Project Trash 3D - Game Design Document

## 1. Tóm tắt

**Thể loại:** Action-adventure 3D, chạy mission theo khu vực, extraction-risk.

**Nền tảng mục tiêu:** Windows PC. Có thể mở rộng sang controller nhưng không phải yêu cầu MVP.

**Mục tiêu người chơi:** Dọn sạch các khu vực ô nhiễm trong thành phố, thu thập scrap, chế tạo và nâng cấp trang bị, rút lui an toàn, rồi đánh bại Boss Núi Rác cuối cùng.

**High concept:** Người chơi tìm và xóa từng nguồn ô nhiễm bằng kỹ năng chiến đấu; vật phẩm chủ yếu mở hướng xử lý môi trường, không thay thế kỹ năng né, phản công và quản lý tài nguyên.

## 2. Experience goal

### Câu chuyện rút gọn

Một thành phố ngập trong rác và ô nhiễm đã sinh ra quái vật. Người chơi là người dọn thợ từng khu vực để làm suy yếu "màn chắn" bảo vệ Boss Núi Rác.

### Cảm giác phải có

- Mỗi chuyến thám hiểm phải có quyết định: tiếp tục tìm vật phẩm hay extraction.
- Chiến đấu phải công bằng, hiểu được hướng tấn công của quái.
- Hao mòn là rủi ro chiến thuật, không phải penalty bất ngờ làm người chơi mất mood.
- Rời khu vực không phải cách nghỉ dịch chuyển sang reset map; người chơi phải chịu nguy hiểm khi di chuyển từ đầu lại.

### Vòng lặp cốt lõi

1. Chọn khu vực tại căn cứ.
2. Di chuyển vào khu vực và phòng chiến đấu.
3. Tiêu diệt quái, thu scrap và tài nguyên.
4. Hồi phục/dọn loot hoặc tiếp tục khám phá.
5. Tại điểm extraction:
   - Rút lui thành công: giữ tài nguyên, hồi phục 100% và mở/rực base upgrades.
   - Từ bỏ/hạ gục: mất tài nguyên chưa extract, trừ phần quy định trong MVP.
6. Tiêu diệt đủ Boss khu vực để phá màn chắn.
7. Khi tất cả khu vực hoàn thành, mở Boss Núi Rác cuối.

## 3. MVP

### Phạm vi MVP

MVP phải có một khu vực hoàn chỉnh, một loại quái phổ biến, một loại quái đặc thù khu vực và một Boss khu vực. Không yêu cầu nhiều khu vực hoặc nội dung procedural.

Các hệ thống bắt buộc:

- Di chuyển nhân vật 3D bằng WASD và gamepad.
- Camera theo nhân vật.
- Máu, sát thương, khả năng nhận damage và hồi máu có giới hạn.
- Tấn công cơ bản và né; có thể phản công bằng khiên nếu scope được implement.
- AI quái: tuần tra, truy đuổi, tấn công và bị stun.
- Boss với tối thiểu hai pattern chuyển pha.
- Scrap, loot nhặt được và loot rơi khi tiêu diệt quái.
- Inventory tối thiểu 20 slot.
- Chế tạo hoặc nâng cấp ít nhất một vũ khí và một giáp.
- Hao mòn vũ khí, hiển thị trong HUD.
- Extraction cố định và điều kiện kích hoạt rõ ràng.
- HUD: máu, stamina, ammo/durability, scrap, trạng thái enemy room.
- Màn hình Pause, Victory, Death/Failed Extraction.
- Một scene khu vực hoàn chỉnh, có điểm bắt đầu, loot, room/battlezone, Boss và extraction.

### Không nằm trong MVP

- Procedural map.
- Multiplayer.
- Dịch chuyển tức thời trong khu vực.
- Hệ thống crafting lớn/mở rộng vô hạn.
- Hàng chục loại trang bị.
- Hệ thống ngôn ngữ nhiều bản.
- Steam/cloud save.

## 4. Điều khiển

| Hành động            | Keyboard/Mouse | Gamepad          |
| ----------------------- | -------------- | ---------------- |
| Di chuyển              | WASD/Arrow     | Left stick       |
| Nhìn mục tiêu        | Mouse          | Right stick      |
| Tấn công cơ bản     | Chuột trái   | Right trigger    |
| Tương tác nhặt đồ | E              | X/North          |
| Né                     | Space          | B/East           |
| Khiên/phản            | Chuột phải   | Left trigger     |
| Sprint                  | Shift          | Left stick nhấn |
| Pause                   | Esc            | Menu             |

Việc hỗ trợ gamepad có binding sẵn trong Input System; gameplay không được hard-code phím.

## 5. Combat

### Quy tắc chung

- Mọi sát thương có:
  - source
  - target
  - damage base
  - armor mitigation
  - hit reaction
- Không cho phép hit nhiều lần cho cùng collider trong một frame.
- Player không thể nổ máu hoặc chết do nhận damage đồng thời nhiều nguồn hơn một lần.
- Thời gian invulnerability sau né hoặc nhận damage phải được hiển thị bằng hiệu ứng.

### Né

- Thời gian né: 0.25-0.35 giây.
- Cooldown: 0.8 giây.
- Có stamina cost.
- Trong suốt i-frame, player không nhận damage vật lý.
- Nếu né đúng hướng và gần enemy, có thể buff stamina hồi nhanh nhưng không bắt buộc MVP.

### Khiên

- Khiên chỉ phủ góc trước player.
- Phản thành công nếu timing trong 0.20 giây sau khi shield active và incoming attack thuộc loại có thể phản.
- Phản thành công không giảm durability của khiên.
- Shield trúng hit nhưng không phản giảm durability theo lượng damage.
- Shield hỏng ở 0 durability: disable 5 giây, sau đó repair hoặc sửa tại base.

### Vũ khí và durability

- Mỗi vũ khí có:
  - maximum durability
  - current durability
  - damage
  - attack speed
  - stamina cost
  - durability loss mỗi hit trúng
- 80-100% durability: hiệu suất 100%.
- 50-79%: hiệu suất 100%.
- 20-49%: hiệu suất 90%.
- 1-19%: hiệu suất 75%, hiển thị cảnh báo.
- 0%: vũ khí không thể dùng cho tới khi repair.

Durability không giảm trên hit miss để tránh phân hạt random.

## 6. Khu vực và progression

### Luật khu vực

- Mỗi khu vực đại diện một loại ô nhiễm.
- `cleaned` chỉ trở thành true khi Boss khu vực bị tiêu diệt.
- Khi vào battlezone, cửa được khóa tới khi enemy room đạt trạng thái cleared.
- Người chơi có thể rút lui bằng cửa extraction nếu không đang trong combat-lock.
- Extraction không hồi 100% durability và không lấy toàn bộ loot; nguyên liệu extract giữ nguyên trạng thái tại căn cứ.

### Khu vực MVP đề xuất

**Tên:** Khu Tái Chế

**Ô nhiễm:** Rác điện tử.

**Cách chống:** Enemies yếu với discharges theo chu kỳ. Tấn công/né đúng timing sẽ tránh chain damage.

**Enemy phổ biến:**

- Trashling: chase melee, 1-2 attack pattern.
- Circuit Rat: dash short-range, telegraph rõ.

**Boss:**

- Circuit Jor: 2,000 máu tham chiếu.
- Phase 1: dash và discharge.
- Phase 2 dưới 50% máu: summon 2 trash spawner và tăng tốc attack.
- Khi boss chết: mở thưởng scrub và đánh dấu khu vực cleaned.

### Difficulty

Không tăng difficulty bằng ẩn stats mơ hồ. Sau mỗi khu vực cleaned:

- +15% enemy max health.
- +10% enemy move/attack speed.
- +10% enemy count trong khu vực tiếp theo.
- Giảm loot normal 10%.
- Boss mới luôn giữ riêng scaling, không nhân stack vô hạn.

Boss final sử dụng toàn bộ kỹ năng thu thập từ khu vực đã clean thay vì chỉ cộng số lượng.

## 7. Extraction

### Điểm extraction MVP

- Có một điểm extraction tại đầu khu vực.
- Player phải đứng trong vùng 3m và giữ Interact 3 giây.
- Combat phải clear; extraction bị khóa trong battlezone hoặc 5 giây sau lần enemy cuối attack.
- Sau khi bắt đầu extraction, có cửa sổ cancel 1 giây.
- Khi extraction hoàn thành:
  - giữ toàn bộ scrap và loot đã được đánh dấu.
  - hồi máu 100%.
  - repair không tự động.
  - reset current run.

### Risk state

- Nếu player chết: chỉ giữ 25% stack scrap đã nhặt và mất toàn bộ equipped temporary items.
- Nếu player tự rời bằng command hoặc scene unload không hợp lệ: hành vi này được coi là abort và áp dụng Death state.
- Không cho quit/save exploit; dữ liệu run được lưu trước khi hành động nguy hiểm.

## 8. Scraps, inventory và crafting

### Currency tài nguyên

- `MetalScrap`
- `PlasticScrap`
- `CircuitPart`
- `BioWaste` (dành cho khu vực tương lai)

Tất cả scrap có stack tối đa 999.

### Loot

- Enemy normal: 20-40% drop scrap.
- Chest: chỉ chứa resource và một consumable.
- Boss: resource guaranteed + phần thưởng khu vực.

### Inventory MVP

- 20 slot, stack theo loại.
- Không có slot khác nhau cho equipment.
- Equipment slot tối thiểu:
  - Weapon
  - Shield
  - Armor
  - Healing item

### Crafting MVP

Tại base, cho phép:

- Repair weapon = 20% durability / 10 metal.
- Upgrade weapon tier = 30 metal + 10 circuit.
- Upgrade armor = 20 metal + 20 plastic.
- Craft heal pack = 5 bio hoặc 10 plastic.

Crafting không được cho phép trong active run; chỉ tại base.

## 9. UI

MVP HUD gồm:

- Top-left: health, stamina.
- Top-right: room/khu vực objective.
- Bottom-left: durability, ammo hoặc attack cooldown.
- Bottom-center: interaction prompt.
- Bottom-right: inventory shortcut và scrap count.
- Boss bar chỉ xuất hiện trong boss fight.

Màn hình Pause gồm:

- Resume
- Controls
- Settings
- Return to Base

Khi rời bằng Pause, trạng thái Run phải được lưu hoặc huỷ theo confirmation rõ ràng.

## 10. Save

MVP lưu persistent:

- World zone cleaned state.
- Scrap inventory tại base.
- Equipment và durability.
- Crafting unlock.
- Boss final unlock state.

Mỗi save slot là 1 JSON:

- Không lưu scene object reference.
- Lưu `runSessionId`.
- Lưu checksum cơ bản để phát hiện corrupt save.
- Không lưu Unity component hay MonoBehaviour object.

## 11. Acceptance criteria

Một build được coi là MVP hoàn thành khi:

1. Player di chuyển 60 FPS ở máy Windows mục tiêu; camera không xuyên vật thể trong 95% thời gian.
2. Có thể tấn công, nhận damage, né và bị chết.
3. Enemy có thể tuần tra/chase/attack và bị eliminate.
4. Boss có tối thiểu hai phase với telegraph mỗi move.
5. Player nhặt scrap, xem inventory và craft/repair ít nhất hai item.
6. Weapon durability thay đổi, hạ thấp và cảnh báo; 0 durability không tiếp tục dùng.
7. Chiến đấu khóa cửa; clear room mở cửa.
8. Extraction cần 3 giây Interact và giữ tài nguyên sau khi hoàn tất.
9. Death/abort không thể giữ toàn bộ loot chưa extract.
10. Từ run về base, health hồi 100% và scrap persistent được hiển thị.
11. Có Victory final cho boss khu vực và màn hình pause.

## 12. Milestones đề xuất

### M1 - Vertical slice

- Player controller
- Camera
- Health/damage
- Basic melee
- HUD cơ bản

### M2 - Combat

- Enemy AI
- Room lock
- Loot
- Death

### M3 - Meta loop

- Inventory
- Craft/repair
- Base
- Extraction
- Save/load

### M4 - Boss và polish

- Boss hai phase
- Complete khu vực
- UI/feedback
- Windows build

Mỗi milestone cần có test trong Unity trước khi sang milestone tiếp theo.
