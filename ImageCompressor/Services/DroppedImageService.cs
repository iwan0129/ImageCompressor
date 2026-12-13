namespace ImageCompressor.Services;

public sealed class DroppedImageService
{
    public event Action<string>? ImageDropped;

    public void Publish(string filePath) => ImageDropped?.Invoke(filePath);
}