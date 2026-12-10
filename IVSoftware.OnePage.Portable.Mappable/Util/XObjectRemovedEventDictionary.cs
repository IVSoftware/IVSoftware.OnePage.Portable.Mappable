using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable;

namespace IVSoftware.OnePage.Portable.Mappable.Util
{
    /// <summary>
    /// Holds removal events until they are consumed or the watchdog expires.
    /// </summary>
    /// <remarks>
    /// A single lock serializes dictionary operations and watchdog restarts.
    /// Only the completion for the latest restart may clear the entries.
    /// </remarks>
    sealed class XObjectRemovedEventDictionary
    {
        private readonly object _gate = new object();
        private readonly Dictionary<XObject, XObjectRemovedEventArgs> _entries = new();
        private readonly WatchdogTimer _wdtDictReset = new();
        private EventArgs? _currentExpiration;

        /// <summary>
        /// Connects the watchdog to deferred cleanup of expired entries.
        /// </summary>
        public XObjectRemovedEventDictionary()
        {
            // Queue cleanup so the watchdog callback never waits for the dictionary lock.
            _wdtDictReset.RanToCompletion += (_, expiration) =>
            {
                ThreadPool.QueueUserWorkItem(_ => ClearIfCurrent(expiration));
            };
        }

        /// <summary>
        /// Accesses a removal event and renews the dictionary's expiration window.
        /// </summary>
        public XObjectRemovedEventArgs this[XObject key]
        {
            get
            {
                lock (_gate)
                {
                    RestartExpiration();
                    return _entries[key];
                }
            }
            set
            {
                lock (_gate)
                {
                    RestartExpiration();
                    _entries[key] = value;
                }
            }
        }

        /// <summary>
        /// Removes a handled event without extending the expiration window.
        /// </summary>
        public bool Remove(XObject key)
        {
            lock (_gate)
            {
                return _entries.Remove(key);
            }
        }

        /// <summary>
        /// Retrieves and removes a captured event in one operation.
        /// </summary>
        /// <remarks>
        /// Lookup and removal share the watchdog cleanup lock, so expiration
        /// cannot clear the capture between them. A missing key returns false.
        /// </remarks>
        internal bool TryTake(XObject key, out XObjectRemovedEventArgs? args)
        {
            lock (_gate)
            {
                if (!_entries.TryGetValue(key, out args))
                {
                    return false;
                }

                return _entries.Remove(key);
            }
        }

        /// <summary>
        /// Starts a watchdog countdown with a fresh completion token.
        /// </summary>
        private void RestartExpiration()
        {
            // Publish the token under the caller's lock before starting the watchdog.
            var expiration = new EventArgs();
            _currentExpiration = expiration;
            _wdtDictReset.StartOrRestart(expiration);
        }

        /// <summary>
        /// Clears the dictionary when the watchdog completes the latest countdown.
        /// </summary>
        private void ClearIfCurrent(EventArgs expiration)
        {
            lock (_gate)
            {
                // A get or set can restart the watchdog while this completion is queued.
                if (ReferenceEquals(_currentExpiration, expiration))
                {
                    _entries.Clear();
                    _currentExpiration = null;
                }
            }
        }
    }
}
