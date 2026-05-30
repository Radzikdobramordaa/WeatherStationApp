namespace WeatherStationApp.Interfaces
{
    public interface IObserver
    {
        void Update(float temperature, float humidity, string forecast);
    }
}
