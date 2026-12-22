# Konna roadmap

## Disclaimer

This roadmap is not final and may change in the future.
Even in upcoming versions, yes.

## v. 0.1.0 (or 0.7.0, if we contunue from KonnaJ) - The New Beginning

- [ ] Reject Java, embrace C++ and C# (set up project environment for using these
      languages, i.e. build, tests etc.)
  - [ ] Setup CI pipeline for testing on Windows and Linux
  - [ ] Setup CI pipeline for linting and stylechecking Konna.Kernel (C++)
- [ ] Add an abstraction over memory allocation and raw memory
      structures (C++ and C#)
  - [ ] Make that allocator use `rpmalloc`
- [ ] Implement very-very base application bootstrapping via Konnex - Konna eXecutor
      (just like in old DOOM)
  - [ ] Implement Konnex itself with nethost embeeding and loading the Konna.Core
  - [ ] Implement bootstrapping that starts a game passed to Konnex cmdline with
        Konna.Core
- [ ] Implement a `KValue` model for easy (de)serialization without
      coupling to a specific format
  - [ ] Port KStandardJson* classes from KonnaJ with fitting into `KValue` API
- [ ] Port DI system from KonnaJ
- [ ] Port component infrastructure (that is `KModule` now) from KonnaJ
- [ ] Port `KFrameTaskSystem` from KonnaJ
  - [ ] Add support for task graphs. Use native memory for storing them
- [ ] Implement `KLogger` with async log dumping with `KFrameTaskSystem`
- [ ] Add base editor infrastructure
  - [ ] Add the feature to start an editor with Konnex (with a game or not)
  - [ ] Add immediate-mode GUI abstraction over Dear ImGui (not direct biding)
  - [ ] Add some very basic (?) classes for editor UI rendering
  - [ ] Add feature to create an empty project
- [ ] Ahh, yes, custom collections
  - [ ] Add custom classes and interfaces for collections in C# code,
        but implement them using standard collections.
        They will be replaced with own much later

## v. 0.2.0 - Väinämöinen

- [ ] Implement ECS. No dependencies
  - [ ] Integrate systems into `KFrameTaskSystem`. Maybe we should
        add some kind of system graphs…?
- [ ] Port `KMessageSystem` from KonnaJ (C++ and C#)
- [ ] Port `KAssetLoader` from KonnaJ (C#)
  - [ ] Add infsrastructure to define asset editors
- [ ] Port `KResourceLoader` from KonnaJ (C#)

## v. 0.3.0 - Can you see me, Jotaro?

- [ ] Implement frame module
  - [ ] Add SDL as a dependency
  - [ ] Make some sort of a synchronization mechanism that handles
        all frame tasks that need to execute in the same frame
        (except ones that are async)
- [ ] Implement input module
  - [ ] Add input schemes as assets
- [ ] VULKAN! (implement graphics module)

## v. ???

- [ ] to be continued
