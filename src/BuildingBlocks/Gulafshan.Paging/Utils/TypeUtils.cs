using System.Collections.Concurrent;
using System.Reflection;

namespace Gulafshan.Paging.Utils
{
    internal static class TypeUtils
    {
        private static readonly ConcurrentDictionary<(Type, string), PropertyInfo?> _cache = new();

        public static PropertyInfo? GetProperty(Type type, string propertyName)
        {
            return _cache.GetOrAdd((type, propertyName), static key =>
            {
                var (t, name) = key;
                var parts = name.Split('.');

                if (parts.Length > 1)
                {
                    var nestedProperty = t.GetProperty(parts[0])
                        ?? throw new InvalidOperationException($"Property ${parts[0]} not does not exist.");

                    return GetProperty(nestedProperty.PropertyType, string.Join('.', parts.Skip(1)));
                }

                return t.GetProperty(name);
            });
        }
    }
}
