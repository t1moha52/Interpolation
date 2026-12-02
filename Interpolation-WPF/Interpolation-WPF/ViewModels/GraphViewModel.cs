using Interpolation_WPF.Models;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace Interpolation_WPF.ViewModels
{
    internal class GraphViewModel
    {
        public PlotModel PlotModel { get; }

        public List<Point> Points { get; }
        public Polynom Polynom { get; }


        public GraphViewModel(List<Point> points, Polynom polynom)
        {
            Points = points;
            Polynom = polynom;

            double minX = Points.Min(p => p.X);
            double maxX = Points.Max(p => p.X);

            double minY = Points.Min(p => p.Y[0]);
            double maxY = Points.Max(p => p.Y[0]);

            double padding = Math.Max((maxX - minX) * 0.1, 5);

            PlotModel = new PlotModel
            {
                Title = "Interpolation Graph",
                Subtitle = "f(x) = " + Polynom.Display(),
                PlotType = PlotType.Cartesian
            };

            PlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                PositionAtZeroCrossing = true,
                AxislineStyle = LineStyle.Solid,
                AxislineThickness = 2,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot,

                Minimum = minX - padding,
                Maximum = maxX + padding
            });

            PlotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                PositionAtZeroCrossing = true,
                AxislineStyle = LineStyle.Solid,
                AxislineThickness = 2,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot,

                Minimum = minY - padding,
                Maximum = maxY + padding
            });

            PlotModel.Series.Add(CreateFunction());

            PlotModel.Series.Add(CreatePoints());

        }

        private LineSeries CreateFunction()
        {
            var functionSeries = new LineSeries
            {
                Title = "Interpolation polynomial"
            };

            double minimum = Points.Min(p => p.X);
            double maximum = Points.Max(p => p.X);

            double padding = (maximum - minimum);

            if (padding == 0)
                padding = 10;

            for (double x = minimum - padding; x <= maximum + padding; x += 0.1)
            {
                double y = Polynom.Evaluate(x);

                functionSeries.Points.Add(new DataPoint(x, y));
            }

            functionSeries.Color = OxyColors.Blue;

            return functionSeries;
        }

        private ScatterSeries CreatePoints()
        {
            var pointsSeries = new ScatterSeries
            {
                Title = "Input points",
                MarkerType = MarkerType.Circle,
                MarkerSize = 3,
                MarkerFill = OxyColors.Red
            };

            foreach (var point in Points)
            {
                pointsSeries.Points.Add(
                    new ScatterPoint(point.X, point.Y[0])
                );
            }

            return pointsSeries;
        }


    }
}
