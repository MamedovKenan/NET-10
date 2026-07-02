// task 1

using static System.Runtime.InteropServices.JavaScript.JSType;

int[] arr = { 50, 10, 20, 1, 30, 40, 110, 60, 70, 80, 78, 90, 100 };

MyArray array = new MyArray(arr);
array.Show();
Console.WriteLine("Write some information: ");
string sometxt = Console.ReadLine();
array.Show(sometxt);

// task 2

Console.WriteLine("Max: " + array.Max());
Console.WriteLine("Min: " + array.Min());
Console.WriteLine("Avarage: " + array.Avg());
Console.WriteLine("Search 100: " + array.Search(100));
Console.WriteLine("Search 99: " + array.Search(99));


// task 3 
Console.WriteLine("Исходный массив:");
array.Show();

Console.WriteLine("Сортировка по возрастанию:");
array.SortAsc();
array.Show();

Console.WriteLine("Сортировка по убыванию:");
array.SortDesc();
array.Show();

Console.WriteLine("SortByParam(true):");
array.SortByParam(true);
array.Show();

Console.WriteLine("SortByParam(false):");
array.SortByParam(false);
array.Show();


// task 4
Circle circle = new Circle(10);
Rectangle rectangle = new Rectangle(4, 6);
Triangle triangle = new Triangle(3, 4, 5);

Console.WriteLine("Круг:");
Console.WriteLine("Площадь = " + circle.CalculateArea());
Console.WriteLine("Периметр = " + circle.CalculatePerimeter());
Console.WriteLine();
Console.WriteLine("Прямоугольник:");
Console.WriteLine("Площадь = " + rectangle.CalculateArea());
Console.WriteLine("Периметр = " + rectangle.CalculatePerimeter());
Console.WriteLine();
Console.WriteLine("Треугольник:");
Console.WriteLine("Площадь = " + triangle.CalculateArea());
Console.WriteLine("Периметр = " + triangle.CalculatePerimeter());
Console.WriteLine();

// task 5
Car car = new Car();
Motorcycle motorcycle = new Motorcycle();

Console.WriteLine(" Автомобиль ");
car.StartEngine();
car.Drive();
car.StopEngine();

Console.WriteLine();

Console.WriteLine(" Мотоцикл ");
motorcycle.StartEngine();
motorcycle.Drive();
motorcycle.StopEngine();

interface IOutput
{
    void Show();
    void Show(string info);
}

interface IDrivable
{
    void StartEngine();
    void StopEngine();
    void Drive();
}

interface IMath
{
    int Max();
    int Min();
    float Avg();
    bool Search(int valueToSearch);
}

interface ISort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}


class MyArray : IOutput, IMath, ISort
{
   
    public int[] numbers;
    public MyArray(int[] array)
    {
        numbers = array;
    }
    

    public void Show()
    {
        Console.WriteLine("Array elements: ");
        foreach (var item in numbers)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }

    public void Show(string info)
    {
        Console.WriteLine("Array elements: ");
        foreach (var item in numbers)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
        Console.WriteLine(info);
    }

    public int Max()
    {
        int max = numbers[0];

        foreach (int item in numbers)
        {
            if (item > max)
                max = item;
        }

        return max;
    }

    public int Min()
    {
        int min = numbers[0];

        foreach (int item in numbers)
        {
            if (item < min)
                min = item;
        }

        return min;
    }

    public float Avg()
    {
        int sum = 0;

        foreach (int item in numbers)
        {
            sum += item;
        }

        return (float)sum / numbers.Length;
    }

    public bool Search(int valueToSearch)
    {
        foreach (int item in numbers)
        {
            if (item == valueToSearch)
                return true;
        }

        return false;
    }

    public void SortAsc()
    {
        Array.Sort(numbers);
    }

    public void SortDesc()
    {
        Array.Sort(numbers);
        Array.Reverse(numbers);
    }

  
    public void SortByParam(bool isAsc)
    {
        if (isAsc)
            SortAsc();
        else
            SortDesc();
    }
}





interface IShape
{
    double CalculateArea();
    double CalculatePerimeter();
}

class Circle : IShape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }
}


class Rectangle : IShape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public double CalculateArea()
    {
        return Width * Height;
    }

    public double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }
}


class Triangle : IShape
{
    public double A { get; set; }
    public double B { get; set; }
    public double C { get; set; }

    public Triangle(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
    }

    public double CalculateArea()
    {
        double p = CalculatePerimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }

    public double CalculatePerimeter()
    {
        return A + B + C;
    }
}

class Car : IDrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Двигатель автомобиля запущен.");
    }

    public void StopEngine()
    {
        Console.WriteLine("Двигатель автомобиля остановлен.");
    }

    public void Drive()
    {
        Console.WriteLine("Автомобиль едет.");
    }
}


class Motorcycle : IDrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Двигатель мотоцикла запущен.");
    }

    public void StopEngine()
    {
        Console.WriteLine("Двигатель мотоцикла остановлен.");
    }

    public void Drive()
    {
        Console.WriteLine("Мотоцикл едет.");
    }
}
