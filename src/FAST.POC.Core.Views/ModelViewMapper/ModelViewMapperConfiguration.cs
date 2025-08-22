using FAST.POC.Core.Views;
using FAST.POC.Core.Views.ModelViewMapper;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection;

public static class ModelViewMapperConfiguration
{
    internal static readonly Dictionary<Type, Type> _modelViewMap = [];

    public static Type GetViewTypeForModelType(Type modelType)
    {
        if (!_modelViewMap.TryGetValue(modelType, out var viewType))
        {
            throw new Exception($"No view configured for type {modelType.Name}");
        }
        return viewType!;
    }

    public static void ConfigureModelViewMapper(params IEnumerable<Assembly> assemblies)
    {
        var viewTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t.CustomAttributes.Any(at => at.AttributeType == typeof(ModelViewMapperAttribute)))
            .ToArray();

        foreach (var viewType in viewTypes)
        {
            var modelAttribute = viewType.GetCustomAttribute<ModelViewMapperAttribute>()!;
            var modelType = modelAttribute.ModelType;
            _modelViewMap.Add(modelType, viewType);
        }
    }
}
