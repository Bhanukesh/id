using System.Text;
using System.Text.Json;

namespace ApiService.Python;

public class PythonClient(HttpClient httpClient)
{
    public async Task<string> ParsePersonalInfo(string inputText)
    {
        var request = new { input_text = inputText };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await httpClient.PostAsync("/api/personal-info/parse", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}
