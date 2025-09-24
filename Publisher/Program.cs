using System.Net.Http.Json;

Console.WriteLine("Press ESC to stop");
do
{

    while (!Console.KeyAvailable)
    {
        Console.Write("Plese enter topic Id: ");
        int topicId = int.Parse(Console.ReadLine());
        Console.Write("Plese enter topic message: ");
        string topicMessage = Console.ReadLine();
        HttpClient client = new HttpClient();
        await AddMessageToTopicAsync(client, topicId, topicMessage);

        Thread.Sleep(2000);
    }

} while (Console.ReadKey(true).Key != ConsoleKey.Escape);

static async Task AddMessageToTopicAsync(HttpClient client, int topicId, string topicMessage)
{
    Message message = new Message() { TopicMessage = topicMessage };
    var response = await client.PostAsJsonAsync($"http://localhost:5113/api/topics/{topicId}/messages", message);
    var returnMessage = await response.Content.ReadAsStringAsync();

    Console.WriteLine(returnMessage);
}

class Message {
    public string TopicMessage { get; set; }
}