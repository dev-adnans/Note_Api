using Application.Repository;
using Application.Services;
using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;
using System.Net;

namespace Note_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoteController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly INoteRepository _repo;
        public NoteController(INoteRepository repo,IMapper mapper)
        {  
            _mapper = mapper;
            _repo = repo;
        }
        [HttpPost("CreateNote")]
        public async Task<IActionResult> Create(NoteDTOs dto)
        {
            var note = _mapper.Map<Note>(dto);
            await _repo.AddAsync(note);
            return Ok(_mapper.Map<NoteDTOs>(note));
                          //this code for service layer implementation
            //var result = await _noteService.CreateNoteAsync(noteDTOs);
            //return Ok(new { result, successMessage = " Note Add successfully" });
        }
        [HttpGet("GetNotes")]
        public async Task<IActionResult> GetAllNotes()
        {
            var note = await _repo.GetAllNotesAsync();
            return Ok(_mapper.Map<List<NoteDTOs>>(note));
            //var result = await _noteService.GetAllNotesAsync();
            //return Ok(result);
        }
        [HttpGet("GetNoteById/{id}")]
        public async Task<IActionResult> GetNoteById(int id)
        {
            var note = await _repo.GetNoteByIdAsync(id);
            return Ok(_mapper.Map<NoteDTOs>(note));
            //var result = await _noteService.GetNoteByIdAsync(id);
            //return Ok(result);
        }
        [HttpPut("UpdateNote/{id}")]
        public async Task<IActionResult> UpdateNote(int id, NoteDTOs noteDTOs)
        {
            var note = await _repo.GetNoteByIdAsync(id);
            if (note == null)
            {
                return NotFound(new { errorMessage = "Note not found" });
            }
            _mapper.Map(noteDTOs, note);
            await _repo.Update(id, noteDTOs);
            return Ok(_mapper.Map<NoteDTOs>(note));
            //var result = await _noteService.UpdateNoteAsync(id, noteDTOs);
            //return Ok(new {result, successMessage = " Note Update successfully" });

        }
        [HttpDelete("DeleteNote/{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var isdeleted = await _repo.DeleteNoteAsync(id);
            if(!isdeleted)
            {
                return NotFound(new { errorMessage="Note not found"});
            }
            return Ok(new { successMessage = "Note is deleted" });
        }    
    }
    }