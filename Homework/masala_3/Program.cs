interface IStorage
{
    void Upload(string fileName);
    void Download(string fileName);
}

interface StorageInfo 
{
    long GetAvailableSpace();
}

interface IStorageDevice : IStorage, StorageInfo
{
}
class CloudStorage : IStorageDevice
{
    public void Upload(string fileName)
    {
        Console.WriteLine($"Uploaded {fileName} to Cloud.");
    }

    public void Download(string fileName)
    {
        Console.WriteLine($"Downloaded {fileName } from Cloud.");
    }
    public long GetAvailableSpace()
    {
        return 500;
    }
}

class UsbStorage  : IStorageDevice
{
    public void Upload(string fileName)
    {
        Console.WriteLine($"Uploaded {fileName} to USB.");
    }

    public void Download(string fileName)
    {
        Console.WriteLine($"Downloaded {fileName } from USB.");
    }
    public long GetAvailableSpace()
    {
        return 350;
    }
}


class MemoryCardStorage : IStorageDevice
{
    public void Upload(string fileName)
    {
        Console.WriteLine($"Uploaded {fileName} to memory card.");
    }

    public void Download(string fileName)
    {
        Console.WriteLine($"Dowloaded {fileName } from memory card.");
    }
    public long GetAvailableSpace()
    {
        return 150;
    }
}


class Program
{
    static void Main()
    {
        IStorageDevice[] storages =
        [
            new CloudStorage(),
            new UsbStorage(),
            new MemoryCardStorage()
        ];

        foreach(IStorageDevice storage in storages)
        {
            storage.Upload("course.zip");
            storage.Download("course.zip");
            System.Console.WriteLine($"Available space: {storage.GetAvailableSpace()}");
        }
    }
}