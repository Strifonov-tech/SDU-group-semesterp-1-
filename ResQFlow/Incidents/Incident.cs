namespace ResQFlow;

public interface IIncident
{
    int Id { get; set; }
    string Title { get; set; }
    string Description { get; set; }
    string Location { get; set; }
    DateTime CallTimestamp { get; set; }
    string CallerName { get; set; }
    string CallerPhone { get; set; }
    string DispatchNotes { get; set; }
    string AssignedPriority { get; set; }
    bool IsRejected { get; set; }
    IncidentStatus Status { get; set; }
    TimeSpan Duration { get; set; }
    int CallsToFinish { get; set; }
    DateTime? DispatchedAt { get; set; }
    int CallsSinceDispatch { get; set; }
}

public class Incident : IIncident
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime CallTimestamp { get; set; }
    public string CallerName { get; set; } = string.Empty;
    public string CallerPhone { get; set; } = string.Empty;
    public string DispatchNotes { get; set; } = string.Empty;

    public string AssignedPriority { get; set; } = "Unassigned";
    public bool IsRejected { get; set; } = false;
    // wondered if it would be good to have calls that can be rejected so i added them anyways (we can remove them easily if you want)

    public IncidentStatus Status { get; set; } = IncidentStatus.REPORTED;

    // How long this type of incident takes to resolve once dispatched, or how many new calls must arrive
    public TimeSpan Duration { get; set; } = TimeSpan.FromMinutes(5);
    public int CallsToFinish { get; set; } = 3;
    public DateTime? DispatchedAt { get; set; }
    public int CallsSinceDispatch { get; set; } = 0;

    public void SetStatus(IncidentStatus status)
    {
        this.Status = status;
        if (status == IncidentStatus.DISPATCHED && this.DispatchedAt == null)
        {
            this.DispatchedAt = DateTime.Now;
            this.CallsSinceDispatch = 0;
        }
    }

    public bool ShouldAutoFinish(DateTime currentTime)
    {
        if (this.Status != IncidentStatus.DISPATCHED || this.DispatchedAt == null)
        {
            return false;
        }

        bool timeElapsed = (currentTime - this.DispatchedAt.Value) >= this.Duration;
        bool enoughCallsReceived = this.CallsSinceDispatch >= this.CallsToFinish;

        return timeElapsed || enoughCallsReceived;
    }
}