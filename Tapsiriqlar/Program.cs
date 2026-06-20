#region Musbet ve ya menfi
//Console.WriteLine("Eded daxil edin:");
//int eded = int.Parse(Console.ReadLine());
//string netice = eded > 0 ? "Musbet" : "Menfi";
//Console.WriteLine(netice);
#endregion

#region Muqayise
//int a = 50;
//int b = 10;
//string muqayise = a > b ? "a boyukdur b-den" : "a kicikdir b-den";
//Console.WriteLine(muqayise);
#endregion


#region Telebenin balina esasen qiymetlendirme
//Console.WriteLine("Telebenin balini daxil edin:");
//bool stringToInt = int.TryParse(Console.ReadLine(), out int bal);

//switch (bal)
//{
//    case > 90:
//        Console.WriteLine("A");
//        break;
//    case > 80:
//        Console.WriteLine("B");
//        break;
//    case > 70:
//        Console.WriteLine("C");
//        break;
//    case > 60:
//        Console.WriteLine("D");
//        break;
//    case >= 50:
//        Console.WriteLine("E");
//        break;
//    case < 50:
//        Console.WriteLine("Telebe kesilib");
//        break;
//}
#endregion


#region Heftenin gunleri
//Console.WriteLine("Eded daxil edin:");
//int eded = int.Parse(Console.ReadLine());

//switch (eded)
//{
//    case 1:
//        Console.WriteLine("Bazar ertesi:");
//        break;
//    case 2:
//        Console.WriteLine("Cersembe axsami");
//        break;
//    case 3:
//        Console.WriteLine("Cersenbe");
//        break;
//    case 4:
//        Console.WriteLine("Cume axsami");
//        break;
//    case 5:
//        Console.WriteLine("Cume");
//        break;
//    case 6:
//        Console.WriteLine("Senbe");
//        break;
//    case 7:
//        Console.WriteLine("Bazar");
//        break;
//    case > 7 or <= 0:
//        Console.WriteLine("Duzgun eded daxil edin");
//        break;
//}
#endregion

#region Kalkulyator
//Console.WriteLine("Birinci ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("Ikinci ededi daxil edin");
//int b = int.Parse(Console.ReadLine());
//Console.WriteLine("Operator secin: +,-,*, /");
//char emeliyyat = Convert.ToChar(Console.ReadLine());
//switch (emeliyyat)
//{
//    case '+':
//        Console.WriteLine(a + b);
//        break;
//    case '-':
//        Console.WriteLine(a - b);
//        break;
//    case '*':
//        Console.WriteLine(a * b);
//        break;
//    case '/':
//        Console.WriteLine(a / b);
//        break;
//}
#endregion

//Console.WriteLine("Birinci ededi daxil edin");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("Ikinci ededi daxil edin");
//int b = int.Parse(Console.ReadLine());
//bool isOnline = a > b;
//if(isOnline)
//{
//    Console.WriteLine("User online");
//} else
//{
//    Console.WriteLine("Not online");
//}

//int t = Convert.ToInt32(Console.ReadLine());
//int age = t;
//bool isAdult = age >= 18;
//Console.WriteLine(isAdult ? "Adult" : "Not adult");

//int a = 5;
//int b = 5;
//bool beraberdirmi = a == b;
//Console.WriteLine(beraberdirmi ? "Beraberdir" : "Berarber deyil");

//int a = int.Parse(Console.ReadLine());
//int b = 5;
//Console.WriteLine(a > b ? "A boyukdur" : "B boyukdur");

//int number = int.Parse(Console.ReadLine());
//bool musbetdir = number > 0;
//if (musbetdir)
//{
//    Console.WriteLine("Musbetdir");
//}
//else
//{
//    Console.WriteLine("Menfidir");
//}

//bool hasTicket = true;
//bool hasMoney = true;

//if (hasTicket && hasMoney)
//{
//    Console.WriteLine("Daxil ola biler");
//} else
//{
//    Console.WriteLine("Daxil ola bilmez");
//}

//bool isStudent = true;
//Console.WriteLine(!isStudent);

//int x = int.Parse(Console.ReadLine());
//Console.WriteLine(30 >= x && x >= 20 ? "intervaldadir" : "intervalda deyil");

//int temp = int.Parse(Console.ReadLine());
//Console.WriteLine(temp > 30 ? "Istidir" : "Soyuqdur");

//bool isTeacher = false;
//bool isDirector = true;

//if(isTeacher || isDirector)
//{
//    Console.WriteLine("Daxil ola biler");
//}
//else
//{
//    Console.WriteLine("Daxil ola bilmez");
//}

//char herf = Convert.ToChar(Console.ReadLine().ToUpper());
//if (herf == 'A')
//{
//    Console.WriteLine("Dogru herf");
//} else
//{
//    Console.WriteLine("Yanlish herf");
//}

//char herf = 'E';
//char[] saitler = { 'A', 'E', 'I', 'O', 'U' };
//if (Array.Exists(saitler, h => h == herf))
//{
//    Console.WriteLine("Saitdir");
//}
//else
//{
//    Console.WriteLine("Samitdir");
//}

//char herf = 'A';
//Console.WriteLine(char.IsUpper(herf) ? char.ToLower(herf) : herf);

//char herf = 'm';

//if (char.IsLower(herf))
//{
//    Console.WriteLine(char.ToUpper(herf));
//}

//char c = '7';
//int number = (int)c;
//Console.WriteLine(number);

//char a = 'A';
//char a2 = 'A';

//if(a == a2)
//{
//    Console.WriteLine("Eynidir");
//}
//else
//{
//    Console.WriteLine("Eyni deyil");
//}

//int age = 20;
//char gender = 'M';

//if (age >= 18 && gender == 'M')
//{
//    Console.WriteLine("Yetkin kishi");
//}

char c = '3';

if (char.IsDigit(c))
{
    Console.WriteLine("Digit");

}
else
{
    Console.WriteLine("Reqem deyil");
}