using Application.Repository;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using static Azure.Core.HttpHeader;
namespace Infrastructure.NoteRepositories
{
    public class NoteRepo : INoteRepository
    {
        private readonly MyDbContext _context;

        public NoteRepo(MyDbContext context)
        {
            this._context = context;
        }
        public async Task<Note> CreateNoteAsync(NoteDTOs noteDTOs)
        {
            var note = new Note
            {
                Title = noteDTOs.Title,
                Content = noteDTOs.Content,
                CreatedAt = DateTime.Now,
            };
            //var note = _mapper.map<Note>(noteDTOs);
            //_context.notes.Add(note);
            await _context.SaveChangesAsync();
            return note;
        }
        public async Task<bool> DeleteNoteAsync(int id)
        {
            var data = await _context.notes.FirstOrDefaultAsync(x => x.NoteId == id);
            if(data==null)
            {
            return false;   
            }
            _context.notes.Remove(data);
            await _context.SaveChangesAsync();
            return true;
        }
        public  Task<List<Note>> GetNoteByIdAsync(int id)
        {
            var data = Task.FromResult( _context.notes.Where(x => x.NoteId == id).ToList());
            if (data == null)
            {
                throw new KeyNotFoundException("Data not found");
            }
            return data;
        }
        public async Task<Note> Update(int id, NoteDTOs notes)
        {
            var exsitingdata= _context.notes.FirstOrDefault(x => x.NoteId == id);
            if(exsitingdata==null)
            {
                throw new KeyNotFoundException("Data not found");
            }
            exsitingdata.Title = notes.Title;
            exsitingdata.Content = notes.Content;
            await  _context.SaveChangesAsync();
            return exsitingdata;
        }
        public Task<List<Note>> GetAllNotesAsync()
        {
            return Task.FromResult(_context.notes.ToList());
        }

        public Task AddAsync(Note note)
        {
            throw new NotImplementedException();
        }
    }

}
