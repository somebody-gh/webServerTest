using System.Buffers.Text;
using System.Net;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace passwordTest
{
    internal class webServer
    {
        static string hashFunction(string pText) // converts the desired password to a hash for comparison.
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] byteArray = sha256.ComputeHash(Encoding.UTF8.GetBytes(pText));
                StringBuilder outString = new StringBuilder();
                foreach(byte b in byteArray)
                {
                    outString.Append(b.ToString("x2"));
                }
                return outString.ToString();
            }
        }
        static void Main(string[] args)
        {
            string hPass = hashFunction("password");
            string hUser = "user";
            bool running = true;
            Console.WriteLine("Starting Web Server");
            HttpListener web = new HttpListener();
            web.Prefixes.Add("http://localhost:8000/"); // the local port that the server "runs" on.
            web.Start();

            while (running){ // loop that constantly communicates with the "server".
                HttpListenerContext context = web.GetContext();
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;
                Console.WriteLine($"request for {request.Url.LocalPath} from {request.UserHostName}");


                string url = request.Url.LocalPath; 

                if (url == "/" || url == "") // if the user does not enter a url, default to login page.
                {
                    url = "/index.html";
                }

                string fileName = url.Replace("/", "");
                string html = "<h1>404</h1> file not found"; // defaults to an error message if a file cannot be found. 
                if (File.Exists(fileName))
                {
                    html = File.ReadAllText(fileName);

                }

                if (fileName == "index.html")
                {
                    string username = request.QueryString["hUsername"]; // gets the username and password from the input boxes.
                    string password = request.QueryString["hPassword"];
                    Console.WriteLine(password);
                    Console.WriteLine($"Detected Login attempt with {username}");
                    if (username == hUser && password == hPass) // checks if the password and username match.
                    {
                        html = File.ReadAllText("landingPage.html");
                    }
                }
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(html); // transmits html to receiver.
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer);
                response.OutputStream.Close();
            }
            web.Stop();
        }
    }
}