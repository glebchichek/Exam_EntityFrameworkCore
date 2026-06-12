namespace Exam_EntityFramework.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public int PublisherId { get; set; }
    public int GenreId { get; set; }
    public int PageCount { get; set; }
    public int Year { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int? IsSequelOf { get; set; }
    public int StockQuantity { get; set; }
    public bool IsOnSale { get; set; }
    public decimal? SaleDiscount { get; set; }
    
    public Author Author { get; set; }
    public Publisher Publisher { get; set; }
    public Genre Genre { get; set; }
    public Book SequelOf { get; set; }
}