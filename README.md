# Todo list: React + .NET 8 + PostgreSQL (EF Core, JWT login)

Sign in, then add, remove, mark done, and filter pending tasks. Each user sees only their own tasks.

## Prerequisites
- Docker (for PostgreSQL)
- .NET 8 SDK
- Node.js 18+
- Amazon ec2 instance

### Install git and docker on Amazon Linux 2023 / Ubuntu Server

```bash
#!/bin/bash
set -e

sudo apt update -y
# Add Docker's official GPG key:
sudo apt update
sudo apt install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

# Add the repository to Apt sources:
sudo tee /etc/apt/sources.list.d/docker.sources <<EOF
Types: deb
URIs: https://download.docker.com/linux/ubuntu
Suites: $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}")
Components: stable
Architectures: $(dpkg --print-architecture)
Signed-By: /etc/apt/keyrings/docker.asc
EOF

sudo apt update

sudo apt install docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin

sudo usermod -aG docker $USER
newgrp docker

git config --global user.name "Your Name"
git config --global user.email "you@example.com"
git config --global init.defaultBranch main

docker --version
docker compose version
git --version

echo "Setup complete!"
```

1. Create and open the file on your ec2 instance using vi setup_script.sh
2. Paste the above script and save the file
3. Make it executable using  'chmod +x setup_script.sh'
4. Clone your repo and go to your root folder of app and run 'docker compose up' command


## Quick start with Docker (everything in containers)
```bash
docker compose up --build
```
Then open http://localhost:5173 or ec2 instance public dns and sign in with the demo account below.

| Service | Container     | URL / port                             |
|---------|---------------|----------------------------------------|
| web     | todo-web      | http://localhost:80 or ec2 public dns  |
| api     | todo-api      | http://localhost:5000                  |
| db      | todo-postgres | localhost:5432                         |

- Set your own signing secret, database credentials and ec2 dns in .env file and run `docker compose up -d`
- The API address is baked into the frontend at build time (`VITE_API_URL` in `docker-compose.yml`).
  If you change the API URL or port, rebuild with `docker compose build web`.
- Stop with `docker compose down`; add `-v` to also delete the database volume.

## Demo login
| Email              | Password   |
|--------------------|------------|
| demo@example.com   | Demo@1234  |

The demo user starts with 5 tasks (4 pending, 1 done). You can also create your own account on the login page.

## Before deploying
- Replace `Jwt:Key` in `appsettings.json` with a long random secret (use an environment variable or secret store).
- Serve over HTTPS and restrict the CORS origin to your real frontend URL.
