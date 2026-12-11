# Assassin Game Project
Author: Niti Chaudhary

A third-person stealth-action prototype built in Unity 6 (URP) for CCT382. Parkour across a three-room level, drop onto guards from above with an air assassination dive, and avoid or fight guards driven by a five-state AI.

[**Video Showcase**](NitiC_CCT382_Final_Project_Demo.mp4) · [**Windows Build**](Milestone3Deliverables/Milestone3Build.zip) · [**Final Report**](NitiC_CCT382_Final_Project_Report.pdf)

![Dive kill](docs/Hero.gif)

## Contents

[Features](#features) · [Architecture](#architecture) · [Controls](#controls) · [How to run it](#how-to-run-it) · [Credits](#credits)

## Features

### Air assassination dive

Jump from a height onto a guard for a stealth kill, then chain into a second target.

- Three-state machine (Idle, Diving, Chain). A height check separates a true dive from a ground lunge.
- 1.5s chain window, 3s cooldown and a combo counter.
- Auto-aim to the nearest target in front of the player.
- Camera shake, hit particles, and whoosh and knife sounds that pitch up with the combo.
- Tuning values and events live in ScriptableObjects, so feel can be adjusted without recompiling.

![Dive and chain kill](docs/Dive_Chain.gif)

### Guard AI

Guards patrol waypoints, watch with a vision cone and react through five states. The cone and the sphere above each guard change colour with the state.

| State | Colour | Behaviour |
|---|---|---|
| Patrol | Blue | Walks through its waypoints |
| Alert | Yellow | Stops and faces where it saw the player |
| Investigate | Orange | Walks to the last known position, then looks around |
| Chase | Red | Runs at the player |
| Attack | Dark red | Stops, faces the player and hits on a cooldown |

Sight is a cone check (distance and angle) plus one raycast from the guard's eye to the player's chest, so walls and pillars block it. Guards cross the trench with a scripted jump arc over a NavMesh Off-Mesh Link.

| States and Line of Sight | Guard Trench Jump |
|:---:|:---:|
| ![Guard States and Line of Sight](docs/State_Line_Break.gif) | ![Trench Jump](docs/Jump_Link.gif) |

### Parkour
 
Run, jump and slide through the level, with dust and footsteps. Falls of more than 2 m trigger a hard landing with camera shake, a heavy thud and a short recovery where movement is slowed.
 
| Run and Jump | Slide and Hard Fall |
|:---:|:---:|
| ![Run and Jump](docs/Running_Jumping.gif) | ![Slide and Hard Fall](docs/Slide.gif) |
 
### Game flow
 
A shared health value and event drive the health bar. Reaching the goal room wins, running out of health loses, and `R` restarts the game.
 
| Win | Lose |
|:---:|:---:|
| ![Win](docs/Win.gif) | ![Lose](docs/Lose.gif) |

## Architecture

| Script | Role |
|---|---|
| `PlayerController` | Movement, jump, slide, landing effects, footsteps |
| `DiveController` | Dive state machine, targeting, chain, cooldown and damage immunity |
| `DiveConfigSO`, `DiveEventsSO` | Dive tuning values and events |
| `DiveAudio` | Whoosh and knife sounds with combo pitch |
| `GuardAI` | Five-state FSM, vision, NavMesh patrol, attack and off-mesh jump |
| `FloatVariableSO`, `GameEventSO` | Shared health value and health-changed event |
| `HealthTrigger` | Damage from enemies |
| `GameFlow` | Win and lose UI and restart |

## Controls

| Action | Input |
|---|---|
| Move / Run | `W` `A` `S` `D` |
| Jump | `Space` |
| Slide | `Ctrl` |
| Dive and chain kills | `F` |
| Restart | `R` |

## How to run it

Download the [Milestone 3 build](Milestone3Deliverables/Milestone3Build.zip), unzip it and run `CCT382_Milestone3.exe`.

## Credits

AI implementation reference: Millington, I. (2019). *Artificial Intelligence for Games* (3rd ed.). CRC Press.

### Animations: [Mixamo](https://www.mixamo.com/)

**Movement:** Fast Run, Hard Landing, Idle, Jumping, Running Slide, Walking

**Combat:** Stabbing, Stealth Assassination Kill, Stealth Assassination Death, Death From Right, Standing Death Forward

### Sound Effects: [Pixabay](https://pixabay.com/sound-effects)

| Sound | Author |
|---|---|
| Walking on Concrete | [freeeverythingxx-47251115](https://pixabay.com/users/freeeverythingxx-47251115/) |
| Jump Landing | [u_qqkrn9bn55](https://pixabay.com/users/u_qqkrn9bn55-52083300/) |
| Heavy Thud | [freesound_community](https://pixabay.com/users/freesound_community-46691455/) |
| Slide on Gravel | [floraphonic](https://pixabay.com/users/floraphonic-38928062/) |
| Whoosh Effect | [DRAGON-STUDIO](https://pixabay.com/users/dragon-studio-38165424) |
| Ground Impact | [universfield](https://pixabay.com/users/universfield-28281460/) |
| Metal Blade Slice 55 | [floraphonic](https://pixabay.com/users/floraphonic-38928062) |

### Particles

- [Particle Pack](https://kenney.nl/assets/particle-pack) by Kenney (hit effects)
- [Smoke Particle Assets](https://opengameart.org/content/smoke-particle-assets) by Kenney, via OpenGameArt.org (dust)

### Music

*Sahara Sunset – Oriental Relax (ambiance désert, flûte + oud)* by Djovan, used in the demo video. [Pixabay](https://pixabay.com/music/acoustic-group-sahara-sunset-oriental-relax-ambiance-d%C3%A9sert-fl%C3%BBte-oud-489155/)