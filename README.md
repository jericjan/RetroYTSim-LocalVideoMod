# Retro YouTube Simulator - Local Video Player Mod

## Pre-requisites
1. If compiling from source, you need [.NET SDK](https://dotnet.microsoft.com/en-us/download). No need if you just download from Releases.

## Installing
1. Get the latest win_x64 version of [BepInEx](https://github.com/BepInEx/BepInEx/releases)
2. Extract it to your `YouTubeRetro` folder
   - Should look like:
        ```
        BepInEx/
        doorstop_config.ini
        winhttp.dll
        ytretro.exe
        ```
3. Run the game once. It will generate necessary files. 
4. Edit `\YouTubeRetro\BepInEx\config\BepInEx.cfg`:
   1. Under `[Preloader.Entrypoint]`, change `Type = Application` to `Type = Camera`
5. Two ways:
   1. **Compile from source:**
      1. Clone this repo
      2. Run: `dotnet build -p:GameDir="YOUR_FOLDER_THAT_HAS_ytretro.exe" -c Release`
      3. Copy `bin\Release\net35\LocalVideoMod.dll` to `YouTubeRetro\BepInEx\plugins\LocalVideoMod.dll`
   2. **Download the DLL** from Releases and copy it to `YouTubeRetro\BepInEx\plugins\LocalVideoMod.dll`
6. Paste any MP4 video you want to `YouTubeRetro\ytretro_Data\StreamingAssets\.videos`
   - I recommend H.264 video and AAC audio for best compatibility. H.265 works but it could depend on your hardware
8. Launch game and enjoy!
   - `q <query>` to search for videos (`q *` to list all), `r <index>` to select it
