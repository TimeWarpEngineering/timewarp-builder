#region Purpose
// Kotlin-inspired scope extension methods (Also, Apply, Let, Run) for fluent object manipulation.
#endregion

#region Design
// Also runs a side effect and returns the receiver. Apply configures the receiver and returns
// it. Let transforms the receiver into a TResult. Run executes an action and ends the chain.
// Also and Apply share an implementation; they exist separately to signal intent at the call
// site (Apply = configuration, Also = incidental side effect), mirroring Kotlin's apply/also.
// T is deliberately unconstrained so the extensions attach to every type — any object can join
// a fluent chain without its type opting in; the IntelliSense noise is the accepted trade-off.
// Delegates are null-guarded and throw ArgumentNullException; the receiver is not, matching
// BCL extension-method convention.
#endregion

namespace TimeWarp.Builder;

public static class ScopeExtensions
{
  public static T Also<T>(this T obj, Action<T> action)
  {
    ArgumentNullException.ThrowIfNull(action);
    action(obj);
    return obj;
  }

  public static T Apply<T>(this T obj, Action<T> action)
  {
    ArgumentNullException.ThrowIfNull(action);
    action(obj);
    return obj;
  }

  public static TResult Let<T, TResult>(this T obj, Func<T, TResult> transform)
  {
    ArgumentNullException.ThrowIfNull(transform);
    return transform(obj);
  }

  public static void Run<T>(this T obj, Action<T> action)
  {
    ArgumentNullException.ThrowIfNull(action);
    action(obj);
  }
}
