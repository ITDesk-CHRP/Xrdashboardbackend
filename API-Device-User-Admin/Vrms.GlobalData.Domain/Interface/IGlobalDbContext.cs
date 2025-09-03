using MongoDB.Driver;
using Vrms.GlobalData.Domain.Entities.File;
using Vrms.GlobalData.Domain.Entities.PinCode;

namespace Avinyacrm.GlobalData.Domain.Interface;

public interface IGlobalDbContext
{
    // Connection String for the database
    string? ConnectionStrings { get; set; }

    // MongoDB Collections for various entities
    IMongoCollection<PincodeEntity> PincodeEntity { get; }
    IMongoCollection<DocumentTypeEntity> DocumentTypeEntity { get; }
}