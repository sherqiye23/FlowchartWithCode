// See https://aka.ms/new-console-template for more information
Console.WriteLine("");
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Flowchart tapşırıqları
// 1.FlowChart- Algoritms

#region Task1
// 1. İki ədəd daxil edin. Onların cəmini hesablayıb ekranda göstərin.
static void CalculateSum()
{
    Console.Write("1-ci ədədi daxil edin: ");
    string a = Console.ReadLine();
    Console.Write("2-ci ədədi daxil edin: ");
    string b = Console.ReadLine();

    if (float.TryParse(a, out float resulta) && float.TryParse(b, out float resultb))
    {
        float sum = resulta + resultb;
        Console.WriteLine(sum);
    } else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//CalculateSum();
#endregion

#region Task2
// 2. Düzbucaqlının uzunluğunu və enini daxil edin. Sahəsini və perimetrini hesablayıb ekranda göstərin.
static void CalculateAreaAndPerimeter()
{
    Console.Write("Düzbucaqlının uzunluğunu daxil edin: ");
    string a = Console.ReadLine();
    Console.Write("Düzbucaqlının enini daxil edin: ");
    string b = Console.ReadLine();

    if (float.TryParse(a, out float resulta) && float.TryParse(b, out float resultb) && resulta > 0 && resultb > 0)
    {
        float area = resulta * resultb;
        float perimeter = 2 * (resulta + resultb);
        Console.WriteLine($"Düzbucaqlının sahəsi {area}, perimetri {perimeter}.");
    }
    else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//CalculateAreaAndPerimeter();
#endregion

#region Task3
// 3. Müsbət üçrəqəmli ədəd daxil edin. Tam bölmə və qalıqdan istifadə edərək rəqəmlərinin cəmini hesablayıb ekranda göstərin.
static void CalculateNumbersSum()
{
    Console.Write("Müsbət üçrəqəmli ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum > 0 && num.Length == 3)
    {
        int sum = (intNum / 100) + ((intNum % 100) / 10) + ((intNum % 100) % 10);
        Console.WriteLine($"Ədədin rəqəmlərinin cəmi: {sum}");
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//CalculateNumbersSum();
#endregion

#region Task4
// 4. Verilmiş n tam ədədinin həm 3-ə, həm də 7-yə qalıqsız bölünüb-bölünmədiyini müəyyən edib nəticəni ekranda göstərin.
static void isDivisibleBy3And7()
{
    Console.Write("Tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum % 1 == 0)
    {
        if (intNum % 3 == 0 && intNum % 7 == 0)
        {
            Console.WriteLine("Ədəd həm 3-ə, həm də 7-yə qalıqsız bölünür.");
        } else
        {
            Console.WriteLine("Ədəd 3 və 7-yə eyni anda qalıqsız bölünmür.");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//isDivisibleBy3And7();
#endregion

#region Task5
// 5. n və m tam ədədləri verilir. Hər iki ədəd cütdürsə, onların cəmini hesablayıb ekranda göstərin. Əks halda, “Hər iki ədəd cüt deyil” yazısını göstərin.
static void checkEvenNumbers()
{
    Console.Write("1-ci ədədi daxil edin: ");
    string n = Console.ReadLine();
    Console.Write("2-ci ədədi daxil edin: ");
    string m = Console.ReadLine();

    if (int.TryParse(n, out int intN) && int.TryParse(m, out int intM))
    {
        if (intN % 2 == 0 && intM % 2 == 0)
        {
            Console.WriteLine($"Ədədlərin cəmi: {intN + intM}");
        }
        else
        {
            Console.WriteLine("Hər iki ədəd cüt deyil.");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//checkEvenNumbers();
#endregion

#region Task6
// 6. Verilmiş n və m tam ədədləri (n < m) arasındakı tək ədədlərin sayını tapıb ekranda göstərin. n və m sərhədlərini hesaba daxil etməyin.
static void countOddNumbers()
{
    Console.Write("1-ci ədədi daxil edin: ");
    string n = Console.ReadLine();
    Console.Write("2-ci ədədi daxil edin: ");
    string m = Console.ReadLine();

    if (int.TryParse(n, out int intN) && int.TryParse(m, out int intM) && intN < intM)
    {
        int count = 0;
        intN += 1;
        while (intN < intM)
        {
            if (intN % 2 == 1)
            {
                count += 1;
            }
            intN += 1;
        }
        Console.WriteLine($"Tək ədədlərin sayı: {count}");
    }
    else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//countOddNumbers();
#endregion

#region Task7
// 7. Verilmiş n tam ədədinin həm 2-yə, həm də 5-ə qalıqsız bölünüb-bölünmədiyini müəyyən edib nəticəni ekranda göstərin.
static void isDivisibleBy2And5()
{
    Console.Write("Tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum % 1 == 0)
    {
        if (intNum % 2 == 0 && intNum % 5 == 0)
        {
            Console.WriteLine("Ədəd həm 2-yə, həm də 5-ə qalıqsız bölünür.");
        }
        else
        {
            Console.WriteLine("Ədəd 2 və 5-ə eyni anda qalıqsız bölünmür.");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//isDivisibleBy2And5();
#endregion

#region Task8
// 8. n və m tam ədədləri verilir. Hər iki ədəd təkdirsə, onların hasilini hesablayıb ekranda göstərin. Əks halda, “Hər iki ədəd tək deyil” yazısını göstərin.
static void checkOddNumbers()
{
    Console.Write("1-ci ədədi daxil edin: ");
    string n = Console.ReadLine();
    Console.Write("2-ci ədədi daxil edin: ");
    string m = Console.ReadLine();

    if (int.TryParse(n, out int intN) && int.TryParse(m, out int intM))
    {
        if (intN % 2 != 0 && intM % 2 != 0)
        {
            Console.WriteLine($"Ədədlərin hasili: {intN * intM}");
        }
        else
        {
            Console.WriteLine("Hər iki ədəd tək deyil.");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//checkOddNumbers();
#endregion

#region Task9
// 9. Verilmiş n və m tam ədədləri (n < m) arasındakı cüt ədədlərin cəmini hesablayıb ekranda göstərin. n və m sərhədlərini hesaba daxil etməyin.
static void sumEvenNumbers()
{
    Console.Write("1-ci ədədi daxil edin: ");
    string n = Console.ReadLine();
    Console.Write("2-ci ədədi daxil edin: ");
    string m = Console.ReadLine();

    if (int.TryParse(n, out int intN) && int.TryParse(m, out int intM) && intN < intM)
    {
        int sum = 0;
        intN += 1;
        while (intN < intM)
        {
            if (intN % 2 == 0)
            {
                sum += intN;
            }
            intN += 1;
        }
        Console.WriteLine($"Cüt ədədlərin cəmi: {sum}");
    }
    else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//sumEvenNumbers();
#endregion

// 2.Loop-Condition
#region Task1
// 1. Alış-veriş və pulun çatması.
// Məhsulun qiymətini və alıcının verdiyi pulu daxil edin. Pul kifayətdirsə, qaytarılacaq məbləği, əks halda çatışmayan məbləği ekranda göstərin.
static void CalculateShopping()
{
    Console.Write("Pulu daxil edin: ");
    string money = Console.ReadLine();
    Console.Write("Qiyməti daxil edin: ");
    string price = Console.ReadLine();

    if (float.TryParse(money, out float fMoney) && float.TryParse(price, out float fPrice))
    {
        float result = 0;
        if (fMoney >= fPrice)
        {
            result = fMoney - fPrice;
            Console.WriteLine($"Qaytarılacaq məbləğ: {result} ");
        } else
        {
            result = fPrice - fMoney;
            Console.WriteLine($"Çatışmayan məbləğ: {result} ");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədədlər daxil edin.");
    }
}
//CalculateShopping();
#endregion

#region Task2
// 2. Kinoya bilet
// Yaşı daxil edin.Yaş 12-dən azdırsa, bilet 5 manat, əks halda 8 manatdır. Biletin qiymətini ekranda göstərin.
static void TicketPrice()
{
    Console.Write("Yaşınızı daxil edin: ");
    string age = Console.ReadLine();

    if (byte.TryParse(age, out byte byteAge))
    {
        if (byteAge < 12)
        {
            Console.WriteLine("Biletin qiyməti: 5");
        }
        else
        {
            Console.WriteLine("Biletin qiyməti: 8");
        }
    }
    else
    {
        Console.WriteLine("Düzgün yaş daxil edin.");
    }
}
//TicketPrice();
#endregion

#region Task3
// 3. İmtahan nəticəsi
// 0 - 100 aralığında bal daxil edin. Bal 51 və ya daha çoxdursa, "Keçdi", əks halda "Kəsildi" yazısını göstərin.
static void ResultExam()
{
    Console.Write("Balınızı daxil edin: ");
    string point = Console.ReadLine();

    if (byte.TryParse(point, out byte bytePoint) && bytePoint >= 0 && bytePoint <= 100)
    {
        if (bytePoint < 51)
        {
            Console.WriteLine("Kəsildi");
        }
        else
        {
            Console.WriteLine("Keçdi");
        }
    }
    else
    {
        Console.WriteLine("Düzgün bal daxil edin.");
    }
}
//ResultExam();
#endregion

#region Task4
// 4. Pulsuz çatdırılma
// Sifarişin məbləğini daxil edin. Məbləğ 50 manat və ya daha çoxdursa, çatdırılma pulsuzdur. Əks halda 5 manat əlavə edin. Yekun məbləği göstərin.
static void FreeDelivery()
{
    Console.Write("Qiyməti daxil edin: ");
    string price = Console.ReadLine();

    if (float.TryParse(price, out float fPrice))
    {
        if (fPrice < 50)
        {
            fPrice += 5;
        }
        Console.WriteLine($"Yekun məbləğ: {fPrice}");
    }
    else
    {
        Console.WriteLine("Düzgün məbləğ daxil edin.");
    }
}
//FreeDelivery();
#endregion

#region Task5
// 5. Müsbət, mənfi, yoxsa sıfır?
// Tam ədəd daxil edin. Ədədin müsbət, mənfi və ya sıfır olduğunu müəyyən edib ekranda göstərin.
static void PositiveNegativeOrZero()
{
    Console.Write("Tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum))
    {
        if (intNum > 0)
        {
            Console.WriteLine("Ədəd müsbət ədəddir.");
        } else if (intNum < 0)
        {
            Console.WriteLine("Ədəd mənfi ədəddir.");
        }
        else
        {
            Console.WriteLine("Ədəd sıfırdır.");
        }

    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//PositiveNegativeOrZero();
#endregion

#region Task6
// 6. Ardıcıl ədədlər
// Müsbət n tam ədədini daxil edin. Dövrdən istifadə edərək 1-dən n-ə qədər bütün tam ədədləri ekranda göstərin. Hər iki sərhəd daxildir.
static void ConsecutiveNumbers()
{
    Console.Write("Müsbət tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum > 0)
    {
        for (int i = 1; i < intNum+1; i++)
        {
            Console.Write($"{i} ");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//ConsecutiveNumbers();
#endregion

#region Task7
// 7. Ədədlərin cəmi
// Müsbət n tam ədədini daxil edin. Dövrdən istifadə edərək 1-dən n-ə qədər bütün tam ədədlərin cəmini hesablayıb göstərin. Hər iki sərhəd daxildir.
static void ConsecutiveNumbersSum()
{
    Console.Write("Müsbət tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum > 0)
    {
        int sum = 0;
        for (int i = 1; i < intNum + 1; i++)
        {
            sum += i;
        }
        Console.WriteLine($"1 və {intNum} aralığındakı bütün tam ədədlərin cəmi: {sum}");
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//ConsecutiveNumbersSum();
#endregion

#region Task8
// 8. Vurma cədvəli
// Bir tam ədəd daxil edin. Onun 1-dən 10-a qədər ədədlərə vurulmasının nəticələrini ekranda göstərin.
static void MultiplicationTable()
{
    Console.Write("Tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum))
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{intNum * i} ");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//MultiplicationTable();
#endregion

#region Task9
// 9. Həftəlik kitab oxuma
// 7 günün hər biri üçün oxunan səhifə sayını növbə ilə daxil edin. Həftə ərzində oxunan səhifələrin ümumi sayını hesablayıb göstərin.
static void WeeklyBookReading()
{
    int result = 0;
    for (int i = 1; i <= 7; i++)
    {
        Console.Write($"{i}-ci gün oxunan səhifə sayı: ");
        string page = Console.ReadLine();
        if (int.TryParse(page, out int intPage) && intPage >= 0)
        {
            result += intPage;
        }
        else
        {
            Console.WriteLine("Düzgün say daxil edin.");
            i--;
        }
    }
    Console.Write($"Ümumi oxunan səhifə sayı: {result}");
}
//WeeklyBookReading();
#endregion

#region Task10
// 10. Geri sayım
// Müsbət n tam ədədini daxil edin. n-dən başlayaraq 1-ə qədər ədədləri azalan sıra ilə ekranda göstərin.
static void Countdown()
{
    Console.Write($"Müsbət tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum > 0)
    {
        for (int i = intNum; i > 0; i--)
        {
            Console.Write($"{i} ");
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//Countdown();
#endregion

#region Task11
// 11. Sinifdə imtahan nəticələri
// Tələbə sayını, sonra hər tələbənin 0-100 aralığında balını daxil edin. 51 və daha çox bal alanlar imtahandan keçir. Keçən və kəsilən tələbələrin sayını göstərin.
static void ExamResults()
{
    Console.Write($"Tələbə sayını daxil edin: ");
    string student = Console.ReadLine();

    if (int.TryParse(student, out int intStudent) && intStudent > 0)
    {
        int count = 0;
        for (int i = 1; i <= intStudent; i++)
        {
            Console.Write($"{i}-ci tələbənin balını daxil edin: ");
            string point = Console.ReadLine();
            if (byte.TryParse(point, out byte intPoint) && intPoint >= 0 && intPoint <= 100)
            {
                if (intPoint >= 51)
                {
                    count++;
                }
            }
            else
            {
                Console.WriteLine("Düzgün bal daxil edin.");
                i--;
            }
        }
        Console.Write($"İmtahandan keçən tələbələrin sayı: {count} \n");
        Console.Write($"İmtahandan kəsilən tələbələrin sayı: {intStudent - count}");
    }
    else
    {
        Console.WriteLine("Düzgün say daxil edin.");
    }
}
//ExamResults();
#endregion

#region Task12
// 12. Müsbət ədədlərin cəmi
// Neçə ədəd daxil ediləcəyini bildirmək üçün müsbət n tam ədədini daxil edin. Sonra n tam ədədi növbə ilə daxil edin. Yalnız müsbət ədədlərin cəmini hesablayıb göstərin.
static void SumPositiveNumbers()
{
    Console.Write($"Ədəd sayını daxil edin: ");
    string count = Console.ReadLine();

    if (int.TryParse(count, out int intCount) && intCount > 0)
    {
        float sum = 0;
        for (int i = 1; i <= intCount; i++)
        {
            Console.Write($"{i}-ci ədədi daxil edin: ");
            string num = Console.ReadLine();
            if (float.TryParse(num, out float intNum))
            {
                if (intNum > 0)
                {
                    sum += intNum;
                }
            }
            else
            {
                Console.WriteLine("Düzgün ədəd daxil edin.");
                i--;
            }
        }
        Console.WriteLine($"Müsbət ədədlərin cəmi: {sum}");
    }
    else
    {
        Console.WriteLine("Düzgün say daxil edin.");
    }
}
//SumPositiveNumbers();
#endregion

// Alqoritm
#region Task7
// 7. Ədədi tərsinə çevirin
// Müsbət tam ədəd daxil edin. Tam bölmə və qalıqdan istifadə edərək rəqəmlərini tərsinə düzün və nəticəni göstərin. Nümunə: 472 → 274; 1200 → 21.
static void ReverseNumber()
{
    Console.Write("Müsbət tam ədəd daxil edin: ");
    string num = Console.ReadLine();
    
    if (int.TryParse(num, out int intNum) && intNum > 0)
    {
        while (intNum % 10 == 0)
        {
            intNum = intNum / 10;
        }
        int reverse = 0;
        for (int i = intNum; i > 0; i = i / 10)
        {
            int m = i % 10;
            reverse = reverse * 10 + m;
        }
        Console.WriteLine(reverse);
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//ReverseNumber();
#endregion

#region Task8
// 8. Fibonacci ardıcıllığı 
// Müsbət n tam ədədini daxil edin. Fibonacci ardıcıllığının ilk n ədədini göstərin. Ardıcıllıq 0 və 1 ilə başlayır; hər sonrakı ədəd əvvəlki iki ədədin cəmidir.
// Nümunə: n = 70, 1, 1, 2, 3, 5, 8
static void Fibonacci()
{
    Console.Write("Müsbət tam ədəd daxil edin: ");
    string num = Console.ReadLine();

    if (int.TryParse(num, out int intNum) && intNum > 0)
    {
        int a = 0;
        int b = 1;
        int c = 0;
        for (int i = 0; i < intNum; i++)
        {
            Console.Write($"{a} ");
            c = a;
            a = a + b;
            b = c;
        }
    }
    else
    {
        Console.WriteLine("Düzgün ədəd daxil edin.");
    }
}
//Fibonacci();
#endregion

#region Task10
// 10. Siyahıdakı ən böyük ədəd
// Əvvəlcə neçə ədəd daxil ediləcəyini bildirən müsbət n tam ədədini, sonra həmin n tam ədədi daxil edin. Ən böyük qiyməti tapın. Alqoritm bütün ədədlər mənfi olduqda da düzgün işləməlidir.
static void MaxNumber()
{
    Console.Write($"Ədəd sayını daxil edin: ");
    string count = Console.ReadLine();

    if (int.TryParse(count, out int intCount) && intCount > 0)
    {
        float[] arr = new float[intCount];
        for (int i = 1; i <= intCount; i++)
        {
            Console.Write($"{i}-ci ədədi daxil edin: ");
            string num = Console.ReadLine();
            if (float.TryParse(num, out float fNum))
            {
                arr[i-1] = fNum;
            }
            else
            {
                Console.WriteLine("Düzgün ədəd daxil edin.");
                i--;
            }
        }

        float maxNum = arr[0];
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > maxNum)
            {
                maxNum = arr[i];
            }
        }
        Console.WriteLine($"Siyahıdakı ən böyük ədəd: {maxNum}");
    }
    else
    {
        Console.WriteLine("Düzgün say daxil edin.");
    }
}
//MaxNumber();
#endregion

#region Task11
// 11. Cəm 100-ə çatana qədər
// Müsbət tam ədədləri bir-bir daxil edin. Cəm 100-ə çatdıqda və ya 100-ü keçdikdə girişi dayandırın. Yekun cəmi və qəbul edilən ədədlərin sayını göstərin. Sıfır və mənfi ədədləri qəbul etməyin.
static void Sum100()
{
    int sum = 0;
    while (sum < 100)
    {
        Console.Write("Müsbət tam ədəd daxil edin: ");
        string num = Console.ReadLine();

        if (int.TryParse(num, out int intNum) && intNum > 0)
        {
            sum += intNum;
        }
        else
        {
            Console.WriteLine("Düzgün ədəd daxil edin.");
        }
    }
    
}
//Sum100();
#endregion

#region Task12
// 12. Şifrə üçün üç cəhd
// Düzgün şifrəni Code123 qəbul edin. İstifadəçiyə ən çox 3 cəhd verin. Şifrə düzgün daxil edilərsə, "Giriş uğurludur" göstərib alqoritmi dayandırın. Üç uğursuz cəhddən sonra "Giriş bloklandı" göstərin.
static void PasswordAttempt()
{
    string pass = "Code123";
    byte attempt = 3;

    while (attempt > 0)
    {
        Console.Write($"İstifadəçi parolunu daxil edin (Cəhd sayınız - {attempt}): ");
        string userPass = Console.ReadLine();

        if (pass == userPass)
        {
            Console.WriteLine("Giriş uğurludur.");
            break;
        }
        else attempt--;
    }
    if (attempt == 0) Console.WriteLine("Giriş bloklandı.");
}
//PasswordAttempt();
#endregion