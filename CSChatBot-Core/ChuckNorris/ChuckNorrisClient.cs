using DB;
using DB.Models;
using HtmlAgilityPack;
using ModuleFramework;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Threading.Tasks;
using ChuckNorris.Models;
using Pathoschild.Http.Client;
using Telegram.Bot;

namespace ChuckNorris
{
    public class ChuckNorrisClient
    {
        public async Task<Joke> GetRandomJoke()
        {
            Joke joke = await new FluentClient()
                .PostAsync("https://api.chucknorris.io/jokes/random")
                .As<Joke>();

            return joke;
        }
    }
}
