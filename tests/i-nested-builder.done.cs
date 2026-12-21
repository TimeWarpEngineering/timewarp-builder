#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for INestedBuilder<TParent>: nested builders build their child, hand it to the
// parent, and return the parent via Done() for continued fluent chaining.
#endregion

#region Design
// The covariance test relies on INestedBuilder<out TParent>: a RobotBuilder-parented nested
// builder is usable where an object-parented one is expected.
// NestedArmBuilder mirrors TimeWarp.Nuru's NestedCompiledRouteBuilder<TParent>: it wraps the
// child state, and Done() builds the child, hands it to the parent, and returns the parent.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace INestedBuilder_
{
  [TestTag("Interfaces")]
  public sealed class Done_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Done_Given_>();

    public static async Task NestedBuilder_Should_ReturnParentInstance()
    {
      RobotBuilder parentRobotBuilder = new();

      RobotBuilder returnedRobotBuilder = parentRobotBuilder.AddArm(nestedArmBuilder => nestedArmBuilder.WithLength(2).Done());

      returnedRobotBuilder.ShouldBeSameAs(parentRobotBuilder);
      await Task.CompletedTask;
    }

    public static async Task Done_Should_PassBuiltChildToParent()
    {
      Robot robot = new RobotBuilder()
        .AddArm(nestedArmBuilder => nestedArmBuilder.WithLength(2).Done())
        .AddArm(nestedArmBuilder => nestedArmBuilder.WithLength(3).Done())
        .Build();

      robot.Arms.Count.ShouldBe(2);
      robot.Arms[0].Length.ShouldBe(2);
      robot.Arms[1].Length.ShouldBe(3);
      await Task.CompletedTask;
    }

    public static async Task CovariantTParent_Should_AssignToBaseTypedInterface()
    {
      RobotBuilder parentRobotBuilder = new();
      INestedBuilder<object> objectNestedBuilder = new NestedArmBuilder<RobotBuilder>(parentRobotBuilder, _ => { });

      objectNestedBuilder.Done().ShouldBeSameAs(parentRobotBuilder);
      await Task.CompletedTask;
    }

    public static async Task FluentChain_Should_ComposeWithScopeExtensions()
    {
      List<int> observedLengths = [];

      Robot robot = new RobotBuilder()
        .AddArm(nestedArmBuilder => nestedArmBuilder.WithLength(5).Done())
        .Also(robotBuilder => robotBuilder.AddArm(nestedArmBuilder => nestedArmBuilder.WithLength(7).Done()))
        .Build()
        .Apply(builtRobot => observedLengths.AddRange(builtRobot.Arms.Select(arm => arm.Length)));

      robot.Arms.Count.ShouldBe(2);
      observedLengths.ShouldBe(new[] { 5, 7 });
      await Task.CompletedTask;
    }
  }

  internal sealed record Arm(int Length);

  internal sealed record Robot(IReadOnlyList<Arm> Arms);

  internal sealed class NestedArmBuilder<TParent> : INestedBuilder<TParent> where TParent : class
  {
    private readonly TParent Parent;
    private readonly Action<Arm> OnBuilt;
    private int Length;

    public NestedArmBuilder(TParent parent, Action<Arm> onBuilt)
    {
      Parent = parent;
      OnBuilt = onBuilt;
    }

    public NestedArmBuilder<TParent> WithLength(int length)
    {
      Length = length;
      return this;
    }

    public TParent Done()
    {
      OnBuilt(new Arm(Length));
      return Parent;
    }
  }

  internal sealed class RobotBuilder : IBuilder<Robot>
  {
    private readonly List<Arm> Arms = [];

    public RobotBuilder AddArm(Func<NestedArmBuilder<RobotBuilder>, RobotBuilder> configure)
    {
      ArgumentNullException.ThrowIfNull(configure);
      return configure(new NestedArmBuilder<RobotBuilder>(this, Arms.Add));
    }

    public Robot Build() => new([.. Arms]);
  }
}
