using System.Diagnostics;
using System.Net.NetworkInformation;

public class SystemInfoService
{
    public (int cpu, int ram) GetSystemInfo()
    {
        var cpu = (int)(new PerformanceCounter("Processor", "% Processor Time", "_Total").NextValue());
        var ram = (int)((1 - new PerformanceCounter("Memory", "Available MBytes").NextValue() / (float)TotalRAM()) * 100);
        return (cpu, ram);
    }

    public int TotalRAM()
    {
        // Наприклад, 16 ГБ = 16*1024 МБ
        return 16 * 1024;
    }

    public int GetNetworkSpeedMbps()
    {
        int speed = 0;
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus == OperationalStatus.Up &&
                (ni.NetworkInterfaceType != NetworkInterfaceType.Loopback && ni.NetworkInterfaceType != NetworkInterfaceType.Tunnel))
            {
                speed += (int)(ni.Speed / 1_000_000); // біт/с → Мбіт/с
            }
        }
        return speed;
    }


    public string GetLogs()
    {
        // Наприклад останні 50 рядків з твого лога
        var path = "log.txt";
        if (!File.Exists(path)) return "";
        return string.Join("\n", File.ReadLines(path).Reverse().Take(50).Reverse());
    }
}
