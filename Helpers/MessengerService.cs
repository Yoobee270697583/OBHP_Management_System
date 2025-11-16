using System;
using System.Collections.Generic;
using System.Linq;

namespace OBHP_Management_System.Helpers
{
    public static class MessengerService
    {
        private static readonly Dictionary<Type, List<Delegate>> _subscribers = new();

        public static void Subscribe<T>(Action<T> handler)
        {
            var messageType = typeof(T);
            if (!_subscribers.TryGetValue(messageType, out var handlers))
            {
                handlers = new List<Delegate>();
                _subscribers[messageType] = handlers;
            }

            handlers.Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            var messageType = typeof(T);
            if (_subscribers.TryGetValue(messageType, out var handlers))
            {
                handlers.Remove(handler);
            }
        }

        public static void Send<T>(T message)
        {
            var messageType = typeof(T);
            if (_subscribers.TryGetValue(messageType, out var handlers))
            {
                foreach (var handler in handlers.ToArray())
                {
                    try
                    {
                        ((Action<T>)handler)(message);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"MessengerService error: {ex.Message}");
                    }
                }
            }
        }
    }

    public class NavigationMessage
    {
        public Type? ViewType { get; set; }
        public object? Data { get; set; }
        public string? ViewName { get; set; }
    }
}