#region Purpose
// Contract for nested builders that finish via Done() and return control to a parent builder.
#endregion

#region Design
// Done() bundles three steps: build the child, hand the result to the parent, return the
// parent — enabling deep fluent chains without the caller juggling intermediate results.
// TParent is covariant (out) and constrained to class; nested builders typically wrap a
// standalone IBuilder<TBuilt> internally (see TimeWarp.Nuru's NestedCompiledRouteBuilder).
// Example: app.Map(r => r.WithLiteral("deploy").WithParameter("env").Done()) builds the
// route and returns the EndpointBuilder, so .WithHandler(handler).Done() continues the chain.
#endregion

namespace TimeWarp.Builder;

public interface INestedBuilder<out TParent> where TParent : class
{
  TParent Done();
}
