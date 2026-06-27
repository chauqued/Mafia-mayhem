# Mafia × FNAF Prototype

This branch adds a single-player Unity prototype implementing a hybrid of Mafia and FNAF-style night camera gameplay.

Files added
- Assets/Scripts/GameManager.cs
- Assets/Scripts/CameraController.cs
- Assets/Scripts/PowerSystem.cs
- Assets/Scripts/AIPlayer.cs
- Assets/Scripts/VotingSystem.cs
- Assets/Scripts/JumpScare.cs

Quick setup
1. Open the project in Unity (2020.3+ recommended).
2. Create a new Scene (or open an existing one) and save it as Assets/Scenes/Main.unity.
3. Create GameObjects and hook scripts:
   - GameManager (attach GameManager.cs) and assign references:
     - cameraController → CameraSystem GameObject
     - powerSystem → PowerSystem component
     - votingSystem → VotingSystem GameObject
     - nightHUD, dayHUD, jumpScarePanel → corresponding UI panels
     - players → drag character instances (one with isHuman=true)
   - CameraSystem (attach CameraController.cs) and populate `cameraViews` with room transforms
   - PowerSystem (attach PowerSystem.cs) and link a UI Slider to `powerSlider`
   - VotingSystem (attach VotingSystem.cs) and set `voteListParent` (UI container) and `voteButtonPrefab` (a simple Button)

4. Characters:
   - Create simple character prefabs with a SpriteRenderer and AIPlayer.cs attached.
   - Mark one prefab instance as `isHuman = true` and give each a distinct `playerName`.

5. UI:
   - NightHUD: power slider, camera view Image (optional), camera next/prev buttons (call CameraController.NextView/PrevView)
   - DayHUD: vertical layout for vote buttons, results Text
   - JumpScarePanel: full-screen Image, initially disabled; attach JumpScare.cs and an AudioSource for the scare sound

Notes & next steps
- The prototype is intentionally minimal. You can extend it by adding:
  - RoomController to track whether a room is locked or being watched and cancel night kills accordingly.
  - Better AI: coordinated mafia kills, suspicion adjustments, and dialogue during day phases.
  - Visual polish: 2D sprites for rooms and characters, ambient audio, jump-scare animations.

Commit message
"Add Mafia×FNAF prototype scripts and README"
