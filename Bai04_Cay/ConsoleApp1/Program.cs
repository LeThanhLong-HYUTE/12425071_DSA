using System;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int info;
        public Node left;
        public Node right;

        public Node(int x)
        {
            info = x;
            left = null;
            right = null;
        }
    }

    class Program
    {
        static int NhapSoNguyen(string thongBao)
        {
            int kq;
            while (true)
            {
                Console.Write(thongBao);
                if (int.TryParse(Console.ReadLine(), out kq))
                    return kq;
                Console.WriteLine("Gia tri khong hop le, nhap lai so nguyen!");
            }
        }

        static Node TaoCay()
        {
            int x = NhapSoNguyen("Nhap gia tri nut (-1 la khong co nut): ");
            if (x == -1) return null;

            Node p = new Node(x);
            p.left = TaoCay();
            p.right = TaoCay();
            return p;
        }

        static void Bai1()
        {
            int DemNut(Node T)
            {
                if (T == null) return 0;
                return 1 + DemNut(T.left) + DemNut(T.right);
            }

            Console.WriteLine("\n=== Bai 1: Dem so nut tren cay nhi phan ===");
            Node root = TaoCay();
            Console.WriteLine("So nut tren cay: " + DemNut(root));
        }

        static void Bai2()
        {
            long TongNut(Node T)
            {
                if (T == null) return 0;
                return T.info + TongNut(T.left) + TongNut(T.right);
            }

            Console.WriteLine("\n=== Bai 2: Tinh tong gia tri cac nut ===");
            Node root = TaoCay();
            Console.WriteLine("Tong gia tri cac nut: " + TongNut(root));
        }

        static void Bai3()
        {
            void HienThi(Node T)
            {
                if (T == null) return;
                Console.Write(T.info + " ");
                HienThi(T.left);
                HienThi(T.right);
            }

            Console.WriteLine("\n=== Bai 3: Hien thi gia tri cac nut ===");
            Node root = TaoCay();
            if (root == null)
            {
                Console.WriteLine("Cay rong!");
                return;
            }
            Console.Write("Cac nut tren cay: ");
            HienThi(root);
            Console.WriteLine();
        }

        static void Bai4()
        {
            void HienThiChan(Node T)
            {
                if (T == null) return;
                if (T.info % 2 == 0)
                    Console.Write(T.info + " ");
                HienThiChan(T.left);
                HienThiChan(T.right);
            }

            Console.WriteLine("\n=== Bai 4: Hien thi cac nut co gia tri chan ===");
            Node root = TaoCay();
            Console.Write("Cac nut co gia tri chan: ");
            HienThiChan(root);
            Console.WriteLine();
        }

        static void Bai5()
        {
            int DemChan(Node T)
            {
                if (T == null) return 0;
                int dem = 0;
                if (T.info % 2 == 0) dem = 1;
                return dem + DemChan(T.left) + DemChan(T.right);
            }

            Console.WriteLine("\n=== Bai 5: Dem so nut co gia tri chan ===");
            Node root = TaoCay();
            Console.WriteLine("So nut co gia tri chan: " + DemChan(root));
        }

        static void Bai6()
        {
            Node TimNut(Node T, int giaTri)
            {
                if (T == null) return null;
                if (T.info == giaTri) return T;
                Node kq = TimNut(T.left, giaTri);
                if (kq != null) return kq;
                return TimNut(T.right, giaTri);
            }

            Console.WriteLine("\n=== Bai 6: Dem so con cua mot nut ===");
            Node root = TaoCay();
            int x = NhapSoNguyen("Nhap gia tri nut can dem con: ");
            Node nut = TimNut(root, x);
            if (nut == null)
            {
                Console.WriteLine("Khong tim thay nut " + x);
                return;
            }

            int soCon = 0;
            if (nut.left != null) soCon++;
            if (nut.right != null) soCon++;
            Console.WriteLine("Nut " + x + " co " + soCon + " con");
        }
        static void Bai7()
        {
            void LNR(Node T)
            {
                if (T == null) return;
                LNR(T.left);
                Console.Write(T.info + " ");
                LNR(T.right);
            }

            Console.WriteLine("\n=== Bai 7: Hien thi cac nut tren cay con trai ===");
            Node root = TaoCay();
            if (root == null || root.left == null)
            {
                Console.WriteLine("Cay con trai rong!");
                return;
            }

            Console.Write("Cac nut tren cay con trai (LNR): ");
            LNR(root.left);
            Console.WriteLine();
        }

        static void Bai8()
        {
            void NLR(Node T)
            {
                if (T == null) return;
                Console.Write(T.info + " ");
                NLR(T.left);
                NLR(T.right);
            }

            void LNR(Node T)
            {
                if (T == null) return;
                LNR(T.left);
                Console.Write(T.info + " ");
                LNR(T.right);
            }

            void LRN(Node T)
            {
                if (T == null) return;
                LRN(T.left);
                LRN(T.right);
                Console.Write(T.info + " ");
            }

            Console.WriteLine("\n=== Bai 8: Duyet cay theo NLR, LNR, LRN ===");
            Node root = TaoCay();
            if (root == null)
            {
                Console.WriteLine("Cay rong!");
                return;
            }

            Console.Write("NLR: ");
            NLR(root);
            Console.WriteLine();

            Console.Write("LNR: ");
            LNR(root);
            Console.WriteLine();

            Console.Write("LRN: ");
            LRN(root);
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== MENU BUOI 04 - CAY ===");
                Console.WriteLine("1. Bai 1 - Dem so nut tren cay");
                Console.WriteLine("2. Bai 2 - Tinh tong gia tri cac nut");
                Console.WriteLine("3. Bai 3 - Hien thi gia tri cac nut");
                Console.WriteLine("4. Bai 4 - Hien thi cac nut co gia tri chan");
                Console.WriteLine("5. Bai 5 - Dem so nut co gia tri chan");
                Console.WriteLine("6. Bai 6 - Dem so con cua mot nut");
                Console.WriteLine("7. Bai 7 - Hien thi cac nut tren cay con trai");
                Console.WriteLine("8. Bai 8 - Duyet cay theo NLR, LNR, LRN");
                Console.WriteLine("0. Thoat");

                int chon = NhapSoNguyen("Chon bai: ");
                if (chon == 0) break;

                switch (chon)
                {
                    case 1: Bai1(); break;
                    case 2: Bai2(); break;
                    case 3: Bai3(); break;
                    case 4: Bai4(); break;
                    case 5: Bai5(); break;
                    case 6: Bai6(); break;
                    case 7: Bai7(); break;
                    case 8: Bai8(); break;
                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            }
        }
    }
}