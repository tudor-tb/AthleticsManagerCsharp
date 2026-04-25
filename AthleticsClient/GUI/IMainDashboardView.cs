namespace TrackEventManagerCS.GUI;
using System.Collections.Generic;


public interface IMainDashboardView
{
    string Nume { get; set; }
    string Cnp { get; set; }
    string Varsta { get; set; }
    List<string> SelectedProbe { get; }
    
    EventTableRow SelectedEvent { get; }
    ParticipantTableRow SelectedParticipant { get; }

    void SetEventsDataSource(List<EventTableRow> events);
    void SetParticipantsDataSource(List<ParticipantTableRow> participants);
    void ShowMessage(string message, string title);
    void ShowError(string message, string title);
    void ClearInputs();
    void InvokeOnUI(Action action);
}
