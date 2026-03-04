using System;

namespace RUI.Reactivity
{
    /// <summary>
    /// Declares that changing this property does not invalidate layout or trigger a repaint.
    /// Use for behavioral / configuration properties (e.g. <c>MaxLength</c>, <c>IsReadOnly</c>,
    /// <c>IsNumericOnly</c>, <c>KeyboardType</c>) that affect only input handling or internal
    /// logic, not the visual output.
    ///
    /// A fluent setter is still generated unless <c>[NoFluent]</c> is also applied.
    /// The property will NOT be registered in <c>RegisterLayoutProperties</c> or
    /// <c>RegisterPaintProperties</c>, so no automatic invalidation occurs on change.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    public sealed class InertPropertyAttribute : Attribute
    {
    }
}
