using WeatherStationApp.Interfaces;

namespace WeatherStationApp.Interfaces
{
    public interface Subject
    {
        void Attach(Observer observer);
        void Detach(Observer observer);
        void Notify();
    }
}
