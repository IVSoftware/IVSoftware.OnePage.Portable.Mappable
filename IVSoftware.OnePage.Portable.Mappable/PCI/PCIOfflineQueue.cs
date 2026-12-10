using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace IVSoftware.OnePage.Portable.Mappable.PCI
{
    /// <summary>
    /// Retains one pending notification per property in timestamp order.
    /// </summary>
    public class PCIOfflineQueue
    {
        public PCIOfflineQueue(bool overwriteTimeStamp = true) => _overwriteTimeStamp = overwriteTimeStamp;

        public SQLiteConnection Cnx
        {
            get
            {
                lock (_sync)
                {
                    ThrowIfDisposed();

                    if (_cnx is null)
                    {
                        var cnx = new SQLiteConnection(":memory:");
                        try
                        {
                            cnx.CreateTable<Change>();
                            _cnx = cnx;
                        }
                        catch
                        {
                            cnx.Dispose();
                            throw;
                        }
                    }
                    return _cnx;
                }
            }
        }
        SQLiteConnection? _cnx = null;

        readonly bool _overwriteTimeStamp;

        public void Enqueue(string? propertyName) =>
            Enqueue(new PropertyChangedEventArgs(propertyName));

        public void Enqueue(PropertyChangedEventArgs e)
        {
            if (e is null)
            {
                this.ThrowHard<ArgumentNullException>();
            }
            else
            {
                lock (_sync)
                {
                    var cnx = Cnx;
                    // Null and empty both represent an all-properties notification.
                    var propertyName = e.PropertyName ?? string.Empty;

                    if (!_overwriteTimeStamp && cnx.Find<Change>(propertyName) is not null)
                    {
                        return;
                    }

                    cnx.InsertOrReplace(new Change
                    {
                        PropertyName = propertyName
                    });
                }
            }
        }

        /// <summary>
        /// Returns the pending notifications in timestamp order and closes the queue.
        /// </summary>
        /// <remarks>
        /// An empty drain also closes the queue. The disposal callback runs outside the lock.
        /// </remarks>
        public Queue<PropertyChangedEventArgs> DequeueAllAndDispose(Action? onDispose)
        {
            var pending = new Queue<PropertyChangedEventArgs>();
            SQLiteConnection? connection;
            lock (_sync)
            {
                ThrowIfDisposed();

                connection = _cnx;
                if (connection is not null)
                {
                    foreach (var entry in connection.Table<Change>().OrderBy(item => item.TimeStamp))
                    {
                        pending.Enqueue(new PropertyChangedEventArgs(entry.PropertyName));
                    }
                }

                _disposed = true;
                _cnx = null;
            }

            try
            {
                connection?.Dispose();
            }
            finally
            {
                onDispose?.Invoke();
            }

            return pending;
        }

        /// <summary>
        /// Closes the queue before replaying pending notifications in timestamp order.
        /// </summary>
        public void DequeueAllAndDispose(Action<PropertyChangedEventArgs> raisePropertyChanged, Action? onDispose = null)
        {
            if (raisePropertyChanged is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(raisePropertyChanged));
            }
            else
            {
                foreach (var notification in DequeueAllAndDispose(onDispose))
                {
                    raisePropertyChanged(notification);
                }
            }
        }


        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                this.ThrowHard<ObjectDisposedException>(nameof(PCIOfflineQueue));
            }
        }

        readonly object _sync = new();
        bool _disposed = false;

        [Table("changes")]
        private sealed class Change
        {
            [PrimaryKey, NotNull]
            public string PropertyName { get; set; } = string.Empty;

            public DateTimeOffset TimeStamp { get; set; } = DateTimeOffset.Now;
        }
    }
}
