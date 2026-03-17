using System.ComponentModel.Design;
using CodeWear.Domain.Interfaces;
using MediatR;
namespace CodeWear.Application.Designs.Commands;
public class CreateDesignCommand: IRequest<int>
{
    public string Content {get; set;} = string.Empty;
    public string Style {get; set;} = "default";
}