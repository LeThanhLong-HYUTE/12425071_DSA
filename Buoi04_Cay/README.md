# Buổi 04 – Cây

Họ tên: Lê Thành Long · MSV: 12425071

## Bài đã làm

Toàn bộ bài tập của buổi thực hành (Chương 6 – 6.7.2. Bài tập áp dụng) được tổ chức trong một project console C# (`Buoi04_Cay`). File `Program.cs` chạy tuần tự từng bài từ Bài 1 đến Bài 8, cho phép người dùng nhập dữ liệu cây nhị phân trực tiếp từ bàn phím (nhập `-1` nếu không có nút) và in kết quả tương ứng.

```
Buoi04_Cay/
├── README.md
├── Buoi04_Cay.csproj
└── Program.cs
```

| Bài | Hàm thực thi | Nội dung |
|:---:|---|---|
| 1 | `Bai1Chuong6()` | Cài đặt thuật toán đếm số nút trên cây nhị phân |
| 2 | `Bai2Chuong6()` | Cài đặt thuật toán tính tổng giá trị các nút trên cây nhị phân |
| 3 | `Bai3Chuong6()` | Cài đặt thuật toán hiển thị giá trị các nút trên cây nhị phân |
| 4 | `Bai4Chuong6()` | Cài đặt thuật toán hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân |
| 5 | `Bai5Chuong6()` | Cài đặt thuật toán đếm giá trị các nút có giá trị chẵn trên cây nhị phân |
| 6 | `Bai6Chuong6()` | Cài đặt thuật toán đếm số con của một nút trên cây nhị phân |
| 7 | `Bai7Chuong6()` | Cài đặt thuật toán hiển thị giá trị các nút trên cây con trái của cây nhị phân |
| 8 | `Bai8Chuong6()` | Cài đặt thuật toán duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN) |

## Cách chạy

Chạy từ thư mục gốc của repo (cần cài .NET SDK 10.0):

```
dotnet run --project Buoi04_Cay
```

Chương trình chạy lần lượt từ Bài 1 đến Bài 8, nhập giá trị các nút theo thứ tự duyệt trước (nhập `-1` để kết thúc nhánh rỗng) và xem kết quả hiển thị trên màn hình.

## Kết quả chạy

**Bài 1** – nhập cây nhị phân gồm 4 nút (`10`, `4`, `2`, `7`) và đếm tổng số nút:

```
===Bai1Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
So nut tren cay: 4
```

**Bài 2** – tính tổng giá trị các nút trên cây:

```
===Bai2Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Tong gia tri cac nut: 23
```

**Bài 3** – hiển thị giá trị các nút trên cây:

```
===Bai3Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Cac nut tren cay: 10 4 2 7
```

**Bài 4** – hiển thị các nút có giá trị chẵn trên cây:

```
===Bai4Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Cac nut co gia tri chan: 10 4 2
```

**Bài 5** – đếm số nút có giá trị chẵn trên cây:

```
===Bai5Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
So nut co gia tri chan: 3
```

**Bài 6** – tìm nút có giá trị `x = 10` và đếm số con của nút đó:

```
===Bai6Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut can dem con: 10
Nut 10 co 2 con
```

**Bài 7** – hiển thị giá trị các nút trên cây con trái:

```
===Bai7Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Cac nut tren cay con trai: 4 2
```

**Bài 8** – duyệt cây nhị phân theo 3 thứ tự NLR, LNR, LRN:

```
===Bai8Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
NLR: 10 4 2 7
LNR: 2 4 10 7
LRN: 2 4 7 10
```
````[cite: 1, 2]