using Application.Repository;
using Domain.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class NoteServices
    {
        private readonly INoteRepository _noteRepository;
        public NoteServices(INoteRepository noteRepository)
        {
            this._noteRepository = noteRepository;
        }
        public async Task<Note>CreateNoteAsync(NoteDTOs noteDTOs)
        {
            return await _noteRepository.CreateNoteAsync(noteDTOs);
        }
        public async Task<List<Note>> GetAllNotesAsync() 
        { 
        return await _noteRepository.GetAllNotesAsync();
        }
        public async Task<List<Note>> GetNoteByIdAsync(int id)
        {
            return await _noteRepository.GetNoteByIdAsync(id);
        }
        public async Task<Note> UpdateNoteAsync(int id, NoteDTOs noteDTOs)
        {
            return await _noteRepository.Update(id, noteDTOs);
        }
        public async Task<bool> DeleteNoteAsync(int id)
        {
            var deleteNote = await _noteRepository.DeleteNoteAsync(id);
            if(deleteNote)
            {
                return true;
            }
            else
            {
                throw new KeyNotFoundException("Note not found.");
            }

        }
    }
}
