using System;
using System.Threading;
using System.Diagnostics;
using System.Reflection;
using System.Device.Gpio;
using System.Device.I2c;
using Avans.StatisticalRobot;


// display version and build timestamp
FileVersionInfo vi = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
FileInfo fileInfo = new System.IO.FileInfo(vi.FileName);
DateTime createTime = fileInfo.CreationTime;
Console.WriteLine($"SimpleRobot started (v{vi.FileVersion} @ {createTime}) ");
// Robot.PlayNotes("g>g");

// Create a boolean for toggling the yellow led on the Romi board
bool blinkLedOn = true;

// Create the WheeledRobot object and initialize it
WheeledRobot robot = new WheeledRobot();
await robot.Init();

// Enter the main infinite processing loop
while (true)
{
    robot.Update(); // Let robot perform its functions

    // Blink yellow led on Romi board to show activity
    // blinkLedOn = !blinkLedOn;
    // Robot.LEDs(0, (byte)(blinkLedOn ? 255 : 0), 0);

    Robot.Wait(200); // This wait time can be optimized for better response
}

// ButtonSensor buttonSensor = new ButtonSensor(6);
// UltrasonicSensort ultrasonicSensort = new UltrasonicSensort(16);
// TemperatureAndHumiditySensor temperatureAndHumiditySensor = new TemperatureAndHumiditySensor(12);
// DHT11 dht11 = new DHT11(12);

// int count = 0;

// while (true)
// {
//     int[] data = dht11.GetTemperatureAndHumidity();
//     while (data[0] == 0 && data[1] == 0 && data[2] == 0 && data[3] == 0 && data[4] == 0)
//     {
//         data = dht11.GetTemperatureAndHumidity();
//         foreach (var item in data)
//         {
//             Console.WriteLine(item);
//         }
//         count++;
//     }

//     Console.WriteLine($"Count: {count}");
//     count = 0;
//     Robot.Wait(500);
// }



// Console.WriteLine($"Successfully read Temperature: {temperature}°C, Humidity: {humidity}%");

// while (true)
// {
//     // Get temperature and humidity
//     var (currentTemp, currentHumidity) = temperatureAndHumiditySensor.getCurrentMeasurement();

//     if (!double.IsNaN(currentTemp) && !double.IsNaN(currentHumidity))
//     {
//         Console.WriteLine($"Temperature: {currentTemp}°C, Humidity: {currentHumidity}%");
//     }
//     else
//     {
//         Console.WriteLine("Failed to read temperature and humidity.");
//     }

//     // Ensure sufficient delay between readings
//     Robot.Wait(2000); // Minimum delay is 1-2 seconds for DHT11
// }
