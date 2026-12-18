#!/usr/bin/env python3
"""Checks repository assets and wiring. Does not compile C# or run Unity."""
import hashlib
from pathlib import Path
import re
import subprocess
import unittest

ROOT = Path(__file__).resolve().parents[1]
BASE_REVISION = '927982a'

def text(path):
    return (ROOT / path).read_text()

def guid(path):
    return re.search(r'^guid: (\w+)$', text(path + '.meta'), re.M)[1]

def block(path, file_id):
    match = re.search(r'^--- !u!\d+ &' + str(file_id) + r'(?: stripped)?\n(.*?)(?=^--- !u!|\Z)', text(path), re.M | re.S)
    if match is None:
        raise AssertionError(f'No serialized object {file_id} in {path}')
    return match[1]

def field_vec(block_text, field):
    value = re.search(r'  ' + field + r': \{(.*?)\}', block_text)[1]
    return {k: float(v) for k, v in re.findall(r'(\w+): ([^,]+)', value)}

class BaseAssets(unittest.TestCase):
    def test_audio_original(self):
        self.assertEqual(hashlib.sha256((ROOT / 'Assets/Audio/Estela.wav').read_bytes()).hexdigest(), 'ed51981b9aaee43b6c9e24e0165c5c12fb9b7483d4c14fd6348e7be98701d64e')
        self.assertEqual(hashlib.sha256((ROOT / 'Assets/Audio/Impuls.wav').read_bytes()).hexdigest(), 'f6b4a1185d61fb5c0271a04a73912c0c83d313488a2f66f1e6f6c69975701423')
        self.assertEqual(guid('Assets/Audio/Estela.wav'), '74c3bb767f6f65248a70d020d16d09c4')
        self.assertIn(guid('Assets/Audio/Impuls.wav'), text('Assets/Resources/MusicaRescue.prefab'))

    def test_yaml_documents_parse(self):
        ruby = "require 'yaml'; ARGV.each {|p| s=File.read(p).lines.reject {|l| l.start_with?('%')}.join.gsub(/^--- !u!\\d+ &-?\\d+( stripped)?$/, '---'); YAML.load_stream(s)}; puts 'ok'"
        paths = sorted([*ROOT.glob('Assets/Scenes/*.unity'), *ROOT.glob('Assets/Prefabs/*.prefab'),
                        *ROOT.glob('Assets/ArtRescue/**/*.prefab'), *ROOT.glob('Assets/Resources/*.prefab')])
        result = subprocess.run(['ruby', '-e', ruby, *map(str, paths)], capture_output=True, text=True)
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(result.stdout.strip(), 'ok')

    def test_original_script_guids_preserved(self):
        current = 'Assets/Scripts/Obstacle/DestrueixPont.cs'
        old = 'Assets/Scripts/Obstacle/DestrueixEstructura.cs.meta'
        original = subprocess.check_output(['git', 'show', BASE_REVISION + ':' + old], cwd=ROOT, text=True)
        self.assertEqual(guid(current), re.search(r'guid: (\w+)', original)[1])
        self.assertIn(guid(current), text('Assets/Prefabs/Pont.prefab'))
        self.assertEqual(guid('Assets/Scripts/Jugador.cs'), 'c72638cfe8aabad45a49ea29c6c6e03f')
        metas = list(ROOT.glob('Assets/**/*.meta'))
        guids = [re.search(r'^guid: (\w+)', p.read_text(), re.M)[1] for p in metas]
        self.assertEqual(len(guids), len(set(guids)), 'Duplicate GUID')
        for p in ROOT.glob('Assets/**/*.cs'):
            self.assertTrue(Path(str(p) + '.meta').exists(), str(p))

    def test_menu_build_and_player_bindings(self):
        build = text('ProjectSettings/EditorBuildSettings.asset')
        self.assertIn('path: Assets/Scenes/MainMenu.unity', build)
        self.assertIn('path: Assets/Scenes/Riu.unity', build)
        self.assertIn('m_StringArgument: Riu', text('Assets/Scenes/MainMenu.unity'))
        player = block('Assets/Scenes/Riu.unity', 99943371)
        self.assertIn('Assembly-CSharp::Jugador', player)
        visual_id = int(re.search(r'visual: \{fileID: (\d+)\}', player).group(1))
        children = re.findall(r'^  - \{fileID: (\d+)\}', block('Assets/Scenes/Riu.unity', visual_id), re.M)
        self.assertEqual(len(children), 1)
        canonical = 'Assets/ArtRescue/Vehicles/Submari.prefab'
        self.assertIn(guid(canonical), block('Assets/Scenes/Riu.unity', children[0]))
        self.assertIn(guid('Assets/Scripts/VisualVehicle.cs'), text(canonical))
        self.assertIn(guid('Assets/Models/sub.obj'), text(canonical))
        self.assertIn('previsualitzacio: {fileID: 59418920}', block('Assets/Scenes/Riu.unity', 631860205))
        self.assertIn('m_CorrespondingSourceObject:', block('Assets/Scenes/Riu.unity', 59418920))
        # El menú ara mostra la composició estàtica de prefabs, sense un segon raïl.
        menu = 'Assets/Scenes/MainMenu.unity'
        preview = block(menu, 342067812)
        refs = [block(menu, child) for child in re.findall(r'^  - \{fileID: (\d+)\}', preview, re.M)]
        self.assertEqual(sum(guid(canonical) in t for t in refs), 1)
        self.assertEqual(sum(guid('Assets/ArtRescue/Escenaris/RiuRec.prefab') in t for t in refs), 7)
        self.assertNotIn(guid('Assets/Scripts/CreaRiu.cs'), text(menu))

    def test_rail_physics_audio_configuration(self):
        rail = block('Assets/Scenes/Riu.unity', 1402756581)
        self.assertIn('m_PlayOnAwake: 0', rail)
        self.assertIn('m_LoopMode: 0', rail)
        body = block('Assets/Scenes/Riu.unity', 99943368)
        self.assertIn('m_IsKinematic: 1', body)
        self.assertIn('m_CollisionDetection: 3', body)
        music = text('Assets/Resources/MusicaRescue.prefab')
        self.assertIn('m_Enabled: 1', music)
        self.assertIn('  Loop: 1', music)
        self.assertIn(guid('Assets/Audio/Estela.wav'), music)
        self.assertIn(guid('Assets/Scripts/MusicaRescue.cs'), music)
        for scene in ('MainMenu', 'Riu', 'Cel', 'Espai', 'PlanetaBoss', 'PracticaCombat'):
            self.assertNotIn(guid('Assets/Audio/Estela.wav'), text(f'Assets/Scenes/{scene}.unity'))

    def test_turn_prefab_data_and_mirrored_mesh(self):
        left = field_vec(block('Assets/Prefabs/Esq.prefab', 8671937848977154593), 'm_LocalRotation')
        right = field_vec(block('Assets/Prefabs/Dre.prefab', 3899632372244274006), 'm_LocalRotation')
        self.assertLess(left['y'], 0)
        self.assertLess(right['y'], 0)
        self.assertAlmostEqual(left['y'], right['y'])
        # Unity reflects the child world rotation with the parent's negative X scale.
        # The actual forward vectors are checked by ValidacioBase inside Unity.
        self.assertEqual(field_vec(block('Assets/Prefabs/Dre.prefab', 3494457632008520762), 'm_LocalScale')['x'], -1)
        for rotation in (left, right):
            self.assertAlmostEqual(sum(v*v for v in rotation.values()), 1, places=5)

    def test_river_sequence_and_obstacle_references_remain_valid(self):
        river = block('Assets/Scenes/Riu.unity', 631860205)
        entries = re.search(r'  riu:\n(.*?)  cami:', river, re.S)[1]
        values = [tuple(map(int, row)) for row in re.findall(r'\{x: (-?\d+), y: (\d+), z: (-?\d+)\}', entries)]
        self.assertEqual(len(values), 52)  # Recorregut de Denis integrat a main7ccc47a.
        self.assertEqual(sum(row[1] for row in values), 195)
        self.assertEqual(sum(row[2] == 0 for row in values), 10)
        self.assertEqual(sum(row[2] == 1 for row in values), 6)
        for prefab, count, obstacle in values:
            self.assertIn(prefab, (0, 1, 2))
            self.assertGreater(count, 0)
            self.assertIn(obstacle, (-1, 0, 1))
        model_guids = {guid(str(p.relative_to(ROOT))[:-5]) for p in ROOT.glob('Assets/Models/**/*.obj.meta')}
        for name in ['Rec', 'Esq', 'Dre']:
            original = text('Assets/Prefabs/' + name + '.prefab')
            decorated_path = 'Assets/ArtRescue/Escenaris/Riu' + name + '.prefab'
            self.assertIn(guid(decorated_path), river)
            original_meshes = set(re.findall(r'guid: (\w+)', original)) & model_guids
            self.assertTrue(original_meshes, name)
            for mesh_guid in original_meshes:
                self.assertIn(mesh_guid, text(decorated_path))
        self.assertIn(guid('Assets/Prefabs/Pont.prefab'), river)

    def test_no_lfs_pointers_and_binary_attributes(self):
        pointers = [str(p.relative_to(ROOT)) for p in ROOT.glob('Assets/**/*') if p.is_file()
                    and p.stat().st_size < 300 and p.read_bytes().startswith(b'version https://git-lfs')]
        self.assertEqual(pointers, [])
        result = subprocess.check_output(['git', 'check-attr', 'filter', '--', 'Assets/Audio/Estela.wav'], cwd=ROOT, text=True)
        self.assertIn('unspecified', result)
        for path in ['Library/test', 'Temp/test', 'Logs/test', 'output/windows/Rescue.exe']:
            result = subprocess.run(['git', 'check-ignore', path], cwd=ROOT, capture_output=True)
            self.assertEqual(result.returncode, 0, path)

if __name__ == '__main__':
    unittest.main(verbosity=2)
