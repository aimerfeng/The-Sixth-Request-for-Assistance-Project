namespace AutoCamera.Services;

public interface IPhotoService
{
    IReadOnlyList<CapturedPhoto> Photos { get; }
    CapturedPhoto? SelectedPhoto { get; }
    
    event Action? OnPhotosChanged;
    
    void AddPhoto(string base64Data);
    void SelectPhoto(Guid id);
    void DeletePhoto(Guid id);
    void ClearAll();
    Task DownloadPhotoAsync(Guid id);
}

public record CapturedPhoto
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Base64Data { get; init; } = string.Empty;
    public DateTime CapturedAt { get; init; } = DateTime.Now;
    
    public string DataUrl => $"data:image/png;base64,{Base64Data}";
}
