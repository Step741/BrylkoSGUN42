using System.Collections.Generic;

namespace Game.ECS
{
    internal static class EcsServiceResolver
    {
        public static T Get<T>(Dictionary<System.Type, object> services)
            where T : class
        {
            if (services == null)
                return null;

            foreach (object service in services.Values)
            {
                if (service is T typedService)
                    return typedService;
            }

            return null;
        }
    }
}
