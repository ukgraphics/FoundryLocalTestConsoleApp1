// See https://aka.ms/new-console-template for more information
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using System.ClientModel;

Console.WriteLine("Microsoft.Extensions.AIを利用してFoundry Local（Phi-4）を試してみる");

FoundryLocalManager manager = new();
await manager.StartServiceAsync(CancellationToken.None);
List<ModelInfo> models = await manager.ListCachedModelsAsync();

IChatClient client = new ChatClient(
    models.First().DisplayName,
    new ApiKeyCredential(manager.ApiKey),
    new OpenAI.OpenAIClientOptions()
    {
        Endpoint = manager.Endpoint
    }
).AsIChatClient();

//Console.WriteLine(await client.GetResponseAsync(
//    "ActiveReportsについて300文字程度で簡単に教えてください。",
//    new ChatOptions { MaxOutputTokens = 400 }));

await foreach (var update in client.GetStreamingResponseAsync(
    "ActiveReportsについて300文字程度で簡単に教えてください。",
    new ChatOptions { MaxOutputTokens = 400 }))
{
    Console.Write(update);
}

await manager.StopServiceAsync(CancellationToken.None);
await manager.DisposeAsync();