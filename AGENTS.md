# Rules for coding agents

This file applies to every coding agent that changes this repository. The
repository builds against [the Nobara engine](https://github.com/NobaraEngine/nobara.engine),
whose [documentation guide](https://github.com/NobaraEngine/nobara.engine/blob/main/docs/contributing/documentation.md)
applies here too.

## Git

1. Never push to `main`. Work on a branch named `type/short-description`
   created from an up-to-date `main`, and open a pull request.
2. One pull request is one feature or one fix. Do not mix a refactoring with
   a behavior change.
3. The pull request title follows Conventional Commits:
   `type(scope)!: description`.
   - Types: `feat`, `fix`, `perf`, `refactor`, `docs`, `test`, `build`, `ci`,
     `chore`.
   - Scope: the name of a folder under `src/`. Omit the scope for a change
     that spans the repository.
   - The description is in the imperative mood, starts with a lowercase
     letter, has no final period. The whole title is at most 72 characters.
   - Commit messages and titles are neutral: they do not refer to planning
     steps.
4. The description explains why the change is made, then lists the
   documentation files that were changed. It becomes the body of the
   squashed commit.
5. A breaking change to a public API adds `!` to the title and a
   `BREAKING CHANGE:` paragraph to the description.
6. Never bypass a CI check: no `#pragma warning disable`, no `<NoWarn>`, no
   disabled rule, no disabled job.
7. Never merge a pull request. Only squash merging is enabled.

## Language and content

- Write all code, comments, documentation, commit messages, and pull request
  text in American English, even when the task is given in another language.
- The list of forbidden terms is
  `../nobara/.github/scripts/forbidden-terms.txt`. None of them appears in
  the repository, nor in a pull request. Examples use a neutral fictional
  game.
- Before changing a module, read its `README.md` and follow it. If the code
  contradicts it, report the difference.
- Every public API member has an XML comment (`CS1591` is an error). Do not
  add filler comments to silence it.
- A change is complete when it has code, tests, and documentation. Do not
  document what is not implemented; list it under *Known limitations*
  instead.
- Add every new domain term to the glossary of the engine, in a pull request
  there. Code excerpts in guides come from compiled sample files.
- End each task by listing the documentation files changed, or why none was.

## Modules

- The layout is the one of the engine: one folder per module under `src/`,
  with the projects `src/<folder>/<name>/<name>.csproj` and a `README.md`.
  Tests are in `<name>.Tests`, next to the module. No empty folder.
- A module is named `NobKit.<Name>` and its identifier is the same name in
  lowercase (`nobkit.<name>`). An extension of a module is
  `NobKit.<Name>.<Extension>`.
- Each module works on its own: a dependency on another module of NobKit is
  declared like any other, and only when the module needs it.
- Every module project uses `Nobara.Sdk` (`<Project Sdk="Nobara.Sdk/1.0.0">`).
  `module.nobara` declares its dependencies, never the `.csproj`.
- `NobKit.slnx` is generated: never edit it by hand. After adding or removing a
  project, run `generate` and commit the result.
- Sections of a module `README.md` between `nobara:generated` markers come
  from `module.nobara`: run `docs` instead of editing them.

## Licensing

- Every source file (`.cs`, `.proto`, `.props`, `.targets`, and scripts)
  starts with the MPL 2.0 notice, in the comment syntax of the file:

  ```text
  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at https://mozilla.org/MPL/2.0/.
  ```

- Every third-party dependency has a license compatible with MPL 2.0 (for
  example MIT, BSD, Apache 2.0). Check before adding one, and mention it in
  the pull request.

## The engine

- `repository.nobara` expects a clone of the engine in `../nobara`. Set it up
  once, and pack the SDK again after updating the clone (then run
  `dotnet build-server shutdown`, so that no build node keeps the old tasks):

  ```sh
  git clone https://github.com/NobaraEngine/nobara.engine.git ../nobara
  dotnet pack ../nobara/tools/Nobara.Sdk -c Release -o ../nobara/artifacts/packages
  ```

- `main` builds against `main` of the engine. When a change of the engine
  breaks this repository, a pull request here follows it at once.
- The CI clones the engine at the `ref` set in
  `.github/actions/clone-engine/action.yml`, and nowhere else.
- The check scripts are those of the clone of the engine. Never copy them
  here.

## Checks

Every CI check can run locally from the repository root. Python 3.12 or later
is required; Node.js is required for markdownlint. Run `generate` first: a
fresh clone has no module map.

| Check | Command |
| --- | --- |
| Generation | `dotnet run --project ../nobara/tools/Nobara.Cli -- generate` |
| Generated solution | `dotnet run --project ../nobara/tools/Nobara.Cli -- generate --check` |
| Build | `dotnet build NobKit.slnx` |
| Tests | `dotnet test NobKit.slnx --filter "Category!=GPU&Category!=Audio"` |
| Generated sections of the module sheets | `dotnet run --project ../nobara/tools/Nobara.Cli -- docs --check` |
| License headers | `python ../nobara/.github/scripts/check_headers.py --root .` |
| Forbidden terms | `python ../nobara/.github/scripts/check_terms.py --root .` |
| Internal Markdown links | `python ../nobara/.github/scripts/check_links.py --root .` |
| Markdown style | `npx markdownlint-cli2 README.md AGENTS.md "src/*/README.md"` |
| Pull request title and description | `python ../nobara/.github/scripts/check_pr.py --root . --title "chore: example" --body-file body.md` |

Tests that need a GPU carry `[Trait("Category", "GPU")]`, and those that need
an audio output `[Trait("Category", "Audio")]`. The CI skips both: run them on
a machine that has the device, without the filter.
