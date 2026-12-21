# Oflayn AI

[O'zbekcha](README.md) | **English** | [Русский](README.ru.md)

An installer and control panel for running a large language model (Qwen4, Gemma 4) on your own computer, offline. For Windows, Linux and macOS.

The program checks your hardware, suggests a suitable model, downloads and installs the server and the model, then lets you start, stop, pause and configure it. The model runs on a [llama.cpp](https://github.com/ggml-org/llama.cpp) server and is exposed as an OpenAI and Anthropic compatible API at `http://127.0.0.1:1234`.

Once the model is downloaded, no internet connection is needed. Your prompts never leave the computer.

The interface is available in Uzbek, English and Russian.

## Features

- Detects the GPU and memory and recommends a model that fits
- Downloads the model: resumes after interruptions and verifies the SHA-256 hash of every file
- Runs the model as a background service, with no terminal window left open
- Start, stop, restart, timed pause (30 minutes, 1 hour, 2 hours)
- The model sleeps when idle and frees memory; it wakes up on the first request
- Starts automatically with the computer
- Switch to another model (downloaded on demand)
- Open Claude Code with the local model
- Browser control tool for Claude Code (Playwright MCP)
- Install [Strata](https://github.com/Niko1221/Strata)
- Interface in three languages: Uzbek, English, Russian

## Requirements

| | Minimum | Recommended |
|---|---|---|
| System | Windows 10/11 x64, Linux (with systemd) x64/ARM64, or macOS (Apple Silicon: M1 and newer) | |
| RAM | 16 GB (for the small Gemma) | 64 GB (for Qwen4 35B Q4) |
| GPU | not required (runs slowly on the CPU) | NVIDIA, 12-16 GB or more |
| Disk | 10 GB | 45 GB |

NVIDIA cards run through CUDA; AMD and others through Vulkan.

## Models

| Model | Size | Memory needed* | Notes |
|---|---|---|---|
| Qwen4 35B Q4 | 36 GB | 25 GB | Best answer quality |
| Qwen4 35B Q3 | 29 GB | 19 GB | Slightly lower quality |
| Qwen4 35B Q2 | 23 GB | 14 GB | For weaker computers, more mistakes |
| Gemma 4 31B Q4 | 20 GB | 22 GB | Google model, the largest |
| Gemma 4 26B-A4B Q4 | 18 GB | 20 GB | Google model, the fast variant |
| Gemma 4 12B Q4 | 7.6 GB | 10 GB | For mid-range computers |
| Gemma 4 E4B Q4 | 6.3 GB | 7 GB | The lightest |

\* Roughly: (RAM − 7 GB) + (GPU memory − 1.5 GB) should not be less than this number.

Every model can also read images (the mmproj file is downloaded with it).

## Installing on Windows

1. Download `OflaynAIOrnatish.exe` from the [Releases](../../releases/latest) page.
2. Run it. The program is not code-signed, so Windows may warn "Windows protected your PC": **More info → Run anyway**.
3. Choose the model and the folder (by default `C:\Users\YOU\OflaynAI`) and press **Install**.
4. When the download finishes, the panel opens and the model starts. An **Oflayn AI** shortcut appears on the desktop.

Language: choose it from the list in the top right corner of the installer window, or at the bottom of the panel (O'zbekcha, English, Русский). The window reopens in that language; the model is not touched.

Updating: run the new `OflaynAIOrnatish.exe`. The model and settings are kept; nothing is downloaded again.

Uninstalling:
1. In the panel press **Stop**, then close the panel: right-click the icon next to the clock and choose **Exit the program**.
2. In Task Scheduler delete the **Oflayn AI Server** and **Oflayn AI** tasks.
3. Delete the install folder (`OflaynAI`) and the desktop shortcut.

## Installing on Linux and macOS

Both use the same file. Only Python 3.8+ is required (plus systemd on Linux); no extra packages are installed.

```bash
curl -LO https://github.com/doston-usmonov/oflayn-ai/releases/latest/download/oflayn-ai
python3 oflayn-ai install
```

The installer asks which model you want, downloads everything into `~/.local/share/oflayn-ai` and puts the `oflayn-ai` command into `~/.local/bin`. Unattended install: `python3 oflayn-ai install --model=7 --yes` (the number follows the order of the table above).

The installer asks for the language first; you can also pass `--lang=uz`, `--lang=en` or `--lang=ru`. Change it later with `oflayn-ai set lang en` or from the list at the bottom of the panel.

**macOS specifics:**

- Apple Silicon only (M1 and newer); Intel Macs are not supported. The model runs through Metal.
- The first time `python3` is called, macOS may offer to install the "Command Line Tools": accept, then run the command again.
- Files go to `~/Library/Application Support/OflaynAI`, the model runs as a launchd service, and a link to the panel (**Oflayn AI**) appears on the desktop.
- Memory is unified on a Mac, so the whole model has to fit in RAM. Roughly: 16 GB — Gemma 4 12B, 32 GB — Gemma 4 31B, 64 GB — Qwen4 35B Q4.
- Strata: the `.dmg` is downloaded and opened; you drag it to Applications yourself.

Installing to another folder: `OFLAYN_AI_HOME=/big/disk/oflayn-ai python3 oflayn-ai install`

### Commands

| Command | What it does |
|---|---|
| `oflayn-ai status` | State, speed, memory |
| `oflayn-ai start` / `stop` / `restart` | Start, stop, restart |
| `oflayn-ai pause 30` | Pause for 30 minutes, then start again automatically |
| `oflayn-ai models` / `use 4` | List models, switch to another one |
| `oflayn-ai set context 65536` | Context size |
| `oflayn-ai set sleep 30` | Minutes of idle time before sleeping (0 = never) |
| `oflayn-ai set thinking on` | Think before answering |
| `oflayn-ai set lang en` | Interface language: `uz`, `en` or `ru` |
| `oflayn-ai autostart on` | Start with the computer |
| `oflayn-ai open` | Open the control panel in a browser |
| `oflayn-ai claude [folder]` | Open Claude Code with this model |
| `oflayn-ai browser clean` | Browser control tool (`off`, `clean`, `own`) |
| `oflayn-ai strata` | Install or open Strata |
| `oflayn-ai log` | Server log |
| `oflayn-ai uninstall [--purge]` | Uninstall (`--purge`: together with the models) |

On a server without a desktop, reach the panel over SSH: `ssh -L 8765:127.0.0.1:8765 user@server`, then open `http://127.0.0.1:8765/` on your own computer.

Updating: download the new file and run `python3 oflayn-ai install` again. The server keeps running.

## Using the model

**Chat in the browser:** the "Chat in browser" button in the panel, or `http://127.0.0.1:1234`.

**With Claude Code:** the "Open Claude Code" button in the panel on Windows, or `oflayn-ai claude` on Linux and macOS. Claude Code must be installed separately: <https://claude.com/claude-code>

**From your own program (OpenAI API):**

```bash
curl http://127.0.0.1:1234/v1/chat/completions -H "Content-Type: application/json" -d '{"messages":[{"role":"user","content":"Hello"}]}'
```

The Anthropic API is available too: `http://127.0.0.1:1234/v1/messages`. No key is required; any value works. The model name is `qwen4-35b-a3b`, or for a Gemma model something like `gemma-4-e4b` (shown in the panel).

The server answers up to 4 requests at once; the context is shared between them.

## Browser control

When enabled, Claude Code can open websites, click and read them. Chrome, Edge or Chromium must be installed.

- **Clean window** (recommended): a new, empty browser opens; your accounts are not touched.
- **My own browser**: connects to the browser you use. You install the "Playwright Extension" in it yourself. Warning: in this mode the model can act on behalf of the accounts you are signed in to (mail, bank).

## Security

- The server listens only on this computer (`127.0.0.1`). On Linux and macOS, `oflayn-ai set host 0.0.0.0` opens it to everyone on the network without a password: use it only on a trusted network.
- The URL, size and SHA-256 hash of every downloaded file (server, models, Node.js, Playwright, Strata) are pinned in the code; a file that does not match is deleted.
- Files come from official sources: GitHub (llama.cpp, Strata), Hugging Face (models), nodejs.org, npm.
- The browser panel on Linux and macOS listens only on the local address and accepts commands only with a secret token.
- The Windows installer and the Strata installer are not code-signed.

## Troubleshooting

- **"Port 1234 is in use"**: another program (for example LM Studio) holds port 1234. Close it or turn off its server.
- **The model is very slow**: it does not fit into the GPU and RAM. Choose a lighter model or reduce the context.
- **The first answer is slow**: the model was asleep and is being loaded back into memory (10-30 seconds).
- **Linux, macOS: `oflayn-ai` not found**: `~/.local/bin` is not in PATH. Open a new terminal or type the full path.
- **Linux: the model does not start when the computer boots**: `sudo loginctl enable-linger $USER`

## Building from source

Windows (nothing extra to install; the C# compiler built into Windows is used):

```powershell
powershell -ExecutionPolicy Bypass -File windows\build.ps1
```

Result: `windows\OflaynAI.exe`. The installer and the panel are the same file; on a computer where it is not installed yet, it opens as the installer.

The Linux and macOS version is a single Python file, `linux-macos/oflayn-ai`; there is nothing to build.

## Layout

```
windows/   Lang.cs (languages), Server.cs (service and settings), Setup.cs (catalog, downloads, installer window),
           Panel.cs (control window), Browser.cs, Strata.cs, start-server.ps1
linux-macos/  oflayn-ai (installer, commands and browser panel)
```

## Tested on

- Windows 11, RTX 5060 Ti 16 GB, 64 GB RAM: Qwen4 35B Q4 and Gemma 4 E4B.
- Linux: Gemma 4 E4B on WSL Ubuntu 24.04. Not yet tested on a real Linux machine, an AMD GPU or ARM.
- macOS: **not yet tested on a real Mac.** The Mac-specific code has only been checked in a simulated environment. If you try it, please report the result in Issues.

## Built on

[llama.cpp](https://github.com/ggml-org/llama.cpp), [Qwen4](https://huggingface.co/Qwen/Qwen4-35B-A3B), Gemma 4, [Playwright MCP](https://github.com/microsoft/playwright-mcp), [Strata](https://github.com/Niko1221/Strata).

## License

[MIT](LICENSE). The downloaded models and programs have their own licenses.
