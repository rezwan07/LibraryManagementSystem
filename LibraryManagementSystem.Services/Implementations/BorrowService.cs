using AutoMapper;
using LibraryManagementSystem.Core.Entities;
using LibraryManagementSystem.Core.Exceptions;
using LibraryManagementSystem.Core.Interfaces;
using LibraryManagementSystem.Services.DTOs;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services.Implementations
{
    public class BorrowService : IBorrowService
    {
        private const decimal FINE_PER_DAY = 10m;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<BorrowService> _logger;

        public BorrowService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<BorrowService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BorrowRecordDTO> BorrowBookAsync(int userId, BorrowRequestDTO request)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(request.BookId);
            if(book == null || book.IsDeleted)
                throw new BookNotFoundException($"Book{request.BookId} not found");

            if (book.AvailableCopies <= 0)
                throw new BookNotAvailableException("No copies available for this book");

            var existing = await _unitOfWork.BorrowRecords.FindAsync(
                b => b.UserId == userId && b.BookId == request.BookId && b.ReturnDate == null);

            if (existing.Any())
                throw new DuplicateBorrowException("You already have this book borrowed");


            book.AvailableCopies -= 1;
            await _unitOfWork.Books.UpdateAsync(book);

            var record = new BorrowRecord
            {
                UserId = userId,
                BookId = request.BookId,
                BorrowDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(request.Days),
                FineAmount = 0,
                Status = "Borrowed",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.BorrowRecords.AddAsync(record);
            await _unitOfWork.SaveChangeAsync();

            return await GetRecordDtoAsync(record.Id);
        }

        public async Task<BorrowRecordDTO> ReturnBookAsync(int borrowRecordId, int userId)
        {
            var record = await _unitOfWork.BorrowRecords.GetByIdAsync(borrowRecordId);

            if(record == null)
                throw new BorrowNotFoundException("Borrow record not found");

            if(record.UserId != userId)
                throw new UnauthorizedBorrowAccessException("You can only return your own books");

            if(record.ReturnDate.HasValue)
                throw new InvalidBorrowOperationException("This book is already returned");

            var today = DateTime.UtcNow.Date;
            var dueDate = record.DueDate.Date;

            if(today > dueDate)
            {
                var daysLate = (today - dueDate).Days;
                record.FineAmount = daysLate * FINE_PER_DAY;
                record.Status = "returnedLate";
            }
            else
            {
                record.Status = "Returned";
            }
            record.ReturnDate = DateTime.UtcNow;
            record.UpdatedAt = DateTime.UtcNow;

            var book = await _unitOfWork.Books.GetByIdAsync(record.BookId);
            if (book != null)
            {
                book.AvailableCopies += 1;
                await _unitOfWork.Books.UpdateAsync(book);
            }

            await _unitOfWork.BorrowRecords.UpdateAsync(record);
            await _unitOfWork.SaveChangeAsync();

            return await GetRecordDtoAsync(borrowRecordId);
        }

        public async Task<IEnumerable<BorrowRecordDTO>> GetUserBorrowsAsync(int userId)
        {
            var records = await _unitOfWork.BorrowRecords.FindAsync(b=> b.UserId == userId);

            return records.OrderByDescending(r => r.BorrowDate)
                            .Select(r => _mapper.Map<BorrowRecordDTO>(r));
        }

        public async Task<IEnumerable<BorrowRecordDTO>> GetAllActiveBorrowsAsync()
        {
            var records = await _unitOfWork.BorrowRecords.FindAsync(b => b.ReturnDate == null);
            return records.OrderBy(r => r.DueDate)
                            .Select(r => _mapper.Map<BorrowRecordDTO>(r));
        }

        private async Task<BorrowRecordDTO> GetRecordDtoAsync(int id)
        {
            var record = await _unitOfWork.BorrowRecords.GetByIdAsync(id);
            return _mapper.Map<BorrowRecordDTO>(record);
        }
    }
}
