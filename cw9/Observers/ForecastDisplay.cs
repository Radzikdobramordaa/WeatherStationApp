using WeatherStationApp.Interfaces;

namespace WeatherStationApp.Observers
{
    public class ForecastDisplay : Observer
    {
        public void Update(float temperature, float humidity, string forecast)
        {
            Console.WriteLine("Prognoza:");
            Console.WriteLine(forecast);
        }
    }
}