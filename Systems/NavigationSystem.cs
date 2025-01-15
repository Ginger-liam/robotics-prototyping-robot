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

    private int turnState = 0; // Tracks the robot's turn sequence
    private bool turnLeft = true; // Alternates the initial turn direction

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
                HandleObstacle();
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
        switch (turnState)
        {
            case 0: // Initial turn
                if (turnLeft)
                {
                    Console.WriteLine("Turning left");
                    driveSystem.Turn90Degrees("left");
                }
                else
                {
                    Console.WriteLine("Turning right");
                    driveSystem.Turn90Degrees("right");
                }
                turnState = 1;
                break;

            case 1: // Move forward after first turn
                driveSystem.MoveForward(0.2, 1000);// Adjust distance as needed
                turnState = 2;
                break;

            case 2: // Complete 180-degree turn
                if (turnLeft)
                {
                    Console.WriteLine("Turning left");
                    driveSystem.Turn90Degrees("left");
                }
                else
                {
                    Console.WriteLine("Turning right");
                    driveSystem.Turn90Degrees("right");
                }
                turnLeft = !turnLeft; // Alternate direction for next obstacle
                turnState = 3;
                break;

            case 3: // Move forward after completing the turn
                Console.WriteLine("moving forward");
                driveSystem.MoveForward(0.2, 500);// Adjust distance as needed
                turnState = 0; // Reset state
                break;
        }
    }
}
