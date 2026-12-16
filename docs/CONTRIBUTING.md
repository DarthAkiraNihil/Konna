# Contributing to Konna

This project is simply a hobby for me, so I don't actually expect other
developers to contribute to this project. However, I think that it would
be nice to have guidelines for the future.

## NO AI is allowed

- A game engine is not the place where you can ball around and do whatever you want.
  Consider that AI is limited in its context sight, so it can just make a changes
  that will break something another in the codebase. It may lead to a crash,
  which is not fun for a player, right?
- PRs written in any way with AI will be rejected if its author will not intend
  ti remove AI-generated code. Else the PR may remain until editing is completed.
- AI-generated documentation is discouraged and should be avoided.
- AI-assisted code review is discouraged and should be avoided. However, it may
  be used locally during development, but you _must_ understand what it provided
  to you.
- _You can use AI to ask questions during development, but there must be not
  AI-generated code in the project_.
- PRs, containing AGENTS.md, CLAUDE.md or the like files will be rejected without
  investigation.
- All contributions made by Claude, Copilot or the like users will be rejected
  without investigation.

## These "community standard" files

- Standard files of the repo are:
  - [README.md](../README.md)
  - [Contributing guide](.\CONTRIBUTING.md)
  - [Codestyle guide](.\CODESTYLE.md)
- If you think that the standard files should be rewritten, clarified
  or sort of getting an upgrade, then it will be highly appreciated.
- Since the project owner is not experienced enough in maintaining
  open source projects, all changes must be explained in PR comments

## Feature requests

- If you want to offer a feature that would be nice for Konna to have,
  you need to contact [the project owner](https://github.com/DarthAkiraNihil)
  first. However, it is not required, but preferred for us all just
  to save time in PR discussions.
- All features _must_ fit the project philosophy. It is also preferred to fit
  the roadmap too.
- If a feature is not in the roadmap, then it should be discussed.

## Pull requests

- All code in PRs must fit the codestyle. Same for commit messages
- Title of a PR should match the template: `[#<issue>] <keyword>: <summary>`.
  It is allowed to address multiple issues, so they need
  to be separated with a comma.
  - Example: `[#4] Feat: add a feature`

  - Keyword is taken from the codestyle guide and starts with _a capital letter_
- PR description should describe (of course) all the work you have done
  and it will be included in the changelog (uhm, where is it?)
  - This means you need to include `sec`, `feat`, `fix` and `ref` commits
    ti the description
  - Other commit types are allowed, if you think it is important
  - Do not include issue number(s) to the description
- No PR that fails all checks will be merged!
- A PR have to be reviewed and approved by the project owner himself
  - It is connected with the fact that Konna is also _my passion project_.
    Some features are something I want to see in it. Maybe I should
    not open source it, but why not?
  - To be more specific, each change must follow the philosophy, and
    so far there is only me that understand it at its fullness
- Merged branch should be deleted
- If there is a comment in a review that asks about explaining something,
  when answering keep explanations simple yet full enough.

## Documentation

- All code must be documented
  - C++ uses doxygen style of documentation comments
  - C# uses standard C# style of documentation comments (as described in MSDN)
  - There are some exceptions of where documentation may not be written:
    - zero-arg constructors
    - exception constructors, that are derived from the base class
      (`KException` in C# code)
    - private fields and methods
    - internal utility classes
      - an utility class is a class that only acts as a support for
        another class and does not invoke Konna.Kernel (for C# code)
      - genuinely, this is so subjective that should be discussed
    - test classes

## Testing

- All written code should be covered at least in the way overall project coverage
  is equal or greater than 90%.
