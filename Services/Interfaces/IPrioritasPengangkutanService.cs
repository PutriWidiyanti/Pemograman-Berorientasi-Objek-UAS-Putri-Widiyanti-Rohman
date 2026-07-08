
public interface IPrioritasPengangkutanService
{
    Task<List<PrioritasPengangkutanViewModel>> GetPrioritasAsync();
    Task<PrioritasPengangkutanViewModel?> GetByIdAsync(Guid tempatSampahId);
}