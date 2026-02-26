using System.Net;
using System.Net.Sockets;

namespace CollegeScheduleMobile.Utils;

public static class NetworkUtils
{
    public static string GetLocalIpAddress()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
        }
        catch
        {
            // В случае ошибки возвращаем адрес для эмулятора
        }

        return "10.0.2.2"; // Дефолтный для эмулятора
    }

    public static string GetApiBaseUrl()
    {
        var ip = GetLocalIpAddress();
        return $"http://{ip}:5268";
    }
}