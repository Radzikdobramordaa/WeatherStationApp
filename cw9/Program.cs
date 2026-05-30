using WeatherStationApp.Subjects;
using WeatherStationApp.Observers;

namespace WeatherStationApp
{
    internal class Program
    {
        static void Main()
        {
            ConcreteSubject subject = new();

            subject.Attach(new CurrentConditionsDisplay());
            subject.Attach(new ForecastDisplay());

            subject.SetWeatherData(
                23.5f,
                60f,
                "Słonecznie"
            );

            subject.SetWeatherData(
                17.0f,
                85f,
                "Deszcz po południu"
            );
        }
    }
}