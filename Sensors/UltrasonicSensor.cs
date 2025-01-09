using Avans.StatisticalRobot;
using RoboticsPrototyping.Robot.Interfaces;

public class UltrasonicSensort : ISensor<int>
{
  private Ultrasonic _ultrasonic;

  public UltrasonicSensort(int pin)
  {
    _ultrasonic = new Ultrasonic(pin);
  }

  public int getCurrentMeasurement()
  {
    return _ultrasonic.GetUltrasoneDistance();
  }
}
