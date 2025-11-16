namespace OBHP_Management_System.Services
{
    public class ServiceLocator
    {
        private static ServiceLocator? _instance;
        private readonly Dictionary<Type, object> _services = new();

        public static ServiceLocator Instance => _instance ??= new ServiceLocator();

        public void RegisterService<T>(T service) where T : class
        {
            _services[typeof(T)] = service;
        }
        public T GetService<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;

            throw new InvalidOperationException($"Service of type {typeof(T).Name} is not registered.");
        }

        public bool IsServiceRegistered<T>() where T : class
        {
            return _services.ContainsKey(typeof(T));
        }
    }
}
