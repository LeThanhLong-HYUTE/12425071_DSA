using System;
using System.Collections.Generic;

namespace CayNhiPhanDSA
{
    public class NutCay
    {
        public int giaTri;
        public NutCay trai;
        public NutCay phai;

        public NutCay(int giaTri)
        {
            this.giaTri = giaTri;
            this.trai = null;
            this.phai = null;
        }
    }

    public class CayNhiPhan
    {
        public NutCay goc;

        public CayNhiPhan()
        {
            goc = null;
        }

        public NutCay TimNut(NutCay p, int x)
        {
            if (p == null)
            {
                return null;
            }

            if (p.giaTri == x)
            {
                return p;
            }

            NutCay kqTrai = TimNut(p.trai, x);
            if (kqTrai != null)
            {
                return kqTrai;
            }

            return TimNut(p.phai, x);
        }

        // Bai 1: Dem so nut tren cay nhi phan
        public int DemSoNut(NutCay p)
        {
            if (p == null)
            {
                return 0;
            }

            return 1 + DemSoNut(p.trai) + DemSoNut(p.phai);
        }

        // Bai 2: Tinh tong gia tri cac nut tren cay nhi phan
        public int TinhTongGiaTri(NutCay p)
        {
            if (p == null)
            {
                return 0;
            }

            return p.giaTri + TinhTongGiaTri(p.trai) + TinhTongGiaTri(p.phai);
        }

        // Bai 3: Hien thi gia tri cac nut tren cay nhi phan
        public void HienThiCacNut(NutCay p)
        {
            if (p == null)
            {
                return;
            }

            Console.Write(p.giaTri + " ");
            HienThiCacNut(p.trai);
            HienThiCacNut(p.phai);
        }

        // Bai 4: Hien thi gia tri cac nut co gia tri chan tren cay nhi phan
        public void HienThiNutChan(NutCay p)
        {
            if (p == null)
            {
                return;
            }

            if (p.giaTri % 2 == 0)
            {
                Console.Write(p.giaTri + " ");
            }

            HienThiNutChan(p.trai);
            HienThiNutChan(p.phai);
        }

        // Bai 5: Dem so nut co gia tri chan tren cay nhi phan
        public int DemNutChan(NutCay p)
        {
            if (p == null)
            {
                return 0;
            }

            int dem = (p.giaTri % 2 == 0) ? 1 : 0;
            return dem + DemNutChan(p.trai) + DemNutChan(p.phai);
        }

        // Bai 6: Dem so con truc tiep cua mot nut co gia tri x tren cay nhi phan
        public int DemSoConCuaNut(NutCay p, int x)
        {
            NutCay nutCanTim = TimNut(p, x);
            if (nutCanTim == null)
            {
                return -1;
            }

            int soCon = 0;
            if (nutCanTim.trai != null)
            {
                soCon++;
            }
            if (nutCanTim.phai != null)
            {
                soCon++;
            }

            return soCon;
        }

        // Bai 7: Hien thi gia tri cac nut tren cay con trai cua cay nhi phan
        public void HienThiCayConTrai(NutCay p)
        {
            if (p == null || p.trai == null)
            {
                Console.WriteLine("Cay khong co cay con trai.");
                return;
            }

            HienThiCacNut(p.trai);
            Console.WriteLine();
        }

        // Bai 8: Duyet cay nhi phan theo cac thu tu
        public void DuyetTruoc(NutCay p)
        {
            if (p == null)
            {
                return;
            }

            Console.Write(p.giaTri + " ");
            DuyetTruoc(p.trai);
            DuyetTruoc(p.phai);
        }

        public void DuyetGiua(NutCay p)
        {
            if (p == null)
            {
                return;
            }

            DuyetGiua(p.trai);
            Console.Write(p.giaTri + " ");
            DuyetGiua(p.phai);
        }

        public void DuyetSau(NutCay p)
        {
            if (p == null)
            {
                return;
            }

            DuyetSau(p.trai);
            DuyetSau(p.phai);
            Console.Write(p.giaTri + " ");
        }

        public void DuyetTheoChieuRong(NutCay p)
        {
            if (p == null)
            {
                return;
            }

            Queue<NutCay> hangDoi = new Queue<NutCay>();
            hangDoi.Enqueue(p);

            while (hangDoi.Count > 0)
            {
                NutCay hienTai = hangDoi.Dequeue();
                Console.Write(hienTai.giaTri + " ");

                if (hienTai.trai != null)
                {
                    hangDoi.Enqueue(hienTai.trai);
                }

                if (hienTai.phai != null)
                {
                    hangDoi.Enqueue(hienTai.phai);
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            CayNhiPhan cay = new CayNhiPhan();
            cay.goc = new NutCay(10);
            cay.goc.trai = new NutCay(5);
            cay.goc.phai = new NutCay(15);
            cay.goc.trai.trai = new NutCay(2);
            cay.goc.trai.phai = new NutCay(8);
            cay.goc.phai.phai = new NutCay(20);

            Console.WriteLine("Bai 1 - Tong so nut: " + cay.DemSoNut(cay.goc));
            Console.WriteLine("Bai 2 - Tong gia tri cac nut: " + cay.TinhTongGiaTri(cay.goc));

            Console.Write("Bai 3 - Gia tri cac nut: ");
            cay.HienThiCacNut(cay.goc);
            Console.WriteLine();

            Console.Write("Bai 4 - Gia tri cac nut chan: ");
            cay.HienThiNutChan(cay.goc);
            Console.WriteLine();

            Console.WriteLine("Bai 5 - So luong nut chan: " + cay.DemNutChan(cay.goc));

            int x = 5;
            int soCon = cay.DemSoConCuaNut(cay.goc, x);
            if (soCon == -1)
            {
                Console.WriteLine($"Bai 6 - Khong tim thay nut {x} tren cay.");
            }
            else
            {
                Console.WriteLine($"Bai 6 - So con truc tiep cua nut {x}: {soCon}");
            }

            Console.Write("Bai 7 - Gia tri cac nut tren cay con trai: ");
            cay.HienThiCayConTrai(cay.goc);

            Console.Write("Bai 8a - Duyet truoc (NLR): ");
            cay.DuyetTruoc(cay.goc);
            Console.WriteLine();

            Console.Write("Bai 8b - Duyet giua (LNR): ");
            cay.DuyetGiua(cay.goc);
            Console.WriteLine();

            Console.Write("Bai 8c - Duyet sau (LRN): ");
            cay.DuyetSau(cay.goc);
            Console.WriteLine();

            Console.Write("Bai 8d - Duyet theo chieu rong (BFS): ");
            cay.DuyetTheoChieuRong(cay.goc);
            Console.WriteLine();
        }
    }
}