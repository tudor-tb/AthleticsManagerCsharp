using AthleticsModel.Service;

namespace TrackEventManagerCS.Controller;
using System;
using TrackEventManagerCS.GUI;

public class LoginController
{
    private readonly ILoginView _view;
    private readonly IAthleticsServices _service; 

    public LoginController(ILoginView view, IAthleticsServices service)
    {
        _view = view;
        _service = service;
    }

    public void AttemptLogin()
    {
        try
        {
            var user = _service.Login(_view.Username, _view.Password, null);
            _view.LoginSuccessful();
        }
        catch (Exception ex)
        {
            _view.ShowError(ex.Message);
            _view.Password = "";
            _view.FocusPassword();
        }
    }
}