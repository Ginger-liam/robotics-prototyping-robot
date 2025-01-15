using Avans.StatisticalRobot;
using Avans.StatisticalRobot.Interfaces;
using SimpleMqtt;

public class WheeledRobot : IUpdatable
{
    // Define local constants for hardware related details
    const int AlertLedPinNumber = 5;
    const int EmergencyStopButtonPinNumber = 6;
    const byte LcdAddress = 0x3E; // I2C address for the LCD grove module

    private PeriodTimer sendMeasurementTimer = new PeriodTimer(10000);

    private DriveSystem driveSystem;
    private NavigationSystem navigationSystem;
    private ObstacleDetectionSystem obstacleDetectionSystem;
    private AlertSystem alertSystem;
    private CommunicationSystem communicationSystem;
    private Led alertLed;
    private Button emergencyStopButton;
    private LCD16x2 lcd;
    private TemperatureAndHumiditySensor temperatureAndHumiditySensor;
    private bool stopped = false;

    public WheeledRobot()
    {
        Console.WriteLine("DEBUG: WheeledRobot constructor called");

        // Create the DriveSystem and ObstacleDetectionSystem objects
        driveSystem = new DriveSystem();
        obstacleDetectionSystem = new ObstacleDetectionSystem();

        // Create the Led, Button and LCD16x2 objects for the AlertSystem to use
        alertLed = new Led(AlertLedPinNumber);
        emergencyStopButton = new Button(EmergencyStopButtonPinNumber);
        lcd = new LCD16x2(LcdAddress);
        temperatureAndHumiditySensor = new TemperatureAndHumiditySensor(12);

        // Pass references to the Led, the Button and the LCD16x2 to our new AlertSystem object
        alertSystem = new AlertSystem(alertLed, emergencyStopButton, lcd);

        // Create the CommunicationSystem object and give it a reference to our
        // own object (this) so that it can call our method HandleMessage()
        communicationSystem = new CommunicationSystem(this);
        navigationSystem = new NavigationSystem(obstacleDetectionSystem, alertSystem, driveSystem, communicationSystem);
    }

    /// <summary>
    /// Initializes the WheeledRobot
    /// </summary>
    /// <returns></returns>
    public async Task Init()
    {
        Console.WriteLine("DEBUG: WheeledRobot Init() called");
        // Configure the DriveSystem so that it accelerates and decelerates slowly
        driveSystem.SpeedStep = 0.025;
        // Temporarily disable motors for quick testing during debugging
        // driveSystem.DriveActive = false;

        // Configure the CommunicationSystem
        await communicationSystem.Init();
        await communicationSystem.SendAlertState("Off");

        // Let the user know that we're up and running
        lcd.SetText("SimpleRobot");
        Console.WriteLine("DEBUG: WheeledRobot Init() finished");
    }

    public void HandleMessage(SimpleMqttMessage msg)
    {
        switch (msg.Topic)
        {
            case "avansict/ict1.2/lesdemo/getBatteryLevel":
                sendBatteryLevel();
                break;
            case "avansict/ict1.2/lesdemo/toggleRobot":
                alertSystem.EmergencyStop = msg.Message == "On" ? false : true;
                break;
            default:
                Console.WriteLine($"Incoming MQTT message on {msg.Topic}:{msg.Message}");
                break;
        }
        Console.WriteLine($"Message received (topic:msg) = {msg.Topic}:{msg.Message}");
    }

    private void sendBatteryLevel()
    {
        int batterylevel = Robot.ReadBatteryMillivolts();

        // Convert battery level to percentage (assuming 7000mV is 0% and 8400mV is 100%)
        int batteryPercentage = (batterylevel - 7000) * 100 / (8400 - 7000);
        Console.WriteLine($"Battery level: {batteryPercentage}%");

        communicationSystem.SendBatteryMeasurement(batteryPercentage);
    }

    public async void Update()
    {
        // Call all logic components to let them do their internal updates
        obstacleDetectionSystem.Update();
        driveSystem.Update();
        alertSystem.Update();
        navigationSystem.Update();

        int distance = obstacleDetectionSystem.ObstacleDistance;
        if (sendMeasurementTimer.Check())
        {
            Console.WriteLine("TIMER TRIGGERED");
            await communicationSystem.SendDistanceMeasurement(distance);
            Console.WriteLine($"DEBUG: Distance {distance} cm");

            // Read temperature and humidity
            double[] temperatureAndHumidity = temperatureAndHumiditySensor.getCurrentMeasurement();
            Console.WriteLine($"DEBUG: Temperature {temperatureAndHumidity[0]}°C, Humidity {temperatureAndHumidity[1]}%");
            await communicationSystem.SendTemperatureAndHumidityMeasurement(temperatureAndHumidity[0], temperatureAndHumidity[1]);
        }

        Console.WriteLine($"DEBUG: Target speed {driveSystem.TargetSpeed}");
    }
}
