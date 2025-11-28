# UnityGame
Repository for Keezhan and I to create a game in Unity together for the U of M mentorship program.

Current Project Unity Version: Unity 6.0 (6000.0.62f1)
Recommended IDE: Either JetBrains Rider or Visual Studio



Free game assets found on [Itch.io](https://itch.io/game-assets/free) (I'll try to find a good place to upload the ones I downloaded/am using)
Animations found on Adobe's [Mixamo](https://www.mixamo.com/#/)

To get started, open the scene named "SimpleThirdPersonScene" and press play in Unity
Use the W key to walk forward and the A and D keys to turn left and right.

While the game us running, you can click on the "Character" object and view the Character Controller (Script) in the inspector.
Feel free to play around with the values to see how it changes the movement of the character.

Also checkout the CharacterController.cs script for the implementation of the character movement.
Including handing the animation, and sound. 
(This script is a little messy but I threw a lot of it together to get it working, I tried to add a lot of comments to help explain what's going on)

All movement is physics based with forces applied to the character



Next Steps:
Add a running feature to the character controller
Add a jump feature to the character controller
Move input to the actual Unity input controller rather then just checking keys pressed
(this will help with adding controller support)

Try out a side scrolling (still 3D) fighting game-like scene with a new/different character controller

Brainstorm gameplay features, win conditions, etc.

Don't forget, for a full game we'll need things like menu's, pause menu, main menu, win screen, UI, stuff like that
This stuff is usally low hanging fruit