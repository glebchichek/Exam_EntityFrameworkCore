namespace Exam_EntityFramework.Models;

public class Reservation
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string UserLogin { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsCompleted { get; set; }
}