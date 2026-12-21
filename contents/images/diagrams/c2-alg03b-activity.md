# Resolve chain, dọn chain và xếp Trigger

Bố cục theo phác thảo của người dùng: ba cột từ trái sang phải.

- A: resolve lần lượt các Chain Link, bỏ qua effect không hợp lệ, quay lại kiểm tra chain.
- B: dọn Spell/Trap và kiểm tra LP; nhánh kết thúc duel đi xuống nút kết thúc chung.
- C: đóng phản hồi, thu thập/lọc Trigger, xếp SEGOC và mở phản hồi cho chain mới khi còn Trigger.

Giữ nguyên 12 hành động. Các nhánh thay thế đi qua merge node, không dùng fork/join.
Có một initial node, một activity final node. Kiểu trình bày đối chiếu trực tiếp
với `c2-alg03a-activity.svg`: font Verdana 12 (điều kiện/guard 11), nét đen 1,
bo góc 12.5, initial node tròn viền và final node hai vòng như bản strictuml
trong báo cáo. Điều kiện ghi trong hình thoi kéo dài; guard `[có]`, `[không]`,
`[còn]`, `[hết]` ghi cạnh control flow; merge node là hình thoi nhỏ không nhãn.
Ba cột giữ bố cục A → B → C, giảm khoảng trống và dùng cùng nhịp dọc ở cột C.
Kích thước LaTeX giới hạn rộng 0.80 textwidth, cao 0.44 textheight.
A/B/C chỉ mô tả bố cục phác thảo, không phải tên phần tử thêm vào sơ đồ.

Nguồn luồng ngữ nghĩa: `c2-alg03b-activity.puml`.
Nguồn chỉnh sửa bố cục: `c2-alg03b-activity.drawio`.
PDF/SVG/PNG xuất cục bộ bằng `python agent-work/tools/layout_resolve_chain.py`
từ thư mục Report. Script dựng lại bố cục; nếu chỉnh thủ công trong draw.io,
xuất ảnh từ draw.io để giữ các chỉnh sửa đó.

Bản trước khi sửa nằm trong `agent-work/backups/resolve-chain-layout/`.
