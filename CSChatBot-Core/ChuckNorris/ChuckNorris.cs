using System.Threading.Tasks;
using DB;
using DB.Models;
using ModuleFramework;
using Telegram.Bot;

namespace ChuckNorris
{
    [ModuleFramework.Module(Author = "AlexGipp", Name = "ChuckNorris", Version = "1.0")]
    public class ChuckNorris
    {
        private TelegramBotClient _bot;
        public ChuckNorris(Instance db, Setting settings, TelegramBotClient bot)
        {
            _bot = bot;
        }
        
        [ChatCommand(Triggers = new[] { "chucknorris", "Joke" }, HelpText = "Gets a random ChuckNorris joke")]
        public async Task<CommandResponse> GetChuckNorrisJoke()
        {
            var client = new ChuckNorrisClient();
            var joke = await client.GetRandomJoke();
            return new CommandResponse($"{joke.Value}");
        }
    }
}