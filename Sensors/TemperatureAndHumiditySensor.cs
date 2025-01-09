using Avans.StatisticalRobot;
using RoboticsPrototyping.Robot.Interfaces;

public class TemperatureAndHumiditySensor : ISensor<(double Temperature, double Humidity)>
{
  private DHT11 _temperatureAndHumidity;

  // Store the last valid values
  private double _lastValidTemperature = double.NaN;
  private double _lastValidHumidity = double.NaN;

  public TemperatureAndHumiditySensor(int pin)
  {
    _temperatureAndHumidity = new DHT11(pin);
  }

  public (double Temperature, double Humidity) getCurrentMeasurement()
  {
    int[] data = _temperatureAndHumidity.GetTemperatureAndHumidity();

    foreach (var item in data)
    {
      Console.WriteLine(item);
    }

    double humidity = data[0] + (data[1] / 10.0);
    double temperature = data[2] + (data[3] / 10.0);

    // Check if values are non-zero
    if (humidity > 0 || temperature > 0)
    {
      _lastValidHumidity = humidity;
      _lastValidTemperature = temperature;
    }

    // Return the last valid values
    return (_lastValidTemperature, _lastValidHumidity);
  }
}
