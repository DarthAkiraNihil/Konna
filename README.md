# Konna

![logo](./public/logo.png)

Yet another free and open-source game engine for roguelike games, that is,
in fact, simply a passion project of my dreams. Maybe it will turn into
something bigger than just a hobby.

It is the brand new version of [KonnaJ](https://github.com/DarthAkiraNihil/KonnaJ/),
that was named Konna before getting rewritten. This version uses C++ and C#
instead of Java.

## Feature list

- There are no features😭

The project roadmap can be seen [in this file](ROADMAP.md)

## The Core Principles, or the Project Philosophy

### The Hyperpurism

Konna should use as few dependencies as possible in its runtime.

A game engine is that piece of software that should remain stable. Using
libraries, code or other similar things couples it to an external vendor,
that bring some degree of unknowing, since that code in uncontrollable.

However, there are some exceptions, when it is allowed to use dependencies:

- That are not used in runtime, but in compile time: code generators, analyzers
  and the like;
- Test libraries: mocking, unit tests base, coverage calculations, assertions
  and the like;
- Native libraries and their loaders, that implement really low-level functionality:
  - Memory allocators (rpmalloc);
  - Application window management (SDL);
  - Low-level input handling;
  - Graphics API and their loaders (Vulkan and Volk, etc.).
- That provide functions that are a bit too hard to implement at the moment;

The list is not final and may change in future.

### The Hypertuningability

Konna must keep that design which allows to easily modify it to fit needs software
a particular rogulike game. However, one should keep it in mind that the engine
is especially for roguelike games, so some design solutions may limit possibilities
to use Konna for other types of games

### The Hyperindependency

I like to think that Konna follows hexagonal architecture in its core design. Though
it is more like a microkernel-and-plugins system, but it is just about terminology.

This does not cancel the fact that no engine module should know about other modules,
as well as the core should not know what modules are connected to it. To be more
specific, it is about that it does not define what modules to load, but modules
push themselves inside the core.

With this fact, it is also obvious that components should communicate with messages,
not with direct method calls.

## Project structure

```text
Konna/
├── Konna.Kernel/ // Konna Kernel (C++ part of the Core)
├── Konna.core/ // Konna Core (C# part of the Core that wraps Konna.Kernel)
├── CSharpTests // Tests for C# code of Konna
│   └── ...
└── ... // other source code
```

## Getting started

1. First of all, you need to clone this repository

   ```shell
   git clone https://github.com/DarthAkiraNihil/KonnaJ
   ```

2. Update repository submodules

   ```shell
   git submodule init && git submodule update --recursive
   ```

3. Run the setup script. It will install all required toolchains for the project
   2.1. Windows

   ```powershell
   ./setup.ps1
   ```

   2.2. Linux

   ```shell
       chmod +x ./setup.sh && ./setup.sh
   ```

   2.3. MacOS is not supported yet

## Building from source

I assure you there will be a convenient script for it. Nevertheless, there is still
a guide for it.

### Prerequisites

Alongside toolchains you have installed on Getting started, you also have to install:

- CMake with version 3.20 or above
- Ninja, compatible with CMake (sorry, I do not know the version)

So far these things are not installed by the setup script, so you should take care
of installing them yourself.

### Kernel

In order to build Konna.Kernel, you need to switch to the corresponding directory,
and select one of these CMake build presets:

- `konna-kernel-release-win`
- `konna-kernel-debug-win`
- `konna-kernel-release-linux`
- `konna-kernel-debug-linux`

You can note that presets names speak for themselves. They follow a template `konna-kernel-<build_type>-<platform>`.

Then you just run cmake and build the Konna.Kernel!

```shell

cd ./Konna.Kernel/
cmake --preset <selected_preset>
# for shared version of the kernel.
cmake <selected_preset> --target Konna.Kernel.shared
# or
# for static version of the kernel.
cmake <selected_preset> --target Konna.Kernel.static
```

### Core

So far it is not written yet, as I haven't tried to build the core yet.
When I do this, I will write a guide here.

## Project status

![Repobeats analytics](https://repobeats.axiom.co/api/embed/e94e0d2b3510ebb7c4ce253f4a245d58039e9519.svg "Repobeats analytics image")

## Contributing

See [contributing guide](.\docs\CONTRIBUTING.md) for more information
