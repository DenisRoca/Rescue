#!/bin/bash
set -euo pipefail
rescue_root="$(cd "$(dirname "$0")/.." && pwd)"
rescue_editor="${RESCUE_UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.5.0f1/Unity.app/Contents/MacOS/Unity}"
if [[ ! -x "$rescue_editor" ]]; then
  echo "No se encuentra Unity 6000.5.0f1: $rescue_editor" >&2
  exit 1
fi
rescue_expected="$(sed -n 's/^m_EditorVersion: //p' "$rescue_root/ProjectSettings/ProjectVersion.txt")"
rescue_actual="$("$rescue_editor" -version)"
if [[ "$rescue_actual" != "$rescue_expected" || "$rescue_actual" != "6000.5.0f1" ]]; then
  echo "Versión incorrecta: editor=$rescue_actual, proyecto=$rescue_expected. No se abre ni migra el proyecto." >&2
  exit 1
fi
cd "$rescue_root"
mkdir -p output/logs
case "${1:-check}" in
  check)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod ValidacioBase.Executar -logFile "$rescue_root/output/logs/validacio-editor.log"
    ;;
  playtest)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioExecucio.Comencar -logFile "$rescue_root/output/logs/validacio-execucio.log"
    ;;
  playtest-menu)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioExecucio.ComencarMenu -logFile "$rescue_root/output/logs/validacio-menu.log"
    ;;
  prepare-combat)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod PrepararCombat.Executar -logFile "$rescue_root/output/logs/preparar-combat.log"
    ;;
  playtest-combat)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioCombat.Comencar -logFile "$rescue_root/output/logs/validacio-combat.log"
    ;;
  prepare-enemies)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod PrepararEnemics.Executar -logFile "$rescue_root/output/logs/preparar-enemics.log"
    ;;
  playtest-enemies)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioEnemics.Comencar -logFile "$rescue_root/output/logs/validacio-enemics.log"
    ;;
  prepare-level)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod PrepararNivell.Executar -logFile "$rescue_root/output/logs/preparar-nivell.log"
    ;;
  playtest-level)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioNivell.Comencar -logFile "$rescue_root/output/logs/validacio-nivell.log"
    ;;
  build-mac)
    mkdir -p output/mac
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -buildTarget osxuniversal -buildOSXUniversalPlayer "$rescue_root/output/mac/Rescue.app" -logFile "$rescue_root/output/logs/build-mac.log"
    ;;
  prepare-boss)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod PrepararBoss.Executar -logFile "$rescue_root/output/logs/preparar-boss.log"
    ;;
  prepare-history)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod PrepararHistoria.Executar -logFile "$rescue_root/output/logs/preparar-historia.log"
    ;;
  playtest-history)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioHistoria.Comencar -logFile "$rescue_root/output/logs/validacio-historia.log"
    ;;
  playtest-boss)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioBoss.Comencar -logFile "$rescue_root/output/logs/validacio-boss.log"
    ;;
  build-windows)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -buildTarget win64 -executeMethod BuildWindows.Construir -logFile "$rescue_root/output/logs/build-windows.log"
    ;;
  open)
    exec "$rescue_editor" -projectPath "$rescue_root" -logFile "$rescue_root/output/logs/editor-gui.log"
    ;;
  *)
    echo "Uso: $0 {check|playtest|playtest-menu|prepare-combat|playtest-combat|prepare-enemies|playtest-enemies|prepare-level|playtest-level|prepare-boss|playtest-boss|prepare-history|playtest-history|build-mac|build-windows|open}" >&2
    exit 2
    ;;
esac
