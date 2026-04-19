using SocialMediaApp.Application.Abstraction.Contracts.Translation;
using System.Text;
using System.Text.Json;

namespace SocialMediaApp.Infrastructure.Services.Translation
{
    public class LibreTranslateService : ITranslationService
    {
        private readonly HttpClient _httpClient;

        public LibreTranslateService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Asynchronously translates text from a source language to a target language via a POST request.
        public async Task<string?> TranslateAsync(string text, string from, string to)
        {
            // Avoid processing empty input
            if (string.IsNullOrWhiteSpace(text)) return null;

            // Prepare the JSON request payload
            var requestBody = new
            {
                q = text,
                source = from,
                target = to,
                format = "text"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            // Execute the translation request to the external endpoint
            var response = await _httpClient.PostAsync(
                "https://libretranslate.de/translate",
                content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseString = await response.Content.ReadAsStringAsync();

            try
            {
                // Parse the response and extract the translated text property
                using var doc = JsonDocument.Parse(responseString);
                return doc.RootElement
                          .GetProperty("translatedText")
                          .GetString();
            }
            catch (JsonException)
            {
                // Handle potential JSON parsing errors
                return null;
            }
        }



    }
}
