namespace Vrms.GlobalData.Domain.DTO_s.Area;

public class Pincode
{
}

public class AutocompleteDtoPincode
{
    public string? PincodeId { get; set; }
    public string? Circlename { get; set; }
    public string? Latitude { get; set; }
    public string? Officename { get; set; }
    public string? Officetype { get; set; }
    public string? Longitude { get; set; }
    public string? Delivery { get; set; }
    public string? Pincode { get; set; }
    public string? District { get; set; }
    public string? Divisionname { get; set; }
    public string? Regionname { get; set; }
    public string? Statename { get; set; }
}

public class AutocompleteDtoState
{
public string? StateName { get; set; }
}
public class AutocompleteDtoCity
{
    public string? CityName { get; set; }
}
