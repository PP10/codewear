using MediatR;
using CodeWear.Domain.Entities;

namespace CodeWear.Application.Designs.Queries;

public class GetDesignsQuery: IRequest<List<Design>>
{
    
}