namespace OctoCon.Web.Models;

public class ContactBlock
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class DesignTeamMember
{
    public string FirstName { get; set; } = string.Empty;
    public string InstagramHandle { get; set; } = string.Empty;
    public string InstagramUrl => $"https://www.instagram.com/{InstagramHandle}/";
}

public class ImpressumPageModel
{
    public ContactBlock Organizer { get; set; } = new();
    public ContactBlock Partner { get; set; } = new();
    public string InstagramHandle { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public List<DesignTeamMember> DesignTeam { get; set; } = new();
}
