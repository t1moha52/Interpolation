using Interpolation_WPF.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Interpolation_WPF.ViewModels;

namespace Interpolation_WPF
{
    /// <summary>
    /// Interaction logic for GraphWindow.xaml
    /// </summary>
    public partial class GraphWindow : Window
    {
        public GraphWindow(List<Models.Point> points, Polynom polynom)
        {
            InitializeComponent();

            DataContext = new GraphViewModel(points, polynom);
        }
    }
}
