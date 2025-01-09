namespace RoboticsPrototyping.Robot.Interfaces
{
  public interface ISensor<T>
  {
    T getCurrentMeasurement();
  }
}
