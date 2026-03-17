using MediatR;
using CodeWear.Domain.Entities;
using CodeWear.Domain.Interfaces;

namespace CodeWear.Application.Designs.Commands;
public class CreateDesignCommandHandler : IRequestHandler<CreateDesignCommand, int>
{
    private readonly IDesignRepossitory _designRepossitory;

    public CreateDesignCommandHandler(IDesignRepossitory designRepossitory)
    {
        _designRepossitory = designRepossitory;
    }

    public async Task<int> Handle(CreateDesignCommand request, CancellationToken cancellationToken)
    { 
        var design = new Design(request.Content, request.Style);
        await _designRepossitory.AddAsync(design);
        return design.Id;
    }
}