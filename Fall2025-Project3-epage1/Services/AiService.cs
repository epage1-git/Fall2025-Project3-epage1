using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json.Nodes;

namespace Fall2025_Project3_epage1.Services;
  public class AiService
  {
    private readonly ChatClient _chat;
    private readonly string _modelName;
    public AiService(IConfiguration config)
    {
        var ApiKey = config["OpenAI:ApiKey"];
        var Endpoint = config["OpenAI:Endpoint"];
        _modelName = config["OpenAI:Model"] ?? "gpt-4.1-nano";

        if (string.IsNullOrEmpty(ApiKey))
            throw new ArgumentNullException(nameof(ApiKey), "OpenAI API key is missing!");

        if (string.IsNullOrEmpty(Endpoint))
            throw new ArgumentNullException(nameof(Endpoint), "OpenAI endpoint is missing!");

        var aiClient = new AzureOpenAIClient(
            new Uri(Endpoint),
            new ApiKeyCredential(ApiKey)
            );

        _chat = aiClient.GetChatClient(_modelName);
    }

    public async Task<List<string>> GetMovieReviews(string movTitle)
    {
        var aiMessages = new ChatMessage[]
        {
            new UserChatMessage(
               $"Generate 3 short and unique movie reviews for the film '{movTitle}', return the reviews as a numbered list, each one on a new line."
            )
        };

        ClientResult<ChatCompletion> result = await _chat.CompleteChatAsync(aiMessages);

        string aiText = result.Value.Content[0].Text;

        return ParseNumberedList(aiText);
    }

    public async Task<List<(string twitUser, string Tweet)>> GetActorTweets(string actName)
    {
        var aiMessages = new ChatMessage[]
        {
        new SystemChatMessage(
            "You will be Twitter's API, Return a JSON array of 5 object each with a 'twitUser' and a 'Tweet', they must begin with '['"
        ),
        new UserChatMessage(
           $"Generate 3 short and unique fake tweets about the actor '{actName}', return the reviews as a numbered list, each one on a new line."
        )
        };

        ClientResult<ChatCompletion> result = await _chat.CompleteChatAsync(aiMessages);

        string jsonResult = result.Value.Content[0].Text;
        JsonArray json = JsonNode.Parse(jsonResult)!.AsArray();

        List<(string twitUser, string Tweet)> list = new();

        foreach(var item in json)
        {
            string user = item?["username"]?.ToString() ?? "";
            string tweet = item?["tweet"]?.ToString() ?? "";
            list.Add((user, tweet));
        }
        return list;
    }

    private List<string> ParseNumberedList(string aiText)
    {
        var lines = aiText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(line => line.Trim()).ToList();

        List<string> cleanText = new();

        foreach (string line in lines)
        {
            int index = line.IndexOf('.');
            if (index > 0)
            {
                cleanText.Add(line[(index + 1)..].Trim());
            }
            else
            {
                cleanText.Add(line);
            }
        }
        return cleanText;
    }
}
    
    