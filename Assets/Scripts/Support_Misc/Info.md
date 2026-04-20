GIT

1. Initial setup (once per project)
git init
git add .
git commit -m "Initial commit"

If using remote (e.g. GitHub):

git remote add origin <repo-url>
git branch -M main
git push -u origin main


2. Daily workflow (core loop)
Check status: git status
See changes: git diff
Stage files: git add <file>
            git add .            # all changes
Commit: git commit -m "Short clear message"
Push to remote: git push


3. Pull latest changes
git pull


4. Branching (recommended even for small projects)
Create and switch
git checkout -b feature-name
Switch branch
git checkout main
Merge back
git checkout main
git merge feature-name
