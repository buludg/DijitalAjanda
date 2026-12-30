using DijitalAjanda.WebUI.Dtos.NoteDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace DijitalAjanda.WebUI.Controllers
{
    public class NoteController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NoteController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> NoteList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7266/api/Notes");
            if(responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultNoteDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateNote()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateNote(CreateNoteDto createNoteDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createNoteDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7266/api/Notes", stringContent);
            if(responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("NoteList");
            }
            return View();
        }

        public async Task<IActionResult> DeleteNote(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7266/api/Notes?id=" + id);
            return RedirectToAction("NoteList");
        }


    }
}
