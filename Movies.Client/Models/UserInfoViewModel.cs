namespace Movies.Client.Models;
public sealed class UserInfoViewModel(Dictionary<string, string> userInfoDictionary)
{
    public Dictionary<string, string> UserInfoDictionary { get; private set; } = userInfoDictionary;
}
