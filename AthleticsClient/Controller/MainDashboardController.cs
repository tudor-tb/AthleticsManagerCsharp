using AthleticsModel.Domain;
using AthleticsModel.Service;

namespace TrackEventManagerCS.Controller;
using System;
using System.Collections.Generic;
using TrackEventManagerCS.GUI;

public class MainDashboardController: IAthleticsObserver
{
    private readonly IMainDashboardView _view;
    private readonly IAthleticsServices _service;

    public MainDashboardController(IMainDashboardView view, IAthleticsServices service)
    {
        _view = view;
        _service = service;
    }

    public void LoadAllEvents()
    {
        var eventRows = new List<EventTableRow>();
        foreach (var ev in _service.GetAllTrackEvents())
        {
            eventRows.Add(new EventTableRow
            {
                NumeProba = ev.Name,
                VarstaMin = ev.MinAge,
                VarstaMax = ev.MaxAge,
                NumarDeInscrieri = _service.CountRegistrationsForEvent(ev.Id),
                OriginalEvent = ev 
            });
        }
        _view.SetEventsDataSource(eventRows);
    }

    public void EventSelected()
    {
        var selectedRow = _view.SelectedEvent;
        if (selectedRow != null)
        {
            LoadKidsForEvent(selectedRow.OriginalEvent);
        }
        else
        {
            _view.ClearInputs();
        }
    }

    public void RegistrationUpdated()
    {
        _view.InvokeOnUI(() =>
        {
            RefreshTables();
        });
    }

    public void ParticipantSelected()
    {
        var selectedKid = _view.SelectedParticipant;
        if (selectedKid != null)
        {
            _view.Nume = selectedKid.NumeCopil;
            _view.Cnp = selectedKid.CNP;
            _view.Varsta = selectedKid.Varsta.ToString();
        }
        else
        {
            _view.ClearInputs();
        }
    }

    public void RegisterNewParticipant()
    {
        try
        {
            if (!int.TryParse(_view.Varsta, out int age))
                throw new FormatException("Varsta trebuie sa fie un numar valid!");

            var validEvents = new List<TrackEvent>();
            foreach (string eventName in _view.SelectedProbe)
            {
                validEvents.Add(_service.GetEventForAge(eventName, age));
            }

            _service.RegisterParticipant(_view.Nume, _view.Cnp, age, validEvents);
            
            _view.ShowMessage("Copil inregistrat cu succes la categoria sa de varsta!", "Succes");
            RefreshTables();
        }
        catch (Exception ex)
        {
            _view.ShowError(ex.Message, "Eroare");
        }
    }

    public void AddEventToParticipant()
    {
        try
        {
            var participant = _service.FindParticipantByCnp(_view.Cnp);
            if (participant == null) throw new Exception("Participantul cu acest CNP nu exista in sistem!");
            
            int age = participant.Age;

            if (_view.SelectedProbe.Count != 1)
                throw new Exception("Selectati exact o proba din lista!");

            string selectedEventName = _view.SelectedProbe[0];
            TrackEvent validEvent = _service.GetEventForAge(selectedEventName, age);

            _service.AddEventToParticipant(_view.Cnp, validEvent);
            
            _view.ShowMessage("Proba adaugata cu succes!", "Succes");
            RefreshTables();
        }
        catch (Exception ex)
        {
            _view.ShowError(ex.Message, "Eroare");
        }
    }

    public void RemoveEventFromParticipant()
    {
        try
        {
            if (_view.SelectedParticipant == null)
                throw new Exception("Selectati un copil din tabelul 'Copii Inscrisi' pentru a sterge inscrierea!");

            if (_view.SelectedEvent == null)
                throw new Exception("Eroare: Nicio proba nu este selectata in tabelul principal!");

            _service.RemoveEventFromParticipant(_view.SelectedParticipant.CNP, _view.SelectedEvent.OriginalEvent);
            
            _view.ShowMessage("Inscrierea a fost stearsa cu succes!", "Succes");
            RefreshTables();
        }
        catch (Exception ex)
        {
            _view.ShowError(ex.Message, "Eroare");
        }
    }

    private void RefreshTables()
    {
        LoadAllEvents();
        if (_view.SelectedEvent != null)
        {
            LoadKidsForEvent(_view.SelectedEvent.OriginalEvent);
        }
    }

    private void LoadKidsForEvent(TrackEvent selectedEvent)
    {
        var tableRows = new List<ParticipantTableRow>();
        var participants = _service.GetParticipantsByEventAndAge(
            selectedEvent.Id, selectedEvent.MinAge, selectedEvent.MaxAge);

        foreach (var p in participants)
        {
            int eventCount = _service.GetRegistrationCountForParticipant(p.Id);
            tableRows.Add(new ParticipantTableRow
            {
                NumeCopil = p.Name,
                Varsta = p.Age,
                NrProbe = eventCount,
                CNP = p.NationalID
            });
        }

        _view.SetParticipantsDataSource(tableRows);
    }
}
