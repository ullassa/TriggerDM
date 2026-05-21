using TriggerDM.Core.DTOs;
using TriggerDM.Core.Entities;
using AutoMapper;

namespace TriggerDM.Infrastructure;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();

        // Instagram Account mappings
        CreateMap<InstagramAccount, InstagramAccountDto>();

        // Automation mappings
        CreateMap<Automation, AutomationDto>()
            .ForMember(dest => dest.Keywords,
                opt => opt.MapFrom(src => src.Keywords.Select(k => k.Keyword).ToList()))
            .ForMember(dest => dest.SuccessRate,
                opt => opt.MapFrom(src => src.TriggerCount > 0 
                    ? (double)src.SuccessCount / src.TriggerCount * 100 
                    : 0));

        // DM Log mappings
        CreateMap<DmLog, DmLogDto>()
            .ForMember(dest => dest.AutomationName,
                opt => opt.MapFrom(src => src.Automation.Name));

        // Subscription mappings
        CreateMap<Subscription, SubscriptionDto>();

        // Payment mappings
        CreateMap<Payment, PaymentDto>();
    }
}

public class PaymentDto
{
    public Guid Id { get; set; }
    public string RazorpayOrderId { get; set; }
    public string RazorpayPaymentId { get; set; }
    public decimal AmountInPaise { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
