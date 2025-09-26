using AudioSwitcher.AudioApi.CoreAudio;

public class AudioService
{
    private readonly CoreAudioController _controller;

    public AudioService()
    {
        _controller = new CoreAudioController();
    }

    public IEnumerable<(string Id, string Name, bool IsDefault)> GetPlaybackDevices()
        => _controller.GetPlaybackDevices()
                      .Select(d => (d.Id.ToString(), d.FullName, d.IsDefaultDevice));

    public void SetDefaultDevice(string deviceId)
    {
        if (Guid.TryParse(deviceId, out var guid))
        {
            var device = _controller.GetDevice(guid);
            device?.SetAsDefault();
        }
    }

    public void SetVolume(double volume)
    {
        var defaultDevice = _controller.DefaultPlaybackDevice;
        if (defaultDevice != null)
            defaultDevice.Volume = volume;
    }

    public double GetVolume()
    {
        var defaultDevice = _controller.DefaultPlaybackDevice;
        return defaultDevice?.Volume ?? 0;
    }

    public void ToggleMute()
    {
        var defaultDevice = _controller.DefaultPlaybackDevice;
        if (defaultDevice != null)
            defaultDevice.Mute(!defaultDevice.IsMuted);
    }

    // === Новий метод ===
    public CoreAudioDevice? GetDeviceById(Guid id)
    {
        return _controller.GetPlaybackDevices().FirstOrDefault(d => d.Id == id);
    }
}
