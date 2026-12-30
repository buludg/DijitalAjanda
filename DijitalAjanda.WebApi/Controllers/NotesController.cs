using DijitalAjanda.WebApi.Context;
using DijitalAjanda.WebApi.Dtos.NoteDtos;
using DijitalAjanda.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DijitalAjanda.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly AjandaContext _context;

        public NotesController(AjandaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult NotesList()
        {
            var values= _context.Notes.ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateNote(CreateNotesDto createNotesDto)
        {
            Note note = new Note();
            note.Content = createNotesDto.Content;
            note.CreatedDate = DateTime.Now;
            _context.Notes.Add(note);
            _context.SaveChanges();
            return Ok("Ekleme başarılı");
        }

        [HttpDelete]
        public IActionResult DeleteNote(int id)
        {
            var value = _context.Notes.Find(id);
            _context.Notes.Remove(value);
            _context.SaveChanges();
            return Ok("Silme işlemi başarılı");
        }

        [HttpPut]
        public IActionResult UpdateNote(UpdateNoteDto updateNoteDto)
        {
            Note note = new Note();
            note.NoteId = updateNoteDto.NoteId;
            note.Content = updateNoteDto.Content;
            note.IsDone = updateNoteDto.IsDone;
            _context.Notes.Update(note);
            _context.SaveChanges();
            return Ok("Güncelleme başarılı");
        }
    
    }



}
