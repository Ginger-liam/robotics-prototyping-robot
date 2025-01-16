using Avans.StatisticalRobot;
using RoboticsPrototyping.Robot.Interfaces;

public class TemperatureAndHumiditySensor : ISensor<double[]>
{
  private DHT11 _temperatureAndHumidity;

  // Store the last valid values
  private double _lastValidTemperature = double.NaN;
  private double _lastValidHumidity = double.NaN;

  public TemperatureAndHumiditySensor(int pin)
  {
    _temperatureAndHumidity = new DHT11(pin);
  }

  public double[] getCurrentMeasurement()
  {
    int[] data;
    int retryCount = 0;

    // Retry until a valid measurement is found
    do
    {
      data = _temperatureAndHumidity.GetTemperatureAndHumidity();

      // foreach (var item in data)
      // {
      //   Console.WriteLine(item);
      // }

      // Count retries
      retryCount++;
      // if (retryCount > 1)
      // {
      //   Console.WriteLine($"Retrying... Attempt: {retryCount}");
      // }

      // Add a small delay to avoid overloading the sensor
      Robot.Wait(100);

    } while (data[0] == 0 && data[1] == 0 && data[2] == 0 && data[3] == 0 && data[4] == 0);

    // Calculate the humidity and temperature
    double humidity = data[0] + (data[1] / 10.0);
    double temperature = data[2] + (data[3] / 10.0);

    // Store the last valid values
    _lastValidHumidity = humidity;
    _lastValidTemperature = temperature;

    // Return the valid measurement
    return [_lastValidTemperature, _lastValidHumidity];
  }
}
