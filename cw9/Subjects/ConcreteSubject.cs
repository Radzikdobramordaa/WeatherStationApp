using WeatherStationApp.Interfaces;

namespace WeatherStationApp.Subjects
{
    public class ConcreteSubject : Subject
    {
        private readonly List<Observer> observers = [];
        private float temperature;
        private float humidity;
        private string forecast = "";

        public void Attach(Observer observer)
        {
            observers.Add(observer);
        }

        public void Detach(Observer observer)
        {
            observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in observers)
            {
                observer.Update(temperature, humidity, forecast);
            }
        }

        public void SetWeatherData(float temperature, float humidity, string forecast)
        {
            this.temperature = temperature;
            this.humidity = humidity;
            this.forecast = forecast;

            Notify();
        }
    }
}