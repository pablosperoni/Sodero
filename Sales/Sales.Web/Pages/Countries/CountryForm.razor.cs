using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Sales.Shared.Entities;

namespace Sales.Web.Pages.Countries;

public partial class CountryForm
{
    private EditContext _editContext  = null!;
   [EditorRequired, Parameter] public Country Country { get; set; } = null!;
    [EditorRequired, Parameter] public EventCallback OnValidSubmit { get; set; }

}
