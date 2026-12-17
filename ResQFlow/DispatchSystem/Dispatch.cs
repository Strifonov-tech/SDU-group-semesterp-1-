namespace ResQFlow;

public class Dispatch
{
    private readonly List<EmergencyUnit> assignedUnitsList = new();
    public readonly Incident incident;
    public IReadOnlyList<EmergencyUnit> assignedUnits => assignedUnitsList;
    public DateTime timestamp { get; }
    public Guid id { get; } = Guid.NewGuid(); //The function Guid id = Guid.NewGuid() generates automaticly an unique Id for the index "id", everytime a new object is created;

    public Dispatch(Incident incident, List<EmergencyUnit> assignedUnits)
    {
        this.incident = incident;
		this.timestamp = DateTime.Now;
        this.assignedUnitsList.AddRange(assignedUnits);
        incident.SetStatus(IncidentStatus.DISPATCHED);
        foreach (EmergencyUnit unit in assignedUnits)
        {
            unit.Occupy();
        }
    }

    public void assignUnit(EmergencyUnit unit)
    {
		if(incident.Status==IncidentStatus.FINISHED || incident.IsRejected){
			throw new InvalidOperationException("This incident is closed. Units can't be assigned.");}
        if (unit == null || !unit.isAvailable)
        {
            throw new ArgumentException("Unit not available or field not filled");
        } //In case the "unit" variable is either a null or it isn't available;
        else
        {
            assignedUnitsList.Add(unit);
            unit.Occupy();
        } //If the periferals are available and the unit is not a null, then said unit is getting dispatched and its availability is set to false(cant be sent anymore till it gets back);
    }

    public void ComeBackUnit (EmergencyUnit unit)
    {
        if (unit == null || unit.isAvailable == true)
        {
            throw new ArgumentException("Unit already available or field not filled");
        } //If the "unit" variable is a null or is already available;
        else
        {
            assignedUnitsList.Remove(unit);
            unit.Free();
        } //Basiclly the unit is called back, it can be because its be wrongfully sent or some other reason;
    }

    public void FinishDispatch()
    {
        foreach (EmergencyUnit unit in assignedUnits)
        {
            unit.Free();
        }
        assignedUnitsList.Clear();
    }
}