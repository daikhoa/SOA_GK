using LibrarySOA.BorrowService.Contracts.Models;

namespace LibrarySOA.BorrowService.Contracts
{
    public interface IBorrowService
    {
        Task<IEnumerable<Borrow>> GetAllAsync();
        Task<Borrow?> GetByIdAsync(int id);
        Task<Borrow> CreateAsync(Borrow borrow);
        Task<Borrow?> UpdateAsync(int id, Borrow borrow);
        /*Task<bool> DeleteAsync(int id);*/
    }
}
