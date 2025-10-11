using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace DataExplorerAPI.Services
{
    public abstract class LLMService 
    {
        private readonly AppSettings _appSettings;
        private readonly ChatClient _client;

        public LLMService(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value ?? throw new ArgumentNullException(nameof(appSettings));
            _client = new(
                model: _appSettings.OpenRouterModel,
                credential: new System.ClientModel.ApiKeyCredential(_appSettings.ApiKey),
                options: new OpenAIClientOptions { Endpoint = new Uri(_appSettings.OpenRouterEndpoint) });
        }

        public async virtual Task<string> CompleteChatAsync(string query, CancellationToken cancellationToken = default)
        {
            ChatCompletion completion = await _client.CompleteChatAsync(query);
            return completion.Content[0].Text;
        }
    }
}