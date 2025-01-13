using Avans.StatisticalRobot;
using Avans.StatisticalRobot.Interfaces;

public class NavigationSystem : IUpdatable
{
    private bool stopped = false;
    private bool firstRun = true;
    private bool previousAlertState = false;

    private ObstacleDetectionSystem obstacleDetectionSystem;
    private AlertSystem alertSystem;
    private DriveSystem driveSystem;
    private CommunicationSystem communicationSystem;

    public NavigationSystem(ObstacleDetectionSystem obstacleDetectionSystem, AlertSystem alertSystem, DriveSystem driveSystem, CommunicationSystem communicationSystem)
    {
        // Store the reference to the ObstacleDetectionSystem object
        this.obstacleDetectionSystem = obstacleDetectionSystem;
        // Store the reference to the AlertSystem object
        this.alertSystem = alertSystem;
        // Store the reference to the DriveSystem object
        this.driveSystem = driveSystem;
        // Store the reference to the CommunicationSystem object
        this.communicationSystem = communicationSystem;
    }

    public void Update()
    {

        // Deal with any emergency stop conditions, such as
        // a nearby obstacle or the emergency button being pressed
        if (!firstRun)
        {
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
                driveSystem.Turn90Degrees("left");
            }
            else if (obstacleDetectionSystem.ObstacleDistance >= 7 && stopped)
            {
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
        }


        // Determine the target speed based on the distance to the nearest obstacle
        if (obstacleDetectionSystem.ObstacleDistance >= 5 && obstacleDetectionSystem.ObstacleDistance < 15)
        {
            driveSystem.TargetSpeed = 0.1;
        }
        else if (obstacleDetectionSystem.ObstacleDistance >= 15 && obstacleDetectionSystem.ObstacleDistance < 40)
        {
            driveSystem.TargetSpeed = 0.2;
        }
        else if (obstacleDetectionSystem.ObstacleDistance >= 40)
        {
            driveSystem.TargetSpeed = 0.4;
        }
    }
}
