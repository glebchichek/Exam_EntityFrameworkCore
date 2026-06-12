namespace Exam_EntityFramework;
using Models;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;



class Program
{
       private static string _connectionString;
    private static string _currentUser;
    private static bool _isAdmin;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json");
        
        var config = builder.Build();
        _connectionString = config.GetConnectionString("DefaultConnection");
        
        if (!TestConnection()) return;
        
        if (!Login()) return;
        
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Книгарня === Пользователь: {_currentUser} {(_isAdmin ? "(Админ)" : "")}");
            Console.WriteLine("1. Показать все книги");
            Console.WriteLine("2. Добавить книгу (Админ)");
            Console.WriteLine("3. Удалить книгу (Админ)");
            Console.WriteLine("4. Редактировать книгу (Админ)");
            Console.WriteLine("5. Продать книгу");
            Console.WriteLine("6. Списать книгу (Админ)");
            Console.WriteLine("7. Внести книгу в акцию (Админ)");
            Console.WriteLine("8. Отложить книгу для покупателя");
            Console.WriteLine("9. Поиск книг");
            Console.WriteLine("10. Новинки");
            Console.WriteLine("11. Самые популярные книги");
            Console.WriteLine("12. Самые популярные авторы");
            Console.WriteLine("13. Самые популярные жанры");
            Console.WriteLine("0. Выход");
            Console.Write("\nВаш выбор: ");
            
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1": ShowAllBooks(); break;
                case "2": if (_isAdmin) AddBook(); break;
                case "3": if (_isAdmin) DeleteBook(); break;
                case "4": if (_isAdmin) EditBook(); break;
                case "5": SellBook(); break;
                case "6": if (_isAdmin) WriteOffBook(); break;
                case "7": if (_isAdmin) PutOnSale(); break;
                case "8": ReserveBook(); break;
                case "9": SearchBooks(); break;
                case "10": ShowNewBooks(); break;
                case "11": ShowMostPopularBooks(); break;
                case "12": ShowMostPopularAuthors(); break;
                case "13": ShowMostPopularGenres(); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    
    static bool TestConnection()
    {
        try
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            db.Open();
            Console.WriteLine("Подключение к базе данных успешно!");
            Console.ReadKey();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка подключения: {ex.Message}");
            return false;
        }
    }
    
    static bool Login()
    {
        Console.Clear();
        Console.WriteLine("=== Вход в систему ===");
        Console.Write("Логин: ");
        var login = Console.ReadLine();
        Console.Write("Пароль: ");
        var password = Console.ReadLine();
        
        using IDbConnection db = new SqlConnection(_connectionString);
        var user = db.QueryFirstOrDefault<User>(
            "select * from Users where Login = @Login and PasswordHash = @Password",
            new { Login = login, Password = password });
        
        if (user != null)
        {
            _currentUser = user.Login;
            _isAdmin = user.IsAdmin;
            return true;
        }
        
        Console.WriteLine("Неверный логин или пароль!");
        Console.ReadKey();
        return false;
    }
    
    static void ShowAllBooks()
    {
        Console.Clear();
        using IDbConnection db = new SqlConnection(_connectionString);
        
        var sql = @"
            select b.*, 
                   a.FullName as Author, 
                   p.Name as Publisher, 
                   g.Name as Genre,
                   s.Title as SequelTitle
            from Books b
            join Authors a on b.AuthorId = a.Id
            join Publishers p on b.PublisherId = p.Id
            join Genres g on b.GenreId = g.Id
            left join Books s on b.IsSequelOf = s.Id";
        
        var books = db.Query<dynamic>(sql);
        
        foreach (var b in books)
        {
            Console.WriteLine($"ID: {b.Id} | {b.Title}");
            Console.WriteLine($"   Автор: {b.Author}");
            Console.WriteLine($"   Издательство: {b.Publisher}");
            Console.WriteLine($"   Жанр: {b.Genre}");
            Console.WriteLine($"   Страниц: {b.PageCount}, Год: {b.Year}");
            Console.WriteLine($"   Цена: {b.SellingPrice} грн");
            Console.WriteLine($"   В наличии: {b.StockQuantity} шт.");
            if (b.SequelTitle != null)
                Console.WriteLine($"   Продолжение книги: {b.SequelTitle}");
            if (b.IsOnSale)
                Console.WriteLine($"   АКЦИЯ! Скидка {b.SaleDiscount}%");
            Console.WriteLine();
        }
        Console.ReadKey();
    }
    
    static void AddBook()
    {
        Console.Clear();
        
        using IDbConnection db = new SqlConnection(_connectionString);
        
        var authors = db.Query<Author>("select * from Authors");
        var publishers = db.Query<Publisher>("select * from Publishers");
        var genres = db.Query<Genre>("select * from Genres");
        var books = db.Query<Book>("select * from Books");
        
        Console.WriteLine("=== Добавление новой книги ===");
        
        Console.Write("Название: ");
        var title = Console.ReadLine();
        
        Console.WriteLine("\nВыберите автора:");
        foreach (var a in authors)
            Console.WriteLine($"{a.Id}. {a.FullName}");
        Console.Write("ID автора: ");
        var authorId = int.Parse(Console.ReadLine());
        
        Console.WriteLine("\nВыберите издательство:");
        foreach (var p in publishers)
            Console.WriteLine($"{p.Id}. {p.Name}");
        Console.Write("ID издательства: ");
        var publisherId = int.Parse(Console.ReadLine());
        
        Console.WriteLine("\nВыберите жанр:");
        foreach (var g in genres)
            Console.WriteLine($"{g.Id}. {g.Name}");
        Console.Write("ID жанра: ");
        var genreId = int.Parse(Console.ReadLine());
        
        Console.Write("Количество страниц: ");
        var pageCount = int.Parse(Console.ReadLine());
        
        Console.Write("Год издания: ");
        var year = int.Parse(Console.ReadLine());
        
        Console.Write("Себестоимость: ");
        var costPrice = decimal.Parse(Console.ReadLine());
        
        Console.Write("Цена для продажи: ");
        var sellingPrice = decimal.Parse(Console.ReadLine());
        
        Console.Write("Количество в наличии: ");
        var stock = int.Parse(Console.ReadLine());
        
        Console.WriteLine("\nЯвляется ли книга продолжением? (введите ID книги или 0)");
        foreach (var b in books)
            Console.WriteLine($"{b.Id}. {b.Title}");
        var sequelOf = int.Parse(Console.ReadLine());
        if (sequelOf == 0) sequelOf = 0;
        
        var sql = @"
            insert into Books 
            (Title, AuthorId, PublisherId, GenreId, PageCount, Year, CostPrice, SellingPrice, StockQuantity, IsSequelOf)
            values (@Title, @AuthorId, @PublisherId, @GenreId, @PageCount, @Year, @CostPrice, @SellingPrice, @StockQuantity, @IsSequelOf)";
        
        db.Execute(sql, new
        {
            Title = title,
            AuthorId = authorId,
            PublisherId = publisherId,
            GenreId = genreId,
            PageCount = pageCount,
            Year = year,
            CostPrice = costPrice,
            SellingPrice = sellingPrice,
            StockQuantity = stock,
            IsSequelOf = sequelOf == 0 ? null : (int?)sequelOf
        });
        
        Console.WriteLine("Книга успешно добавлена!");
        Console.ReadKey();
    }
    
    static void DeleteBook()
    {
        Console.Clear();
        Console.Write("Введите ID книги для удаления: ");
        var id = int.Parse(Console.ReadLine());
        
        using IDbConnection db = new SqlConnection(_connectionString);
        db.Execute("delete from Books where Id = @Id", new { Id = id });
        
        Console.WriteLine("Книга удалена!");
        Console.ReadKey();
    }
    
    static void EditBook()
    {
        Console.Clear();
        Console.Write("Введите ID книги для редактирования: ");
        var id = int.Parse(Console.ReadLine());
        
        using IDbConnection db = new SqlConnection(_connectionString);
        var book = db.QueryFirstOrDefault<Book>("select * from Books where Id = @Id", new { Id = id });
        
        if (book == null)
        {
            Console.WriteLine("Книга не найдена!");
            Console.ReadKey();
            return;
        }
        
        Console.WriteLine($"Редактирование: {book.Title}");
        Console.Write($"Новая цена (текущая: {book.SellingPrice}): ");
        var priceInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(priceInput))
            book.SellingPrice = decimal.Parse(priceInput);
        
        Console.Write($"Новое количество (текущее: {book.StockQuantity}): ");
        var stockInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(stockInput))
            book.StockQuantity = int.Parse(stockInput);
        
        db.Execute("update Books set SellingPrice = @Price, StockQuantity = @Stock where Id = @Id",
            new { Price = book.SellingPrice, Stock = book.StockQuantity, Id = id });
        
        Console.WriteLine("Книга обновлена!");
        Console.ReadKey();
    }
    
    static void SellBook()
    {
        Console.Clear();
        Console.Write("Введите ID книги: ");
        var id = int.Parse(Console.ReadLine());
        Console.Write("Количество: ");
        var quantity = int.Parse(Console.ReadLine());
        
        using IDbConnection db = new SqlConnection(_connectionString);
        var book = db.QueryFirstOrDefault<Book>("select * from Books where Id = @Id", new { Id = id });
        
        if (book == null || book.StockQuantity < quantity)
        {
            Console.WriteLine("Недостаточно книг в наличии!");
            Console.ReadKey();
            return;
        }
        
        var price = book.IsOnSale && book.SaleDiscount.HasValue
            ? book.SellingPrice * (1 - book.SaleDiscount.Value / 100)
            : book.SellingPrice;
        
        var total = price * quantity;
        
        db.Execute("update Books set StockQuantity = StockQuantity - @Qty where Id = @Id",
            new { Qty = quantity, Id = id });
        
        db.Execute(@"
            insert into Sales (BookId, Quantity, TotalPrice, SaleDate)
            values (@BookId, @Quantity, @TotalPrice, getdate())",
            new { BookId = id, Quantity = quantity, TotalPrice = total });
        
        Console.WriteLine($"Продажа успешна! Общая сумма: {total} грн");
        Console.ReadKey();
    }
    
    static void WriteOffBook()
    {
        Console.Clear();
        Console.Write("Введите ID книги для списания: ");
        var id = int.Parse(Console.ReadLine());
        Console.Write("Количество для списания: ");
        var quantity = int.Parse(Console.ReadLine());
        
        using IDbConnection db = new SqlConnection(_connectionString);
        var book = db.QueryFirstOrDefault<Book>("select * from Books where Id = @Id", new { Id = id });
        
        if (book == null || book.StockQuantity < quantity)
        {
            Console.WriteLine("Недостаточно книг!");
            Console.ReadKey();
            return;
        }
        
        db.Execute("update Books set StockQuantity = StockQuantity - @Qty where Id = @Id",
            new { Qty = quantity, Id = id });
        
        Console.WriteLine($"Списано {quantity} книг");
        Console.ReadKey();
    }
    
    static void PutOnSale()
    {
        Console.Clear();
        Console.Write("Введите ID книги: ");
        var id = int.Parse(Console.ReadLine());
        Console.Write("Скидка (%): ");
        var discount = decimal.Parse(Console.ReadLine());
        
        using IDbConnection db = new SqlConnection(_connectionString);
        db.Execute(@"
            update Books 
            set IsOnSale = 1, SaleDiscount = @Discount 
            where Id = @Id",
            new { Discount = discount, Id = id });
        
        Console.WriteLine("Акция добавлена!");
        Console.ReadKey();
    }
    
    static void ReserveBook()
    {
        Console.Clear();
        Console.Write("Введите ID книги: ");
        var id = int.Parse(Console.ReadLine());
        Console.Write("Имя покупателя: ");
        var customerName = Console.ReadLine();
        Console.Write("Телефон покупателя: ");
        var phone = Console.ReadLine();
        
        using IDbConnection db = new SqlConnection(_connectionString);
        var book = db.QueryFirstOrDefault<Book>("select * from Books where Id = @Id", new { Id = id });
        
        if (book == null || book.StockQuantity < 1)
        {
            Console.WriteLine("Нет в наличии!");
            Console.ReadKey();
            return;
        }
        
        db.Execute(@"
            insert into Reservations (BookId, UserLogin, CustomerName, CustomerPhone, ExpiryDate)
            values (@BookId, @UserLogin, @CustomerName, @CustomerPhone, dateadd(day, 3, getdate()))",
            new
            {
                BookId = id,
                UserLogin = _currentUser,
                CustomerName = customerName,
                CustomerPhone = phone
            });
        
        Console.WriteLine("Книга отложена на 3 дня!");
        Console.ReadKey();
    }
    
    static void SearchBooks()
    {
        Console.Clear();
        Console.WriteLine("Поиск по:");
        Console.WriteLine("1. Названию");
        Console.WriteLine("2. Автору");
        Console.WriteLine("3. Жанру");
        Console.Write("Выбор: ");
        var choice = Console.ReadLine();
        
        using IDbConnection db = new SqlConnection(_connectionString);
        
        string sql = @"
            select b.*, a.FullName as Author, p.Name as Publisher, g.Name as Genre
            from Books b
            join Authors a on b.AuthorId = a.Id
            join Publishers p on b.PublisherId = p.Id
            join Genres g on b.GenreId = g.Id
            where 1=1";
        
        object param = null;
        
        if (choice == "1")
        {
            Console.Write("Введите название: ");
            var title = Console.ReadLine();
            sql += " and b.Title like @Title";
            param = new { Title = $"%{title}%" };
        }
        else if (choice == "2")
        {
            Console.Write("Введите автора: ");
            var author = Console.ReadLine();
            sql += " and a.FullName like @Author";
            param = new { Author = $"%{author}%" };
        }
        else if (choice == "3")
        {
            Console.Write("Введите жанр: ");
            var genre = Console.ReadLine();
            sql += " and g.Name like @Genre";
            param = new { Genre = $"%{genre}%" };
        }
        
        var books = db.Query<dynamic>(sql, param);
        
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id}. {b.Title} - {b.Author} ({b.Genre}) | {b.SellingPrice} грн | В наличии: {b.StockQuantity}");
        }
        Console.ReadKey();
    }
    
    static void ShowNewBooks()
    {
        Console.Clear();
        using IDbConnection db = new SqlConnection(_connectionString);
        
        var sql = @"
            select top 10 b.*, a.FullName as Author
            from Books b
            join Authors a on b.AuthorId = a.Id
            order by b.Year desc";
        
        var books = db.Query<dynamic>(sql);
        
        Console.WriteLine("=== Новинки ===\n");
        foreach (var b in books)
            Console.WriteLine($"{b.Title} - {b.Author} ({b.Year})");
        Console.ReadKey();
    }
    
    static void ShowMostPopularBooks()
    {
        Console.Clear();
        Console.WriteLine("Выберите период: 1 - день, 2 - неделя, 3 - месяц, 4 - год");
        var period = Console.ReadLine();
        
        string dateFilter = period switch
        {
            "1" => "s.SaleDate >= dateadd(day, -1, getdate())",
            "2" => "s.SaleDate >= dateadd(day, -7, getdate())",
            "3" => "s.SaleDate >= dateadd(month, -1, getdate())",
            "4" => "s.SaleDate >= dateadd(year, -1, getdate())",
            _ => "1=1"
        };
        
        using IDbConnection db = new SqlConnection(_connectionString);
        
        var sql = $@"
            select top 10 b.Title, sum(s.Quantity) as TotalSold
            from Sales s
            join Books b on s.BookId = b.Id
            where {dateFilter}
            group by b.Title
            order by TotalSold desc";
        
        var books = db.Query<dynamic>(sql);
        
        Console.WriteLine("\n=== Самые популярные книги ===\n");
        foreach (var b in books)
            Console.WriteLine($"{b.Title} - продано {b.TotalSold} шт.");
        Console.ReadKey();
    }
    
    static void ShowMostPopularAuthors()
    {
        Console.Clear();
        Console.WriteLine("Выберите период: 1 - день, 2 - неделя, 3 - месяц, 4 - год");
        var period = Console.ReadLine();
        
        string dateFilter = period switch
        {
            "1" => "s.SaleDate >= dateadd(day, -1, getdate())",
            "2" => "s.SaleDate >= dateadd(day, -7, getdate())",
            "3" => "s.SaleDate >= dateadd(month, -1, getdate())",
            "4" => "s.SaleDate >= dateadd(year, -1, getdate())",
            _ => "1=1"
        };
        
        using IDbConnection db = new SqlConnection(_connectionString);
        
        var sql = $@"
            select top 10 a.FullName, sum(s.Quantity) as TotalSold
            from Sales s
            join Books b on s.BookId = b.Id
            join Authors a on b.AuthorId = a.Id
            where {dateFilter}
            group by a.FullName
            order by TotalSold desc";
        
        var authors = db.Query<dynamic>(sql);
        
        Console.WriteLine("\n=== Самые популярные авторы ===\n");
        foreach (var a in authors)
            Console.WriteLine($"{a.FullName} - продано {a.TotalSold} шт.");
        Console.ReadKey();
    }
    
    static void ShowMostPopularGenres()
    {
        Console.Clear();
        Console.WriteLine("Выберите период: 1 - день, 2 - неделя, 3 - месяц, 4 - год");
        var period = Console.ReadLine();
        
        string dateFilter = period switch
        {
            "1" => "s.SaleDate >= dateadd(day, -1, getdate())",
            "2" => "s.SaleDate >= dateadd(day, -7, getdate())",
            "3" => "s.SaleDate >= dateadd(month, -1, getdate())",
            "4" => "s.SaleDate >= dateadd(year, -1, getdate())",
            _ => "1=1"
        };
        
        using IDbConnection db = new SqlConnection(_connectionString);
        
        var sql = $@"
            select top 10 g.Name, sum(s.Quantity) as TotalSold
            from Sales s
            join Books b on s.BookId = b.Id
            join Genres g on b.GenreId = g.Id
            where {dateFilter}
            group by g.Name
            order by TotalSold desc";
        
        var genres = db.Query<dynamic>(sql);
        
        Console.WriteLine("\n=== Самые популярные жанры ===\n");
        foreach (var g in genres)
            Console.WriteLine($"{g.Name} - продано {g.TotalSold} шт.");
        Console.ReadKey();
    }
}