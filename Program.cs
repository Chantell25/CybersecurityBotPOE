using System;
using System.Threading.Tasks;

namespace CybersecurityBotPOE
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Cybersecurity Awareness Bot";


            try
            {
                Console.SetWindowSize(100, 40);
            }
            catch
            {
               
            }

            var chatbot = new Chatbot();
            await chatbot.StartAsync();
        }
    }
}
