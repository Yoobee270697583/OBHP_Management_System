# CONTRIBUTING.md

## Overview

This repo uses a **merge-only** workflow with `dev` as the integration branch. All work happens on short-lived feature branches and is merged into `dev` via Pull Requests (PRs). **No direct commits to dev**

---

## Quick Start

```bash
# one-time setup (Clone and CD should be done so you can skip)
git clone <repo-url>
cd <repo>

git switch dev                 # Ensure you're on the dev branch (not main)
git pull origin dev            # Pull the latest changes from dev so you stay up to date

# start a new feature
git switch dev && git pull origin dev   # Ensures you're on dev & up to date

git switch -c feature/<short-desc>      # Creates a new branch and switches to it

# do work (-A stages all new, modified, and deleted files — safest)
git add -A
git commit -m "feat: <message>"

# first push (-u links your local branch to the remote version of it)
git push -u origin feature/<short-desc>

# after the first push, you can simply use:
git push     # Push new commits from your feature branch to GitHub
```

---

## Keeping Your Branch Up To Date

**Goal:** Make sure your feature branch stays up-to-date with the latest work on `dev`, so your final merge is clean and doesn't cause conflicts. Think of it as _syncing_ before finishing.

### When should I do this?

- **Right before you create a Pull Request** (always)
- If you notice new commits have been merged into `dev` while you were still working
- If GitHub shows your branch is **"behind dev"**

### Why do we merge `dev` into your feature branch?

- So your work is based on the **latest** code
- So that any conflicts are handled **by you**, on your own branch (not dumped into `dev`)
- So your PR is easy to review and safe to merge

### How to do it

Run these **while on your feature branch**:

```bash
git fetch origin            # Get the newest state of the remote repo
git merge origin/dev        # Pull the latest dev changes into your branch

# If there are conflicts:
# - Open the files Git tells you about
# - Choose the correct code
# - Then run:

git add <file-you-fixed>
git commit                  # Finish the merge

git push                    # Update your branch on GitHub
```

> **Key idea:** We merge `dev → feature` while developing.
> When finished, we create a **Pull Request to merge feature → dev**.

---

## Example Walkthrough: adding a feature and syncing with `dev`

> Scenario: You're building **`feature/login-button`**. While you work, a teammate merges new commits into `dev`. You'll merge the latest `origin/dev` _into your feature branch_ before opening your PR.

### 0) One-time (or start of day)

```bash
git clone <repo-url>
cd <repo>
```

### 1) Start from a fresh `dev` and branch

```bash
git switch dev                    # be on dev
git pull origin dev               # ensure dev is up to date

git switch -c feature/login-button   # create feature branch from dev
```

### 2) Do some work and commit

```bash
echo "<button>Login</button>" > src/LoginButton.jsx

git add -A
git commit -m "feat: add basic LoginButton component"

git push -u origin feature/login-button   # publish your branch
```

### 3) Teammate moves `dev`

Someone else merges into `dev` (e.g., header layout changes). Your branch is now **behind** `dev`.

### 4) Bring latest `dev` into _your_ branch (no PR yet)

> You are **still on** `feature/login-button` when you do this:

```bash
git fetch origin                   # learn about the new commits on GitHub
git merge origin/dev               # merge dev → your feature branch
```

#### If there are **no conflicts**

```bash
git push                            # update your remote feature branch
```

#### If there **are conflicts**

Git tells you which files conflict, e.g. `src/Header.jsx`.

```bash
# open and fix conflict markers <<<<<<<, =======, >>>>>>> in each file
# choose the correct combined code

git add src/Header.jsx             # mark resolved

git commit                         # completes the merge commit

git push                           # share the merged branch
```

> Why do this here? So the conflict is handled **in your feature branch**, not dumped into `dev` during the final merge. This keeps `dev` stable and your PR easy to review.

### 5) Finish feature → open PR

On GitHub, open a **Pull Request**:

- **Base**: `dev`
- **Compare**: `feature/login-button`
- Ensure CI passes, get review, **Squash & Merge**, delete the branch.

### 6) Sync after merge

```bash
git switch dev
git pull origin dev                # get your merged code on dev
```

---

## Open a Pull Request

- **Base**: `dev`
- **Compare**: `feature/<short-desc>`
- Prefer **Squash & Merge** to keep `dev` history tidy (team setting may enforce this).
- Delete the branch after merging.

### PR Checklist

- [ ] Tests pass locally
- [ ] Code is properly formatted
- [ ] Branch is up to date with `dev`
- [ ] Commit messages follow conventional format
- [ ] No secrets or credentials committed

---

## Branch Naming

Use lowercase with hyphens as needed:

- `feature/<short-desc>` e.g. `feature/login-form`
- `bugfix/<short-desc>` e.g. `bugfix/fix-null-check`
- `chore/<short-desc>` e.g. `chore/update-deps`
- `hotfix/<short-desc>` e.g. `hotfix/rollback-config`

---

## Commit Message Style (Conventional)

Use Conventional Commit prefixes:

- `feat: ...` new feature
- `fix: ...` bug fix
- `docs: ...` documentation only
- `chore: ...` non-production changes (deps, tooling)
- `refactor: ...` code change that doesn't fix a bug or add a feature
- `test: ...` adding or updating tests

**Examples**

```text
feat: add password strength meter to signup
fix: handle null user profile on dashboard load
chore: bump eslint and prettier
```

> Keep subject ≤ 72 chars. Add a body paragraph if the change needs context.

---

## After Merge: Clean Up Locally

```bash
git switch dev
git pull origin dev
git branch -d feature/<short-desc>
git push origin --delete feature/<short-desc>
```

---

## Handling Conflicts

If `git merge origin/dev` reports conflicts:

1. Open the files, choose correct code.
2. `git add <file>` for each resolved file.
3. `git commit` to complete the merge.
4. `git push`.

Abort a merge in trouble:

```bash
git merge --abort
```

---

## Stashing (optional)

```bash
git stash push -m "wip: <desc>"
# switch branches
git stash pop
```

---

## Useful Git Settings (recommended)

```bash
# fast-forward only pulls on your machine (avoids accidental merge commits when pulling)
git config --global pull.ff only

# set the upstream automatically on first push (newer git often does this)
git config --global push.autoSetupRemote true

# alias to merge dev into current branch quickly
git config --global alias.updev "!git fetch origin && git merge origin/dev"
```

---

## Do / Don't

**Do**

- Small, focused PRs when possible
- Write clear commit messages
- Keep `dev` green (CI must pass)

**Don't**

- Don't commit directly to `dev`
- Don't force-push to `dev`
- Don't commit secrets, API keys, env files with credentials

---

## Repository Hygiene

- Large/binary artifacts: prefer Git LFS or external storage.
- Update docs when behavior changes.
- Favor code comments for non-obvious decisions.

---

## Local Verification Before PR

- Run tests/linters/formatters locally (document commands here if available):

```bash
# examples – customise for your stack
npm test
npm run lint
npm run build
```