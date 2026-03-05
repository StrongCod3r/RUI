using RUI.Core;
using System.Collections.Concurrent;

namespace RUI.Reactivity;

internal static class GeneratedTrackRegistry
{
    private static readonly ConcurrentDictionary<Type, Action<VisualElement>> Registrations = new();

    internal static void Register<TElement>(Action<TElement> registration)
        where TElement : VisualElement
    {
        Registrations[typeof(TElement)] = element => registration((TElement)element);
    }

    internal static void Apply(VisualElement element)
    {
        if (Registrations.TryGetValue(element.GetType(), out var registration))
            registration(element);
    }
}
