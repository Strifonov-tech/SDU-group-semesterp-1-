namespace ResQFlow;

public interface IIncident
{
    int Id { get; }
    string Title { get; }
    string Description { get; }
    string Location { get; }
    DateTime CallTimestamp { get; }
    string CallerName { get; }
    string CallerPhone { get; }
    string DispatchNotes { get; }
    string AssignedPriority { get; }
    bool IsRejected { get; }
    IncidentStatus Status { get; }
    TimeSpan Duration { get; }
    int CallsToFinish { get; }
    DateTime? DispatchedAt { get; }
    int CallsSinceDispatch { get; }
    void SetAssignedPriority(string priority);
}

public class Incident : IIncident
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public DateTime CallTimestamp { get; private set; }
    public string CallerName { get; private set; } = string.Empty;
    public string CallerPhone { get; private set; } = string.Empty;
    public string DispatchNotes { get; private set; } = string.Empty;

    public string AssignedPriority { get; private set; } = "Unassigned";
    public bool IsRejected { get; private set; } = false;
    // wondered if it would be good to have calls that can be rejected so i added them anyways (we can remove them easily if you want)

    public IncidentStatus Status { get; private set; } = IncidentStatus.REPORTED;

    // How long this type of incident takes to resolve once dispatched, or how many new calls must arrive
    public TimeSpan Duration { get; private set; } = TimeSpan.FromMinutes(5);
    public int CallsToFinish { get; private set; } = 3;
    public DateTime? DispatchedAt { get; private set; }
    public int CallsSinceDispatch { get; private set; } = 0;
    public Incident(int id, string title, string description, string location, DateTime callTimestamp, string callerName, string callerPhone, string dispatchNotes, TimeSpan duration, int callsToFinish)
    {
        this.Id = id;
        this.Title = title;
        this.Description = description;
        this.Location = location;
        this.CallTimestamp = callTimestamp;
        this.CallerName = callerName;
        this.CallerPhone = callerPhone;
        this.DispatchNotes = dispatchNotes;
        this.Duration = duration;
        this.CallsToFinish = callsToFinish;
    }
    
    public void SetAssignedPriority(string priority)
    {
        this.AssignedPriority = priority;
    }
    public void SetCallTimestamp(DateTime timestamp)
    {
        this.CallTimestamp = timestamp;
    }
    public void AddCall()
    {
        this.CallsSinceDispatch++;
    }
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
