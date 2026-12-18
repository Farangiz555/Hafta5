using System;

class Program
{
    static void Main()
    {
        // ==========================================
        // 1-topshiriq: 10 ta int elementli massiv yaratish va foreach bilan chiqarish
        // ==========================================
        Console.WriteLine("--- 1-topshiriq ---");
        int[] massiv = { 4, 8, 15, 16, 23, 42, 7, 12, 9, 30 };

        Console.Write("Massiv elementlari: ");
        foreach (int element in massiv)
        {
            Console.Write(element + " ");
        }
        Console.WriteLine("\n");


        // ==========================================
        // 2-topshiriq: Yuqoridagi massiv elementlari YIG'INDISINI for sikli yordamida hisoblash
        // ==========================================
        Console.WriteLine("--- 2-topshiriq ---");
        int yigindi = 0;

        // Eslatmaga ko'ra qat'iy son (10) o'rniga massiv.Length ishlatildi
        for (int i = 0; i < massiv.Length; i++)
        {
            yigindi += massiv[i];
        }
        Console.WriteLine("Massiv elementlari yig'indisi: " + yigindi);
        Console.WriteLine();


        // ==========================================
        // 3-topshiriq: Random klassi yordamida 5 ta elementli massivni 1 dan 6 gacha sonlar bilan to'ldirish
        // ==========================================
        Console.WriteLine("--- 3-topshiriq ---");
        int[] zarMassiv = new int[5];
        Random rand = new Random();

        for (int i = 0; i < zarMassiv.Length; i++)
        {
            // Next(1, 7) -> 1 dan 6 gacha (7 kirmaydi) tasodifiy son beradi
            zarMassiv[i] = rand.Next(1, 7);
        }

        Console.Write("Zar tashlash natijalari (1-6): ");
        foreach (int zar in zarMassiv)
        {
            Console.Write(zar + " ");
        }
        Console.WriteLine("\n");


        // ==========================================
        // 4-topshiriq (qo'shimcha): 3x3 o'lchamli ikki o'lchamli massiv yaratish va ichma-ich for siklida to'ldirish
        // ==========================================
        Console.WriteLine("--- 4-topshiriq ---");
        int[,] matritsa = new int[3, 3];
        int qiymat = 1;

        // Massivni to'ldirish va ekranga jadval ko'rinishida chiqarish
        for (int i = 0; i < matritsa.GetLength(0); i++) // Qatorlar soni (3)
        {
            for (int j = 0; j < matritsa.GetLength(1); j++) // Ustunlar soni (3)
            {
                matritsa[i, j] = qiymat;
                qiymat++;
                Console.Write(matritsa[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
