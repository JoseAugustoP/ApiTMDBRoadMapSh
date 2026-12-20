using System.Text.Json;

Console.WriteLine("Digite o nome do usuário do GitHub");
var username = Console.ReadLine();

try
{
    HttpClient cliente = new HttpClient();
    cliente.DefaultRequestHeaders.Add("User-Agent", "C# API");
    var response = await cliente.GetAsync($"https://api.github.com/users/{username}/events");
    response.EnsureSuccessStatusCode();
    string data = await response.Content.ReadAsStringAsync();
    var events = JsonDocument.Parse(data).RootElement;
    

    foreach (var item in events.EnumerateArray())
    {
        string action = string.Empty;
        string type = item.GetProperty("type").GetString();
        string repoName = item.GetProperty("repo").GetProperty("name").GetString();
        switch (type)
        {
            case "Pushitem":
                int commitCount = item.GetProperty("payload").GetProperty("commits").GetArrayLength();
                action = $"Pushed {commitCount} commit(s) to {repoName}";
                break;
            case "Issuesitem":
                action = $"{char.ToUpper(item.GetProperty("payload").GetProperty("action").ToString()[0])}{item.GetProperty("payload").GetProperty("action").GetString().Substring(1)} an issue in {repoName}";
                break;
            case "Watchitem":
                action = $"Starred {repoName}";
                break;
            case "Forkitem":
                action = $"Forked {repoName}";
                break;
            case "Createitem":
                action = $"Created {item.GetProperty("payload").GetProperty("ref_type").GetString()} in {repoName}";
                break;
            default:
                action = $"{type.Replace("item", "")} in {repoName}";
                break;
        }

        Console.WriteLine(action);
     }
}
catch (Exception e)
{
    Console.WriteLine($"Foi localizado um erro:{e}");
}


