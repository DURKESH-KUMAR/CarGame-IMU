# Car Game - IMU

> A Unity city racing game, intended as the base for driving with an IMU motion sensor.

The game currently has a drivable car, AI opponents and a race with a countdown start. The goal is to steer it with an Inertial Measurement Unit. **The sensor input is not in this repository yet, so the car is driven by keyboard.**

## Features

- `WheelCollider` car physics with acceleration, steering and braking
- AI opponents that follow waypoints
- Countdown start and finish-line screen
- Main menu with an orbiting camera
- Day, night and overcast city scenes

## Controls

| Action | Input |
| --- | --- |
| Accelerate / reverse | W / S |
| Steer | A / D |
| Brake | Space |

## Files

- `Assets/Script/Player/` - player car controller and waypoints
- `Assets/Script/Opponent Car/` - AI driving
- `Assets/Script/UI/` - countdown, finish screen and menu camera
- `Assets/Script/Core/SceneLoader.cs` - scene loading
- `Script/` - a second copy of the scripts outside the Unity project

## Getting started

```bash
git clone https://github.com/DURKESH-KUMAR/CarGame-IMU.git
cd CarGame-IMU
```

1. Install Unity **6000.4.7f1** through Unity Hub.
2. In Unity Hub choose **Add project from disk** and select the project folder.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

## Planned

- Read IMU orientation data, for example over serial
- Map tilt to steering and acceleration

## License

Shared for educational and portfolio purposes. Unless otherwise specified, all content remains the property of the repository owner.

## Author

**Durkesh Kumar S** - [GitHub](https://github.com/DURKESH-KUMAR) | [LinkedIn](https://www.linkedin.com/in/durkeshkumar)
