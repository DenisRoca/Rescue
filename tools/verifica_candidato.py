#!/usr/bin/env python3
"""Identifica el contingut revisat i comprova si ha canviat després del tancament."""
import argparse
import hashlib
import json
import subprocess
from datetime import datetime
from pathlib import Path
from zoneinfo import ZoneInfo

ROOT = Path(__file__).resolve().parents[1]
MANIFEST = ROOT / "output/candidato-6g/manifest.json"


def sha(path):
    h = hashlib.sha256()
    with path.open("rb") as source:
        for block in iter(lambda: source.read(1024 * 1024), b""):
            h.update(block)
    return h.hexdigest()


def inventory(folders):
    return {
        str(p.relative_to(ROOT)): sha(p)
        for folder in folders
        for p in sorted((ROOT / folder).rglob("*"))
        if p.is_file() and p.name != ".DS_Store"
    }


def fingerprint(files):
    return hashlib.sha256(json.dumps(files, sort_keys=True, separators=(",", ":")).encode()).hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["crear", "comprobar"])
    parser.add_argument("--manifest", type=Path, default=MANIFEST,
                        help="Manifest alternatiu per conservar candidats anteriors.")
    args = parser.parse_args()
    manifest = args.manifest if args.manifest.is_absolute() else ROOT / args.manifest
    files = inventory(["Assets", "Packages", "ProjectSettings"])
    game = {p: h for p, h in files.items() if not p.startswith("Assets/Editor/") and p != "Assets/Editor.meta"}
    if args.action == "crear":
        builds = inventory(["output/mac/Rescue.app", "output/windows"])
        if not (ROOT / "output/windows/Rescue.exe").is_file() or not (ROOT / "output/mac/Rescue.app/Contents/MacOS/Rescue").is_file():
            parser.error("Cal generar els dos candidats abans d'identificar-los.")
        document = {
            "fecha": datetime.now(ZoneInfo("Europe/Madrid")).isoformat(timespec="seconds"),
            "baseGit": subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip(),
            "algoritmo": "SHA256 de JSON {ruta: SHA256 bytes}, claves ordenadas y separadores compactos; sin .DS_Store",
            "contenido": fingerprint(files), "juegoSinEditor": fingerprint(game),
            "fuentes": files, "builds": builds, "contenidoBuilds": fingerprint(builds),
        }
        manifest.parent.mkdir(parents=True, exist_ok=True)
        manifest.write_text(json.dumps(document, indent=2, ensure_ascii=False) + "\n")
        print(f"Candidato {document['contenido']} ({len(files)} archivos). {manifest.relative_to(ROOT)}")
        return
    previous = json.loads(manifest.read_text())
    current = {**files, **inventory(["output/mac/Rescue.app", "output/windows"])}
    old = {**previous["fuentes"], **previous["builds"]}
    changes = [p for p in sorted(current.keys() | old.keys()) if current.get(p) != old.get(p)]
    if changes:
        print("El candidato ha cambiado:\n" + "\n".join(changes))
        raise SystemExit(1)
    print(f"Candidato conservado: {previous['contenido']} ({len(files)} archivos de fuentes).")


if __name__ == "__main__":
    main()
