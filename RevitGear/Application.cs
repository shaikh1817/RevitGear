using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RevitGear
{
    public class Application : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication uictlapp)
        { 
        
            // Assembly
            string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;

            // Getting the Location of the assembly path
            string path = System.IO.Path.GetDirectoryName(thisAssemblyPath);


            // Creating a Tab in Revit Interface
            string tabname = "RevitGear";

            uictlapp.CreateRibbonTab(tabname);

            //Create a panel in the tab 
            RibbonPanel ribbonPanel = uictlapp.CreateRibbonPanel(tabname, "RevitGear");


            // Creating Pushbutton 
            var Buttonname = "Revit Gear";

            PushButtonData button1 = new PushButtonData(Buttonname, "Revit Gear", thisAssemblyPath, "RevitGear.Command");

            button1.ToolTip = "My First Plugin";

            Uri urlimage = new Uri(@"C:\Users\moham\OneDrive\Pictures\button.png");

            button1.LargeImage = new BitmapImage(urlimage);

            // Adding buttons to the panel

            ribbonPanel.AddItem(button1);

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication uictlapp)
        {


            return Result.Succeeded;    
        }

    }
}
