namespace OnlineCoursesPlatForm.Core.Common
{
    public class JwtSettings
    {
        public string Key { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int DurationInDays { get; set; } = 7;
    }
}
