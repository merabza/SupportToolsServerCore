using SupportToolsServerCore.Domain.ProjectModelTemplates;
using Xunit;

namespace SupportToolsServerCore.Tests.ProjectModelTemplates;

public sealed class ProjectModelTemplateTests
{
    [Fact]
    public void Constructor_SetsTheValues_AndRaisesNoDomainEvent()
    {
        var id = ProjectModelTemplateId.CreateUnique();

        var projectModelTemplate = new ProjectModelTemplate(id, "ReduxApp", "redux-typescript", 5);

        Assert.Equal(id, projectModelTemplate.Id);
        Assert.Equal("ReduxApp", projectModelTemplate.Name);
        Assert.Equal("redux-typescript", projectModelTemplate.Content);
        Assert.Equal(5, projectModelTemplate.Version);
        Assert.Empty(projectModelTemplate.DomainEvents);
    }

    [Fact]
    public void Create_ReturnsANewProjectModelTemplateWithAUniqueIdAndTheFirstVersion()
    {
        ProjectModelTemplate first = ProjectModelTemplate.Create("TypeScriptApp", "typescript");
        ProjectModelTemplate second = ProjectModelTemplate.Create("TypeScriptApp", "typescript");

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal("TypeScriptApp", first.Name);
        Assert.Equal("typescript", first.Content);
        Assert.Equal(1, first.Version);
        Assert.Empty(first.DomainEvents);
    }

    [Fact]
    public void Update_ChangesTheValuesKeepingTheIdAndIncrementsTheVersion()
    {
        var id = ProjectModelTemplateId.CreateUnique();
        var projectModelTemplate = new ProjectModelTemplate(id, "ReduxApp", "redux", 2);

        projectModelTemplate.Update("REDUXAPP", "redux-typescript");

        Assert.Equal(id, projectModelTemplate.Id);
        Assert.Equal("REDUXAPP", projectModelTemplate.Name);
        Assert.Equal("redux-typescript", projectModelTemplate.Content);
        Assert.Equal(3, projectModelTemplate.Version);

        projectModelTemplate.Update("REDUXAPP", "cra-template-redux-typescript");
        Assert.Equal("cra-template-redux-typescript", projectModelTemplate.Content);
        Assert.Equal(4, projectModelTemplate.Version);
    }

    [Fact]
    public void Ids_WithTheSameValueAreEqual()
    {
        ProjectModelTemplateId id = ProjectModelTemplateId.CreateUnique();

        Assert.Equal(id, new ProjectModelTemplateId(id.Value));
        Assert.NotEqual(id, ProjectModelTemplateId.CreateUnique());
    }
}
