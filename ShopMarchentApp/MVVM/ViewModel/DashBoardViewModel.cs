using GalaSoft.MvvmLight;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Prism.Common;
using ShopMarchentApp.MVVM.NewFolder.Model;
using SkiaSharp;

namespace ShopMarchentApp.MVVM.ViewModel
{
    public class DashBoardViewModel : ObservableObject
    {
         //── KPI Cards ─────────────────────────────────────────────────────────

        private KpiCardModel _totalRevenue = new()
        {
            Title = "Total Revenue",
            Value = "$23.1K",
            Trend = "↑ 13%",
            IsPositive = true
        };
        public KpiCardModel TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        private KpiCardModel _conversionRate = new()
        {
            Title = "Sales Conversion Rate",
            Value = "12%",
            Trend = "↑ 8%",
            IsPositive = true
        };
        public KpiCardModel ConversionRate
        {
            get => _conversionRate;
            set => SetProperty(ref _conversionRate, value);
        }

        private KpiCardModel _avgSalesValue = new()
        {
            Title = "Avg Sales Value",
            Value = "$53",
            Trend = "↑ 9%",
            IsPositive = true
        };
        public KpiCardModel AvgSalesValue
        {
            get => _avgSalesValue;
            set => SetProperty(ref _avgSalesValue, value);
        }

        private KpiCardModel _totalSales = new()
        {
            Title = "Total Sales",
            Value = "531",
            Trend = "↑ 2",
            IsPositive = true
        };
        public KpiCardModel TotalSales
        {
            get => _totalSales;
            set => SetProperty(ref _totalSales, value);
        }

        // ── Chart 1: Sales Over Time (Line) ───────────────────────────────────
        public ISeries[] SalesOverTimeSeries { get; }
        public Axis[] TimeXAxis { get; }
        public Axis[] DefaultYAxis { get; }

        // ── Chart 2: Avg Sales Value (Stacked Bar) ────────────────────────────
        public ISeries[] AvgSalesSeries { get; }
        public Axis[] CategoryXAxis { get; }
        public Axis[] AvgYAxis { get; }

        // ── Chart 3: Sales Conversion Rate (Area) ─────────────────────────────
        public ISeries[] ConversionRateSeries { get; }
        public Axis[] DaysXAxis { get; }
        public Axis[] ConversionYAxis { get; }

        // ─────────────────────────────────────────────────────────────────────
        public DashBoardViewModel()
        {
            // Chart 1 — line
            SalesOverTimeSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values          = new double[] { 1.2, 2.5, 2.1, 3.0, 2.8, 3.2, 2.6, 3.1, 2.9, 3.4 },
                    Name            = "Sales",
                    Stroke          = new SolidColorPaint(SKColor.Parse("#3B82F6"), 2),
                    Fill            = null,
                    GeometrySize    = 0,
                    LineSmoothness  = 0.8
                }
            };
            TimeXAxis = new Axis[]
            {
                new Axis
                {
                    Labels      = new[] { "09:00","10:00","11:00","12:00","13:00","14:00","15:00","16:00","17:00","18:00" },
                    TextSize    = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6B7280"))
                }
            };
            DefaultYAxis = new Axis[]
            {
                new Axis
                {
                    TextSize    = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6B7280"))
                }
            };

            // Chart 2 — stacked bar
            AvgSalesSeries = new ISeries[]
            {
                new StackedColumnSeries<double>
                {
                    Values = new double[] { 4, 6, 3, 7, 5, 4, 6, 8 },
                    Name   = "Previous",
                    Fill   = new SolidColorPaint(SKColor.Parse("#CBD5E1")),
                    Stroke = null
                },
                new StackedColumnSeries<double>
                {
                    Values = new double[] { 2, 3, 1, 2, 4, 2, 3, 1 },
                    Name   = "Current",
                    Fill   = new SolidColorPaint(SKColor.Parse("#60A5FA")),
                    Stroke = null
                }
            };
            CategoryXAxis = new Axis[]
            {
                new Axis
                {
                    Labels      = new[] { "Mon","Tue","Wed","Thu","Fri","Sat","Sun","Mon" },
                    TextSize    = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6B7280"))
                }
            };
            AvgYAxis = new Axis[]
            {
                new Axis
                {
                    TextSize    = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6B7280"))
                }
            };

            // Chart 3 — area
            ConversionRateSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = new double[]
                    {
                        1000,2800,2500,3200,3000,3600,3200,3800,3500,3200,
                        2800,3000,3400,3800,3600,3200,2600,2200,2800,3200,
                        3000,3400,3800,3600,3200,3000,3400,3800,3600,3200
                    },
                    Name           = "Series A",
                    Stroke         = new SolidColorPaint(SKColor.Parse("#94A3B8"), 2),
                    Fill = new SolidColorPaint(new SKColor(191, 219, 254, 120)),
                    GeometrySize   = 0,
                    LineSmoothness = 0.9
                },
                new LineSeries<double>
                {
                    Values = new double[]
                    {
                        800,1200,1000,1600,1400,1800,1600,2000,1800,1400,
                        1200,1400,1800,2000,1800,1600,1200,900,1200,1600,
                        1400,1800,2000,1800,1600,1400,1800,2200,2000,1800
                    },
                    Name           = "Series B",
                    Stroke         = new SolidColorPaint(SKColor.Parse("#64748B"), 2),
                    Fill = new SolidColorPaint(new SKColor(148, 163, 184, 80 )),
                    GeometrySize   = 0,
                    LineSmoothness = 0.9
                }
            };
            DaysXAxis = new Axis[]
            {
                new Axis
                {
                    Labels      = Enumerable.Range(1, 30).Select(i => i.ToString()).ToArray(),
                    TextSize    = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6B7280"))
                }
            };
            ConversionYAxis = new Axis[]
            {
                new Axis
                {
                    TextSize    = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6B7280"))
                }
            };
        }
    }
}
