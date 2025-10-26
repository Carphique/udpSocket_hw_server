using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace udpSocket_hw_server
{
    internal class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // ПАРАМЕТРИ СЕРВЕРА 
            int port = 5000; // Порт, на якому слухає сервер
            UdpClient server = new UdpClient(port); // UDP сервер
            Console.WriteLine($"Сервер запущено на порту {port}. Очікування клієнтів...");

            // ЗАГАДУЄМО ЧИСЛО 
            Random rnd = new Random();
            int secretNumber = rnd.Next(1, 101); // Випадкове число від 1 до 100
            Console.WriteLine($"(Секретне число: {secretNumber})");

            bool gameOver = false; // Чи завершено гру

            // ОСНОВНИЙ ЦИКЛ ОЧІКУВАННЯ ПОВІДОМЛЕНЬ 
            while (!gameOver)
            {
                UdpReceiveResult result = await server.ReceiveAsync();
                string msg = Encoding.UTF8.GetString(result.Buffer);
                IPEndPoint clientEP = result.RemoteEndPoint;
                Console.WriteLine($"Від [{clientEP}] отримано: {msg}");

                if (int.TryParse(msg, out int guess))
                {
                    string response;
                    if (guess < secretNumber)
                        response = "Занадто мало!";
                    else if (guess > secretNumber)
                        response = "Занадто багато!";
                    else
                    {
                        response = $"Гравець із [{clientEP}] ВИГРАВ!";
                        gameOver = true;

                        // Відправляємо повідомлення ВСІМ гравцям (широкомовно)
                        byte[] winMsg = Encoding.UTF8.GetBytes(response);
                        await server.SendAsync(winMsg, winMsg.Length, new IPEndPoint(IPAddress.Broadcast, port));
                        Console.WriteLine(response);
                        break;
                    }

                    // Відповідаємо конкретному клієнту
                    byte[] data = Encoding.UTF8.GetBytes(response);
                    await server.SendAsync(data, data.Length, clientEP);
                }
                else
                {
                    string bad = "Надішліть лише число";
                    byte[] data = Encoding.UTF8.GetBytes(bad);
                    await server.SendAsync(data, data.Length, clientEP);
                }
            }

            Console.WriteLine("Гру завершено. Натисніть Enter, щоб вийти.");
            Console.ReadLine();
        }
    }
}
