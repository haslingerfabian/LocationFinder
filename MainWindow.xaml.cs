using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SharpMap;
using SharpMap.Layers;
using BruTile.Web;
using System.IO;
using BruTile.Tms;
using BruTile.Wms;
using BruTile.Predefined;
using Mapsui;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Utilities;
using Mapsui.Widgets;
using Mapsui.Widgets.ScaleBar;
using Mapsui.Widgets.Zoom;
using Mapsui.Tiling;
using Mapsui.Extensions;
using Mapsui.UI.Wpf;
using System.Timers;
using Mapsui.Tiling.Layers;
using Mapsui.Providers;
using Mapsui.Styles;
using Mapsui.Nts;
using HarfBuzzSharp;
using NetTopologySuite.Features;

namespace LocationFinder
{

    public partial class MainWindow : Window
    {
        //Folgende Nuget-Pakete müssen installiert werden:
        //  -MapsUI
        //  -MapsUI.Tiling
        //  -MapsUI.Nts
        //  -MapsUI.Rendering.Skia
        //  -MapsUI.WPF
        //  -MapsUI.Extensions

        static HttpClient _client;
        double resolution = 50;     //Zoomgrad
        Mapsui.Map map;

        public MainWindow()
        {
            InitializeComponent();
            map = InitializeMap();
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://www.geojs.io");
            _client.DefaultRequestHeaders.Accept.Clear();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            GetIPAsync();
        }

        public async void GetIPAsync()
        {
            try
            {
                var geo = await GetGeoModel("https://get.geojs.io/v1/ip/geo.json");

                if (geo != null)
                {
                    Trace.WriteLine(geo.Ip);
                    Trace.WriteLine(geo.latitude.GetType());
                    Trace.WriteLine(geo.longitude.GetType());
                    lbIP.Content = geo.Ip;
                    lbTimezone.Content = geo.Timezone;
                    lbCountryCode.Content = geo.Country_code;
                    LoadMapImage(geo.latitude,geo.longitude);
                }
            }
            catch (System.Exception exe)
            {
                MessageBox.Show($"Fehler: {exe.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task<GeoModel> GetGeoModel(string path)
        {
            HttpResponseMessage response = await _client.GetAsync(path);

            if (response.IsSuccessStatusCode)
            { 
                var json = await response.Content.ReadFromJsonAsync<GeoModel>();
                return json;
            }

            return null;
        }

        public void LoadMapImage(string lat, string longi)
        {
            
            Trace.WriteLine(lat + longi);

             double longiDouble = Convert.ToDouble(longi, new System.Globalization.CultureInfo("en-US"));
             double latDouble = Convert.ToDouble(lat, new System.Globalization.CultureInfo("en-US"));


            try
            {
                map.Layers.Add(OpenStreetMap.CreateTileLayer());

                map.Widgets.Add(new ScaleBarWidget(map) { TextAlignment = Mapsui.Widgets.Alignment.Left });
                map.Widgets.Add(new ZoomInOutWidget());

                var position = SphericalMercator.FromLonLat(longiDouble, latDouble);
                mapControl.Map = map;

                AddPin(position.x, position.y);                  

                mapControl.Map.Navigator.CenterOnAndZoomTo(new MPoint(position.x, position.y), resolution, 5000);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Fehler: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public Mapsui.Map InitializeMap()
        {
            var map = new Mapsui.Map
            {
                CRS = "EPSG:3857"   // Standard-Koordinatensystem
            };

            map.Layers.Add(OpenStreetMap.CreateTileLayer());

            map.Widgets.Add(new ScaleBarWidget(map) { TextAlignment = Mapsui.Widgets.Alignment.Left });
            map.Widgets.Add(new ZoomInOutWidget());

            mapControl.Map = map;

            return map;
        }

        public void AddPin(double X, double Y)
        {
            var pin = new PointFeature(X, Y)
            {
                ["Label"] = "test"
            };

            var pinStyle = new SymbolStyle
            {
                SymbolScale = 1.0,
                Fill = new Mapsui.Styles.Brush { Color = Mapsui.Styles.Color.Red },
                Outline = new Mapsui.Styles.Pen { Color = Mapsui.Styles.Color.Black, Width = 2 }
            };

            pin.Styles.Add(pinStyle);

            var pinLayer = map.Layers.FirstOrDefault(l => l.Name == "Pins") as MemoryLayer;

            if (pinLayer == null)
            {
                pinLayer = new MemoryLayer
                {
                    Name = "Pins",
                    IsMapInfoLayer = true,
                    Features = new List<Mapsui.IFeature>()
                };

                map.Layers.Add(pinLayer);
            }

            var updatedFeatures = pinLayer.Features.ToList();
            updatedFeatures.Add(pin);
            pinLayer.Features = updatedFeatures;

            mapControl.Refresh();
        }

        private void slResolution_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            resolution = slResolution.Value;
            mapControl.Map.Navigator.ZoomTo(resolution, 5000);
        }
    }
}