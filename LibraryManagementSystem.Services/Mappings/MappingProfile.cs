using AutoMapper;
using LibraryManagementSystem.Core.Entities;
using LibraryManagementSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book mappings
            CreateMap<Book, BookDTO>();
            CreateMap<CreateBookDTO, Book>();
            CreateMap<UpdateBookDTO, Book>();

            //User mappings
            // PasswordHash auto ignore
            CreateMap<User, UserDTO>();

            CreateMap<BorrowRecord, BorrowRecordDTO>()
                .ForMember(d => d.BookTitle, o=>o.MapFrom(s=> s.Book != null ? s.Book.Title: ""))
                .ForMember(d => d.BookAuthor, o=>o.MapFrom(s=> s.Book != null ? s.Book.Author: ""))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FullName : ""))
                .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.User != null ? s.User.Email : ""));
        }
    }
}
