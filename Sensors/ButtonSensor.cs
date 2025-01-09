using Avans.StatisticalRobot;
using RoboticsPrototyping.Robot.Interfaces;

public class ButtonSensor : ISensor<bool>
{
  private Button _button;

  public ButtonSensor(int pin)
  {
    _button = new Button(pin);
  }

  public bool getCurrentMeasurement()
  {
    return _button.GetState() == "Pressed";
  }
}
