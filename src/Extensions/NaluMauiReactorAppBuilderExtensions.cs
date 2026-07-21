using MauiReactor;
using Nalu.Interfaces;
using Nalu.Internals;

// ReSharper disable once CheckNamespace
namespace Nalu.Extensions;

/// <summary>
/// Provides a fluent API for configuring Nalu navigation in a MauiReactor application.
/// </summary>
public static class NaluMauiReactorAppBuilderExtensions
{
    /// <summary>
    /// Adds Nalu navigation to a MauiReactor application.
    /// </summary>
    /// <param name="builder">Maui app builder.</param>
    /// <param name="configure">Navigation configurator.</param>
    public static MauiAppBuilder UseNaluNavigation(this MauiAppBuilder builder, Action<NavigationConfigurator> configure)
    {
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddScoped<INavigationServiceProviderInternal, NavigationServiceProvider>();
        builder.Services.AddScoped<INavigationServiceProvider>(sp => sp.GetRequiredService<INavigationServiceProviderInternal>());

        var configurator = new NavigationConfigurator(builder.Services, typeof(Component));
        configure(configurator);

        return builder;
    }
}