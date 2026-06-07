namespace JobHunter.API.Services.V4;
using JobHunter.API.Services.V5;
public class FieldClassifierService
{
    private readonly FieldLearningService  _fieldLearningService;
    public FieldClassifierService(
    FieldLearningService fieldLearningService)
{
    _fieldLearningService =
        fieldLearningService;
}
    
    public FieldType Classify(
        string fieldName)
    {
        fieldName =
            fieldName.ToLower();

        if (fieldName.Contains("name"))
            return FieldType.FullName;

        if (
    fieldName.Contains("email") ||
    fieldName.Contains("e-mail")
)
{
    return FieldType.Email;
}

        if (
    fieldName.Contains("phone") ||
    fieldName.Contains("mobile") ||
    fieldName.Contains("contact")
)
{
    return FieldType.Phone;
}

        if (
    fieldName.Contains("experience") ||
    fieldName.Contains("years of experience")
)
{
    return FieldType.Experience;
}
if (
    fieldName.Contains("workauth") ||
    fieldName.Contains("work authorization") ||
    fieldName.Contains("authorized")
)
{
    return FieldType.WorkAuthorization;
}

        if (
    fieldName.Contains("designation") ||
    fieldName.Contains("job title") ||
    fieldName.Contains("position") ||
    fieldName.Contains("current role")
)
{
    return FieldType.CurrentRole;
}

        if (fieldName.Contains("notice"))
            return FieldType.NoticePeriod;

        if (fieldName.Contains("current ctc"))
            return FieldType.CurrentCTC;

        if (fieldName.Contains("expected ctc")
            || fieldName.Contains("expected salary"))
            return FieldType.ExpectedCTC;

        if (
    fieldName.Contains("skills") ||
    fieldName.Contains("technologies") ||
    fieldName.Contains("technical skills")
)
{
    return FieldType.Skills;
}

        if (fieldName.Contains("linkedin"))
            return FieldType.LinkedIn;

        if (fieldName.Contains("github"))
            return FieldType.GitHub;

        if (fieldName.Contains("resume")
            || fieldName.Contains("cv"))
            return FieldType.Resume;
        if (
    fieldName.Contains("notice") ||
    fieldName.Contains("joining") ||
    fieldName.Contains("join") ||
    fieldName.Contains("availability")
)
{
    return FieldType.NoticePeriod;
}

        var learning =
    _fieldLearningService
        .FindLearning(
            fieldName);

if(learning != null)
{
    return Enum.Parse<FieldType>(
        learning.FieldType);
}

return FieldType.Unknown;
    }
}