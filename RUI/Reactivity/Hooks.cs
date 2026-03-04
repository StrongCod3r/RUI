namespace RUI.Reactivity;

using System;
using System.Collections.Generic;

/// <summary>
/// Provides React-style hooks for managing state and side effects in SimpleUI.
/// Designed to work with the Hot Reload system by persisting state across builder re-instantiations.
/// </summary>
public static class Hooks
{
    // Storage: ContextKey -> List of HookStates
    // We use a static dictionary to persist state even when the Builder instance is recreated by Hot Reload.
    private static readonly Dictionary<string, List<object>> _storage = new();
    
    // Current context tracking
    private static string? _currentContextKey;
    private static int _currentHookIndex;

    /// <summary>
    /// Initializes the hooks context for the current builder.
    /// Must be called at the very beginning of the Build() method.
    /// </summary>
    /// <param name="builder">The builder instance (usually 'this').</param>
    public static void Begin(object builder)
    {
        // We use the Type FullName as the key.
        // LIMITATION: This assumes there is only one instance of this Builder type active at a time (e.g. the Root Builder).
        // If you use multiple instances of the same class, they will share state!
        _currentContextKey = builder.GetType().FullName;
        _currentHookIndex = 0;

        if (_currentContextKey != null && !_storage.ContainsKey(_currentContextKey))
        {
            _storage[_currentContextKey] = new List<object>();
        }
    }

    /// <summary>
    /// Creates a reactive state variable that persists across Hot Reloads.
    /// Similar to React's useState, but returns an Observable<T> for easy binding.
    /// </summary>
    /// <typeparam name="T">The type of the state.</typeparam>
    /// <param name="initialValue">The initial value (used only on first render).</param>
    /// <returns>An Observable<T> containing the state.</returns>
    public static Observable<T> Observable<T>(T initialValue)
    {
        EnsureContext();

        var hooks = _storage[_currentContextKey!];

        if (_currentHookIndex < hooks.Count)
        {
            // Return existing state
            // We assume the order of hooks hasn't changed (Rules of Hooks)
            if (hooks[_currentHookIndex] is Observable<T> existingState)
            {
                _currentHookIndex++;
                return existingState;
            }
            else
            {
                // Type mismatch? This happens if code changed significantly.
                // We reset the state for this slot.
                var newState = new Observable<T>(initialValue);
                hooks[_currentHookIndex] = newState;
                _currentHookIndex++;
                return newState;
            }
        }
        else
        {
            // Create new state
            var newState = new Observable<T>(initialValue);
            hooks.Add(newState);
            _currentHookIndex++;
            return newState;
        }
    }

    /// <summary>
    /// Executes a side effect when dependencies change.
    /// Similar to React's useEffect.
    /// </summary>
    /// <param name="effect">The action to execute.</param>
    /// <param name="dependencies">List of dependencies to watch.</param>
    public static void UseEffect(Action effect, params object[] dependencies)
    {
        EnsureContext();

        var hooks = _storage[_currentContextKey!];

        if (_currentHookIndex < hooks.Count)
        {
            // Existing hook
            if (hooks[_currentHookIndex] is EffectHookState hookState)
            {
                if (DependenciesChanged(hookState.Dependencies, dependencies))
                {
                    effect();
                    hookState.Dependencies = dependencies;
                }
                _currentHookIndex++;
            }
            else
            {
                // Type mismatch reset
                effect();
                hooks[_currentHookIndex] = new EffectHookState { Dependencies = dependencies };
                _currentHookIndex++;
            }
        }
        else
        {
            // First run
            effect();
            hooks.Add(new EffectHookState { Dependencies = dependencies });
            _currentHookIndex++;
        }
    }

    /// <summary>
    /// Clears all state for the given builder.
    /// Useful for resetting the application.
    /// </summary>
    public static void Reset(object builder)
    {
        var key = builder.GetType().FullName;
        if (key != null && _storage.ContainsKey(key))
        {
            _storage.Remove(key);
        }
    }

    /// <summary>
    /// Clears all state for ALL builders.
    /// Useful when you want to reset the entire application state.
    /// </summary>
    public static void ResetAll()
    {
        Console.WriteLine("[Hooks] ResetAll called. Clearing storage.");
        _storage.Clear();
    }

    private static void EnsureContext()
    {
        if (_currentContextKey == null)
            throw new InvalidOperationException("Hooks.Begin(this) must be called at the start of the Build() method before using hooks.");
    }

    private static bool DependenciesChanged(object[] oldDeps, object[] newDeps)
    {
        if (oldDeps.Length != newDeps.Length) return true;
        for (int i = 0; i < oldDeps.Length; i++)
        {
            if (!Equals(oldDeps[i], newDeps[i])) return true;
        }
        return false;
    }

    private class EffectHookState
    {
        public object[] Dependencies { get; set; } = Array.Empty<object>();
    }
}
