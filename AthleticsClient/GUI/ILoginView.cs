namespace TrackEventManagerCS.GUI;

public interface ILoginView
{
    string Username { get; }
    string Password { get; set; } 
    void ShowError(string message);
    void LoginSuccessful();
    void FocusPassword();
}