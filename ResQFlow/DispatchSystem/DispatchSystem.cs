namespace ResQFlow;

public class DispatchSystem
{
    private List<Incident> incidents { get; } = new();
    private List<Dispatch> dispatches { get; } = new();
    private List<EmergencyUnit> units = new();
    private readonly Queue<Incident> pendingIncidents = new();
    private DateTime lastCallActivationTime = DateTime.Now;
    private readonly TimeSpan callInterval = TimeSpan.FromSeconds(30);
    public event Action? OnNewCallArrived;

    public DispatchSystem()
    {
        this.units =
        [
            // POLICE UNITS (6)
            new PoliceUnit(1, "Sønderborg Police Station", "AB12345", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(2, "Sønderborg Police Station", "AB12346", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(3, "Sønderborg Police Station", "AB12347", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(4, "Sønderborg Police Station", "AB12348", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(5, "Sønderborg Police Station", "AB12349", PoliceUnitType.CANINE),
            new PoliceUnit(6, "Sønderborg Police Station", "AB12350", PoliceUnitType.CANINE),
            // FIRE DEPARTMENT UNITS (6)
            new FireDepartmentUnit(
                7,
                "Sønderborg Fire Station",
                "CD12345",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            new FireDepartmentUnit(
                8,
                "Sønderborg Fire Station",
                "CD12346",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            new FireDepartmentUnit(
                9,
                "Sønderborg Fire Station",
                "CD12347",
                FireDepartmentUnitType.FIRE_TRUCK
            ),
            new FireDepartmentUnit(
                10,
                "Sønderborg Fire Station",
                "CD12348",
                FireDepartmentUnitType.FIRE_TRUCK
            ),
            new FireDepartmentUnit(
                11,
                "Sønderborg Fire Station",
                "CD12349",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            new FireDepartmentUnit(
                12,
                "Sønderborg Fire Station",
                "CD12350",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            // HOSPITAL / AMBULANCE UNITS (8)
            new HospitalUnit(
                13,
                "Sønderborg University Hospital",
                "EF12345",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                14,
                "Sønderborg University Hospital",
                "EF12346",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                15,
                "Sønderborg University Hospital",
                "EF12347",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                16,
                "Sønderborg University Hospital",
                "EF12348",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                17,
                "Sønderborg University Hospital",
                "EF12349",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                18,
                "Sønderborg University Hospital",
                "EF12350",
                HospitalUnitType.DOCTOR_CAR
            ),
            new HospitalUnit(
                19,
                "Sønderborg University Hospital",
                "EF12351",
                HospitalUnitType.DOCTOR_CAR
            ),
            new HospitalUnit(
                20,
                "Sønderborg University Hospital",
                "EF12352",
                HospitalUnitType.DOCTOR_CAR
            ),
        ];

        List<Incident> loadedIncidents = IncidentLoader.LoadIncidents(55);
        int startIndex = 0;

        if (loadedIncidents.Count > 0)
        {
            Incident firstCall = loadedIncidents[0];
            firstCall.SetCallTimestamp(DateTime.Now); 
            firstCall.SetStatus(IncidentStatus.REPORTED);
            this.incidents.Add(firstCall);
            startIndex = 1;
        }

        int initialActiveCount = Math.Min(startIndex + 8, loadedIncidents.Count);

        for (int i = startIndex; i < initialActiveCount; i++)
        {
            loadedIncidents[i].SetCallTimestamp(DateTime.Now); 
            loadedIncidents[i].SetStatus(IncidentStatus.REPORTED);
            this.incidents.Add(loadedIncidents[i]);
        }

        for (int i = initialActiveCount; i < loadedIncidents.Count; i++)
        {
            loadedIncidents[i].SetStatus(IncidentStatus.REPORTED);
            this.pendingIncidents.Enqueue(loadedIncidents[i]);
        }
    }

    public EmergencyUnit[] GetAllUnits()
    {
        return units.ToArray();
    }

    private void ActivateNextPendingIncidents()
    {
        DateTime now = DateTime.Now;
        while (this.pendingIncidents.Count > 0 && (now - this.lastCallActivationTime) >= this.callInterval)
        {
            Incident nextIncident = this.pendingIncidents.Dequeue();
            nextIncident.SetCallTimestamp(now);
            nextIncident.SetStatus(IncidentStatus.REPORTED);
            this.lastCallActivationTime = now;
            AddIncident(nextIncident);
            this.OnNewCallArrived?.Invoke();
        }
    }

    public void UpdateIncidents()
    {
        ActivateNextPendingIncidents();

        DateTime now = DateTime.Now;
        foreach (Incident incident in incidents)
        {
            if (incident.ShouldAutoFinish(now))
            {
                FinishIncident(incident.Id);
            }
        }
    }

    public void FinishIncident(int incidentId)
    {
        Incident? incident = incidents.Find(existingIncident => existingIncident.Id == incidentId);
        if (incident == null)
        {
            throw new ArgumentException("Incident not found");
        }

        incident.SetStatus(IncidentStatus.FINISHED);

        Dispatch? dispatch = dispatches.Find(existingDispatch => existingDispatch.Incident.Id == incidentId);
        if (dispatch != null)
        {
            dispatch.FinishDispatch();
        }
    }

    public EmergencyUnit[] GetAvailableUnits()
    {
        UpdateIncidents();
        return units.Where(unit => unit.isAvailable).ToArray();
    }
    
    private int PriorityRank(string assignedPriority)
    {
       string[] parts = assignedPriority.Split(' ');
       return parts.Length == 2 && int.TryParse(parts[1], out int level) ? level : 0;
    }

    public Incident[] GetActiveIncidents()
    {
        UpdateIncidents();
        return incidents
            .Where(incident => incident.Status != IncidentStatus.FINISHED && !incident.IsRejected)
            .OrderBy(incident => PriorityRank(incident.AssignedPriority))
            .ThenBy(incident => incident.CallTimestamp)
            .ToArray();
    }

    public Incident[] GetFinishedIncidents()
    {
        UpdateIncidents();
        return incidents.Where(incident => incident.Status == IncidentStatus.FINISHED || incident.IsRejected).ToArray();
    }

    public void CreateDispatch(Incident incident, List<EmergencyUnit> emergencyUnits)
    {
        if (incident == null)
        {
            throw new ArgumentException("Field not filled, try again");
        }
        if (emergencyUnits == null || emergencyUnits.Count == 0)
        {
            throw new ArgumentException("No emergency units availible to dispatch");
        }

        bool hasUnavailableUnits = emergencyUnits.Any(unit =>
            unit == null || unit.isAvailable == false
        );

        if (hasUnavailableUnits)
        {
            throw new ArgumentException("One or more units are unavailable");
        }
        if (incident.Status == IncidentStatus.FINISHED || incident.IsRejected)
        {
            throw new ArgumentException(
                "This incident is already over and cannot get new units assigned"
            );
        }

        bool incidentExists = incidents.Any(existingIncident =>
            existingIncident.Id == incident.Id
        );
        if (!incidentExists)
        {
            throw new ArgumentException("Incident has not been created and cannot be dispatched");
        }
        bool dispatchExists = dispatches.Any(dispatch =>
            dispatch.Incident.Id == incident.Id
        );
        if (dispatchExists)
        {
            throw new ArgumentException("A dispatch already exists for this incident");
        }
        this.dispatches.Add(new Dispatch(incident, emergencyUnits));
    }

    public void AddIncident(Incident incident)
    {
        if (incident == null)
        {
            throw new ArgumentException(
                "The incident is returning null and therefore will not be added"
            );
        }

        bool exists = incidents.Any(existingIncident =>
            existingIncident.Id == incident.Id
        );
        if (!exists)
        {
            foreach (Incident activeIncident in incidents)
            {
                if (activeIncident.Status == IncidentStatus.DISPATCHED)
                {
                    activeIncident.AddCall();
                }
            }

            incidents.Add(incident);
            UpdateIncidents();
        }
        else
        {
            throw new ArgumentException(
                "The incident already exists and has therefore not been added"
            );
        }
    }

    public Dispatch[] GetDispatches()
    {
        return dispatches.ToArray(); // default value so the code compiles for now
    }

    public Dispatch? GetDispatchById(uint id) // possibly change to guid if incident also gets guid assigned
    {
        return dispatches.Find(dispatch => dispatch.Incident.Id == id);
    }
}