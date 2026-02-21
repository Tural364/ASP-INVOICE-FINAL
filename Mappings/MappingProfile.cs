using AutoMapper;
using InvoiceManager.DTO.CustomerDTO;
using InvoiceManager.DTO.InvoiceDTO;
using InvoiceManager.DTO.InvoiceRowDTO;
using InvoiceManager.Models;

namespace InvoiceManager.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<Customer, CreateCustomerDTO>().ReverseMap();
        CreateMap<Customer, UpdateCustomerDto>().ReverseMap();

        CreateMap<Invoice, InvoiceDto>().ReverseMap();
        CreateMap<Invoice, CreatedInvoiceDto>().ReverseMap();
        CreateMap<Invoice, UpdateInvoiceDto>().ReverseMap();

        CreateMap<InvoiceRow, InvoiceRowDto>().ReverseMap();
    }
}