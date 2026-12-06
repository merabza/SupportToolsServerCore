using SupportToolsServerCore.Domain.Primitives;

namespace SupportToolsServerCore.Domain.ProjectModelTemplates;

//პროექტის შაბლონი, SupportToolsParameters.ProjectModelTemplates-ის ჩანაწერი: სახელი და პროექტის მთელი პარამეტრები ერთ
//JSON დოკუმენტად (Content). სერვერი შიგთავსს არ შლის: შაბლონში {ProjectName}-ის მსგავსი კონსტრუქციები სხვა ჩანაწერების
//სახელების ადგილასაც შეიძლება იყოს, ამიტომ მიმართვები (FK) არ აქვს. შიგთავსი საიდუმლოა (KeyGuidPart)
public sealed class ProjectModelTemplate : VersionedEntity<ProjectModelTemplateId>
{
    public const int NameMaxLength = 100;

    public ProjectModelTemplate(ProjectModelTemplateId id, string name, string content, int version) : base(id, version)
    {
        Name = name;
        Content = content;
    }

    public string Name { get; private set; }
    public string Content { get; private set; }

    public static ProjectModelTemplate Create(string name, string content)
    {
        return new ProjectModelTemplate(ProjectModelTemplateId.CreateUnique(), name, content, EntityVersion.Initial);
    }

    //რედაქტირება ვერსიას ზრდის. სახელის შეცვლა (მაგალითად, მხოლოდ რეგისტრის) იგივე ჩანაწერის განახლებაა
    public void Update(string name, string content)
    {
        Name = name;
        Content = content;
        IncrementVersion();
    }
}
