namespace FnacDarty.TechnicalTest.Library.WebApi.Models
{
    using System.Text.Json.Serialization;

    public class BorrowRequest
    {
        [JsonPropertyName("customerId")]
        public required int CustomerId { get; set; }

        [JsonPropertyName("bookIds")]
        public required List<int> BookIds { get; set; }
    }
    public class BorrowResponse
    {
        public List<BorrowedBook> BorrowedBooks { get; set; } = [];
        public List<RejectedBook> RejectedBooks { get; set; } = [];
    }

    public class BorrowedBook
    {
        public int BookId { get; set; }
        public DateTime DueAt { get; set; }
    }

    public class RejectedBook
    {
        public int BookId { get; set; }
        public ReasonCode ReasonCode { get; set; }
        public string? ReasonLabel { get; set; }
    }

    public enum ReasonCode
    {
        NOT_FOUND,
        NOT_AVAILABLE,
        LIMIT_REACHED,
        LOAN_OVERDUE
    }
}