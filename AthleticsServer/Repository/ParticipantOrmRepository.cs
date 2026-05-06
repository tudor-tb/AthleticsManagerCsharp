using AthleticsModel.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AthleticsServer.Repository;

public class ParticipantOrmRepository : IParticipantRepository
{
    public void Add(Participant entity)
    {
        using (var _context = new AthleticsContext())
        {
            if (entity.Registrations != null && entity.Registrations.Any())
            {
                foreach (var registration in entity.Registrations)
                {
                    if (registration.TrackEvent != null)
                    {
                        _context.TrackEvents.Attach(registration.TrackEvent);
                    }
                }
            }

            _context.Participants.Add(entity);
            _context.SaveChanges();
        }
    }

    public void Update(Participant entity)
    {
        using (var _context = new AthleticsContext())
        {
            _context.Participants.Update(entity);
            _context.SaveChanges();
        }
    }

    public void Delete(int id)
    {
        using (var _context = new AthleticsContext())
        {
            var participant = _context.Participants.Find(id);
            if (participant != null)
            {
                _context.Participants.Remove(participant);
                _context.SaveChanges();
            }
        }
    }

    public Participant FindById(int id)
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Participants
                .Include(p => p.Registrations)
                .FirstOrDefault(p => p.Id == id);
        }
    }

    public IEnumerable<Participant> FindAll()
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Participants.ToList();
        }
    }

    public Participant FindByCnp(string cnp)
    {
        using (var _context = new AthleticsContext()){
            return _context.Participants
                .FirstOrDefault(p => p.NationalID == cnp);
        }
    }

    public IEnumerable<Participant> FindByEventAndAgeGroup(int eventId, int minAge, int maxAge)
    {
        using (var _context = new AthleticsContext())
        {
            return _context.Participants
                .Where(p => p.Age >= minAge && p.Age <= maxAge &&
                            p.Registrations.Any(r => r.TrackEventId == eventId))
                .ToList();
        }
    }
}