namespace AutoCamera.Services;

public class PhotoService : IPhotoService
{
    private readonly List<CapturedPhoto> _photos = new();
    private readonly ICameraInterop _cameraInterop;
    
    public IReadOnlyList<CapturedPhoto> Photos => _photos.AsReadOnly();
    public CapturedPhoto? SelectedPhoto { get; private set; }
    
    public event Action? OnPhotosChanged;
    
    public PhotoService(ICameraInterop cameraInterop)
    {
        _cameraInterop = cameraInterop;
    }
    
    public void AddPhoto(string base64Data)
    {
        var photo = new CapturedPhoto
        {
            Id = Guid.NewGuid(),
            Base64Data = base64Data,
            CapturedAt = DateTime.Now
        };
        _photos.Add(photo);
        OnPhotosChanged?.Invoke();
    }
    
    public void SelectPhoto(Guid id)
    {
        SelectedPhoto = _photos.FirstOrDefault(p => p.Id == id);
        OnPhotosChanged?.Invoke();
    }
    
    public void DeletePhoto(Guid id)
    {
        var photo = _photos.FirstOrDefault(p => p.Id == id);
        if (photo != null)
        {
            _photos.Remove(photo);
            if (SelectedPhoto?.Id == id)
            {
                SelectedPhoto = null;
            }
            OnPhotosChanged?.Invoke();
        }
    }
    
    public void ClearAll()
    {
        _photos.Clear();
        SelectedPhoto = null;
        OnPhotosChanged?.Invoke();
    }
    
    public async Task DownloadPhotoAsync(Guid id)
    {
        var photo = _photos.FirstOrDefault(p => p.Id == id);
        if (photo != null)
        {
            var filename = $"photo_{photo.CapturedAt:yyyyMMdd_HHmmss}.png";
            await _cameraInterop.DownloadImageAsync(photo.Base64Data, filename);
        }
    }
}
