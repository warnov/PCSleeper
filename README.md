# PCSleeper

A lightweight Windows Forms application that allows you to schedule system power actions (Hibernate, Sleep, Restart, Shutdown) with a customizable countdown timer.

## 🚀 Features

- **Scheduled Power Actions**: Set a timer to automatically execute system power commands
  - 🌙 **Hibernate**: Put your PC into hibernation mode
  - 💤 **Sleep**: Put your PC to sleep
  - 🔄 **Restart**: Restart your computer
  - 🔌 **Turn Off**: Shutdown your computer

- **Flexible Timer**: Configure countdown time in hours and minutes (up to 23 hours and 59 minutes)

- **Visual Status Indicator**: Real-time display showing the selected action and remaining time in `[Action] in [HH:MM:SS]` format

- **Dynamic Action Switching**: Change the scheduled action on-the-fly without resetting the countdown timer

- **System Tray Integration**: Minimize to system tray to keep the timer running in the background

- **Active Button Highlighting**: Visual feedback showing which action is currently scheduled (green highlight)

## 📋 Requirements

- Windows 10 or later
- .NET 10.0 or later

## 🎯 How to Use

1. **Set the Time**
   - Use the **Hours** and **Minutes** numeric controls to set your desired countdown time
   - Click **Clear** (next to time controls) to reset the time values

2. **Select an Action**
   - Click one of the four action buttons:
	 - **Hibernate**: Saves your session and powers down
	 - **Sleep**: Low-power standby mode
	 - **Restart**: Reboots your computer
	 - **Turn Off**: Complete shutdown
   - The selected button will be highlighted in green

3. **Monitor the Countdown**
   - The status label at the bottom displays: `[Action] in [HH:MM:SS]`
   - Updates every second with the remaining time
   - Example: `Hibernate in 01:30:45`

4. **Change Action (Optional)**
   - While the timer is running, click a different action button
   - The action changes but the countdown continues from the current time
   - Example: `Hibernate in 01:20:30` → Click **Sleep** → `Sleep in 01:20:30`

5. **Cancel/Reset**
   - Click **Clear** (next to action buttons) to stop the timer and clear the scheduled action
   - Status returns to: `No action scheduled`

6. **Minimize to System Tray**
   - Minimize the window to run in the background
   - Find the application icon in the Windows system tray
   - Double-click the tray icon to restore the window
   - Right-click for quick menu options (Show/Exit)

## 🖥️ Interface Overview

```
┌─────────────────────────────────────────────────┐
│  Hours: [▼0]    Minutes: [▼0]    [Clear]       │
│                                                  │
│  [Hibernate] [Sleep] [Restart] [Turn Off]       │
│                                      [Clear]     │
│                                                  │
│        Hibernate in 01:30:45                    │
│            (Status Label)                        │
└─────────────────────────────────────────────────┘
```

## 💡 Use Cases

- **Automatic Shutdown**: Set a timer before going to bed to shutdown your PC after downloads complete
- **Energy Saving**: Schedule sleep mode when you know you'll be away
- **Maintenance Tasks**: Set a restart timer after installing updates
- **Download Manager**: Let downloads finish overnight and automatically shutdown when done

## 🛠️ Technical Details

- **Framework**: .NET 10.0 with Windows Forms
- **Language**: C#
- **Architecture**: Event-driven with System.Windows.Forms.Timer
- **Update Interval**: 1 second tick for countdown
- **Power Actions**: Uses Windows `shutdown` command and `Application.SetSuspendState`

## 🔒 Permissions

The application requires administrative privileges to execute system power commands (Hibernate, Sleep, Restart, Shutdown). Windows may prompt for confirmation depending on your UAC settings.

## 📝 Notes

- The timer continues running even when minimized to the system tray
- Only one action can be scheduled at a time
- The countdown is accurate to within 1 second
- Closing the application (Exit from tray menu) will cancel any pending actions

## 🐛 Known Issues

- Application icon uses the default Windows system icon (custom icon resources were corrupted)

## 🤝 Contributing

Feel free to submit issues, fork the repository, and create pull requests for any improvements.

## 📄 License

This project is open source and available under the MIT License.

## 👨‍💻 Author

Created as a utility tool for scheduling Windows power management actions.

---

**Note**: Always save your work before scheduling a shutdown, restart, or hibernate action!
