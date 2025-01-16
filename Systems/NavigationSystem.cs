using Avans.StatisticalRobot;
using Avans.StatisticalRobot.Interfaces;

public class NavigationSystem : IUpdatable
{
    private bool stopped = false;
    private bool firstRun = true;
    private bool secondRun = false;
    private bool previousAlertState = false;
    private ObstacleDetectionSystem obstacleDetectionSystem;
    private AlertSystem alertSystem;
    private DriveSystem driveSystem;
    private CommunicationSystem communicationSystem;

    private int turnState = 0; // Tracks the robot's turn sequence
    // private bool turnLeft = true; // Alternates the initial turn direction

    public NavigationSystem(ObstacleDetectionSystem obstacleDetectionSystem, AlertSystem alertSystem, DriveSystem driveSystem, CommunicationSystem communicationSystem)
    {
        this.obstacleDetectionSystem = obstacleDetectionSystem;
        this.alertSystem = alertSystem;
        this.driveSystem = driveSystem;
        this.communicationSystem = communicationSystem;
    }

    public void Update()
    {
        if (!firstRun)
        {
            // Emergency stop handling
            if (alertSystem.EmergencyStop)
            {
                stopped = true;
                driveSystem.EmergencyStop();
                if (!previousAlertState)
                {
                    alertSystem.AlertOn($"Emergency stop\nDistance {obstacleDetectionSystem.ObstacleDistance} cm");
                    communicationSystem.SendAlertState("On");
                    previousAlertState = true;
                }
            }
            else if (obstacleDetectionSystem.ObstacleDistance < 5 && !stopped)
            {
                // driveSystem.Turn90Degrees("left");
                HandleObstacle();
                stopped = true;
            }
            else if (obstacleDetectionSystem.ObstacleDistance >= 7 && stopped)
            {
                Console.WriteLine("Moving forward");
                stopped = false;
                if (previousAlertState)
                {
                    alertSystem.AlertOff();
                    communicationSystem.SendAlertState("Off");
                    previousAlertState = false;
                }
            }
        }
        else
        {
            firstRun = false;
            secondRun = true;
        }

        // Adjust target speed based on obstacle distance
        if (obstacleDetectionSystem.ObstacleDistance >= 5 && obstacleDetectionSystem.ObstacleDistance < 15)
        {
            driveSystem.TargetSpeed = 0.15;
        }
        else if (obstacleDetectionSystem.ObstacleDistance >= 15 && obstacleDetectionSystem.ObstacleDistance < 40)
        {
            driveSystem.TargetSpeed = 0.15;
        }
        else if (obstacleDetectionSystem.ObstacleDistance >= 40)
        {
            driveSystem.TargetSpeed = 0.3;
        }
    }


    private void HandleObstacle()
    {
        if (secondRun)
        {
            secondRun = false;
            return;
        }
        if (turnState < 2)
        {
            Console.WriteLine("Turning left");
            driveSystem.Turn90Degrees("left");
            turnState++;
        }
        else if (turnState < 4)
        {
            Console.WriteLine("Turning right");
            driveSystem.Turn90Degrees("right");
            turnState++;
        }

        if (turnState >= 4)
        {
            turnState = 0; // Reset the turn sequence
        }
    }
}
