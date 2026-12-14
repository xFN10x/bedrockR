
<p align="center">
<img alt="bedrockR" src="https://bedrockr.xplate.dev/img/BrandingFullWShadow.png" height=""/>
<br/>
<img alt="GitHub Actions Workflow Status" src="https://img.shields.io/github/actions/workflow/status/xFN10x/bedrockR/gradle.yml"/>
<img alt="Hackatime" src="https://hackatime-badge.hackclub.com/U0923KXMGUR/bedrockR"/>
<img alt="Dependabot" src="https://img.shields.io/badge/dependabot-025E8C?logo=dependabot&amp;logoColor=white"/>
<img alt="Java" src="https://img.shields.io/badge/java-%23ED8B00.svg?logo=openjdk&amp;logoColor=white"/>
<a href="https://jitpack.io/#xFN10x/bedrockR"><img alt="JitPack" src="https://jitpack.io/v/xFN10x/bedrockR.svg"/></a>
<a href="https://hackclub.com/"><img alt="HackClub" height="20" src="https://assets.hackclub.com/flag-standalone.svg"/></a>

</p>
<p align="center">
A Minecraft Bedrock GUI-Based Addon maker, for Windows, Linux, and Mobile.<br/><br/>
<a href="https://www.youtube.com/channel/UCnEJG4HgBw91uNFuaZ2axyA">bedrockR YouTube Channel</a> | <a href="https://bedrockr.xplate.dev">bedrockR Website</a> | <b><a href="https://discord.gg/R2mrKxyGGB">*New* bedrockR Discord</a></b> | <a href="https://github.com/xFN10x/bedrockR-Mobile">bedrockR Mobile</a>
</p>

## Why?

Minecraft Bedrock Addons can be confusing, tedious, and annoying sometimes. bedrockR is what I'm hoping can eliminate
those challenges with a useful user interface, and regular updates. This project is heavily inspired by MCreator, and
how it doesn't have the best Bedrock modding in it.

> [!IMPORTANT]
> bedrockR is **still in alpha**, things can & will probably change and feedback is greatly appreciated!

**(A bedrockR tutorial is [on the wiki](https://github.com/xFN10x/bedrockR/wiki))**

> [!TIP]
> **Hey! I made a bedrockR discord server! Join [here](https://discord.gg/R2mrKxyGGB)**

## Installing

Since bedrockR is made in Java, it is available for any computer that can run Java 25.

You can download the Jar, AppImage, Deb, and Exe from the [releases section](https://github.com/xFN10x/bedrockR/releases).

> [!NOTE]
> Versions of bedrockR before a3.0 **do not include AppImage builds.**


Or, for an even simpler download, go to [the bedrockR Website](https://bedrockr.xplate.dev/download) to download the
latest version.

## Source Code

bedrockR is made with Java 25, and developed with [OpenJDK](https://openjdk.org/). If you don't know which OpenJDK
distro to use, use [Microsoft's](https://learn.microsoft.com/en-ca/java/openjdk/download#openjdk-25) (it's what I use.).

bedrockR (versions a1.0 - a1.5) were made in VSCode with the built-in Java extension, and it uses Gradle (with kotlin
DSL) for dependency management.

> [!IMPORTANT]
> bedrockR Mobile is a _separate program,_ read its source code instructions
on [its repository](https://github.com/xFN10x/bedrockR-Mobile)

### Maven

_(since a2.0)_
You can use bedrockR's addon creation code in your own java projects! This code can be used for:

- Porting bedrockR to other platforms
- Creating a CLI interface
- and more!

[![Jitpack](https://jitpack.io/v/xFN10x/bedrockR.svg)](https://jitpack.io/#xFN10x/bedrockR)

Click the badge above to go to the Jitpack page where it will tell you on how to use bedrockR on your project.

> [!WARNING]
> bedrockR versions released before a2.0 will not work on Jitpack, and are highly discouraged to be used as libraries

### Building

#### Installer (Windows Only)

For Windows, you can create an EXE installer to install bedrockR to your Program Files, and add registry entries.

You can do that by running `./gradlew :br-csharp:packageInstallerWin`. It out puts to `br-csharp/build/win-installer`.

#### Portable (Windows, Linux)

You can create portable versions of bedrockR for if you don't have Java 25 installed, and/or you don't want the jar.

For Windows, run `./gradlew :br-csharp:packagePortableWin`. This outputs to `br-csharp/build/win-portable/`.

For Debian/Ubuntu, run `./gradlew :br-csharp:packagePortableDeb`. This outputs to `br-csharp/build/deb-portable/`.

Also for Linux, you can create an AppImage using `./gradlew :br-csharp:packagePortableAppImg`. This outputs to `br-csharp/build/lin-portable/`.

#### Jar

You can build bedrockR as a Jar for convenience, or for if your platform doesn't support the native builds.

- Run the command: `./gradlew :core:shadowJar`

- Now you should be able to find the JAR in `core/build/builtJars`

#### Libraries

Since a2.0, bedrockR's codebase was reworked to be fully cross-platform. With the following command, you can make a JAR
with only the backend code. This means that you can port bedrockR to any device that can run Java 25.

Use `./gradlew :core:mavenJar` to make this jar. It will be found in `core/build/mavenLibs`.

**It's reccomended that you use the [Jitpack](https://jitpack.io/#xFN10x/bedrockR) maven repo to use this jar.**

> _bedrockR is not associated with Mojang AB, or Microsoft Corp._ <br/>
> _"Minecraft" and the Minecraft Logo are trademarks of Mojang AB._
>
>***bedrockR © Copyright 2025-26 xFN10x (Damien K.)***