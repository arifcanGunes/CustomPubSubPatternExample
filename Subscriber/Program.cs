using System.Net.Http.Json;
using Subscriber.Dtos;


Console.WriteLine("Press ESC to stop");
do
{
    HttpClient client = new HttpClient();
    Console.Write("Plese enter subscription Id: ");
    int subId = int.Parse(Console.ReadLine());
    Console.WriteLine("Listening...");
    while (!Console.KeyAvailable)
    {
        List<int> ackIds = await GetMessagesAsync(client, subId);

        Thread.Sleep(2000);

        if (ackIds.Count > 0)
        {
            await AckMessagesAsync(client, ackIds, subId);
        }
    }

} while (Console.ReadKey(true).Key != ConsoleKey.Escape);

static async Task<List<int>> GetMessagesAsync(HttpClient httpClient, int subId)
{
    List<int> ackIds = new List<int>();
    List<MessageReadDto>? newMessages = new List<MessageReadDto>();

    try
    {
        newMessages = await httpClient.GetFromJsonAsync<List<MessageReadDto>>($"http://localhost:5113/api/subscriptions/{subId}/messages");
    }
    catch
    {
        return ackIds;
    }

    foreach (MessageReadDto msg in newMessages!)
    {
        Console.WriteLine($"{msg.Id} - {msg.TopicMessage} - {msg.MessageStatus}");
        ackIds.Add(msg.Id);
    }

    return ackIds;
}

static async Task AckMessagesAsync(HttpClient httpClient, List<int> ackIds, int subId)
{
    var response = await httpClient.PostAsJsonAsync($"http://localhost:5113/api/subscriptions/{subId}/messages", ackIds);
    var returnMessage = await response.Content.ReadAsStringAsync();

    Console.WriteLine(returnMessage);
}