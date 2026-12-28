# Evolo Civolo

A small puzzle game for Android. You get a bare planet, a volcano, and a sky full of things to grab. Do the right things in the right order and it ends up with a city that can leave.

Everything you do makes the planet a bit older, so whatever is already there grows, cools down, leaks or starves. Water and magma run out. Most orders end badly, and there are 15 ways for a planet to end up.

## Controls

Anything with a white outline can be used. You can tap, drag, rub, hold, flick and trace, and you can spin the planet to pick what's under the sky. Hold the arrow to start over.

On desktop, the mouse does the same thing as a finger.

## Run

```
dotnet run --project Platforms/DesktopGL
dotnet run --project Platforms/WindowsDX
```

For Android, plug in a phone or start an emulator first:

```
dotnet build Platforms/Android -t:Run
```

It needs the Android workload (`dotnet workload install android`) and the Android SDK platform for API 36. If your SDK isn't where .NET looks for it, add `-p:AndroidSdkDirectory=<path>`.

## How it's made

* `Game/World` has the rules. It doesn't know about MonoGame. `World` is the whole planet in one value, and `Solver` knows if a planet can still make it to the good ending.
* `Game/View` draws it and reads the gestures. There are no images, everything is drawn with [Apos.Shapes](https://github.com/Apostolique/Apos.Shapes).
* `Game/Audio` makes the sounds from scratch when the game loads.

To save the battery, the game runs at 60 fps while something is happening, 30 fps when nobody touches it, then 15 fps, and it stops drawing after a minute and a half.

## Test

The tests solve the game. They check that the good ending can be reached, that every bad one can be found, and that playing at random never works.

```
dotnet test Tests
```

## Content

What's in the `Content` folder gets built when you build a platform. `Platforms/ContentBuilder/Builder.cs` picks what gets built and how.

## Debug

In vscode, you can debug the desktop versions by pressing F5.

## Publish

```
dotnet publish Platforms/DesktopGL -c Release -r win-x64 --output artifacts/windows
dotnet publish Platforms/DesktopGL -c Release -r osx-x64 --output artifacts/osx
dotnet publish Platforms/DesktopGL -c Release -r linux-x64 --output artifacts/linux
```

```
dotnet publish Platforms/WindowsDX -c Release -r win-x64 --output artifacts/windowsdx
```

For Google Play, sign the bundle with your own key:

```
dotnet publish Platforms/Android -c Release -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=<path> -p:AndroidSigningKeyAlias=<alias> -p:AndroidSigningKeyPass=env:<variable> -p:AndroidSigningStorePass=env:<variable> --output artifacts/android
```

Raise `ApplicationVersion` in `Platforms/Android/Android.csproj` for every upload.

## License

The code is under the MIT license. The font is [Lilita One](https://fonts.google.com/specimen/Lilita+One), under the [Open Font License](Content/lilita-one-license.txt).
