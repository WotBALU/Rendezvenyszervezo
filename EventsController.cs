using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private static List<Event> events = new();

    [HttpPost]
    public IActionResult Create(Event ev)
    {
        if (string.IsNullOrWhiteSpace(ev.Nev) || ev.MaxResztvevo < 1)
            return BadRequest("Érvénytelen adatok!");

        ev.Id = events.Count + 1;
        events.Add(ev);
        return Ok(ev);
    }

    [HttpGet("upcoming")]
    public IEnumerable<Event> Upcoming() =>
        events.Where(e => e.KezdesIdopont > DateTime.Now);
}
