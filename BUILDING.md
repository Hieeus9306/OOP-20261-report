# Biên dịch báo cáo và từng phần

Dùng LaTeX Workshop trong VS Code, kể cả khi đang mở thư mục cha:

- Mở `main.tex`, nhấn **Ctrl+Alt+B** để biên dịch toàn báo cáo.
- Mở một file `.tex` trong `contents`, nhấn **Ctrl+Alt+B** để chỉ biên dịch phần đó.

Mỗi phần dùng `\documentclass[../main.tex]{subfiles}` để kế thừa preamble
và có `% !TeX root` trỏ đến chính nó, giống project HUST Beamer.
File chính nạp các phần bằng `\subfile{...}`.

Các thư mục đầu ra nằm tại thư mục chứa file chính:

- Biên dịch `main.tex`: PDF vào `outputs/`, file trung gian vào `build/`.
- Biên dịch riêng subfile: PDF vào `outputs/subfiles/`, file trung gian
  vào `build/subfiles/`.

Với `\documentclass[../main.tex]{subfiles}`, project là thư mục chứa
`main.tex`, kể cả khi subfile nằm sâu hơn hoặc VS Code mở thư mục cha.
Không tạo `contents/build/` hay `contents/outputs/`.

`~/.latexmkrc` tự xác định thư mục project từ preamble của lớp `subfiles`
và quyết định vị trí `build/`, `outputs/`. Recipe không truyền tham số
ghi đè các thư mục này.

PDF chỉ được giữ trong `outputs/` hoặc `outputs/subfiles/`, không có bản
sao PDF trong `build/`. Tệp `.synctex.gz`, `.aux`, log và cache vẫn nằm
trong `build/` hoặc `build/subfiles/` tương ứng. LaTeX Workshop đọc SyncTeX
từ đó để hỗ trợ **nhấp đúp chuột phải** trên PDF trong `outputs` quay
về dòng TeX, cũng như đồng bộ từ mã nguồn sang PDF.

User Settings chỉ dùng các biến có sẵn: `%DIR%/outputs` và `%DIR%/build`.
LaTeX Workshop có phần bổ sung cục bộ để tìm thư mục `subfiles/` và đọc
SyncTeX từ `build/`; sau khi cập nhật extension có thể cần áp dụng lại phần
bổ sung này. Việc biên dịch vẫn do `~/.latexmkrc` xác định thư mục.
Ảnh nội dung dùng đường dẫn `images/...` tính từ
thư mục `contents`, dùng được khi biên dịch riêng lẫn toàn báo cáo.

`Phần 4.tex` hiện chỉ có dòng chú thích. Khi biên dịch riêng, file này tạo
một trang trắng để có PDF xem trước.

Các recipe latexmk trong User Settings gọi Perl của MSYS2 để hỗ trợ
tên file tiếng Việt; báo cáo vẫn dùng pdfLaTeX.

Sau khi thay đổi phần hỗ trợ đường dẫn, chạy **Developer: Reload Window**
trong Command Palette của VS Code để nạp lại extension.
Nếu nhấp đúp chuột phải chưa hoạt động trên tab PDF đã mở trước đó, đóng hẳn
tab PDF rồi mở lại từ `outputs/`. Tab cũ có thể còn giữ kết nối với phiên
extension trước; không cần chuyển tệp SyncTeX ra khỏi `build/`.

Thao tác quay về mã TeX dùng chế độ `double-right-click` trong User Settings.
Nhấp chuột phải hai lần nhanh tại cùng vị trí trên trang PDF; không cần giữ
Ctrl. Menu chuột phải trên trang PDF được chặn trong chế độ này. Thao tác
này là phần bổ sung cục bộ cho LaTeX Workshop và áp dụng cho mọi project
dùng trình xem PDF nội bộ.

Khi đổi tên hoặc di chuyển subfile, cập nhật dòng `% !TeX root` theo tên
file hiện tại rồi biên dịch lại chính subfile đó. Dữ liệu SyncTeX cũ vẫn
ghi đường dẫn nguồn trước khi đổi tên; chỉ build `main.tex` không cập nhật
SyncTeX của các PDF subfile đã tạo trước đó.

## Xuất lại sơ đồ sau khi chỉnh nguồn

Chuỗi phase `c1-chuoi-phase` dùng bố cục hai hàng theo vòng hình chữ nhật.
Nguồn `.puml` giữ thứ tự các bước và điều kiện lặp; bộ xuất chung tự gọi
`agent-work/tools/render_phase_cycle.py` để giữ đường nối và nhãn rõ ràng.

Luồng màn hình `c3-luong-man-hinh` được chia thành ba góc nhìn trong cùng hình.
Các tên lặp lại chỉ cùng một màn hình. Nguồn `.puml` lưu các chuyển tiếp;
`agent-work/tools/render_screen_flow.py` bố trí đường nối vuông góc, kiểm tra
đủ 22 chuyển tiếp và xuất SVG/PDF/PNG cục bộ. Lệnh xuất chung bên dưới tự gọi
bộ bố trí này; không xuất trực tiếp bằng PlantUML nếu muốn giữ bố cục báo cáo.

Từ thư mục `Report`, chạy bằng Python đã có PyMuPDF:

```powershell
& D:/Programming/Python/Python314/python.exe agent-work/tools/refine_diagram_layout.py
```

Có thể thêm tên hình không kèm đuôi, ví dụ `sd01-luot-phase`, để chỉ xuất
hình đó. Script dùng PlantUML và rsvg-convert cục bộ, cập nhật SVG/PDF cạnh
nguồn, nắn đường nối thành đoạn thẳng và dịch nhãn quan hệ đang chạm hình
hoặc nhãn khác. Bước nắn này xử lý cả self-loop mà PlantUML vẫn uốn cong
khi đặt `linetype polyline`; không sửa đường bao của phần tử. Ba sơ đồ tuần
tự và wireframe Salt được giữ nguyên. Sau đó biên dịch lại `main.tex`.

Riêng `sd01-luot-phase` và `sd04-phong-online` dùng bố cục vuông góc tường minh
trong `agent-work/tools/render_orthogonal_states.py`, được lệnh trên gọi tự động.
Tên trạng thái và nhãn chuyển tiếp vẫn đọc từ PlantUML; bước xuất kiểm tra mỗi
trạng thái/chuyển tiếp xuất hiện đúng một lần và mọi đoạn nối đều ngang hoặc dọc.
Chỉnh tọa độ gấp khúc trong script này nếu cần thay đổi bố cục hai hình.

Wireframe Duel `c3-wf-duel` dùng nguồn `.drawio` để giữ bố cục như game
(cột thông tin trái, hai nửa sân và phase ở giữa). Nguồn Salt cũ được giữ
trong `agent-work/backups/duel-wireframe/`, không dùng để xuất lại hình.
Sau khi sửa `.drawio`, xuất SVG/PDF/PNG bằng:

```powershell
python agent-work/tools/redraw_duel_wireframe.py --render-only
```

Bỏ `--render-only` để dựng lại bố cục ban đầu từ script.

Hai sơ đồ tổng `c3-package` và `c3-class-tong` dùng bố cục riêng trong
`agent-work/tools/render_system_overviews.py`, được lệnh `refine_diagram_layout.py`
ở trên gọi tự động. Nguồn `.puml` vẫn chứa đầy đủ phần tử và quan hệ.
Sơ đồ package gom nhánh phụ thuộc chung; sơ đồ lớp chia bốn góc nhìn,
mỗi góc nhìn một hàng, trải Hình 14 trên hai trang. Các tên lặp lại chỉ
cùng một lớp. Bộ xuất kiểm tra mỗi quan hệ
gốc được giữ lại. Dùng script thay vì xuất trực tiếp bằng PlantUML để giữ
bố cục của báo cáo.

Ba cây ngoại lệ `c4-exception-a`, `c4-exception-b` và `c4-exception-c` dùng bố cục trong
`agent-work/tools/render_orthogonal_exceptions.py`, được bộ xuất chung gọi tự động.
Các nhánh cùng cha dùng chung một mũi tên tam giác rỗng hướng lên lớp cha.
Khung lớp, chữ và mũi tên dùng chung mã vẽ với hai sơ đồ đa hình.
Bộ xuất đối chiếu đủ lớp/quan hệ với nguồn `.puml`, kiểm tra mọi đoạn nối
ngang hoặc dọc và không xuyên qua ô lớp.
