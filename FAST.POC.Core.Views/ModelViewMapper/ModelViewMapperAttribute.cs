using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAST.POC.Core.Views;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ModelViewMapperAttribute : Attribute
{
    private readonly Type _modelType;

    private readonly string? _key = null;

    public ModelViewMapperAttribute(Type modelType, string? key = null)
    {
        _modelType = modelType;
        _key = key;
    }

    public Type ModelType => _modelType;
    public string? Key => _key;
}
