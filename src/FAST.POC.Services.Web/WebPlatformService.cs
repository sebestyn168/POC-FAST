using FAST.POC.Services.Interfaces;

namespace FAST.POC.Services.Web;

public class WebPlatformService : IPlatformService
{
    public bool IsWeb => true;
    public bool IsMaui => false;
}