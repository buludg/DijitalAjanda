namespace DijitalAjanda.WebApi.Entities
{
    public class Note
    {
        public int NoteId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDone { get; set; }
    }
}
