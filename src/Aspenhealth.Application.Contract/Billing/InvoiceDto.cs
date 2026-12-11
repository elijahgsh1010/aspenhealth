using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Billing;

public class InvoiceDto
{
    public InvoiceDto()
    {
        
    }
    
    public ChasTier ChasTier { get; set; } = ChasTier.None;
    public ChasCardTier ChasCardTier { get; set; } = ChasCardTier.None;
    public bool IsHSG { get; set; }
    public bool IsCDMP { get; set; }

    public VisitType VisitType { get; set; } = VisitType.Acute;
    
    public List<InvoiceLineItemDto> InvoiceLineItem { get; set; } = new List<InvoiceLineItemDto>();
    
    public decimal? Total { get; set; }

    public decimal? SubTotal
    {
        get
        {
            if (InvoiceLineItem.Count == 0) return null;
            
            return InvoiceLineItem.Sum(x => x.LineTotal);
        }
    }

    public decimal GstRate { get; set; }
    public decimal? Tax { get; set; }
    public decimal? Discount { get; set; }
    public decimal? GstAbsorbed { get; set; }
    public decimal? NetPayable { get; set; }
    public decimal? MedisaveDeduction { get; set; }
    public decimal? CashPayable { get; set; }
    public SubsidyScheme AppliedScheme { get; set; }
}

public class InvoiceLineItemDto
{
    public InvoiceLineItemDto(string code, string lineType, decimal price, int quantity)
    {
        Code = code;
        LineType = lineType;
        Price = price;
        Quantity = quantity;
    }

    public InvoiceLineItemDto()
    {
        
    }
    public string Code { get; set; }

    public string LineType { get; set; }

    public string Description { get; set; }

    public decimal? Price { get; set; }
    public decimal? Discount { get; set; }
    public decimal? GstAbsorbed { get; set; }
    public string? SubsidyNote { get; set; }
    public decimal Quantity { get; set; }

    public decimal? LineTotal
    {
        get
        {
            if (Price == null) return null;
            
            return Price.Value * Quantity;
        }
    }

    public SubsidyScheme EligibleScheme { get; set; }
}