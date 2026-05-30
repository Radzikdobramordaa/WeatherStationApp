using WeatherStationApp.Interfaces;

namespace WeatherStationApp.Observers
{
    public class CurrentConditionsDisplay : Observer
    {
        public void Update(float temperature, float humidity, string forecast)
        {
            Console.WriteLine("Aktualne warunki:");
            Console.WriteLine($"Temperatura: {temperature}°C");
            Console.WriteLine($"Wilgotność: {humidity}%");
        }
    }
}