using Kalender2025.DTO;

namespace Kalender2025.Services
{
    public class CalendarApiService
    {
        private readonly HttpClient _httpClient;

        public CalendarApiService(IHttpClientFactory factory, IHttpContextAccessor accessor)
        {
            var client = factory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:5001/");
            
            var context = accessor.HttpContext;
            if (context != null && context.Request.Headers.TryGetValue("Cookie", out var cookieHeader))
            {
                client.DefaultRequestHeaders.Add("Cookie", cookieHeader.ToString());
            }

            _httpClient = client;
        }

        public async Task<IEnumerable<CalendarEventDto>> GetEventsForUserAsync(string userId)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<CalendarEventDto>>($"api/CalendarEvents/user/{userId}")
                   ?? Enumerable.Empty<CalendarEventDto>();
        }
        

        public async Task CreateEventAsync(CalendarEventDto calendarEventDto)
        {
            await _httpClient.PostAsJsonAsync("api/CalendarEvents", calendarEventDto);
        }

        public async Task UpdateEventAsync(int id, CalendarEventDto calendarEventDto)
        {
            await _httpClient.PutAsJsonAsync($"api/CalendarEvents/{id}", calendarEventDto);
        }

        public async Task DeleteEventAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/CalendarEvents/{id}");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Feil ved sletting av event med ID {id}: {response.StatusCode} - {message}");
                throw new ApplicationException($"Kunne ikke slette event med ID {id}. Status: {response.StatusCode}");
            }
        }
    }
}