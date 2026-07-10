using FnacDarty.TechnicalTest.Library.Domain.Entities;

namespace FnacDarty.TechnicalTest.Library.Domain.Interfaces
{
    public interface ILibraryService
    {
        void AddBook(string Title, string Author);
        IReadOnlyCollection<Book> GetAllBooks();
        Book GetBookById(int bookId);
        bool IsBookAvailable(int bookId);
        void BorrowBooks(int customerId, int bookId, DateTime dueDate);
    }
}