using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Routing;

namespace KINReservation.Web
{
    // Cette classe est utilisée pour s'assurer que les contrôleurs dans les Areas
    // sont correctement routés même sans spécifier explicitement [Route] sur chaque action.
    public class AreaControllerRouteConvention : IControllerModelConvention
    {
        public void Apply(ControllerModel controller)
        {
            if (controller.Attributes.Any(a => a is AreaAttribute) &&
                controller.Selectors.Any(s => s.AttributeRouteModel == null))
            {
                // Ajoute une route par défaut pour les contrôleurs dans une Area
                controller.Selectors.Add(new SelectorModel
                {
                    AttributeRouteModel = new AttributeRouteModel(new RouteTemplateModel
                    {
                        Template = "{area}/{controller}/{action}/{id?}"
                    })
                });
            }
        }
    }

    internal class RouteTemplateModel : IRouteTemplateProvider
    {
        public string Template { get; set; } = string.Empty;

        public int? Order { get; set; }

        public string? Name { get; set; }
    }
}
