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
  prepare-6h)
    mkdir -p output/6h
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod Preparar6H.Executar -logFile "$rescue_root/output/6h/preparar.log"
    ;;
  check-6h)
    mkdir -p output/6h
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod Validacio6H.Contractes -logFile "$rescue_root/output/6h/contractes.log"
    ;;
  measure-6h)
    mkdir -p output/6h
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod Validacio6H.Finestres -logFile "$rescue_root/output/6h/finestres.log"
    ;;
  playtest-6h)
    mkdir -p output/6h
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod Tancament6G.Comencar6H -logFile "$rescue_root/output/6h/ruta.log"
    ;;
  prepare-refinements)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararRetocs.Executar -logFile "$rescue_root/output/logs/preparar-retocs.log"
    ;;
  review-refinements)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioDificultat.ComencarRetocs -logFile "$rescue_root/output/logs/revisio-retocs.log"
    ;;
  review-final-entities)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioDificultat.ComencarEntitats -logFile "$rescue_root/output/logs/inventari-6g.log"
    ;;
  playtest-final)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod Tancament6G.Comencar -logFile "$rescue_root/output/logs/validacio-final-6g.log"
    ;;
  prepare-final)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararTancament.Executar -logFile "$rescue_root/output/logs/preparar-tancament.log"
    ;;
  prepare-chase)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararPersecucio.Executar -logFile "$rescue_root/output/logs/preparar-persecucio.log"
    ;;
  measure-route-before|measure-route-after)
    rescue_method="RevisioRitme.Abans"; [[ "$1" == "measure-route-after" ]] && rescue_method="RevisioRitme.Despres"
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod "$rescue_method" -logFile "$rescue_root/output/logs/ritme-$1.log"
    ;;
  prepare-beam)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararFeixBoss.Executar -logFile "$rescue_root/output/logs/preparar-feix.log"
    ;;
  check-presentation-layout)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioPresentacio.ComencarCurt -logFile "$rescue_root/output/logs/validacio-presentacio-retocs.log"
    ;;
  check-presentation-assets)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod ValidacioPresentacioAssets.Executar -logFile "$rescue_root/output/logs/validacio-presentacio-assets.log"
    ;;
  check-presentation)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioPresentacio.Comencar -logFile "$rescue_root/output/logs/validacio-presentacio.log"
    ;;
  review-presentation)
    exec "$rescue_editor" -projectPath "$rescue_root" -executeMethod ValidacioPresentacio.Comencar -logFile "$rescue_root/output/logs/validacio-presentacio.log"
    ;;
  prepare-presentation)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararPresentacio.Executar -logFile "$rescue_root/output/logs/preparar-presentacio.log"
    ;;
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
  prepare-art)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararArt.Executar -logFile "$rescue_root/output/logs/preparar-art.log"
    ;;
  review-art)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod RevisioArt.CapturarDespres -logFile "$rescue_root/output/logs/revisio-art-despres.log"
    ;;
  check-art)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod ValidacioArt.Executar -logFile "$rescue_root/output/logs/validacio-art.log"
    ;;
  playtest-combat)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioCombat.Comencar -logFile "$rescue_root/output/logs/validacio-combat.log"
    ;;
  check-encounters)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod ValidacioTrobades.Executar -logFile "$rescue_root/output/logs/validacio-trobades.log"
    ;;
  prepare-encounters)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod PrepararTrobades.Executar -logFile "$rescue_root/output/logs/preparar-trobades.log"
    ;;
  prepare-enemies)
    exec "$rescue_editor" -batchmode -nographics -quit -projectPath "$rescue_root" -executeMethod PrepararEnemics.Executar -logFile "$rescue_root/output/logs/preparar-enemics.log"
    ;;
  playtest-boss-real)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioDificultat.ComencarBoss -logFile "$rescue_root/output/logs/validacio-boss-real.log"
    ;;
  review-combat)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioDificultat.ComencarVisual -logFile "$rescue_root/output/logs/revisio-combat.log"
    ;;
  playtest-route-real)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioDificultat.ComencarRuta -logFile "$rescue_root/output/logs/validacio-ruta-real.log"
    ;;
  playtest-difficulty)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod ValidacioDificultat.Comencar -logFile "$rescue_root/output/logs/validacio-dificultat.log"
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
  check-history)
    exec "$rescue_editor" -batchmode -quit -projectPath "$rescue_root" -executeMethod ValidacioActorsHistoria.Executar -logFile "$rescue_root/output/logs/validacio-actors-historia.log"
    ;;
  review-history)
    exec "$rescue_editor" -batchmode -projectPath "$rescue_root" -executeMethod RevisioNarrativa.Comencar -logFile "$rescue_root/output/logs/revisio-narrativa.log"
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
    echo "Uso: $0 {prepare-6h|check-6h|measure-6h|playtest-6h|prepare-chase|measure-route-before|measure-route-after|prepare-beam|prepare-presentation|check-presentation-assets|check-presentation-layout|check-presentation|review-presentation|check|check-art|prepare-encounters|check-encounters|review-combat|playtest-difficulty|playtest-route-real|playtest-boss-real|playtest|playtest-menu|prepare-art|review-art|prepare-combat|playtest-combat|prepare-enemies|playtest-enemies|prepare-level|playtest-level|prepare-boss|playtest-boss|prepare-history|check-history|review-history|playtest-history|build-mac|build-windows|open}" >&2
    exit 2
    ;;
esac
