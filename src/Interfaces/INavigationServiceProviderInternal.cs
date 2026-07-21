namespace Nalu.Interfaces;

internal interface INavigationServiceProviderInternal : INavigationServiceProvider
{
    void SetParent(INavigationServiceProvider parent);
    
    void SetContextPage(Page page);
}