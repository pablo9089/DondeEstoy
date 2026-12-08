using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace DondeEstoy
{
    public partial class MainPage : ContentPage
    {
        private readonly Location puntoUTH = new Location(14.6571539, -86.2225294);
        private Location ultimaUbicacion;

        public MainPage()
        {
            InitializeComponent();
            ultimaUbicacion = puntoUTH;
            MirarPunto(puntoUTH, 1);
        }

        private void MirarPunto(Location ubicacion, double kilometros)
        {
            mapa.MoveToRegion(MapSpan.FromCenterAndRadius(ubicacion, Distance.FromKilometers(kilometros)));
        }

        private void OnAcercarClicked(object sender, EventArgs e) => MirarPunto(ultimaUbicacion, 1);

        private void OnAlejarClicked(object sender, EventArgs e) => MirarPunto(ultimaUbicacion, 5);

        private async void OnMiUbicacionClicked(object sender, EventArgs e)
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permiso denegado", "No se puede acceder a la ubicación porque el permiso fue denegado.", "OK");
                    return;
                }

                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                    location = await Geolocation.GetLocationAsync(request);
                }

                if (location != null)
                {
                    var userLocation = new Location(location.Latitude, location.Longitude);
                    ultimaUbicacion = userLocation;

                    mapa.Pins.Clear();

                    var pinActual = new Pin
                    {
                        Label = "Mi ubicación",
                        Address = "Estás aquí",
                        Location = userLocation,
                        Type = PinType.Generic
                    };

                    mapa.Pins.Add(pinActual);

                    lblCoordenadas.Text = $"Latitud: {location.Latitude:F5} | Longitud: {location.Longitude:F5}";

                    MirarPunto(userLocation, 1);
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo determinar la ubicación actual.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al obtener el GPS: {ex.Message}", "OK");
            }
        }
    }
}