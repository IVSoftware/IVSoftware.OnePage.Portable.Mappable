using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Windows.Input;

namespace IVSoftware.OnePage.Portable.Mappable
{
    /// <summary>
    /// Adapts application callbacks to ICommand with standard event subscription lifetimes.
    /// </summary>
    /// <remarks>
    /// Callbacks and event subscribers are retained strongly; unsubscribe when notifications are no longer needed.
    /// Execute invokes the callback directly without checking CanExecute.
    /// </remarks>
    public class OPCommand : ICommand
    {
        private readonly Func<object?, bool>? _canExecute;
        private readonly Action<object?> _execute;
        private readonly WeakEventManager _eventManager = new WeakEventManager();

        /// <summary>
        /// Creates an always-available command that accepts an object parameter.
        /// </summary>
        public OPCommand(Action<object?> execute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        }

        /// <summary>
        /// Creates an always-available command that ignores the supplied parameter.
        /// </summary>
        public OPCommand(Action execute) : this(o => execute())
        {
            if (execute == null)
                throw new ArgumentNullException(nameof(execute));
        }

        /// <summary>
        /// Creates a command whose execution and availability callbacks receive the parameter.
        /// </summary>
        public OPCommand(Action<object?> execute, Func<object?, bool> canExecute) : this(execute)
        {
            _canExecute = canExecute ?? throw new ArgumentNullException(nameof(canExecute));
        }

        /// <summary>
        /// Creates a command whose execution and availability callbacks ignore the parameter.
        /// </summary>
        public OPCommand(Action execute, Func<bool> canExecute) : this(o => execute(), o => canExecute())
        {
            if (execute == null)
                throw new ArgumentNullException(nameof(execute));
            if (canExecute == null)
                throw new ArgumentNullException(nameof(canExecute));
        }

        /// <summary>
        /// Evaluates availability, defaulting to true when no predicate was supplied.
        /// </summary>
        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        /// <summary>
        /// Notifies subscribers that command availability should be evaluated again.
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add { _eventManager.AddEventHandler(value); }
            remove { if (value != null) _eventManager.RemoveEventHandler(value); }
        }

        /// <summary>
        /// Invokes the execution callback without checking availability.
        /// </summary>
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        /// <summary>
        /// Requests an availability refresh from the current subscribers.
        /// </summary>
        public void ChangeCanExecute()
        {
            _eventManager.HandleEvent(this, EventArgs.Empty, nameof(CanExecuteChanged));
        }
    }

    /// <summary>
    /// Adapts typed application callbacks to ICommand with standard event subscription lifetimes.
    /// </summary>
    /// <remarks>
    /// Callbacks and event subscribers are retained strongly; unsubscribe when notifications are no longer needed.
    /// The ICommand boundary validates parameter types; direct typed calls invoke callbacks as supplied.
    /// Execute does not check CanExecute.
    /// </remarks>
    public class OPCommand<T> : ICommand
    {
        private readonly Func<T?, bool>? _canExecute;
        private readonly Action<T?> _execute;
        private readonly WeakEventManager _eventManager = new WeakEventManager();

        /// <summary>
        /// Creates an always-available command that accepts a typed parameter.
        /// </summary>
        public OPCommand(Action<T?> execute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        }

        /// <summary>
        /// Creates an always-available command whose callback ignores the parameter.
        /// </summary>
        public OPCommand(Action execute) : this(o => execute())
        {
            if (execute == null)
                throw new ArgumentNullException(nameof(execute));
        }

        /// <summary>
        /// Creates a command whose execution and availability callbacks receive the typed parameter.
        /// </summary>
        public OPCommand(Action<T?> execute, Func<T?, bool> canExecute) : this(execute)
        {
            _canExecute = canExecute ?? throw new ArgumentNullException(nameof(canExecute));
        }

        /// <summary>
        /// Creates a typed command whose callbacks ignore the parameter.
        /// </summary>
        public OPCommand(Action execute, Func<bool> canExecute) : this(o => execute(), o => canExecute())
        {
            if (execute == null)
                throw new ArgumentNullException(nameof(execute));
            if (canExecute == null)
                throw new ArgumentNullException(nameof(canExecute));
        }

        /// <summary>
        /// Evaluates typed availability, defaulting to true when no predicate was supplied.
        /// </summary>
        public bool CanExecute(T? parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        /// <summary>
        /// Notifies subscribers that command availability should be evaluated again.
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add { _eventManager.AddEventHandler(value); }
            remove { if (value != null) _eventManager.RemoveEventHandler(value); }
        }

        /// <summary>
        /// Invokes the typed execution callback without checking availability.
        /// </summary>
        public void Execute(T? parameter)
        {
            _execute(parameter);
        }

        /// <summary>
        /// Requests an availability refresh from the current subscribers.
        /// </summary>
        public void ChangeCanExecute()
        {
            _eventManager.HandleEvent(this, EventArgs.Empty, nameof(CanExecuteChanged));
        }

        /// <summary>
        /// Checks availability only for compatible parameters, including null when T permits it.
        /// </summary>
        bool ICommand.CanExecute(object? parameter)
            => parameter is T t
                ? CanExecute(t)
                : parameter == null && default(T) == null
                    ? CanExecute(default)
                    : false;

        /// <summary>
        /// Dispatches compatible parameters to typed execution and rejects incompatible values.
        /// </summary>
        void ICommand.Execute(object? parameter)
        {
            if (parameter is T t) Execute(t);
            // Null is valid for reference types and nullable value types only.
            else if (parameter == null && default(T) == null) Execute(default);
            else throw new InvalidOperationException(
                $"Expecting parameter type: {typeof(T).Name} got parameter type {parameter?.GetType()}");
        }
    }

    /// <summary>
    /// Retains event subscriptions and publishes a stable snapshot of their invocation list.
    /// </summary>
    /// <remarks>
    /// The historical class name is retained for public API compatibility; subscriptions are strong.
    /// Unsubscribe to release a subscriber before this manager is collected.
    /// Subscription changes during delivery affect later raises, not the current snapshot.
    /// </remarks>
    public class WeakEventManager
    {
        private readonly object _sync = new object();
        private EventHandler? _eventHandlers;

        /// <summary>
        /// Retains the handler's invocation list in subscription order, ignoring null.
        /// </summary>
        public void AddEventHandler(EventHandler? handler)
        {
            lock (_sync)
            {
                _eventHandlers += handler;
            }
        }

        /// <summary>
        /// Removes the last matching invocation-list sequence using standard event semantics.
        /// </summary>
        public void RemoveEventHandler(EventHandler handler)
        {
            lock (_sync)
            {
                // Delegate removal preserves earlier duplicate subscriptions.
                _eventHandlers -= handler;
            }
        }

        /// <summary>
        /// Invokes a stable subscription snapshot outside the subscription lock.
        /// </summary>
        /// <remarks>
        /// All handlers share one invocation list; eventName is retained for compatibility and does not filter delivery.
        /// </remarks>
        public void HandleEvent(object sender, EventArgs e, string eventName)
        {
            EventHandler? handlers;
            lock (_sync)
            {
                // Delegates are immutable, so later subscription changes leave this snapshot intact.
                handlers = _eventHandlers;
            }

            // Handlers may subscribe, unsubscribe, or raise another event without holding our lock.
            handlers?.Invoke(sender, e);
        }
    }
}
