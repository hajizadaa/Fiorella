using System.Security.Principal;
using Fiorella.Base;

namespace Fiorella.Model;

public class Product : BaseEntity
{
    public string ImageUrl { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}