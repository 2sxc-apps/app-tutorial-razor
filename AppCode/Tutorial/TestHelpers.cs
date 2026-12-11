using System;
using ToSic.Razor.Blade;

namespace AppCode.Tutorial
{
  /// <summary>
  /// Trivial helper to get a value or catch exceptions.
  /// </summary>
  public class TestHelpers: Custom.Hybrid.CodeTyped
  {
    public object TryGet(Func<object> func) {
      try {
        return func();
      } catch (Exception ex) {
        return "⚠️ Exception: " + ex.Message;
      }
    }
  }
}
