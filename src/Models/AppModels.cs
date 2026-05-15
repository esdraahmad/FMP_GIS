namespace UnifierGISModule.Models
{
    public class GisApiConfig
    {
        public string BaseUrl             { get; set; } = "";
        public string IntegrationUser     { get; set; } = "";
        public string IntegrationPassword { get; set; } = "";
        public int    TimeoutSeconds      { get; set; } = 30;
    }

    public class ExperienceBuilderConfig
    {
        public string Url { get; set; } = "";
    }

    public class CookieConfig
    {
        public string Name   { get; set; } = "_ashghal_gis_token";
        public string Domain { get; set; } = ".ashghal.gov.qa";
    }

    public class UserConfig
    {
        public string   Username         { get; set; } = "";
        public string   Password         { get; set; } = "";
        public string   DisplayName      { get; set; } = "";
        public string   Email            { get; set; } = "";
        public string   Department       { get; set; } = "";
        public string   Role             { get; set; } = "";
        public string   UserType         { get; set; } = "";
        public string[] AssignedProjects { get; set; } = [];
    }

    public class ProjectConfig
    {
        public string Id   { get; set; } = "";
        public string Name { get; set; } = "";
    }

    public class LoginViewModel
    {
        public string  Username     { get; set; } = "";
        public string  Password     { get; set; } = "";
        public string? ErrorMessage { get; set; }
    }

    public class DashboardViewModel
    {
        public string              DisplayName      { get; set; } = "";
        public string              Email            { get; set; } = "";
        public string              Department       { get; set; } = "";
        public string              Role             { get; set; } = "";
        public string              UserType         { get; set; } = "";
        public string[]            AssignedProjects { get; set; } = [];
        public List<ProjectConfig> Projects         { get; set; } = [];
    }

    public class GisExchangeRequest
    {
        public GisUserDetails UserDetails      { get; set; } = new();
        public string         ProjectId        { get; set; } = "";
        public string[]       AssignedProjects { get; set; } = [];
        public string         UserType         { get; set; } = "";
        public string         WorkflowStep     { get; set; } = "map_viewer";
    }

    public class GisUserDetails
    {
        public string DisplayName { get; set; } = "";
        public string Email       { get; set; } = "";
        public string Department  { get; set; } = "";
        public string UnifierRole { get; set; } = "";
    }

    public class GisExchangeResponse
    {
        public string          EncryptedPayload { get; set; } = "";
        public GisCookieConfig CookieConfig     { get; set; } = new();
        public string          ExperienceUrl    { get; set; } = "";
        public string          ExpiresAt        { get; set; } = "";
        public string          CorrelationId    { get; set; } = "";
    }

    public class GisCookieConfig
    {
        public string Name     { get; set; } = "";
        public string Domain   { get; set; } = "";
        public string Path     { get; set; } = "/";
        public bool   Secure   { get; set; } = true;
        public bool   HttpOnly { get; set; } = true;
        public string SameSite { get; set; } = "None";
        public int    MaxAge   { get; set; } = 3600;
    }
}
