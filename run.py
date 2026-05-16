#!/usr/bin/env python3
"""
Inicia o projeto DeveloperStore completo.

Uso:
  python3 run.py           (WSL ou Linux) — inicia normalmente
  python3 run.py --reset   — recria o banco antes de iniciar
  python  run.py           (Windows nativo)
"""
import subprocess
import sys
import time
import os
import urllib.request
import urllib.error

RESET = "--reset" in sys.argv

# ── Detecta ambiente ─────────────────────────────────────────────────────────
IS_WSL = (
    sys.platform == "linux"
    and os.path.exists("/proc/version")
    and "microsoft" in open("/proc/version").read().lower()
)

ROOT_LINUX = os.path.dirname(os.path.abspath(__file__))


def to_win(linux_path: str) -> str:
    if IS_WSL:
        r = subprocess.run(["wslpath", "-w", linux_path],
                           capture_output=True, text=True)
        return r.stdout.strip()
    return linux_path


ROOT_WIN   = to_win(ROOT_LINUX)
WEBAPI_WIN = to_win(os.path.join(ROOT_LINUX, "src",
                                  "Ambev.DeveloperEvaluation.WebApi"))
LOG_FILE   = os.path.join(ROOT_LINUX, "api-run.log")
API_URL    = "http://localhost:5013"
DB_NAME    = "developerstore_dev"
PG_CONTAINER = "teste_tec-postgres-1"

if IS_WSL:
    DOTNET = "/mnt/c/Program Files/dotnet/dotnet.exe"
    DOCKER = ["cmd.exe", "/c", "docker"]
else:
    DOTNET = r"C:\Program Files\dotnet\dotnet.exe"
    DOCKER = [r"C:\Program Files\Docker\Docker\resources\bin\docker.EXE"]


# ── Helpers ──────────────────────────────────────────────────────────────────
def ok(msg):      print(f"  ✓ {msg}")
def warn(msg):    print(f"  ! {msg}")
def err(msg, detail=""):
    print(f"  ✗ {msg}" + (f": {detail}" if detail else ""))
    sys.exit(1)
def step(n, total, msg): print(f"\n[{n}/{total}] {msg}...")
def run(cmd, **kw): return subprocess.run(cmd, **kw)

TOTAL_STEPS = 4 if RESET else 3


# ── Passos ───────────────────────────────────────────────────────────────────
def docker_up():
    step(1, TOTAL_STEPS, "Subindo infraestrutura (Docker)")
    r = run(DOCKER + ["compose", "up", "-d"],
            cwd=ROOT_LINUX, capture_output=True, text=True)
    if r.returncode != 0:
        last = (r.stderr or r.stdout).strip().splitlines()
        err("docker compose up", last[-1] if last else "erro desconhecido")

    for _ in range(15):
        r = run(DOCKER + ["ps", "--filter", f"name={PG_CONTAINER}",
                           "--filter", "status=running", "-q"],
                capture_output=True, text=True)
        if r.stdout.strip():
            break
        time.sleep(2)
    else:
        err("PostgreSQL não subiu em 30s")

    ok("PostgreSQL :5432")
    ok("MongoDB    :27017")
    ok("Redis      :6379")


def reset_db():
    step(2, TOTAL_STEPS, f"Recriando banco '{DB_NAME}'")
    psql = lambda sql: run(
        DOCKER + ["exec", PG_CONTAINER, "psql", "-U", "postgres",
                  "-d", "postgres", "-c", sql],
        capture_output=True, text=True
    )
    psql(f"DROP DATABASE IF EXISTS {DB_NAME}")
    r = psql(f"CREATE DATABASE {DB_NAME}")
    if r.returncode != 0:
        err("Falha ao recriar banco", r.stderr.strip())
    ok(f"Banco '{DB_NAME}' recriado")


def build():
    n = 3 if RESET else 2
    step(n, TOTAL_STEPS, "Compilando solução")
    r = run([DOTNET, "build", ROOT_WIN, "--no-restore",
             "-c", "Debug", "--verbosity", "quiet"],
            capture_output=True, text=True)
    if r.returncode != 0:
        errors = [l for l in r.stdout.splitlines() if ": error" in l.lower()]
        for e in errors[:5]:
            print(f"    {e.strip()}")
        err("Build falhou")
    ok("Build")


def start_api():
    n = 4 if RESET else 3
    step(n, TOTAL_STEPS, "Iniciando API")
    with open(LOG_FILE, "w") as log:
        subprocess.Popen(
            [DOTNET, "run", "--project", WEBAPI_WIN, "--no-build"],
            stdout=log, stderr=log
        )

    deadline = time.time() + 90
    dots = 0
    while time.time() < deadline:
        time.sleep(2)
        try:
            urllib.request.urlopen(f"{API_URL}/swagger/index.html", timeout=2)
            print()
            ok(f"API em {API_URL}")
            return
        except (urllib.error.URLError, OSError):
            dots += 1
            print("." if dots % 30 else "\n  ", end="", flush=True)

        with open(LOG_FILE) as f:
            content = f.read()

        if "already exists" in content:
            print()
            warn("Conflito de migration detectado.")
            warn("Rode com --reset para recriar o banco: python3 run.py --reset")
            err("API falhou ao iniciar — veja api-run.log")

        if "Unhandled exception" in content:
            lines = [l for l in content.splitlines()
                     if "Exception" in l or ": error" in l.lower()]
            print()
            for l in lines[:3]:
                print(f"    {l.strip()}")
            err("API falhou ao iniciar — veja api-run.log")

    print()
    err("Timeout — API não respondeu em 90s. Veja api-run.log")


def summary():
    print(f"""
╔══════════════════════════════════════════════════╗
║  DeveloperStore API — rodando                    ║
╠══════════════════════════════════════════════════╣
║  Swagger  →  {API_URL}/swagger
║                                                  ║
║  POST   /api/sales                               ║
║  GET    /api/sales?page=1&pageSize=10            ║
║  GET    /api/sales/{{id}}                          ║
║  PUT    /api/sales/{{id}}                          ║
║  DELETE /api/sales/{{id}}          (cancela)       ║
║  DELETE /api/sales/{{id}}/items/{{itemId}}           ║
╚══════════════════════════════════════════════════╝
  Pressione Ctrl+C para encerrar.
""")


# ── Entry point ──────────────────────────────────────────────────────────────
if __name__ == "__main__":
    print("DeveloperStore — iniciando projeto" + (" [reset]" if RESET else ""))
    docker_up()
    if RESET:
        reset_db()
    build()
    start_api()
    summary()
    try:
        while True:
            time.sleep(1)
    except KeyboardInterrupt:
        print("\nEncerrando.")
