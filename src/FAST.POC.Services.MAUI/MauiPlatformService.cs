using FAST.POC.Services.Interfaces;

namespace FAST.POC.Services.MAUI;

public class MauiPlatformService : IPlatformService
{
    public bool IsWeb => false;
    public bool IsMaui => true;
}
