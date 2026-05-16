using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.Application.Sales.Profiles;

public class SaleProfile : Profile
{
    public SaleProfile()
    {
        CreateMap<Sale, SaleDto>()
            .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.TotalAmount.Amount));

        CreateMap<SaleItem, SaleItemDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity.Value))
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.UnitPrice.Amount))
            .ForMember(d => d.DiscountPercentage, o => o.MapFrom(s => s.Discount.Percentage))
            .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.TotalAmount.Amount));
    }
}
