#region 1.1

//int[] arr = { 1, 2, 3, 4, 5 };
//int value = 5;

//Console.Write("Metoddan evvel ");
//foreach (int i in arr)
//{
//    Console.Write(i+" ");
//}

//Console.WriteLine("");

//Increase(ref arr, 5);

//Console.Write("Metoddan sonra ");
//foreach(int i in arr)
//{
//    Console.Write(i+" ");
//}

//static void Increase(ref int[] arr, int value)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        arr[i] += value;

//    }
//}
#endregion
#region 1.2
//double balance = 100;
//Console.WriteLine("Enter amount: ");
//double amount=Convert.ToDouble(Console.ReadLine());


//Withdraw(ref balance, amount);
//Console.WriteLine($"Balance: {balance}");
//static void Withdraw(ref double balance ,double amount)
//{
//    if (balance < amount)
//    {
//        Console.WriteLine("Not enough balance");
//    }
//    else
//    {
//        balance-=amount;
//    }
//}
#endregion
#region 1.3

//int[] arr = { 4, 7, 1, 9, 2 };
//GetMinMax(arr, out int min, out int max);


//static void GetMinMax(int[] arr, out int min, out int max)
//{
//    min = arr[0];
//    max = arr[0];

//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] < min)
//        {
//            min = arr[i];
//        }

//        if (arr[i] > max)
//        {
//            max = arr[i];
//        }
//    }
//    Console.WriteLine($"en kicik element {min}");
//    Console.WriteLine($"en boyuk element {max}");


//}


////loop/dan istifade etmeden yaziliw 
//GetMinMax1(arr, out int min1, out int max1);
//static void GetMinMax1(int[] arr, out int min1, out int max1)
//{
//    Array.Sort(arr);
//    min1 = arr[0];
//    max1 = arr[arr.Length - 1];
//    Console.WriteLine($"en kicik element {min1}");
//    Console.WriteLine($"en boyuk element {max1}");

//}

#endregion
#region 1.4


//int number = 9;

//Console.WriteLine(ProcessNumber(ref  number,out bool isEven));

//static bool ProcessNumber(ref int number, out bool isEven)
//{
//    number *= 2;

//    if (number % 2 == 0)
//    {
//        isEven = true;
//    Console.WriteLine(number);

//    }
//    else
//    {
//        isEven = false;
//        Console.WriteLine(number);
//    }
//        return isEven;

//}

#endregion
#region 2.1
//Book Book = new Book();
//Book.Name = "Salam";
//Book.Price = 45.54;
//Book.Author = "SA";
//Book.ShowInfo();

//class Product
//{
//    public string Name;
//    public double Price;

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Name: {Name}");
//        Console.WriteLine($"Price: {Price}");
//    }
//}

//class Book : Product
//{
//    public string Author;     
//    public  void ShowInfo()
//    {
        
//        Console.WriteLine($"Name: {Name}");
//        Console.WriteLine($"Price: {Price}");
//        Console.WriteLine($"Author: {Author}");
//    }
//}
 
#endregion