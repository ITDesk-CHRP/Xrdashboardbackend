using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Contact.Address;

public class AddressEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("AddressId")]
    public string? AddressId { get; set; }
    [BsonElement("RowContactId")] public string? RowContactId { get; init; }
    [BsonElement("ContactBookId")] public string? ContactBookId { get; init; }
    [BsonElement("ContactPersonId")] public string? ContactPersonId { get; init; }
    [BsonElement("OrganizationId")] public string? OrganizationId { get; init; }
    [BsonElement("AddressTypeCode")] public string? AddressTypeCode { get; set; }
    [BsonElement("Address1")] public string? Address1 { get; set; }
    [BsonElement("Address2")] public string? Address2 { get; set; }
    [BsonElement("Address3")] public string? Address3 { get; set; }
    [BsonElement("PinCode")] public string? PinCode { get; set; }
    [BsonElement("Location")] public string? Location { get; set; }
    [BsonElement("City")] public string? City { get; set; }
    [BsonElement("NearestLandMark")] public string? NearestLandMark { get; set; }
    [BsonElement("State")] public string? State { get; set; }
    [BsonElement("Country")] public string? Country { get; set; }
    [BsonElement("VisitTimeSlotCode")] public string? VisitTimeSlotCode { get; set; }
    [BsonElement("Holidy")] public string? Holidy { get; set; }
    [BsonElement("IsPrimaryAddress")] public string? IsPrimaryAddress { get; set; }
    [BsonElement("Latitude")] public string? Latitude { get; set; }
    [BsonElement("Longitude")] public string? Longitude { get; set; }
    [BsonElement("ContactPerson")] public string? ContactPerson { get; set; }
    [BsonElement("ContactDetail")] public string? ContactDetail { get; set; }
    [BsonElement("HolidayVisitStatusCode")]
    public string? HolidayVisitStatusCode { get; set; }
}