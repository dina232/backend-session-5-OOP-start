namespace CookiesClass
{
    public class Cookie
    {
        Dictionary<string, string> cookies = new Dictionary<string, string>();
        public string this[string key]
        {
            get {
                string coorsepondingValue;
                if (cookies.TryGetValue(key, out coorsepondingValue))
                    return coorsepondingValue;
                else
                    return "Not set yet";
                }
            set { cookies[key] = value; }
        }
        public void PrintAllCookies()
        {
            foreach (var elmnt in cookies)
                Console.WriteLine($"cookie name : {elmnt.Key}, value : {elmnt.Value}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Cookie c = new Cookie();
            c["user name"] = "dina";
            c["theme"] = "white";
            Console.WriteLine($"Name cookie value : {c["user name"]}");
            Console.WriteLine($"theme cookie value : {c["theme"]}");
            Console.WriteLine($"language cookie value : {c["language"]}");

            c.PrintAllCookies();



        }
    }
}
