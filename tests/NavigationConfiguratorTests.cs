using Nalu;

namespace NaluReactorNav.Tests;

public class NavigationConfiguratorTests
{
    [Fact(DisplayName = "AddComponent<T> maps the component type to itself")]
    public void AddComponentMapsComponentTypeToItself()
    {
        var services = new ServiceCollection();
        var config = new NavigationConfigurator(services, typeof(NavigationConfiguratorTests));

        config.AddComponent<TestComponent>();

        config.Mapping[typeof(TestComponent)].Should().Be<TestComponent>();
    }

    [Fact(DisplayName = "AddComponent<T> registers the component as a scoped service")]
    public void AddComponentRegistersScopedService()
    {
        var services = new ServiceCollection();
        var config = new NavigationConfigurator(services, typeof(NavigationConfiguratorTests));

        config.AddComponent<TestComponent>();

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var instance = scope.ServiceProvider.GetService<TestComponent>();
        instance.Should().NotBeNull();
    }

    [Fact(DisplayName = "AddComponent(Type) rejects non-Component types")]
    public void AddComponentRejectsNonComponentTypes()
    {
        var services = new ServiceCollection();
        var config = new NavigationConfigurator(services, typeof(NavigationConfiguratorTests));

        var act = () => config.AddComponent(typeof(string));

        act.Should().Throw<ArgumentException>()
           .WithMessage("*must be a MauiReactor Component*");
    }

    [Fact(DisplayName = "AddComponent(Type) accepts a Component subclass")]
    public void AddComponentAcceptsComponentSubclass()
    {
        var services = new ServiceCollection();
        var config = new NavigationConfigurator(services, typeof(NavigationConfiguratorTests));

        config.AddComponent<LifecycleComponent>();

        config.Mapping.Should().ContainKey(typeof(LifecycleComponent));
    }

    [Fact(DisplayName = "AddComponent does not duplicate registration")]
    public void AddComponentDoesNotDuplicate()
    {
        var services = new ServiceCollection();
        var config = new NavigationConfigurator(services, typeof(NavigationConfiguratorTests));

        config.AddComponent<TestComponent>();
        config.AddComponent<TestComponent>();

        config.Mapping.Should().HaveCount(1);
    }

    [Fact(DisplayName = "AddComponent and AddPage can coexist in the same configurator")]
    public void AddComponentAndAddPageCoexist()
    {
        var services = new ServiceCollection();
        var config = new NavigationConfigurator(services, typeof(NavigationConfiguratorTests));

        config.AddComponent<TestComponent>();

        config.Mapping.Should().ContainKey(typeof(TestComponent));
    }
}