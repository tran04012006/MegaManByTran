# MegaMan By Tran

A 2D action-platformer game developed with Unity and C#, inspired by classic Mega Man games. The project combines traditional platforming and combat mechanics with a custom web interface, allowing players to experience the game directly in their browsers.

## Live Demo

**Play the game online:**

https://playmegaman.netlify.app

No installation is required. Open the website using a modern desktop browser to start playing.

## Project Overview

MegaMan By Tran is a game development project focused on building an interactive 2D action-platformer experience.

Players navigate different environments, overcome obstacles, fight enemies, defeat bosses, and unlock new levels.

The project also demonstrates the application of software engineering principles, game architecture, design patterns, and Unity WebGL integration with web technologies.

## Main Features

### Gameplay

- 2D character movement, jumping, and shooting.
- Multiple enemy types with different movement and attack behaviors.
- Three playable levels with different environments and challenges.
- Boss battles with specialized attack patterns.
- Health, damage, and score management.
- Checkpoint and game progression systems.
- Level unlocking based on player progression.
- Camera following and camera boundary management.
- Character animations and combat effects.

### User Interface

- Custom main menu.
- Loading screen.
- Checkpoint interface.
- Game-over interface.
- Player health bar and score display.
- Boss health bar.
- Pause and restart functionality.
- Sound effects and background music.
- Custom cursor.

### Web Integration

- Unity WebGL deployment.
- Custom HTML, CSS, and JavaScript interfaces.
- Communication between Unity and JavaScript.
- Preloading of web interface resources.
- Browser-based gameplay without installation.
- Static website deployment using Netlify.

## Technologies Used

| Technology | Purpose |
|---|---|
| Unity 6 | Game development engine |
| C# | Gameplay and application logic |
| Unity WebGL | Browser-based game deployment |
| HTML5 | Web interface structure |
| CSS3 | User interface styling |
| JavaScript | Web interaction and Unity integration |
| Git | Version control |
| GitHub | Source code management |
| Netlify | Website hosting and deployment |

## Software Architecture

The project applies several software design patterns to improve maintainability, modularity, and extensibility.

### State Pattern

Used to manage player states and separate character behaviors, such as:

- Idle
- Running
- Jumping
- Shooting
- Hurt
- Death

### Strategy Pattern

Used to separate enemy behaviors into interchangeable components, including:

- Movement strategies
- Attack strategies
- Enemy triggers

### Singleton Pattern

Used for centralized management systems, such as:

- GameManager
- SoundManager

### Component-Based Architecture

Unity components are used to separate gameplay responsibilities, including:

- Physics and collision detection
- Animation
- Health management
- Enemy behavior
- User interface
- Audio management

## How to Play

### Option 1: Play Online (Recommended)

1. Open a modern web browser, such as Google Chrome or Microsoft Edge.
2. Visit https://playmegaman.netlify.app.
3. Wait for the game resources to finish loading.
4. Select a level from the main menu.
5. Start playing.

A desktop or laptop computer with a keyboard is recommended.

### Game Controls

| Action | Control |
|---|---|
| Move left | A / Left Arrow |
| Move right | D / Right Arrow |
| Jump | W |
| Pause / Resume | Esc |

Refer to the in-game instructions for additional controls, including shooting and other gameplay actions.

## Installation and Local Development

Follow these instructions if you want to open, modify, or build the game from its source code.

### Prerequisites

- Unity Hub
- Unity Editor 6000.4.2f1
- Unity Web Build Support
- Git
- A modern web browser

Recommended code editors:

- Visual Studio
- Visual Studio Code
- JetBrains Rider

### Step 1: Clone the Repository

```bash
git clone https://github.com/tran04012006/MegaManByTran.git
cd MegaManByTran
```

### Step 2: Select the Development Branch

The repository contains multiple development branches.

To access the web integration branch:

```bash
git checkout WebUI
```

To access the gameplay development branch:

```bash
git checkout PlayerState
```

Use the branch that corresponds to the version you want to develop.

### Step 3: Open the Unity Project

1. Open Unity Hub.
2. Select Add Project.
3. Select the cloned MegaManByTran folder.
4. Open the project using Unity Editor 6000.4.2f1.
5. Allow Unity to import the required assets and packages.

### Step 4: Run the Game in Unity

1. Open the Assets/Scenes folder.
2. Select the appropriate starting scene, such as MainMenu or Welcome.
3. Click the Play button in the Unity Editor.

The game can also be tested by opening individual gameplay scenes.

## Build the Web Version

1. Open the Unity project.
2. Navigate to File > Build Profiles.
3. Select the Web platform.
4. Verify the required scenes in the Scene List.
5. Click Build.
6. Select a separate output directory.
7. Wait for Unity to generate the Web build.

The generated build contains runtime files such as:

- `.loader.js`
- `.framework.js`
- `.data`
- `.wasm`

Do not overwrite the existing custom HTML interfaces when generating a new Unity build.

## Run the Web Version Locally

After integrating the Unity Web build with the custom web interface, open a terminal in the website directory containing `index.html`.

If Python is installed, start a local HTTP server:

```bash
python -m http.server 8000
```

Then open:

http://localhost:8000

Do not open `index.html` directly using the `file://` protocol, because Unity WebGL requires an appropriate web server environment.

Ensure that the server provides the correct MIME types and compression headers for the generated Unity build files.

## Deployment

The production website is hosted on Netlify.

Production URL:

https://playmegaman.netlify.app

To deploy a prepared website folder using Netlify CLI:

```bash
npm install -g netlify-cli
netlify login
netlify deploy --prod --dir=.
```

Run these commands from the prepared deployment directory containing `index.html` and all required runtime resources.

To update an existing deployment, link the directory to the existing Netlify project before deploying.

## Project Structure

```text
MegaManByTran/
├── Assets/
│   ├── Scenes/
│   ├── Script/
│   └── Other Unity assets
├── Packages/
├── ProjectSettings/
└── README.md
```

The web integration branch additionally contains HTML and JavaScript files for browser-based gameplay.

## Current Development Status

- Level 1: Implemented
- Level 2: Implemented
- Level 3: Implemented
- Level 4: Under development
- WebGL integration: Implemented
- Online deployment: Available

## Future Improvements

- Additional levels and environments.
- More enemy types and boss battles.
- Additional weapons and gameplay mechanics.
- Improved performance and resource optimization.
- Improved browser compatibility.
- Further gameplay balancing and bug fixes.

## Author

**Ngo Bich Tran**

Student at the University of Information Technology
(VNU-HCM).

Major: Information Systems.

GitHub: https://github.com/tran04012006

## AI-Assisted Development

ChatGPT and OpenAI Codex are used as development assistance tools for:

- Software architecture discussions.
- Code generation and improvement.
- Debugging and troubleshooting.
- Web integration.
- Technical documentation.

## License and Disclaimer

This project is developed for educational and non-commercial purposes.

The Mega Man franchise and its associated characters,
trademarks, and original assets belong to their respective
copyright owners.

This project is an unofficial fan-made game and is not
affiliated with or endorsed by Capcom.

Public access to this repository does not automatically
grant permission to redistribute third-party assets.

## Links

- Play the game: https://playmegaman.netlify.app
- Source code: https://github.com/tran04012006/MegaManByTran
