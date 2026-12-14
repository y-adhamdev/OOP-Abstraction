abstract class MediaAsset(string title)
{
    public string Title {get;} = title;
    public abstract void Play();
    public abstract string GetFormat();
    public void ShowTitle()
    {
        System.Console.WriteLine($"Media: {Title}");
    }
}


class AudioAsset(string title) : MediaAsset(title)
{
    public override void Play()
    {
        System.Console.WriteLine($"Audio ijro etildi:{Title}");
    }
    public override string GetFormat()
    {
        return "MP3";
    }
}

class VideoAsset(string title) : MediaAsset(title)
{
    public override void Play()
    {
        System.Console.WriteLine($"Video ijro etildi: {Title}");
    }
    public override string GetFormat()
    {
        return "MP4";
    }
}

class PodcastAsset(string title) : MediaAsset(title)
{
    public override void Play()
    {
        System.Console.WriteLine($"Podcast tinglandi: {Title}");
    }
    public override string GetFormat()
    {
        return "MP3";
    }
}


class Program
{
    static void Main()
    {
        MediaAsset[] mediaAssets =
        [
            new AudioAsset("Podcast."),
            new VideoAsset("Video dars."),
            new PodcastAsset("C# yangiliklari.")
        ];

        foreach(MediaAsset mediaAsset in mediaAssets)
        {
            mediaAsset.ShowTitle();
            mediaAsset.Play();
            System.Console.WriteLine($"Format: {mediaAsset.GetFormat()}");
        }
    }
}