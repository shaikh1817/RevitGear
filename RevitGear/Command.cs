using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitGear
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Get the current application and document
            UIApplication uiApp = commandData.Application;
            Document document  = uiApp.ActiveUIDocument.Document;

            // Create a new WPF window
            MainWindow wpfForm = new MainWindow(document);

            // Show the WPF window
            wpfForm.ShowDialog();

            // If you want to show the WPF window as a modal dialog, use ShowDialog()
            return Result.Succeeded;

        }
    }

}
