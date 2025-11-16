namespace OBHP_Management_System.Services
{
    public class ServiceLocator
    {
        // A static field that holds the single shared instance of the ServiceLocator
        private static ServiceLocator? _instance;

        // A dictionary that stores services
        // Key = Type of the service, Value = Instance of the service
        private readonly Dictionary<Type, object> _services = new();

        // Public accessor for the global ServiceLocator instance
        // If _instance is null, it creates a new ServiceLocator
        public static ServiceLocator Instance => _instance ??= new ServiceLocator();

        // Registers a service of type T
        // The service instance is stored using its type as the key
        public void RegisterService<T>(T service) where T : class
        {
            _services[typeof(T)] = service;
        }

        // Retrieves a previously registered service of type T.
        public T GetService<T>() where T : class
        {
            // Try to get the service from the dictionary
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service; // Cast the object to the requested type and return it

            // If the service isn't registered, throw an error with a readable message
            throw new InvalidOperationException($"Service of type {typeof(T).Name} is not registered.");
        }

        // Checks whether a service of type T has been registered
        public bool IsServiceRegistered<T>() where T : class
        {
            return _services.ContainsKey(typeof(T));
        }
    }
}
