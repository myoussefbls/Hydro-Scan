using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace AnomalyChecker
{
    internal class ExtApp : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)
        {
            
            string assemblyName = Assembly.GetExecutingAssembly().Location;
            string assemblyPath = System.IO.Path.GetDirectoryName(assemblyName);

            string ribbonTab_Name = "Balas";
            string ribbonPanel_Name = "Controleurs";

            application.CreateRibbonTab(ribbonTab_Name);
            RibbonPanel RibbonPannel = application.CreateRibbonPanel(ribbonTab_Name,ribbonPanel_Name);

            PushButtonData button = new PushButtonData("Contrôleur","Matériaux", assemblyName,"AnomalyChecker.ExtCom");

            button.LargeImage = new BitmapImage(new Uri(assemblyPath + @"\img\AppIcon.png"));

            RibbonPannel.AddItem(button);

            return Result.Succeeded;

        }
    }
}
