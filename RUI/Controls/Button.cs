using RUI.Reactivity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reactive;
using System.Reactive.Subjects;
using System.Text;
using System.Windows.Input;
using RUI.Core;

namespace RUI.Controls;

public class Button : VisualElement
{
    private readonly Subject<Unit> _tapSubject = new();

    public ReactiveProperty<string> Text { get; } = new("");
    public ReactiveProperty<bool> IsPressed { get; } = new(false);

    public event Action? Tap;

    public IObservable<Unit> WhenTapped => _tapSubject;

    public ICommand? Command { get; set; }

    internal void RaiseTap()
    {
        if (!IsEnabled.Value)
            return;

        Tap?.Invoke();
        _tapSubject.OnNext(Unit.Default);

        if (Command?.CanExecute(null) == true)
            Command.Execute(null);
    }
}
