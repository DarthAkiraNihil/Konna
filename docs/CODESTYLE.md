# Konna Code conventions

## General statements

- This document may be incomplete. In case you are not sure if something
  fits the codestyle, you may contact the project owner to discuss it
- The conventions are sort of flexible. They may change unexpectedly, but
  these changes should not be very strong
- Actually I try to write code so one can understand the style from the first
  reading of the code

## Source files

- Use UTF-8 without BOM as the only file encoding!
- Indentation uses 4 _spaces (not tabs)_
- A line must be no more than 80 characters in length. However, it is not
  that controlled so far, but still the lines should not be very long
- Any file must start with Apache 2.0 license preamble
  - Copyright year is 2025 (maybe it should be 2026 but I'm not sure)
  - Example:

    ```cpp
    /*
    * Copyright 2025-present the original author or authors.
    *
    * Licensed under the Apache License, Version 2.0 (the "License");
    * you may not use this file except in compliance with the License.
    * You may obtain a copy of the License at
    *
    *      https://www.apache.org/licenses/LICENSE-2.0
    *
    * Unless required by applicable law or agreed to in writing, software
    * distributed under the License is distributed on an "AS IS" BASIS,
    * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
    * See the License for the specific language governing permissions and
    * limitations under the License.
    */
    ```

## Naming conventions

- Type names
  - All types are names with PascalCase with "K" prefix
    - Example:

      ```cpp
      class Foo { // incorrect

      }

      class KfooBar { // incorrect

      }

      class KFooBar { // correct!

      }
      ```

    - The "K" prefix is not mandatory for nested types
  - Only the first letter of an abbreviation is capital, other letters are not
    - Example:

    ```cpp
    class KFooAPI { // incorrect

    }

    class KFooApi { // correct!

    }
    ```

  - Enumeration members use SCREAMING_CASE
- Variables and fields
  - Variables, fields and method parameters use camelCase
    - However, in C# code, a private field should use "_" as its name prefix
    - Also, in C# code, delegates and events use PascalCase
      (not sure, need to revise)
  - Constants, constant expressions, and `static readonly` fields use SCREAMING_CASE
- Methods
  - `C++`
    - Class and struct member functions and regular functions use camelCase
      - The only exception is exported Konna.Kernel API functions
        since they follow their own convention:
        `KonnaKernel_<functionalArea>_<methodNameInCamelCase`
  - `C#`
    - Methods use PascalCase (even though I don't like this)
      - The only exception is private static methods that reference Konna.Kernel.
        They follow the same convention as described above
    - Properties use PascalCase

## Indentation, braces and line breaks

- Use K&R style for open curly brace placement. I.e. it _must_ be on the same
  line. _In each place_. Also it must be followed with a space before it
  - Example:

  ```cpp
  if (condition) // incorrect
  {

  }

  if (condition){ // incorrect

  }

  if (condition) { // correct!

  }
  ```

- Always wrap expressions in braces. No exceptions!
  - Example:

  ```cpp
  if (condition) // incorrect
    foo();

  if (condition) { // correct!
    foo();
  }
  ```

- If a method parameter list is too long, chop it down!
  - Example:

  ```csharp
  public void method(
    int a,
    int b,
    int c,
    string c
  ) {

  }
  ```

## Other rules

- There must be no redundant `#include`s and `using`s
- `case` block in `switch` should be wrapped in braces
  - Example:

  ```cpp
  int condition = 1;
  switch (condition) {
      case 1: {
          // ...
          break;
          // ... other code
      }
  }
  ```

- Magic numbers are not allowed

## Commit messages

- The first line of a message must match:
  `#<issue>] <keyword>[, <otherKeywords>]: <details>`
  - The keyword is taken from the following list:

    | Keyword | Description                                    |
    | ------- | ---------------------------------------------- |
    | sec     | Security                                       |
    | ci      | Working with CI                                |
    | doc     | Documentation update                           |
    | feat    | Adding new feature(s)                          |
    | fix     | Bugfix                                         |
    | ref     | Refactoring without changing the functionality |
    | revert  | Reverting to previous commits                  |
    | style   | Codestyle fixing                               |
    | test    | Working with tests                             |
    | dev     | Changes that do not fit any category above     |

  - Only use multiple keywords if multiple aspects of editing changed
    (like, you fixed the codestyle by adding docs)
  - Only commits with keywords sec, feat, fix and ref are included in the changelog
  - Detailed commit message is not mandatory
