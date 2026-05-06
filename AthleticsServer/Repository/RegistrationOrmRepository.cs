using AthleticsModel.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AthleticsServer.Repository;

public class RegistrationOrmRepository : IRegistrationRepository
{
    public void Add(Registration entity)
    {
        using (var _context = new AthleticsContext())
        {
            if (entity.Participant != null)
            {
                _context.Participants.Attach(entity.Participant);
            }

            if (entity.TrackEvent != null)
            {
                _context.TrackEvents.Attach(entity.TrackEvent);
            }

            _context.Registrations.Add(entity);
            _context.SaveChanges();
        }
    }

    public void Update(Registration entity)
    {
        using (var _context = new AthleticsContext())
        {
            _context.Registrations.Update(entity);
            _context.SaveChanges();
        }
    }

    public void Delete(int id)
    {
        using (var _context = new AthleticsContext())
        {
            var registration = _context.Registrations.Find(id);
            if (registration != null)
            {
                _context.Registrations.Remove(registration);
                _context.SaveChanges();
            }
        }
    }

    public Registration FindById(int id)
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Registrations
                .Include(r => r.Participant)
                .Include(r => r.TrackEvent)
                .FirstOrDefault(r => r.Id == id);
        }
    }

    public IEnumerable<Registration> FindAll()
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Registrations
                .Include(r => r.Participant)
                .Include(r => r.TrackEvent)
                .ToList();
        }
    }
    public int CountByEvent(int eventId)
    {
        using (var _context = new AthleticsContext()){
        return _context.Registrations
            .Count(r => r.TrackEventId == eventId);
        }
    }

    public IEnumerable<Registration> FindByParticipant(int participantId)
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Registrations
                .Include(r => r.TrackEvent)
                .Where(r => r.ParticipantId == participantId)
                .ToList();
        }
    }

    public Registration FindByParticipantAndEvent(int participantId, int eventId)
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Registrations
                .FirstOrDefault(r => r.ParticipantId == participantId && r.TrackEventId == eventId);
        }
    }
}