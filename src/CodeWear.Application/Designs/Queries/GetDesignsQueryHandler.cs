using MediatR;
using CodeWear.Domain.Entities;
using CodeWear.Domain.Interfaces;

namespace CodeWear.Application.Designs.Queries;

public class GetDesignsQueryHandler : IRequestHandler<GetDesignsQuery, List<Design>>
{
    private readonly IDesignRepository _repository;
    public GetDesignsQueryHandler(IDesignRepository repository)
    {
        _repository = repository;
    }
    public async Task<List<Design>> Handle(GetDesignsQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync();
    }
}