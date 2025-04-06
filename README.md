**Project Overview**
This project is a Unity-based interactive game launcher designed for Dalhousie University's large touchscreen display. It allows users to browse and launch student-made games from the Dalhousie Game Jam collection using a simple and intuitive interface. The launcher is touch-optimized and supports quick game switching without the need for external peripherals.

** Getting Started**
Install Unity Hub

Clone this repository or download the ZIP file.

Open Unity Hub → Add project from disk → Select this folder.

Install Unity Editor version 2022.3.8f1 (if not already installed).

Open the project and run from the Unity Editor.

Install Visual Studio Code or your preferred C# editor.

** Project Structure**
Dashboard/ – Main Unity launcher UI.

Games/ – Built games ready for launch.

Scripts/ – Launcher scripts including OnScreenControls.cs, VirtualInput.cs, and ContentManager.cs.

** Features**
Touchscreen-compatible game selection and control.

One-click game launching and return-to-menu on close.

Built-in menu for switching between multiple games.

Easy integration of new games using prefabs.

Unified Unity version for smooth compatibility.

** Known Limitations**
Multi-user support is not available due to the touchscreen only supporting one input at a time.

Bubble Buddies game has a minor bug where it reopens after game over.

** Deployment**
Build new games using Unity 2022.3.8f1 and place them in the Games/ folder.

Update the launcher via Unity by adding a new button prefab and linking it in ContentManager.cs.

Launch via desktop shortcut.

Note: Manual screen configuration is required before use (approx. 20 mins):

Turn off side monitors.

Disable touch on side monitors.

Enable touch on center four screens.

** Documentation**
See the Closing Document for:

Challenges encountered and how they were solved

Future recommendations



Client: Dr. Rina Wehbe – rina.wehbe@dal.ca

**Support**
For maintenance or assistance, please contact the CS Help Desk.

Project Status
Project Completed – Deployed on Goldberg's large touchscreen display.
Multiplayer support not implemented due to hardware limitations.
0Future improvements recommended (automation, bug fixes, user profiles).

