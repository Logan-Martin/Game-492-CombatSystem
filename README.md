# 3D Combat System

Github Repo for my GAME 492 project, a 3d combat system inspired by Bayonetta. 

---

### Updates:

##### Most Recent Update: [12/9/2026]
```
After Meeting Notes - For the Future!:
- Describe systems more thoroughly, the specs, what i want from the systems rather than what the systems lend itself to or restrict me to as per Roblox
	- walk through what the feature looks like from A to B [what happens when XYZ]
- like for digging example [cool ideas: explicit going from gliding to digging slam attack, attacking auto when letting go of digging when under enemy not attack button, enemy grabbing from under ground]  
- a high-level system would be good for this combat system. like an overall Character state machine so those edge cases aren't so much an issue. Refactoring.
```

```
Before Meeting - Ideas to do:
X Make dodge actually move player backwards 
X Fix bug of getting hit during attack breaking player movement
X Add Hazard avoidance from GAME 330 lab 3
X Fix bug where attacking on spawn/1st time? plr hits the floor?
X Fix bug where enemies spawn at same spawner for some reason instead of their designated spawn points
X Fix bug where Dodging wouldn't clean up player attacks
X Juice it UP!
    X Sound FX [Punching, dodge]
    X Slow time? w/ Animation Events like Lab 11 
X Enemy Turn player positions around player waitingForAttack
    - Notes: could do gameObj points?, have manager for if a spots taken, GetClosestOpenSpot() that can return NULL on spots full
        - this logic called for move closer to player, IG, as in that EnemyState of approachTarget
            - in Bayonetta, at least one enemy tries to get behind the player
X NavMesh for enemies
    - Note: can tweak settings in NavMeshAgent under Enemy Prefab
- Resetting Ability for Player [Health, teleport?, reset waves]
    - Reset waves is a bigger task
```

<details>
<summary>Previous Updates (Click to Open Dropdown)</summary>


<details>
<summary>Template Dropdown [Ignore]:</summary>

```
hiya!
```
</details>





<details>
<summary>12/2/2026: Before Meeting</summary>

```
Ideas to do:
- Dodge roll [like Bayonetta]
    - Notes: 
        - How it works there:
            - mostly backwards dodge
            - minimal control of directional dodging right/left?
        / designers will want to identify i-frames
    - Task List:
        X Backflip Anim
        X Animation State Transition w/ Trigger
        X Input for dodging in PlrMovementInput.cs & Added to PlayerInput Action [Gamepad & Keyboard]
        X Dodge State
        X Fire AppliedRootMotion backward
        X Fix up AppliedRootMotion logic to be based on time, not speed. +helper function to calculate w/ dist / time = speed
        
        Notes: 
        - annoying bugs! [fixed a dodge soft lock. now there's an attacking soft lock w/ hurrKick]
        - Limitation of system [Move()] makes it so I can't move backward?
- Or Juice it UP!
    - Hitstop
    X Dissolve shader on death
    X Can use a Disolve Shader for UNITY URP online resource [try to implement it]
- Enemy Turn player positions around player waitingForAttack
- !! NavMesh for enemies

Next Meeting [December 2nd]:
Merge Conflicts. Choices: choice either version, merge for text-based.
```
</details>


<details>
<summary>11/20/2026: After Meeting</summary>

```
Ideas to do:
!! - NavMesh for enemies
Dodge roll [like Bayonetta]
bigger ask but go into the game, see the core features, implement it
designers will want to identify i-frames
Or Juice it UP!
Hitstop
!! - Dissolve shader on death
Can use a Disolve Shader for UNITY URP online resource [try to implement it]
Enemy Turn player positions around player waitingForAttack

Next Meeting [December 2nd]:
Merge Conflicts
Choices: choice either version, merge for text-based. 
```
</details>


<details>
<summary>11/20/2026: Before Meeting</summary>

```
Task Case:
WAVE 1
    Spawn two enemies in front of player
        - designers want to place spawn points explicitly
        - by the way, I'd want to be able to pick different spawn points to use per wave (or have option to reuse spawn points)
        - draw gizmos for my spawn points
    Once both defeated, complete wave
    NOTE: Between waves, wait ~1.5 seconds

WAVE 2
    Spawn two in front of player
    Spawn one behind player

WAVE 3
    Spawn two in front of player
    Spawn one behind player
 
    Keep total population of enemies at 3 until 10 enemies have been spawned this wave

WAVE 4
    Spawn three in front of player
    Spawn two behind player
 
    Keep active population of enemies at 5 until 90 seconds have passed
================
So the To Do:
X Make the SpawnPoint Prefab use a Gizmo in the Scene editor instead of red cube
X Make EnemyWave_Group Serializable
X Allow designers to set GameObjs for Group & per Wave w/ option to use Group one as default
X Wave 1 Implementation w/ new changes
----
X Make Killing Enemy that was Spawned for Wave Increment Condition for Wave!!
X Enemy clean up on enemy itself
X Make system transition from one wave to next when complete, if another in list of Group
X Implement cooldown between waves [make a EnemyWaveState for in CountDown]
X Make SetEnemyWaveState function [state machine w/ switch case]
X Wave 3 Use Case Implementation // EnemyCountToKill w/ Population
X/ Wave 4 Use Case Implementation // TimeBased Spawning w/ Population
Caveat: Completed timer check based on Enemy killing, and doesn't kill enemies on field or wait for them to be killed to "Complete" the event. Focus on time.
```
</details>



<details>
<summary>11/18/2026:</summary>

In short, wave 1 works w/ the new Serialized field for a custom WaveGroup in the editor. 
I haven't made the transitioning logic. There's the Gizmo, and some fun connection logic for dealing w/ enemy death events.

```
Task Case:
WAVE 1
    Spawn two enemies in front of player
        - designers want to place spawn points explicitly
        - by the way, I'd want to be able to pick different spawn points to use per wave (or have option to reuse spawn points)
        - draw gizmos for my spawn points
    Once both defeated, complete wave
    NOTE: Between waves, wait ~1.5 seconds

WAVE 2
    Spawn two in front of player
    Spawn one behind player

WAVE 3
    Spawn two in front of player
    Spawn one behind player    
    
    Keep total population of enemies at 3 until 10 enemies have been spawned this wave

WAVE 4
    Spawn three in front of player
    Spawn two behind player    
            
    Keep active population of enemies at 5 until 90 seconds have passed
------------
So the To Do:
X Make the SpawnPoint Prefab use a Gizmo in the Scene editor instead of red cube
X Make EnemyWave_Group Serializable
X Allow designers to set GameObjs for Group & per Wave w/ option to use Group one as default
X Wave 1 Implementation w/ new changes
/ Make Killing Enemy that was Spawned for Wave Increment Condition for Wave!!
- Make system transition from one wave to next when complete, if another in list of Group
- Implement cooldown between waves
- Wave 3 Use Case Implementation // EnemyCountToKill w/ Population
- Wave 4 Use Case Implementation // TimeBased Spawning w/ Population
```
</details>


<details>
<summary>11/13/2026: After Meeting [Spec for Wave System]</summary>

```
WAVE 1
    Spawn two enemies in front of player
        - designers want to place spawn points explicitly
        - by the way, I'd want to be able to pick different spawn points to use per wave (or have option to reuse spawn points)
        - draw gizmos for my spawn points
    Once both defeated, complete wave
    NOTE: Between waves, wait ~1.5 seconds

WAVE 2
    Spawn two in front of player
    Spawn one behind player

WAVE 3
    Spawn two in front of player
    Spawn one behind player    
    
    Keep total population of enemies at 3 until 10 enemies have been spawned this wave

WAVE 4
    Spawn three in front of player
    Spawn two behind player    
            
    Keep active population of enemies at 5 until 90 seconds have passed
```
</details>


<details>
<summary>11/13/2026: Before Meeting</summary>

```
To Do [Game 492]:
/ Spawn system w/ waves
   X [WaitingForWave, WaveInProgress, WaveComplete...] [Create diagram]
   - Doesn't currently update/increment conditions to move to next wave if one in sequence
X Score values for Enemy Turn System [Implementing it into score system] [Spreadsheet yay]

===========
Bugs to fix up also:
X Plr can still move around on death. Note no way to revive player yet.
X Enemies don't stop attacking dead Plr
X Enemy use of TargetSyst.cs is wrong implementation wise. Not account for Plr. Currently based on Null so Fwd direction when punching with AppliedRootMotion.
X Player could attack when dead
```
<img width="1068" height="522" alt="image" src="https://github.com/user-attachments/assets/198681de-55d8-4fe2-b18e-1762cdf9a4e8" />

</details>


<details>
<summary>11/4/2026:</summary>

```
To Do [Game 492]:
- Spawn system w/ waves [state machine]
   - [WaitingForWave, WaveInProgress, WaveComplete...] [Create diagram]
- Score values for Enemy Turn System [Spreadsheet yay]

===========
Bugs to fix up also:
- Plr can still move around on death. Note no way to revive player yet.
- Enemies don't stop attacking dead Plr
- Enemy use of TargetSyst.cs is wrong implementation wise. Not account for Plr. Currently based on Null so Fwd direction when punching with AppliedRootMotion.

===========
Ideas:
- stand up sometimes, take breaks, WHITEBOARDS
- for variables don't abbreviate where I dont need to. Syst vs System.
```
</details>


<details>
<summary>11/3/2026:</summary>

```
Ideas for Ind. Study:
* Bayonetta-Inspired Enemy Turn System Implementation
* NavMesh for where enemy should go
* Weights or smth to say like 8 cardinal points to be in front of, behind, etc. the player for enemies
* Jumping for player stuff how that connects to everything
```
</details>



<details>
<summary>10/20/2026:</summary>

```
To DO:
X Hit particles parenting
    X Don't spawn particles if not hitting [and if punching dead enemy]
X Make hitboxes transluscent
X Check root rotation on all attack animations
X First attack: reduce startup frames
X Hit react animation too slow, speed it up
X Stop allowing punch resurrection. If enemy dead, can't attack.
X Make plr move during punch even without target
X Stop free movement on hurricane kick
    [didn't have start & end events]
```
</details>


<details>
<summary>10/16/2026:</summary>

```
- Hit particles parenting
    - Don't spawn particles if not hitting
- Make hitboxes transluscent
- Check root rotation on all attack animations
- First attack: reduce startup frames
- Hit react animation too slow, speed it up
- Stop allowing punch resurrection
- Move during punch even without target
- Stop free movement on hurricane kick
```
</details>


<details>
<summary>10/14/2026:</summary>

```
GOAL: Combat what feel good
    X Lock on to "best" target (face towards best target)
        X Multiple targets required
        X "Best": closest living enemy
        / Should be a max distance for lock on (i.e. possible for no target to be "best") [Auto by implementation of Tigger-Based List of potential targets]
        / Sans target, apply root motion in forward direction [LookAt() to is to this, but seems to be lerp'd by the movement controller to override]
    X Root motion during attack anims
        / MIN(distanceToTarget, maxRootMotionOfAttackAnim) [subtracts vectors, max auto by trigger removal]
    / Bigger max root motion for opening attack [auto by impl. but not customizable by a per-attack design]
        - More generous hitbox


    X Play some Bayonetta
```
</details>


<details>
<summary>10/9/2026:</summary>

```
GOAL: Combat what feel good
    - Lock on to "best" target (face towards best target)
        - Multiple targets required
        - "Best": closest living enemy
        - Should be a max distance for lock on (i.e. possible for no target to be "best")
        - Sans target, apply root motion in forward direction
    - Root motion during attack anims
        - MIN(distanceToTarget, maxRootMotionOfAttackAnim)
    - Bigger max root motion for opening attack
        - More generous hitbox


    - Play some Bayonetta
```
</details>


<details>
<summary>10/8/2026:</summary>

```
things:
X can't attack while walking
    X now attack doesn't transition / play the 2nd or 3rd attack
X both hand hitboxes are active when only the one based on the attack should be
    X no way to differentiate between --> add str param to anim event
X tornado attack doesn't have a hitbox
X make enemy a Prefab [curr has overrides also]
X make enemy respond to being hit
    X Enemy not playing taking hit animation
        X this is bc there's no distinction between when a player is attack --> hurtbox & hitbox tags w/ rigidbody on hurtboxes
    X Play death anim when health @ 0
    X particle cloned w/ play on Awake w/ a free VFX asset from asset store
```
</details>

<details>
<summary>10/7/2026:</summary>

```
things:
X can't attack while walking
    X now attack doesn't transition / play the 2nd or 3rd attack
X both hand hitboxes are active when only the one based on the attack should be
    X no way to differentiate between --> add str param to anim event 
X tornado attack doesn't have a hitbox
X make enemy a Prefab [curr has overrides also]
- make enemy respond to being hit
    - Taking Hit Animation not played when hit
        - okay it does, but only for player when touching enemy.
            - this is bc there's no distinction between when a player is attack
                - the better implementation, i think, than a simple "is attacking" is an attackData with damage data and whatnot [maybe stun]
                - ofc, baby steps
    - No death animation on death (HP not going down? Or condition incorrect? Or collision incorrect?)
    - particle w/ emit?

---------------------------
De-janking Proposals:
- what's the jank:
- what's a way to solve the jank?

- ideas:
    - in psychonauts, it felt like inputs were lined up.
    say spamming attack, and it'd do the two attacks if i pressed within a window [of maybe the recovery of the first attack anim].
```
</details>

<details>
<summary>9/30/2026:</summary>

```
Toggle hitboxes on Action
    Hit Collision / Hit Response
    Use Prefab Variant for enemy

    List of De-janking Proposals
        Identify what is jank?
        Propose fix for said jank
```
</details>


<details>
<summary>9/23/2026:</summary>
	
```
Dieterich Method
    1: Make a test case
        a) Make it as simple as possible (KISS - Keep It Simple, Stupid)
        b) "When I do X, Y will happen"
        c) Start by implementing X
        d) Define your Y
    2: Implement / Fix to get Y to happen
    3: Goto 1 until test is cleared
        a) DO NOT implement anything else!!!!
        b) DO NOT task switch (unless you're being careful)

X Play Idle Anim
X Idle anim not looping
- Play walking anim when walking (gotta Blend!)
- Walking animation doesn't exist!
X Punch animation not playing when pressing X button 
- Attack combo not playing
- Hitboxes not toggling based on attack anims
- Taking Hit Animation not played when hit
- No death animation on death (HP not going down? Or condition incorrect? Or collision incorrect?)
```
</details>
	
<details>
<summary>9/16/2026:</summary>

```
- To Do:
   - Need hitbox on arms and toggle them based on action state
   - Animation transition actually playing [need begin transition and transition back to start. watch out for conditions]
   - Moving Forward:
      - Target dummy w/ Health & OnTrigger Event w/ good feedback [make feel like we're act punching the thing]
         - Say an animation for death, one for taking a hit, and idle  
```
</details>


<details>
<summary>9/15/2026:</summary>

```
   - Added Animations to Animator w/ Transition [Triggers]
   - This is done by having the Animator open, selecting an animation asset [under FBX asset imported], right-clicking inside the Animator, and adding by Selection.
   - Then add a transition of Trigger or Bool or other type. Right-click the AnyState node in Animator, select option to make transition. Unity does most work automatically.
   - Click on Arrow transition made, scroll down to Condition, and add respective transition Trigger or other Type. 
```
</details>

<details>
<summary>9/10/2026:</summary>

```
- Added PlrAttackSystem script w/ time-sensitive chain outputs
- Key thing to work on next: Animation phases w/ animation events. Enum started w/ phases. 
- Cleaned up previous day's formatting.
- Looked at the params of context from ```InputAction.CallbackContext```
	- Unity Docs: [https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/api/UnityEngine.InputSystem.InputAction.CallbackContext.html](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/api/UnityEngine.InputSystem.InputAction.CallbackContext.html)
```
</details>


<details>
<summary>9/9/2026:</summary>

```
- Notes:
   - Use the same button for punch, cross, and hurricane kick. Change in attack based on presses in succession.
   - (!) It's possible to bake movement into animation but can shouldn't for ease of changing that
   - (!) Have a way to define when animation attack is Active [where the hitbox is] Active frame window.
	 - (!) put cube hitbox on Armature -> fist/arm 
   - (!) When in attack animation, no movement
   - idea of combo. Within a certain amount of time allow combo.
- Goal: Implement attack that changes animation based on presses of the same button in succession 
```
</details>


<details>
<summary>9/8/2026:</summary>

```
- Goals:
   - [Done] (!!) Convert Jammo input to use NewInputSystem (Currently uses Old System [Non-GUI-Based])
      - Gamepad support automatic* if done w/ New InputAction system
   - [Watched a video on it] (!) Look into Cinemachine [dependency for Jammo]
   - [Found & Downloaded 3 anims. Not Sure how to Implement] (!) Collect animations for character actions [3x attack animations] [Mixamo link: [https://www.mixamo.com/#/?genres=Combat](https://www.mixamo.com/#/?genres=Combat)]
   - Later Goal: Adding combo attacks
- Notes:
   - The "NewInputSystem" is actually more like 5 years old w/ a variety of implementation techniques. Global custom script, use of Global InputAction system, use of shorthand Classes like Mouse/Keyboard, a generated C# class [most known to me atm], and likely more I'm unaware of. Additionally, there's the system before the "New" one, "Old", as well as a GUI-Based input system. Likely other systems as well.
        - [Using] "New" InputAction-Based System covered here: [https://www.youtube.com/watch?v=Yjee_e4fICc](https://www.youtube.com/watch?v=Yjee_e4fICc)
        - [Not Using] "New" Shorthand Class conversion from Old system to New covered here: [https://www.youtube.com/watch?v=Q7NFzES5GMU](https://www.youtube.com/watch?v=Q7NFzES5GMU)
    - New InputAction Implementation Notes:
      - Config. Or Create New Input Action: [Project Settings --> Input System Package]
         - Press + button beside Action. Binding must be made per ControlScheme [Keyboard, Touch, Gamepad, etc.].    
      - Horizontal & Vertical Movement Vectors: [in JammoChar/Scripts/MovementInput.cs]
          - Old Code:
              - ```InputX = Input.GetAxis ("Horizontal");```
              - ```InputZ = Input.GetAxis ("Vertical");```
          - New Code:
              - ```
                public Vector2 playerInput_MovementVector;
                // and then assignment where needed within existing code.
                // InputX = playerInput_MovementVector.x;
                // InputZ = playerInput_MovementVector.y;
                
                public void UpdateInput_PlayerMovementVector2(InputAction.CallbackContext context)
                {
                   playerInput_MovementVector = context.ReadValue<Vector2>(); // read from context as a Vector2, as is the type
                }
                ```
      - Eye Position Switching [4 total] [in JammoChar/Scripts/CharacterSkinController.cs]
          - Old Code: ```Input.GetKeyDown(KeyCode.Alpha1)``` [x4 w/ switch per direct Keycode]
          - New Code:
             - ```
               // [x4 w/ switch per InputAction - Normal, Happy, Angry, Dead states *in order. Now using 1-4 w/ Keyboard. D-Pad (Up, Left, Right, Down *in that order) w/ Gamepad]
               public void ChangeEyesOnInput_Normal(InputAction.CallbackContext context) // event connected to EventSystem GameObj. -> PlayerInput
               {
                  if (context.performed) { // if statement to stop x3 [start, performed, end] firing
                     //ChangeMaterialSettings(0);
                     ChangeEyeOffset(EyePosition.normal);
                     ChangeAnimatorIdle("normal");
                  }
               }
               ```    
```
</details>



</details>
