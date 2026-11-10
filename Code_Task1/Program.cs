namespace Code_Task1
{
    class Program
    {
        static void Main()
        {
            //Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            //Task6();
            //Task7();
            //Task8();
            //Task9();
            //Task10();
            //Task11();
            //Task12();
            //Task13();
            //Task14();
            //Task15();
            //Task16();
            //Task17();
            //Task18();
            //Task19();
            //Task20();
            //Task21();
            //Task22();
            //Task23();
            //Task24();
            //Task25();
            //Task26();


        }

        //Task 1
        //static void Task1() { 

        //    Console.WriteLine("Birinci ededi daxil edin !");
        //    int a = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("Ikinci ededi daxil edin !");
        //    int b = Convert.ToInt32(Console.ReadLine());

        //    int sum = a + b;

        //    Console.WriteLine("Ededlerin cemi : " + sum);

        //}

        //static void Task2()
        //{
        //    Console.WriteLine("Duzbucaglinin enini daxil edin");
        //    int width = Convert.ToInt32(Console.ReadLine());
        //    Console.WriteLine("Duzbucaglinin uzunlugunu daxil edin");
        //    int length = Convert.ToInt32(Console.ReadLine());

        //    int perimeter = 2 * (width + length);
        //    int area = width * length;

        //    Console.WriteLine("Duzbucaglinin perimetri: " + perimeter);
        //    Console.WriteLine("Duzbucaglinin sahesi: " + area);
        //}

        //static void Task3()
        //{
        //    Console.WriteLine("Musbet 3 reqemli eded daxil edin !");
        //    int a = Convert.ToInt32(Console.ReadLine());
        //    if (a < 100 || a > 999)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet 3 reqemli deyil !");
        //        return;

        //    }
        //    else
        //    {
        //        int sum = 0;
        //        while (a > 0)
        //        {
        //            sum += a % 10;
        //            a /= 10;
        //        }
        //        Console.WriteLine("Ededin reqemlerinin cemi: " + sum);
        //    }

        //}

        //static void Task4()
        //{
        //    Console.WriteLine("Bir eded daxil edin !");
        //    int a = Convert.ToInt32(Console.ReadLine());

        //    if (a % 3 == 0 && a % 7 == 0)
        //    {
        //        Console.WriteLine("Eded hem 3-e hem de 7-e bolunur ");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Eded hem 3-e hem de 7-e bolunMur ");
        //    }



        //}

        //static void Task5()
        //{

        //    Console.WriteLine("n ededini daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("m ededini daxil edin ");
        //    int m = Convert.ToInt32(Console.ReadLine());

        //    if (n%2 == 0 && m % 2 == 0)
        //    {
        //        Console.WriteLine("Her iki eded cütdür");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Ededlerden biri cüt, digəri tekdir");
        //    }

        //}

        //static void Task6()
        //{

        //    Console.WriteLine("n ededi daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("n ededinden boyuk m ededi daxil edin");
        //    int m = Convert.ToInt32(Console.ReadLine());
        //    if (m < n)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz m ededi n ededinden boyuk olmalidir !");
        //    }
        //    else
        //    {
        //        int tekEdedSayi = 0;
        //        for (int i = n+1; i < m; i++)
        //        {
        //            if (i % 2 != 0)
        //            {
        //                tekEdedSayi++;
        //            }
        //        }

        //        Console.WriteLine("tek ededlerin sayi: " + tekEdedSayi);

        //    }

        //    }


        //static void Task7()
        //{
        //    Console.WriteLine("Bir eded daxil edin !");
        //    int a = Convert.ToInt32(Console.ReadLine());

        //    if (a % 2 == 0 && a % 5 == 0)
        //    {
        //        Console.WriteLine("Eded hem 2-e hem de 5-e bolunur ");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Eded hem 2-e hem de 5-e bolunMur ");
        //    }
        //}

        //static void Task8()
        //{
        //    Console.WriteLine("sira ile n ve m tam ededlerin daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int m = Convert.ToInt32(Console.ReadLine());
        //    if (n % 2 != 0 && m % 2 != 0)
        //    {
        //        int sum = n * m;
        //        Console.WriteLine("Ededlerin hasil: " + sum);
        //    }
        //    else
        //    {
        //        Console.WriteLine("Her iki eded tek deyil");
        //    }
        //}


        //static void Task9()
        //{

        //    Console.WriteLine("n ededi daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("n ededinden boyuk m ededi daxil edin");
        //    int m = Convert.ToInt32(Console.ReadLine());
        //    if (m < n)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz m ededi n ededinden boyuk olmalidir !");
        //    }
        //    else
        //    {
        //        int cutEdedSayi = 0;
        //        for (int i = n + 1; i < m; i++)
        //        {
        //            if (i % 2 == 0)
        //            {
        //                cutEdedSayi++;
        //            }
        //        }

        //        Console.WriteLine("tek ededlerin sayi: " + cutEdedSayi);

        //    }

        //}

        //static void Task10()
        //{
        //    Console.WriteLine("Mehsulun qiymetin daxil edin");
        //    int price = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("Alicinin verdiyi pulu daxil et ");
        //    int payment = Convert.ToInt32(Console.ReadLine());

        //    if (payment < price)
        //    {
        //        int shortage = price - payment;
        //        Console.WriteLine("Alici mehsulu almaq ucun bu qeder daha pul odemelidir: " + shortage +"manat");
        //    }
        //    else
        //    {
        //        int change = payment - price;
        //        Console.WriteLine("Alici mehsulu ala biler ve qalan pul: " + change +"manat" );
        //    }


        //}

        //static void Task11()
        //{
        //    Console.WriteLine("Yasinizi daxil edin");
        //    int age = Convert.ToInt32(Console.ReadLine());

        //    if (age < 12)
        //    {
        //        Console.WriteLine("Biletinizin qiymeti 5 manatdir");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Biletinizin qiymeti 8 manatdir");
        //    }
        //}


        //static void Task12()
        //{
        //    Console.WriteLine("0-100 araliginda imtahan balinizi daxil edin");
        //    int score = Convert.ToInt32(Console.ReadLine());

        //    if (score < 0 || score > 100)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz bal 0-100 araliginda olmalidir !");
        //        
        //    }
        //    else
        //    {
        //        if (score >= 51)
        //        {
        //            Console.WriteLine("Tebrikler, siz imtahandan kecdiniz !");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Teessuf ki, siz imtahandan keçmediniz !");
        //        }
        //    }
        //}

        //static void Task13()
        //{
        //    Console.WriteLine("sifarisin meblegin daxil edin");
        //    int orderAmount = Convert.ToInt32(Console.ReadLine());

        //    if(orderAmount > 50)
        //    {
        //        Console.WriteLine("catdirilma pulsuzdur");

        //    }
        //    else
        //    {
        //        Console.WriteLine("catdirilma haqqi 5 manatdir");
        //        Console.WriteLine("umumi odenisiniz ise "  + (orderAmount +5 ) );

        //    }

        //}


        //static void Task14()
        //{
        //    Console.WriteLine("Bir eded daxil edin ");
        //    int a = Convert.ToInt32(Console.ReadLine());

        //    if (a > 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbetdir");
        //    }
        //    else if (a < 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded menfidir");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded sifirdir");
        //    }
        //}

        //static void Task15() { 

        //    Console.WriteLine("Musbet n tam ededini daxil edin ");
        //    int n = Convert.ToInt32(Console.ReadLine());


        //    if (n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //        return;
        //    }
        //    else
        //    {
        //        for(int i = 1; i<=n; i++)
        //        {
        //            Console.WriteLine(i);

        //        }

        //    
        ////}

        //static void Task16()
        //{

        //    Console.WriteLine("Musbet n tam ededini daxil edin ");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //        int sum = 0;


        //    if (n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //        return;
        //    }
        //    else
        //    {
        //        for (int i = 1; i <= n; i++)
        //        {
        //            sum += i;
        //        }
        //        Console.WriteLine(sum);

        //    }

        //}

        //static void Task17()
        //{
        //    Console.WriteLine("Musbet n tam ededini daxil edin ");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 1;

        //    for (int i = 1; i <= n; i++)
        //    {
        //        sum = sum * i;
        //    }
        //    Console.WriteLine(sum);
        //}


        //static void Task18()
        //{
        //    Console.WriteLine("Bugun oxudugunuz sehfe sayini daxil edin ");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;

        //    for (int i = 0; i <= 7; i ++)
        //    {
        //        sum += i;

        //    }
        //    Console.WriteLine("Bir heftede oxudugunuz sehfe sayi: " + sum);

        //    //BUNU DEGIG BILMEDIM
        //}

        //static void Task19()
        //{
        //    Console.WriteLine("Musbet n tam ededini daxil edin ");
        //    int n = Convert.ToInt32(Console.ReadLine());

        //    if (n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //    }
        //    else
        //    {
        //        for (int i = n; i >= 1; i--)
        //        {
        //           Console.WriteLine(i);
        //        }

        //    }
        //}

        //static void Task20()
        //{

        //    Console.WriteLine("Telebe sayini daxil eidn");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int passed = 0;
        //    int failed = 0;
        //    for (int i = 1; i <= n; i++)
        //    {
        //        Console.WriteLine(i + "-ci telebenin balin daxil edin");
        //        int score = Convert.ToInt32(Console.ReadLine());
        //        if (score >= 51)
        //        {
        //            passed++;
        //        }
        //        else
        //        {
        //            failed++;
        //        }


        //    }
        //    Console.WriteLine(" Imtahandan kecen telebe sayi: " + passed);
        //    Console.WriteLine(" Imtahandan kesilen telebe sayi: " + failed);


        //}

        //static void Task21()
        //{
        //    Console.WriteLine("Nece eded daxil edeceyinizi gosteren musbet n tam ededini daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;
        //    if (n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //        return;
        //    }
        //    else
        //    {
        //        for (int i = 1; i <= n; i++)
        //        {
        //            if (i % 2 == 0)
        //            {
        //                sum += i;
        //            }
        //        }
        //        Console.WriteLine(sum);

        //    }
        //}

        //static void Task22()
        //{
        //    Console.WriteLine("Musbet tam ededini daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());

        //    if (n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //        return;
        //    }
        //    else
        //    {
        //        int reverse = 0;

        //        while (n > 0)
        //        {
        //            int digit = n % 10;
        //            reverse = reverse * 10 + digit;
        //            n /= 10;
        //        }
        //        Console.WriteLine("Ededin tersi: " + reverse);
        //    }

        //}

        //static void Task23()
        //{
        //    Console.WriteLine("Musbet n tam ededin daixl edin");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int a = 0;
        //    int b = 1;

        //    if(n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //        return;
        //    }
        //    else
        //    {
        //       for(int i = 1; i < n; i++)
        //        {
        //            Console.WriteLine(a + " ");
        //            int next = a + b;
        //            a = b;
        //            b = next;
        //        }
        //       Console.WriteLine(a + " ");
        //    }
        //}

        //static void Task24()
        //{
        //    Console.WriteLine("Musbet n tam ededini daxil edin");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;

        //    if (n <= 0)
        //    {
        //        Console.WriteLine("Daxil etdiyiniz eded musbet olmalidir !");
        //        return;
        //    }
        //    else
        //    {
        //        Console.WriteLine("1-ci ededi daxil edin:");
        //        int max = int.Parse(Console.ReadLine());

        //        for (int i = 2; i <= n; i++)
        //        {
        //            Console.WriteLine(i + "-ci ededi daxil edin:");
        //            int number = int.Parse(Console.ReadLine());

        //            if (number > max)
        //            {
        //                max = number;
        //            }
        //        }

        //        Console.WriteLine("En boyuk eded: " + max);
        //    }
        //}

        //    static void Task25()
        //    {
        //        int sum = 0;
        //        int count = 0;

        //        while (sum < 100)
        //        {
        //            Console.WriteLine("Musbet eded daxil edin:");
        //            int n = int.Parse(Console.ReadLine());

        //            if (n > 0)
        //            {
        //                sum += n;
        //                count++;
        //            }
        //            else
        //            {
        //                Console.WriteLine("Musbet eded daxil edin!");
        //            }
        //        }

        //        Console.WriteLine("Yekun cem: " + sum);
        //        Console.WriteLine("Ededlerin sayi: " + count);
        //    }
        //}

        //static void Task26()
        //{
        //    string password = "Code123";

        //    for (int i = 1; i <= 3; i++)
        //    {
        //        Console.WriteLine("Sifreni daxil edin:");
        //        string input = Console.ReadLine();

        //        if (input == password)
        //        {
        //            Console.WriteLine("Giris ugurludur");
        //            return;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Sifre yanlisdir!");
        //        }
        //    }

        //    Console.WriteLine("Giris bloklandi");
        //}
    }
}

