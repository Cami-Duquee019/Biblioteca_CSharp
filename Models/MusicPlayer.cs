namespace Biblioteca_C.Models;

public sealed class MusicPlayer : IMediaPlayer
{
    private string current_track = "Sin pista cargada";

    public void LoadTrack(string track_name)
    {
        if (string.IsNullOrWhiteSpace(track_name))
            throw new ArgumentException("El nombre de la pista no puede estar vacío.", nameof(track_name));

        current_track = track_name;
    }

    public void Play() => Console.WriteLine($"Reproduciendo: {GetCurrentTrack()}");

    public void Pause() => Console.WriteLine($"Pausado: {GetCurrentTrack()}");

    public void Stop() => Console.WriteLine($"Detenido: {GetCurrentTrack()}");

    public string GetCurrentTrack() => current_track;
}
