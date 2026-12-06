using System;
using System.Collections.Generic;
using SupportToolsServerCore.Domain.Primitives;

namespace SupportToolsServerCore.Domain.ProjectModelTemplates;

public sealed class ProjectModelTemplateId : ValueObject
{
    public ProjectModelTemplateId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; }

    public static ProjectModelTemplateId CreateUnique()
    {
        return new ProjectModelTemplateId(Guid.NewGuid());
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
