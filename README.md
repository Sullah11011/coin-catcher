# Coin Catcher

A fast arcade game made in **Unity 6 (C#)**. Slide the paddle, catch the falling gold coins and dodge the red bombs. The longer you survive, the faster it gets.

**[Play it in your browser on Hugging Face](https://huggingface.co/spaces/Saadullah11011/coin-catcher)**

**[Download the Android app (APK)](https://github.com/Sullah11011/coin-catcher/raw/main/android/CoinCatcher.apk)**: on-screen touch controls, works offline, Android 7 and newer.

![Coin Catcher screenshot](docs/screenshot.png)

## How to play

| Action | Control |
|---|---|
| Move | A / D or Left / Right arrows |
| Move (mouse or touch) | Hold the mouse button or finger where you want the paddle |
| Restart after game over | R, Space or click |

- Gold coin: +10 points
- Red bomb: lose a life (you start with 3)
- Difficulty ramps up over time: objects fall faster and bombs become more common (20% rising to 45%)
- Your best score is saved between sessions

## Android app

[`android/CoinCatcher.apk`](android/CoinCatcher.apk) is a signed Android build of this game with on-screen touch controls. It runs the same HTML5 port as the browser version, full screen and offline.

To install it, download the APK on your phone and tap it. The first time, Android asks you to allow installs from that app (for example Chrome or Files).

## How it's built

The whole game is created from code at runtime, so there are no prefabs or art files to manage. A single `GameBootstrap` component builds the camera, player, spawner and game manager.

| Script | What it does |
|---|---|
| `GameBootstrap.cs` | Sets up the orthographic camera, player paddle, spawner and manager |
| `GameManager.cs` | Score, lives, high score (PlayerPrefs), difficulty curve and IMGUI HUD |
| `PlayerController.cs` | Keyboard plus mouse/touch-follow movement, clamped to the screen |
| `Spawner.cs` | Spawns coins and bombs with a rising spawn rate and bomb chance |
| `FallingObject.cs` | Falling movement, bomb spin and box-overlap catch detection |
| `SpriteFactory.cs` | Generates square and circle sprites in code |

## Open the project

1. Install **Unity 6000.6** (Unity 6) with the WebGL Build Support module if you want browser builds.
2. In Unity Hub choose **Add > Add project from disk** and select this folder.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

## Build for the web

Menu **Build > WebGL (browser build)**, or from a terminal:

```
Unity.exe -batchmode -quit -projectPath . -executeMethod WebGLBuildTool.Build -logFile build.log
```

The build is written to `Builds/WebGL` without compression, so any static host (Hugging Face Spaces, GitHub Pages, itch.io) can serve it.

## Web version

`web/index.html` is a faithful HTML5 port of this game (same level, rules and controls), so it runs instantly in any browser and powers the [Hugging Face Space](https://huggingface.co/spaces/Saadullah11011/coin-catcher). Open the file locally to play offline.

## Author

Made by **Saad Ullah**: AI engineer, trainer and game developer.
[GitHub](https://github.com/Sullah11011) · [Hugging Face](https://huggingface.co/Saadullah11011) · [LinkedIn](https://www.linkedin.com/in/saadullah-/)

Licensed under the MIT License.
