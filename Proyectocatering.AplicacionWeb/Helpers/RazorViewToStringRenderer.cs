using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.IO;

public static class RazorViewToStringRenderer
{
    public static string RenderViewToString(Controller controller, string viewName, object model)
    {
        controller.ViewData.Model = model;

        using var sw = new StringWriter();

        var engine = controller.HttpContext.RequestServices.GetService(typeof(ICompositeViewEngine)) as ICompositeViewEngine;

        var viewResult = engine.FindView(controller.ControllerContext, viewName, false);
        if (viewResult.Success == false)
        {
            throw new FileNotFoundException($"La vista '{viewName}' no se encontró.");
        }

        var viewContext = new ViewContext(
            controller.ControllerContext,
            viewResult.View,
            controller.ViewData,
            controller.TempData,
            sw,
            new HtmlHelperOptions()
        );

        viewResult.View.RenderAsync(viewContext).Wait();

        return sw.GetStringBuilder().ToString();
    }
}
