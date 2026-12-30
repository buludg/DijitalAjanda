namespace DijitalAjanda.WebApi.Dtos.NoteDtos
{
    public class UpdateNoteDto
    {
        public int NoteId { get; set; }
        public string Content { get; set; }
        public bool IsDone { get; set; }
    }
}
