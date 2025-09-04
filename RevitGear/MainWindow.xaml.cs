using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RevitGear
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Document Doc;
        public MainWindow(Document doc)
        {
            InitializeComponent();
            Doc = doc;
        }
      
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            IList<Element> elements = new FilteredElementCollector(Doc).OfClass(typeof(FamilySymbol)).ToElements().ToList();


            var distinctNames = elements.Cast<FamilySymbol>().Select(f => $"{f.Name} : {f.Family.Name}").Distinct().OrderBy(name => name).ToList();

            foreach (string element in distinctNames)
            {
                 FamilyBox.Items.Add(element);
            }

        }

        private IList<FamilyInstance> GetInstancesByFamilySymbol(string familyName)
        {
            List<Element> Familyname = new FilteredElementCollector(Doc).OfClass(typeof(FamilyInstance))
            .WhereElementIsNotElementType()
            .Where(e => e.Name == familyName || e.Name == familyName) 
            .ToList();


            return Familyname.Cast<FamilyInstance>().ToList();
        }
        
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (FamilyBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a family type.", "Warning");
                return;
            }

            if (string.IsNullOrWhiteSpace(FamilyName.Text))
            {
                MessageBox.Show("Please enter a family name prefix.", "Warning");
                return;
            }

            if (string.IsNullOrWhiteSpace(Parameter.Text))
            {
                MessageBox.Show("Please enter a parameter name.", "Warning");
                return;
            }
            
            string familyName = FamilyBox.SelectedItem.ToString();
            string familyPrefix = FamilyName.Text.Trim();
            string parameterName = Parameter.Text.Trim();

            IList<FamilyInstance> instances = GetInstancesByFamilySymbol(familyName);

            using (Transaction trans = new Transaction(Doc, "Auto Number Family Instances"))
            {
                trans.Start();

                try
                {
                    // Process each instance (matching your Python logic)
                    for (int idx = 0; idx < instances.Count; idx++)
                    {
                        FamilyInstance family = instances[idx];

                        // Create the numbering value
                        string val = $"{familyPrefix}-{idx + 1}";

                        // Find and set the parameter
                        Parameter param = family.LookupParameter(parameterName);

                        if (param != null && !param.IsReadOnly && param.StorageType == StorageType.String)
                        {
                            param.Set(val);
                        }
                    }

                    trans.Commit();

                    MessageBox.Show("Auto numbering completed successfully.", "Success");

                }
                catch (Exception ex)
                {
                    trans.RollBack();
                    TaskDialog.Show("Error", ex.Message);
                }
            }
        }
        
    }
}
