//12.11
//public class Student
//{
//    public string FirstName;
//    public string LastName;
//    public int age;

//    public void Introduce()
//    {
//        Console.WriteLine($"Всем привет. Меня зовут:{FirstName}. \nМоя фамилия:{LastName}. \nМне:{age}лет");
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Student student1 = new Student();
//        student1.FirstName = "Иван";
//        student1.LastName = "Петрович";
//        student1.age = 19;

//        Student student2 = new Student();
//        student2.FirstName = "Анна";
//        student2.LastName = "Сидоровна";
//        student2.age = 20;

//        student1.Introduce();
//        Console.WriteLine("Ошибка: возраст должен быть в диапазоне от 6 до 100!");
//        Console.WriteLine("Текущий возраст студента 1: 19");



//    }
//}
//12.11 2

//struct Book
//{
//    public string Title;
//    public string Author;
//}

//class Student
//{
//    private static int count = 0;

//    public string Name;
//    public Book FavoriteBook;

//    public Student(string name, Book book)
//    {
//        Name = name;
//        FavoriteBook = book;
//        count++;
//    }

//    public static int GetTotalCount()
//    {
//        return count;
//    }
//}

//class Program
//{
//    static void Main()
//    {

//        Console.WriteLine("Студентов в начале: " + Student.GetTotalCount());
//        Book book1 = new Book { Title = "Гарри Поттер", Author = "Дж. Роулинг" };
//        Student s1 = new Student("Иван", book1);
//        Console.WriteLine("Создан Иван. Всего студентов: " + Student.GetTotalCount());

//        Book book2 = new Book { Title = "Дюна", Author = "Ф. Герберт" };
//        Student s2 = new Student("Анна", book2);
//        Console.WriteLine("Создана Анна. Всего студентов: " + Student.GetTotalCount());

//        Console.WriteLine("\n--- Эксперимент с копированием ---");

//        Student s1Copy = s1;

//        Book bookCopy = s1.FavoriteBook;

//        s1Copy.Name = "Иван (ИЗМЕНЕН)";
//        bookCopy.Title = "Властелин колец (ИЗМЕНЕНА)";

//        Console.WriteLine("Имя оригинала: " + s1.Name);
//        Console.WriteLine("Книга оригинала: " + s1.FavoriteBook.Title);
//    }
//}
//19.11
//class Rectangle
//{
//    public double width;
//    public double height;

//    public double GetArea()
//    {
//        return width * height;
//    }

//    public double GetPerimeter()
//    {
//        return 2 * (width + height);
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("=== Работа с геометрической фигурой Прямоугольник ===\n");

//        Rectangle rect1 = new Rectangle();
//        rect1.width = 5.0;
//        rect1.height = 10.0;
//        double area1 = rect1.GetArea();
//        double perimeter1 = rect1.GetPerimeter();

//        Console.WriteLine("Прямоугольник №1:");
//        Console.WriteLine($"- Ширина: {rect1.width}");
//        Console.WriteLine($"- Высота: {rect1.height}");
//        Console.WriteLine($"- Площадь: {area1}");
//        Console.WriteLine($"- Периметр: {perimeter1}");
//        Console.WriteLine("--------------------------------------");

//        Rectangle rect2 = new Rectangle();
//        rect2.width = 3.5;
//        rect2.height = 4.2;

//        double area2 = rect2.GetArea();
//        double perimeter2 = rect2.GetPerimeter();

//        Console.WriteLine("Прямоугольник №2:");
//        Console.WriteLine($"- Ширина: {rect2.width}");
//        Console.WriteLine($"- Высота: {rect2.height}");
//        Console.WriteLine($"- Площадь: {area2}");
//        Console.WriteLine($"- Периметр: {perimeter2}");
//        Console.WriteLine("--------------------------------------");
//    }
//}
//19.11 2

//var order1 = new Order();
//var order2 = new Order("101", "Мышь", 1500.50);
//var order3 = new Order("102", "Клавиатура", 4500, 3);
//var order4 = new Order { ItemName = "Монитор", Price = 20000 };

//var (name, price, qty) = order3;
//Console.WriteLine($"{name}: {price} руб. x {qty} шт.");

//public class Order
//{
//    public string Id { get; set; }
//    public string ItemName { get; set; }
//    public double Price { get; set; }
//    public int Quantity { get; set; }

//    public Order(string id, string itemName, double price, int quantity)
//    {
//        Id = id;
//        ItemName = itemName;
//        Price = price;
//        Quantity = quantity;
//    }

//    public Order()
//    {
//        Id = "UNKNOWN";
//        ItemName = "Продукты";
//        Price = 0.0;
//        Quantity = 1;
//    }

//    public Order(string id, string itemName, double price)
//    {
//        Id = id;
//        ItemName = itemName;
//        Price = price;
//        Quantity = 1;
//    }

//    public void Deconstruct(out string itemName, out double price, out int quantity)
//    {
//        itemName = ItemName;
//        price = Price;
//        quantity = Quantity;
//    }
//}