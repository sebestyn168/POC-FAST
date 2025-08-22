namespace FAST.POC.Services.Interfaces;

public interface IPlatformService
{
    bool IsWeb { get; }
    bool IsMaui { get; }
}
