public class UserContext
{
    public IEnumerable<Claim> UserClaims = [];
    public Session Session = Session.Default;
}