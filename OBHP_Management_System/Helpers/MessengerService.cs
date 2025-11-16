namespace OBHP_Management_System.Helpers
{
    /// <summary>
    /// Simple pub/sub messaging service for loose coupling between ViewModels
    /// Allows ViewModels to communicate without direct references
    /// </summary>
    public static class MessengerService
    {
        private static readonly Dictionary<Type, List<Delegate>> _subscribers = new();
        private static readonly object _lock = new();

        /// <summary>
        /// Subscribe to messages of type T
        /// </summary>
        /// <typeparam name="T">The message type to subscribe to</typeparam>
        /// <param name="handler">The action to execute when message is received</param>
        public static void Subscribe<T>(Action<T> handler)
        {
            lock (_lock)
            {
                var messageType = typeof(T);
                if (!_subscribers.TryGetValue(messageType, out var handlers))
                {
                    handlers = new List<Delegate>();
                    _subscribers[messageType] = handlers;
                }

                handlers.Add(handler);
            }
        }

        /// <summary>
        /// Unsubscribe from messages of type T
        /// </summary>
        /// <typeparam name="T">The message type to unsubscribe from</typeparam>
        /// <param name="handler">The handler to remove</param>
        public static void Unsubscribe<T>(Action<T> handler)
        {
            lock (_lock)
            {
                var messageType = typeof(T);
                if (_subscribers.TryGetValue(messageType, out var handlers))
                {
                    handlers.Remove(handler);
                }
            }
        }

        /// <summary>
        /// Send a message to all subscribers
        /// </summary>
        /// <typeparam name="T">The message type</typeparam>
        /// <param name="message">The message to send</param>
        public static void Send<T>(T message)
        {
            List<Delegate>? handlersCopy = null;

            lock (_lock)
            {
                var messageType = typeof(T);
                if (_subscribers.TryGetValue(messageType, out var handlers))
                {
                    // Create a copy to avoid modification during iteration
                    handlersCopy = new List<Delegate>(handlers);
                }
            }

            // Execute handlers outside of lock to avoid deadlocks
            if (handlersCopy != null)
            {
                foreach (var handler in handlersCopy)
                {
                    try
                    {
                        ((Action<T>)handler)(message);
                    }
                    catch (Exception ex)
                    {
                        // Log exception but don't crash
                        System.Diagnostics.Debug.WriteLine($"MessengerService error: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// Clear all subscribers (useful for cleanup/testing)
        /// </summary>
        public static void ClearAll()
        {
            lock (_lock)
            {
                _subscribers.Clear();
            }
        }

        /// <summary>
        /// Clear all subscribers for a specific message type
        /// </summary>
        public static void Clear<T>()
        {
            lock (_lock)
            {
                var messageType = typeof(T);
                if (_subscribers.ContainsKey(messageType))
                {
                    _subscribers.Remove(messageType);
                }
            }
        }
    }

    // ==================== MESSAGE CLASSES ====================

    /// <summary>
    /// Message for navigation between views
    /// </summary>
    public class NavigationMessage
    {
        public Type? ViewType { get; set; }
        public object? Data { get; set; }
        public string? ViewName { get; set; }
    }

    /// <summary>
    /// Message for notifying data changes
    /// </summary>
    public class DataChangedMessage
    {
        public Type? EntityType { get; set; }
        public object? Entity { get; set; }
        public DataChangeType ChangeType { get; set; }
    }

    public enum DataChangeType
    {
        Created,
        Updated,
        Deleted
    }

    /// <summary>
    /// Message for closing windows
    /// </summary>
    public class CloseWindowMessage
    {
        public Type? WindowType { get; set; }
    }

    /// <summary>
    /// Message for showing notifications
    /// </summary>
    public class NotificationMessage
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
    }

    public enum NotificationType
    {
        Info,
        Success,
        Warning,
        Error
    }

    /// <summary>
    /// Message for user login/logout events
    /// </summary>
    public class AuthenticationMessage
    {
        public object? User { get; set; }
        public bool IsLoggedIn { get; set; }
        public string? UserType { get; set; }  // "Admin" or "Visitor"
    }
}