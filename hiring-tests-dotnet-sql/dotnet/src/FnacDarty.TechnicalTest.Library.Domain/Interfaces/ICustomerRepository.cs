using FnacDarty.TechnicalTest.Library.Domain.Entities;

namespace FnacDarty.TechnicalTest.Library.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        IReadOnlyCollection<Customer> Get();
        Customer GetCustomerById(int id);
        bool HasReachedBorrowLimit(int id);
        bool HasAnyLoanOverdue(int id);
    }
}