using System;

namespace ConsolApp6 {

    internal class Program {
        static void Main(string[] args) {

            #region Foreach Döngüsü

            //foreach(1;2;3;4)

            //1:değişken türü
            //2:değişken adı
            //3:In
            //4:Liste,koleksiyon,dizi

            //string[] cities = { "milano", "roma", "budapeşte", "istanbul" };
            //foreach (string x in cities) { 
            //Console.WriteLine(x);
            //}

            //int[] numbers = {12,34,56,78,99,67,433 };
            //foreach (int a in numbers) { 
            //    Console.WriteLine(a);
            //}

            //int[] numbers = {34,44,23,22,122,77,56,98 };
            //int total = 0;

            //foreach (int a in numbers) {
            //    total += a;
            //}
            //Console.WriteLine(total);

            //List<int> numbers = new List<int>() {
            //1,2,3,4,5,8
            //};

            //foreach (int s in numbers) {
            //    Console.WriteLine(s);
            //}

            //string word = "merhaba";
            //foreach (char c in word) { 
            //Console.WriteLine(c);
            //}






            #endregion

            #region Örnek Sınav Sistemi Uygulaması

        //    Console.Write("*****C# EĞİTİM KAMPI SINAV UYGULAMASI*****");
        //    Console.WriteLine();
        //    Console.WriteLine();
        //    Console.WriteLine();
        //    Console.WriteLine();

        //    //Sınıftaki öğrenci sayısını alma
        //    Console.WriteLine("--------------------------------------");
        //    Console.Write("Sınıfınızda kaç öğrenci var: ");
        //    int studentcount = int.Parse(Console.ReadLine());
        //    Console.WriteLine("---------------------------------------");

        //    //öğrenci isimlerini ve not ort saklayacak diziler
        //    string[] studentnames = new string[studentcount];
        //    double[] examaverage = new double[studentcount];

        //    for (int i = 0; i < studentcount; i++) {

        //        Console.Write($"{i + 1}. öğrencinin ismini giriniz: ");
        //        studentnames[i] = Console.ReadLine();

        //        double totalresult = 0;

        //        //her öğrenci için 3 sınav notu girişi
        //        for (int j = 0; j < 3; j++) {
        //            Console.Write($"{studentnames[i]} adlı öğrencinin {j + 1}. sınav notunu giriniz: ");
        //            double value = double.Parse(Console.ReadLine());
        //            totalresult += value; //notların hepsini topluyoruz.
        //        }
        //        Console.WriteLine();
        //        examaverage[i] = totalresult / 3;

        //        Console.WriteLine();
        //    }
        //    //öğrencilerin ortalaması 

        //    for (int i=0;i<studentcount;i++) { 
        //    Console.WriteLine($"{studentnames[i]} isimli öğrencinin ortalaması: {examaverage[i]}");

        //        //geçip kalma durumları
        //        if (examaverage[i] >= 50)
        //        {

        //            Console.WriteLine($"{studentnames[i]} isimli öğrenci kampı başarıyla tamamlamıştır.");
        //        }
        //        else {
        //            Console.WriteLine($"{studentnames[i]} isimli öğrenci kalmıştır .");
        //        }
        //        Console.WriteLine() ;
        //        Console.WriteLine() ;

        //}



            #endregion



            Console.Read();


        }

    }
}