using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using WindowsInput;
using WindowsInput.Native;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<AudioService>();
builder.Host.UseWindowsService();
var sim = new InputSimulator();

var app = builder.Build();



app.UseDefaultFiles(); // буде шукати index.html
app.UseStaticFiles();  // віддає wwwroot

app.MapGet("/api/volume", (AudioService audio) => audio.GetVolume());
app.MapPost("/api/volume/{val}", (AudioService audio, double val) => { audio.SetVolume(val); return Results.Ok(); });
app.MapPost("/api/mute", (AudioService audio) => { audio.ToggleMute(); return Results.Ok(); });
app.MapGet("/api/devices", (AudioService audio) => audio.GetPlaybackDevices());
app.MapPost("/api/setdefault/{id}", (AudioService audio, string id) => { audio.SetDefaultDevice(id); return Results.Ok(); });
app.MapGet("/api/mute-status/{id}", (AudioService audio, string id) =>
{
    if (Guid.TryParse(id, out var guid))
    {
        var device = audio.GetDeviceById(guid);
        if (device != null) return Results.Ok(device.IsMuted);
    }
    return Results.Ok(false);
});


// Kodi API
app.MapPost("/api/kodi", () =>
{
    try
    {
        WindowHelper.LaunchOrRestartKodi();
        return Results.Ok("Kodi перезапущено і на передньому плані");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});
// System / Network / Logs
var sysService = new SystemInfoService();

app.MapGet("/api/systeminfo", () =>
{
    var (cpu, ram) = sysService.GetSystemInfo();
    return Results.Ok(new { cpu, ram });
});

app.MapGet("/api/network", () =>
{
    var speed = sysService.GetNetworkSpeedMbps();
    return Results.Ok(new { speed });
});

app.MapGet("/api/logs", () =>
{
    var logs = sysService.GetLogs();
    return Results.Ok(logs);
});


app.MapPost("/api/key/{code}", (string code) =>
{
    try
    {
        switch (code)
        {
            case "ArrowUp": sim.Keyboard.KeyPress(VirtualKeyCode.UP); break;
            case "ArrowDown": sim.Keyboard.KeyPress(VirtualKeyCode.DOWN); break;
            case "ArrowLeft": sim.Keyboard.KeyPress(VirtualKeyCode.LEFT); break;
            case "ArrowRight": sim.Keyboard.KeyPress(VirtualKeyCode.RIGHT); break;
            case "KeyF": sim.Keyboard.KeyPress(VirtualKeyCode.VK_F); break;
            case "Pause": sim.Keyboard.KeyPress(VirtualKeyCode.MEDIA_PLAY_PAUSE); break;
            case "Enter": sim.Keyboard.KeyPress(VirtualKeyCode.RETURN); break;
            case "AltTab":
                sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.MENU, VirtualKeyCode.TAB);
                break;
            case "WinTab":
                sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.LWIN, VirtualKeyCode.TAB);
                break;
            case "CtrlTab":
                sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.TAB);
                break;
            case "CtrlShiftTab":
    sim.Keyboard.ModifiedKeyStroke(
        new[] { VirtualKeyCode.CONTROL, VirtualKeyCode.SHIFT },
        VirtualKeyCode.TAB
    );
    break;

        }
        return Results.Ok();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/open", (string url) =>
{
    try
    {
        if (!url.StartsWith("https")) url = "https://" + url;
        Process.Start(new ProcessStartInfo
        {


            FileName = "chrome",
            Arguments = url,
            UseShellExecute = true
        });
        return Results.Ok();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});





app.MapPost("/api/wol", () =>
{
    try
    {
        // Тут вказуєш MAC адреси своїх ПК
        string macAddress = "50:EB:F6:23:A8:C6";
        SendWOL(macAddress);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});


// Рух миші на конкретні координати
app.MapPost("/api/mouse/move", (int x, int y) =>
{
    sim.Mouse.MoveMouseToPositionOnVirtualDesktop(x, y);
    return Results.Ok();
});

// Натискання кнопок миші
app.MapPost("/api/mouse/click", (string button) =>
{
    switch (button.ToLower())
    {
        case "left": sim.Mouse.LeftButtonClick(); break;
        case "right": sim.Mouse.RightButtonClick(); break;
        default: return Results.BadRequest("Invalid button");
    }
    return Results.Ok();
});

// Тримати кнопку натиснутою (для drag'n'drop)
app.MapPost("/api/mouse/down", (string button) =>
{
    switch (button.ToLower())
    {
        case "left": sim.Mouse.LeftButtonDown(); break;
        case "right": sim.Mouse.RightButtonDown(); break;
        default: return Results.BadRequest("Invalid button");
    }
    return Results.Ok();
});

app.MapPost("/api/mouse/up", (string button) =>
{
    switch (button.ToLower())
    {
        case "left": sim.Mouse.LeftButtonUp(); break;
        case "right": sim.Mouse.RightButtonUp(); break;
        default: return Results.BadRequest("Invalid button");
    }
    return Results.Ok();
});






void SendWOL(string macAddress)
{
    var mac = macAddress.Split(new[] { ':', '-' }, StringSplitOptions.RemoveEmptyEntries);
    if (mac.Length != 6) throw new ArgumentException("Invalid MAC address");
    var macBytes = new byte[6];
    for (int i = 0; i < 6; i++) macBytes[i] = Convert.ToByte(mac[i], 16);

    var packet = new byte[6 + 16 * 6];
    for (int i = 0; i < 6; i++) packet[i] = 0xFF;
    for (int i = 6; i < packet.Length; i += 6) Array.Copy(macBytes, 0, packet, i, 6);

    using var client = new UdpClient();
    client.EnableBroadcast = true;
    client.Send(packet, packet.Length, new IPEndPoint(IPAddress.Broadcast, 9));
}



app.Run("http://0.0.0.0:5273"); 


