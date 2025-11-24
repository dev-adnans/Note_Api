using Domain.Entities;
using Domain.DTOs;

namespace Application.Repository
{
    public interface INoteRepository
    {
        public Task<Note> CreateNoteAsync(NoteDTOs noteDTOs);
        public Task<List<Note>> GetNoteByIdAsync(int id);
        public Task<List<Note>> GetAllNotesAsync();
        public Task<Note> Update(int id, NoteDTOs noteDTOs);
        public Task<bool> DeleteNoteAsync(int id);
        Task AddAsync(Note note);
    }
}
