using JobHunter.API.Services.V3;

namespace JobHunter.API.Services.V4;

public class FieldValueResolverService
{
    private readonly ResumeKnowledgeService
        _knowledgeService;

    public FieldValueResolverService(
        ResumeKnowledgeService knowledgeService)
    {
        _knowledgeService =
            knowledgeService;
    }

    public string Resolve(
        FieldType fieldType)
    {
        var knowledge =
            _knowledgeService
                .BuildKnowledge();

        switch (fieldType)
        {
            case FieldType.Experience:

                return knowledge
                    .ExperienceYears
                    .ToString();
            case FieldType.FullName:

    return "Poojari Shiva Kumar";
    case FieldType.NoticePeriod:

    return "30 Days";
    case FieldType.Resume:

    return @"D:\Project\Jobhunter\Resume\Resume.Pdf";

case FieldType.Email:

    return "shivakumar1b2d@gmail.com";
case FieldType.CurrentCTC:
    return "400000";

case FieldType.ExpectedCTC:
    return "550000";

case FieldType.LinkedIn:
    return "https://linkedin.com/in/YOUR_PROFILE";

case FieldType.GitHub:
    return "https://github.com/YOUR_PROFILE";

case FieldType.WorkAuthorization:
    return "Yes";

case FieldType.Phone:

    return "9704188546";

            case FieldType.CurrentRole:
            

    return
        $"{knowledge.OfficialRole} ({knowledge.FunctionalRole})";

            case FieldType.Skills:

                return string.Join(
    ", ",
    knowledge.Skills.Distinct());

            default:

                return "";
        }
    }
}