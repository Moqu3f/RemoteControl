using System;

class Program
{
    static void Main(string[] args)
    {
        var audio = new AudioService();

        while (true)
        {
            Console.WriteLine("\nCommands:");
            Console.WriteLine("1 - Show devices");
            Console.WriteLine("2 - Show volume");
            Console.WriteLine("3 - Set volume");
            Console.WriteLine("4 - Toggle mute");
            Console.WriteLine("5 - Set default device");
            Console.WriteLine("0 - Exit");

            Console.Write("Enter command: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    foreach (var d in audio.GetPlaybackDevices())
                        Console.WriteLine($"{d.Name} | Id={d.Id}");
                    break;

                case "2":
                    Console.WriteLine($"Current volume: {audio.GetVolume()}%");
                    break;

                case "3":
                    Console.Write("Enter volume (0-100): ");
                    if (double.TryParse(Console.ReadLine(), out var vol))
                        audio.SetVolume(vol);
                    break;

                case "4":
                    audio.ToggleMute();
                    Console.WriteLine("Mute toggled.");
                    break;

                case "5":
                    Console.Write("Enter device Id: ");
                    var id = Console.ReadLine();
                    audio.SetDefaultDevice(id);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }
    }
}
