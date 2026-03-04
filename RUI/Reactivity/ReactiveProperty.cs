using System;
using System.Collections.Generic;
using System.Text;
using System.Reactive.Subjects;

namespace RUI.Reactivity;



public class ReactiveProperty<T>
{
    private T _value;
    private readonly BehaviorSubject<T> _subject;

    public ReactiveProperty(T initial = default!)
    {
        _value = initial;
        _subject = new BehaviorSubject<T>(_value);
    }

    public T Value
    {
        get => _value;
        set
        {
            if (!Equals(_value, value))
            {
                _value = value;
                _subject.OnNext(value);
            }
        }
    }

    public IObservable<T> Changed => _subject;

    //    public Action<T,T>? OnChangedBefore { get; private set; }
    //    public Action<T,T>? OnChangedAfter { get; private set; }

    //    public ReactiveProperty(T value, Action<T, T>? onChangedBefore = null, Action<T, T>? onChangedAfter = null)
    //    {
    //        Value = value;
    //        OnChangedBefore = onChangedBefore;
    //        OnChangedAfter = onChangedAfter;
    //    }

    //    public static implicit operator ReactiveProperty<T>(T value) => new ReactiveProperty<T>(value);
    //    public static implicit operator T(ReactiveProperty<T> prop) => prop.Value;
}