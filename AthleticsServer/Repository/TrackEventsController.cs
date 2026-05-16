using Microsoft.AspNetCore.Mvc;
using AthleticsModel.Domain;
using AthleticsServer.Repository;
using System.Collections.Generic;

namespace AthleticsServer.Controllers
{
    [ApiController]
    [Route("track-events")] 
    public class TrackEventsController : ControllerBase
    {
        private readonly ITrackEventRepository _repository;

        public TrackEventsController(ITrackEventRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public ActionResult<IEnumerable<TrackEvent>> GetAll([FromQuery] int? minAge, [FromQuery] int? maxAge)
        {
            if (minAge.HasValue && maxAge.HasValue)
            {
                var filteredEvents = _repository.FindByAgeGroup(minAge.Value, maxAge.Value);
                return Ok(filteredEvents); 
            }
            
            var allEvents = _repository.FindAll();
            return Ok(allEvents);
        }
        [HttpGet("{id}")]
        public ActionResult<TrackEvent> GetById(int id)
        {
            var trackEvent = _repository.FindById(id);
            if (trackEvent == null)
            {
                return NotFound(); 
            }
            return Ok(trackEvent);
        }

        [HttpPost]
        public ActionResult<int> Create([FromBody] TrackEvent trackEvent)
        {
            _repository.Add(trackEvent);
            
            return CreatedAtAction(nameof(GetById), new { id = trackEvent.Id }, trackEvent.Id);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TrackEvent trackEvent)
        {
            var existingEvent = _repository.FindById(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            trackEvent.Id = id; 
            _repository.Update(trackEvent);
            
            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingEvent = _repository.FindById(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            _repository.Delete(id);
            return NoContent();
        }
    }
}