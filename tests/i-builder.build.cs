#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for IBuilder<TBuilt>: standalone builders produce their configured object via Build().
#endregion

#region Design
// The covariance test relies on IBuilder<out TBuilt>: a Widget builder is usable where an
// object builder is expected.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace IBuilder_
{
  [TestTag("Interfaces")]
  public sealed class Build_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Build_Given_>();

    public static async Task ConcreteBuilder_Should_ReturnConfiguredObject()
    {
      Widget widget = new WidgetBuilder()
        .WithName("gizmo")
        .WithSize(10)
        .Build();

      widget.Name.ShouldBe("gizmo");
      widget.Size.ShouldBe(10);
      await Task.CompletedTask;
    }

    public static async Task CovariantTBuilt_Should_AssignToBaseTypedInterface()
    {
      IBuilder<object> builder = new WidgetBuilder().WithName("gizmo");

      builder.Build().ShouldBeOfType<Widget>();
      await Task.CompletedTask;
    }

    public static async Task RepeatedBuild_Should_ProduceIndependentObjects()
    {
      WidgetBuilder widgetBuilder = new WidgetBuilder().WithName("gizmo");

      Widget firstWidget = widgetBuilder.Build();
      Widget secondWidget = widgetBuilder.Build();

      firstWidget.ShouldNotBeSameAs(secondWidget);
      firstWidget.ShouldBe(secondWidget);
      await Task.CompletedTask;
    }
  }

  internal sealed record Widget(string Name, int Size);

  internal sealed class WidgetBuilder : IBuilder<Widget>
  {
    private string Name = "";
    private int Size;

    public WidgetBuilder WithName(string name)
    {
      Name = name;
      return this;
    }

    public WidgetBuilder WithSize(int size)
    {
      Size = size;
      return this;
    }

    public Widget Build() => new(Name, Size);
  }
}
