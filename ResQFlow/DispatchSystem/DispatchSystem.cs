namespace ResQFlow;

public class DispatchSystem
{
    private List<Incident> incidents { get; } = new();
    private List<Dispatch> dispatches { get; } = new();
    private List<EmergencyUnit> units = new();

    public DispatchSystem()
    {
        this.units =
        [
            // POLICE UNITS (6)
            new PoliceUnit(1, "Odense Police Station", "AB12345", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(2, "Odense Police Station", "AB12346", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(3, "Odense Police Station", "AB12347", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(4, "Odense Police Station", "AB12348", PoliceUnitType.PATROL_CAR),
            new PoliceUnit(5, "Odense Police Station", "AB12349", PoliceUnitType.CANINE),
            new PoliceUnit(6, "Odense Police Station", "AB12350", PoliceUnitType.CANINE),
            // FIRE DEPARTMENT UNITS (6)
            new FireDepartmentUnit(
                7,
                "Odense Fire Station",
                "CD12345",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            new FireDepartmentUnit(
                8,
                "Odense Fire Station",
                "CD12346",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            new FireDepartmentUnit(
                9,
                "Odense Fire Station",
                "CD12347",
                FireDepartmentUnitType.FIRE_TRUCK
            ),
            new FireDepartmentUnit(
                10,
                "Odense Fire Station",
                "CD12348",
                FireDepartmentUnitType.FIRE_TRUCK
            ),
            new FireDepartmentUnit(
                11,
                "Odense Fire Station",
                "CD12349",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            new FireDepartmentUnit(
                12,
                "Odense Fire Station",
                "CD12350",
                FireDepartmentUnitType.FIRE_ENGINE
            ),
            // HOSPITAL / AMBULANCE UNITS (8)
            new HospitalUnit(
                13,
                "Odense University Hospital",
                "EF12345",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                14,
                "Odense University Hospital",
                "EF12346",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                15,
                "Odense University Hospital",
                "EF12347",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                16,
                "Odense University Hospital",
                "EF12348",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                17,
                "Odense University Hospital",
                "EF12349",
                HospitalUnitType.AMBULANCE
            ),
            new HospitalUnit(
                18,
                "Odense University Hospital",
                "EF12350",
                HospitalUnitType.DOCTOR_CAR
            ),
            new HospitalUnit(
                19,
                "Odense University Hospital",
                "EF12351",
                HospitalUnitType.DOCTOR_CAR
            ),
            new HospitalUnit(
                20,
                "Odense University Hospital",
                "EF12352",
                HospitalUnitType.DOCTOR_CAR
            ),
        ];
    }

    public EmergencyUnit[] GetAvailableUnits()
    {
        return units.Where(unit => unit.isAvailable).ToArray();
    }

    public EmergencyUnit[] GetAllUnits()
    {
        return units.ToArray();
    }

    public Incident[] GetActiveIncidents()
    {
        return incidents.Where(incident => incident.status != IncidentStatus.FINISHED).ToArray();
    }

    public Incident[] GetFinishedIncidents()
    {
        return incidents.Where(incident => incident.status == IncidentStatus.FINISHED).ToArray();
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
        if (incident.status == IncidentStatus.FINISHED)
        {
            throw new ArgumentException(
                "This incident is already over and cannot get new units assigned"
            );
        }

        bool incidentExists = incidents.Any(existingIncident =>
            existingIncident.incidentId == incident.incidentId
        );
        if (!incidentExists)
        {
            throw new ArgumentException("Incident has not been created and cannot be dispatched");
        }
        bool dispatchExists = dispatches.Any(dispatch =>
            dispatch.incident.incidentId == incident.incidentId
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
            existingIncident.incidentId == incident.incidentId
        );
        if (!exists)
        {
            incidents.Add(incident);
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
        // TODO replace this default value with the actual value
        return dispatches.ToArray(); // default value so the code compiles for now
    }

    // TODO get dispatch based on incident id function
    public Dispatch? GetDispatchById(uint id) // possibly change to guid if incident also gets guid assigned
    {
        return dispatches.Find(dispatch => dispatch.incident.incidentId == id);
    }
}
