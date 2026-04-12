using System;
using System.Diagnostics;
using System.IO;

namespace CybersecurityBotPOE
{
    public class AudioPlayer
    {
        public void PlayGreeting()
        {
            string audioPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

            if (File.Exists(audioPath))
            {
                try
                {
                    // Open the .wav file with the default associated media player
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = audioPath,
                        UseShellExecute = true   // Use the OS shell to open the file
                    });

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[Audio] Launching greeting.wav in default media player...");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Audio Error] Could not play greeting: {ex.Message}");
                    PlayFallbackGreeting();
                }
            }
            else
            {
                Console.WriteLine($"[Audio Info] greeting.wav not found at: {audioPath}");
                PlayFallbackGreeting();
            }
        }

        private void PlayFallbackGreeting()
        {
            // Play a simple notification sound as alternative to WAV file
            try
            {
                Console.Beep(800, 200);
                Console.Beep(1000, 200);
                Console.Beep(1200, 400);
            }
            catch
            {
                // Beep may not be supported on all systems
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[Voice Greeting] Hello! Welcome to the Cybersecurity Awareness Bot. I'm here to help you stay safe online.");
            Console.ResetColor();
        }
    }
}
