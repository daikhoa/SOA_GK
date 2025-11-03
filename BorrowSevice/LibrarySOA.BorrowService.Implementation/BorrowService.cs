using LibrarySOA.BorrowService.Contracts;
using LibrarySOA.BorrowService.Contracts.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text.Json;

namespace LibrarySOA.BorrowService.Implementation
{
    public class BorrowService : IBorrowService
    {
        private readonly LibraryContext _context;
        private readonly HttpClient _httpClient;

        public BorrowService(LibraryContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<Borrow>> GetAllAsync()
        {
            return await _context.Borrows.ToListAsync();
        }

        public async Task<Borrow?> GetByIdAsync(int id)
        {
            return await _context.Borrows.FindAsync(id);
        }

        public async Task<Borrow> CreateAsync(Borrow borrow)
        {
            // ✅ Tùy chọn: kiểm tra logic nội bộ thôi
            if (borrow.BorrowDate == default)
                borrow.BorrowDate = DateTime.Now;

            _context.Borrows.Add(borrow);
            await _context.SaveChangesAsync();
            return borrow;
        }

        public async Task<Borrow?> UpdateAsync(int id, Borrow borrow)
        {
            /*var existing = await _context.Borrows.FindAsync(id);
            if (existing == null) return null;

            existing.BookId = borrow.BookId;
            existing.UserId = borrow.UserId;
            existing.BorrowDate = borrow.BorrowDate;
            existing.ReturnDate = borrow.ReturnDate;
            existing.IsReturned = borrow.IsReturned;

            await _context.SaveChangesAsync();
            return existing;*/

            var existing = await _context.Borrows.FindAsync(id);
            if (existing == null) return null;

            // ✅ Chỉ cập nhật nếu có giá trị
            if (borrow.ReturnDate != default)
                existing.ReturnDate = borrow.ReturnDate;

            // ✅ Cập nhật trạng thái trả
            existing.IsReturned = borrow.IsReturned;

            await _context.SaveChangesAsync();
            return existing;
        }

        /*public async Task<bool> DeleteAsync(int id)
        {
            var borrow = await _context.Borrows.FindAsync(id);
            if (borrow == null) return false;

            _context.Borrows.Remove(borrow);
            await _context.SaveChangesAsync();
            return true;
        }*/

        // 🔹 Hàm kiểm tra tồn tại user/book qua Gateway
        private async Task<bool> CheckExistsAsync(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
