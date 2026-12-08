using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace DondeEstoy
{
    public partial class MainPage : ContentPage
    {
        // Coordenadas de respaldo (UTH en Juticalpa) por si el GPS tarda o falla
        private readonly Location puntoUTH = new Location(14.6571539, -86.2225294);

        public MainPage()
        {
            InitializeComponent();

            var pin = new Pin
            {
                Label = "Universidad Tecnológica de Honduras",
                Address = "Juticalpa",
                Location = puntoUTH,
                Type = PinType.Place
            };

            mapa.Pins.Add(pin);
            MirarPunto(puntoUTH, 1); // Arrancamos enfocando la UTH con zoom de 1 km
        }

        private void MirarPunto(Location ubicacion, double kilometros)
        {
            mapa.MoveToRegion(MapSpan.FromCenterAndRadius(ubicacion, Distance.FromKilometers(kilometros)));
        }

        private void OnAcercarClicked(object sender, EventArgs e) => MirarPunto(puntoUTH, 1);

        private void OnAlejarClicked(object sender, EventArgs e) => MirarPunto(puntoUTH, 5);

        private async void OnMiUbicacionClicked(object sender, EventArgs e)
        {
            try
            {
                // 1. Solicitar permisos de ubicación al usuario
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

                // 2. Obtener la última ubicación conocida (es más rápida) o solicitar una nueva
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                {
                    // Si no hay última ubicación guardada, pedimos una actual con alta precisión
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                    location = await Geolocation.GetLocationAsync(request);
                }

                if (location != null)
                {
                    var userLocation = new Location(location.Latitude, location.Longitude);

                    // 3. Crear un pin opcional para la posición actual
                    var pinActual = new Pin
                    {
                        Label = "Mi ubicación",
                        Address = "Estás aquí",
                        Location = userLocation,
                        Type = PinType.Generic
                    };

                    mapa.Pins.Add(pinActual);

                    // 4. Mover el mapa a las coordenadas del GPS con zoom cercano (1 km)
                    MirarPunto(userLocation, 1);
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo determinar la ubicación actual.", "OK");
                }
            }
            catch (Exception ex) // Manejo correcto de excepciones sin el punto previo
            {
                await DisplayAlert("Error", $"Ocurrió un error al obtener el GPS: {ex.Message}", "OK");
            }
        }
    }
}