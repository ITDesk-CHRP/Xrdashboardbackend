namespace Avinyacrm.Inventory.Domain.DTO_s.Product;

public class Product
{
}

public class SucessDtoProduct
{
    public required string ProductId { get; set; }
    public required string ProductName { get; set; }
}

public class AutocompleteDtoProduct
{
    public required string? ProductId { get; set; }
    public required string? ProductName { get; set; }
    public required string? BillingCycleCode { get; set; }
    public required decimal? ProductMrp { get; set; }
    public required decimal? ProductSaleRate { get; set; }
    public required decimal? ProductAmcCharge { get; set; }
}

public class ProjectionDtoManfucturer
{
    public required string? ManfucturerId { get; set; }
    public required string? ManfucturerName { get; set; }
}

public class ProjectionDtoBrand
{
    public required string? BrandId { get; set; }
    public required string? BrandName { get; set; }
}

public class ProjectionDtoProduct
{
    public string? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? ProductBrandId { get; set; }
    public string? ProductManufacturerId { get; set; }
    public decimal? ProductPurchaseRate { get; set; }
    public decimal? ProductSaleRate { get; set; }
    public decimal? ProductCost { get; set; }
    public decimal? ProductMrp { get; set; }
    public decimal? ProductTax { get; set; }
    public int? IsActive { get; set; }
}

public class ProductDtoHeader
{
    public string? productId { get; set; }
    public string? productCode { get; set; }
    public string? productName { get; set; }
    public string? productUserCode { get; set; }
    public string? productBarCode { get; set; }
    public string? productStatus { get; set; }
    public string? productPacking { get; set; }
    public string? productUnit { get; set; }
    public string? productBrand { get; set; }
    public string? productManufacturer { get; set; }
    public string? productRack { get; set; }
    public string? productLife { get; set; }
    public decimal? productMrp { get; set; } = 0;
    public decimal? productSaleRate { get; set; } = 0;
}