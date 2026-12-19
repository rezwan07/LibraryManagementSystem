using LibraryManagementSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IBorrowService
    {
        Task<BorrowRecordDTO> BorrowBookAsync(int userId, BorrowRequestDTO request);
        Task<BorrowRecordDTO> ReturnBookAsync(int borrowRecordId, int userId);
        Task<IEnumerable<BorrowRecordDTO>> GetUserBorrowsAsync(int userId);
        Task<IEnumerable<BorrowRecordDTO>> GetAllActiveBorrowsAsync();
    }
}
