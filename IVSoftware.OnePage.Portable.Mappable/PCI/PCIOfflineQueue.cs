using IVSoftware.Portable.Common.Exceptions;
using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace IVSoftware.OnePage.Portable.PCI
{
    /// <summary>
    /// Retains one pending notification per property in timestamp order.
    /// </summary>
    public class PCIOfflineQueue : IDisposable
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
        /// Removes and returns all pending notifications in timestamp order.
        /// </summary>
        public Queue<PropertyChangedEventArgs> DequeueAll()
        {
            lock (_sync)
            {
                ThrowIfDisposed();

                var pending = new Queue<PropertyChangedEventArgs>();
                if (_cnx is null)
                {
                    return pending;
                }

                foreach (var entry in _cnx.Table<Change>().OrderBy(item => item.TimeStamp))
                {
                    pending.Enqueue(new PropertyChangedEventArgs(entry.PropertyName));
                }

                _cnx.DeleteAll<Change>();
                return pending;
            }
        }

        /// <summary>
        /// Removes pending notifications and replays them in timestamp order outside the queue lock.
        /// </summary>
        public void DequeueAll(Action<PropertyChangedEventArgs> raisePropertyChanged)
        {
            if (raisePropertyChanged is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(raisePropertyChanged));
            }
            else
            {
                foreach (var notification in DequeueAll())
                {
                    raisePropertyChanged(notification);
                }
            }
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
                _cnx?.Dispose();
                _cnx = null;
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
