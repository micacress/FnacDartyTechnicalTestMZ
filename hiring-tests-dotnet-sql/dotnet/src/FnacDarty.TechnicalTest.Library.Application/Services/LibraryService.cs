using FnacDarty.TechnicalTest.Library.Domain.Entities;
using FnacDarty.TechnicalTest.Library.Domain.Interfaces;

namespace FnacDarty.TechnicalTest.Library.Domain.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ICustomerRepository _customerRepository;

        public LibraryService(IBookRepository bookRepository, ICustomerRepository customerRepository)
        {
            _bookRepository = bookRepository;
            _customerRepository = customerRepository;
        }

        public IReadOnlyCollection<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }

        public void AddBook(string title, string author)
        {
            var allBooks = _bookRepository.GetAll();
            var id = allBooks.Count == 0 ? 1 : allBooks.Max(b => b.Id) + 1;
            var book = new Book(id, title, author);

            _bookRepository.Add(book);
        }

        /// <summary>
        /// Get book by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Book GetBookById(int id)
        {
            var allBooks = _bookRepository.GetAll();
            var book = allBooks.FirstOrDefault(x => x.Id == id) ?? null;
            return book;
        }

        public bool IsBookAvailable (int bookId)
        {
            var allbooks = _bookRepository.GetAll();
            
            var customers = _customerRepository.Get();

            //Verifie parmis les users s'il existe un emprunt pour le livre donné qui n'a pas été retourné
            bool hasActiveLoan = customers
                .SelectMany(c => c.BorrowedBooks)
                .Any(loan => loan.BookId == bookId && loan.ReturnedAt == null);

            //if hasActiveLoan is true, the book is not available, otherwise it is available
            return !hasActiveLoan;
        }

        /// <summary>
        /// Borrow a book for a customer by creating a new Loan and adding it to the customer's borrowed books.
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="bookId"></param>
        /// <param name="dueDate"></param>
        public void BorrowBooks(int customerId, int bookId, DateTime dueDate)
        {
            var customer = _customerRepository.GetCustomerById(customerId);
            var book = GetBookById(bookId);
           
            // Create a new loan and add it to the customer's borrowed books
            var loan = new Loan(
                id: GenerateLoanId(),
                customerId: customer.Id,
                bookId: book.Id,
                borrowedAt: DateTime.Now,
                dueAt: dueDate,
                returnedAt: null
            );
            if (customer.BorrowedBooks is List<Loan> mutableList)
            {
                mutableList.Add(loan);
            }
            else
            {
                var newList = customer.BorrowedBooks.ToList();
                newList.Add(loan);
                customer.BorrowedBooks = newList;
            }
        }


        /// <summary>
        /// Compute the next Loan Id by scanning all existing loans.
        /// Returns 1 when there is no existing loan.
        /// </summary>
        public int GenerateLoanId()
        {
            var customers = _customerRepository.Get();
            var maxId = customers
                .SelectMany(c => c.BorrowedBooks)
                .Select(l => l.Id)
                .DefaultIfEmpty(0)
                .Max();

            return maxId + 1;
        }
    }
}
