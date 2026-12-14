[README.md](https://github.com/user-attachments/files/36308830/README.md)
# Piano

A small Unity project: a playable on-screen piano. Click a key and it plays that note.

## Keys

18 keys, one note each, from C up to F in the next octave:

| Octave | Natural keys | Sharp / flat keys |
|---|---|---|
| Lower | C, D, E, F, G, A, B | C#, D#, F#, G#, Bb |
| Upper | C1, D1, E1, F1 | C#1, D#1 |

## How to play

1. Open the project in Unity (see below) and open the scene `Assets/Piano.unity`.
2. Press the **Play** button at the top of the editor.
3. Click a piano key in the **Game** view with the mouse. The matching note plays.
4. Click as many keys as you like to play a tune. Press Play again to stop.

## How to get it working

### Requirements
- Unity Hub with a recent Unity 6 editor. The exact version is in `ProjectSettings/ProjectVersion.txt`; install that one.
- Uses the Universal Render Pipeline (URP), which comes with the project's packages.

### Steps
1. Clone or download this repository.
2. Open **Unity Hub**, click **Add > Add project from disk**, and pick the repository folder (the one that contains `Assets`, `Packages` and `ProjectSettings`).
3. Open it with the Unity version above. The first open takes a while because Unity rebuilds the `Library` folder. That is normal.
4. In the **Project** window, open `Assets` and double-click `Piano.unity`.
5. Press **Play**.

## How it works

- Each key is a cube named `btnC`, `btnC#`, `btnD` and so on, grouped under `Music_Note_Keys`.
- Every key has a `ConvertToButton` script. When the key is clicked, it calls a method on `MusicNotesCode` (for example `playNoteE`).
- `MusicNotesCode` sits on the `AudioGameObject` and holds a reference to one `Audio Source` per note.

## Troubleshooting

- **No sound:** check the Game view isn't muted (speaker icon at the top of the Game view), that your system volume is up, and that each `Audio Source` has a clip (see below).
- **Keys do nothing when clicked:** make sure you are clicking in the **Game** view while Play mode is on, not in the Scene view.
- **Pink or missing materials:** the project needs the URP package. Open **Window > Package Manager** and check that Universal RP is installed.
- **Scene opens empty or with "Missing" scripts:** the `.meta` files were not committed. Every file in `Assets` needs its `.meta` file next to it.

## Repository contents

Committed: `Assets/`, `Packages/`, `ProjectSettings/` and the `.gitignore`.
Not committed (Unity regenerates them): `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `.vs/`, `*.csproj`, `*.sln`.
