using System;
using System.Collections.Generic;

public class ObservableProperty<T>
{
    private readonly List<Action<T, T>> _changeListeners = new();

    private T _value;
    public T Value
    {
        get => _value;
        set
        {
            if (!Equals(_value, value))
            {
                T previousValue = _value;
                _value = value;
                NotifyChangeListeners(previousValue, value);
            }
        }
    }

    public ObservableProperty(T initialValue)
    {
        _value = initialValue;
    }

    public void AddChangeListener(Action<T, T> handler)
    {
        _changeListeners.Add(handler);
    }


    public void RemoveChangeListener(Action<T, T> handler)
    {
        _changeListeners.Remove(handler);
    }


    private void NotifyChangeListeners(T oldValue, T newValue)
    {
        foreach (var handler in _changeListeners)
        {
            handler?.Invoke(oldValue, newValue);
        }
    }
}