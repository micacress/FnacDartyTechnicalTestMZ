using FnacDarty.TechnicalTest.Library.Domain.Entities;
using FnacDarty.TechnicalTest.Library.Domain.Interfaces;
using FnacDarty.TechnicalTest.Library.Models;
using FnacDarty.TechnicalTest.Library.WebApi.Models;
using Microsoft.AspNetCore.Mvc;


namespace FnacDarty.TechnicalTest.Library.Controllers
{
    [ApiController]
    [Route("api/library")]
    public class LibraryController : ControllerBase
    {
        private readonly ILibraryService _bookService;
        private readonly ICustomerRepository _customerRepository;

        public LibraryController(ILibraryService bookService, ICustomerRepository customerRepository)
        {
            _bookService = bookService;
            _customerRepository = customerRepository;
        }

        [HttpGet("getAllBooks")]
        public IActionResult GetAllBooks()
        {
            var books = _bookService.GetAllBooks();

            return Ok(books);
        }

        [HttpPost("addBook")]
        public IActionResult AddBook([FromForm] AddBookRequest request)
        {
            _bookService.AddBook(request.Title, request.Author);

            return Ok();
        }

        /// <summary>
        /// Endpoint to borrow books for a customer. Validates the request, checks customer existence, and processes borrowing.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("borrow")]
        public IActionResult BorrowBooks([FromBody] BorrowRequest request)
        {
            #region VALIDATE REQUEST
            if (request.CustomerId <= 0)
            {
                return BadRequest("L'id du client doit être renseigné");
            }
            if (request.BookIds == null || request.BookIds.Count == 0)
            {
                return BadRequest("La liste des livres à emprunter doit être renseignée");
            }
            #endregion


            #region CHECK CUSTOMER 
            Customer customer;
            try
            {
                customer = _customerRepository.GetCustomerById(request.CustomerId);

                if (customer == null)
                {
                    return NotFound($"Le client est introuvable");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération du client : {ex.Message}");
            }
            #endregion

            #region PROCESS BORROWING

            var response = new BorrowResponse
            {
                BorrowedBooks = [],
                RejectedBooks = []
            };

            try
            {
                foreach (var bookId in request.BookIds)
                {
                    response = ProcessBookBorrowingAsync(customer.Id, bookId, response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors du traitement de l'emprunt : {ex.Message}");
            }
            #endregion
        }


        #region PRIVATE METHODS

        /// <summary>
        /// PROCESS BOOK BORROWING
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="bookId"></param>
        /// <param name="response"></param>
        private BorrowResponse ProcessBookBorrowingAsync(int customerId, int bookId, BorrowResponse response)
        {
            var book = _bookService.GetBookById(bookId);
            var isrejected = false;
            var isLimitReached = false;
            var isLoanOverdue = false;

            if (book == null)
            {
                response.RejectedBooks.Add(CreateRejectedBook(bookId, ReasonCode.NOT_FOUND, GetMessage(ReasonCode.NOT_FOUND)));
                isrejected = true;
            }

            if (!_bookService.IsBookAvailable(bookId))
            {
                response.RejectedBooks.Add(CreateRejectedBook(bookId, ReasonCode.NOT_AVAILABLE, GetMessage(ReasonCode.NOT_AVAILABLE)));
                isrejected = true;
            }
            if (_customerRepository.HasReachedBorrowLimit(customerId))
            {
                response.RejectedBooks.Add(CreateRejectedBook(bookId, ReasonCode.LIMIT_REACHED, GetMessage(ReasonCode.LIMIT_REACHED)));
                isrejected = true;
                isLimitReached = true;
            }

            if (_customerRepository.HasAnyLoanOverdue(customerId))
            {
                response.RejectedBooks.Add(CreateRejectedBook(bookId, ReasonCode.LOAN_OVERDUE, GetMessage(ReasonCode.LOAN_OVERDUE)));
                isrejected = true;
                isLoanOverdue = true;
            }

            //if the customer has reached the borrow limit or has any overdue loans, reject the borrowing request even if the book is available and exists
            if (isLimitReached || isLoanOverdue)
            {
                isrejected = true;
            }

            // If all checks pass, proceed to borrow the book
            if (!isrejected)
            {
                var dueDate = DateTime.Now.AddDays(21);
                _bookService.BorrowBooks(customerId, bookId, dueDate);
                response.BorrowedBooks.Add(new BorrowedBook { BookId = bookId, DueAt = dueDate });
            }
            return response;
        }


        /// <summary>
        /// Create a RejectedBook object with the given parameters.
        /// </summary>
        /// <param name="bookId"></param>
        /// <param name="reasonCode"></param>
        /// <param name="reasonLabel"></param>
        /// <returns></returns>
        private static RejectedBook CreateRejectedBook(int bookId, ReasonCode reasonCode, string reasonLabel)
        {
            return new RejectedBook
            {
                BookId = bookId,
                ReasonCode = reasonCode,
                ReasonLabel = reasonLabel
            };
        }

        /// <summary>
        /// Get the message corresponding to a ReasonCode.
        /// </summary>
        /// <param name="reasonCode"></param>
        /// <returns></returns>
        public static string GetMessage(ReasonCode reasonCode)
        {
            return reasonCode switch
            {
                ReasonCode.NOT_FOUND => "Le livre est introuvable.",
                ReasonCode.NOT_AVAILABLE => "Le livre n'est pas disponible actuellement.",
                ReasonCode.LIMIT_REACHED => "Le client a atteint la limite de 3 emprunts simultanés.",
                ReasonCode.LOAN_OVERDUE => "La date d'échéance d'un prêt est dépassée.",
                _ => "Erreur inconnue."
            };
        }
        #endregion
    }
}
