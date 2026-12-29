"""Собирает трейлер: кадры S01–S10 + титры + звук -> trailer/3d-footage/deadstock-trailer.mp4.
Запуск из любой папки: python trailer/edit/make_trailer.py. Нужен ffmpeg.
Звуки кадров пишет сам рендер Unity (S0X.sounds.txt), здесь только громкость, музыка и S10."""
import os
import random
import shutil
import subprocess

HERE = os.path.dirname(os.path.abspath(__file__))
FOOT = os.path.abspath(os.path.join(HERE, '..', '3d-footage'))
GAME = os.path.abspath(os.path.join(HERE, '..', '..', 'TD-opus', 'Assets', '_Game'))
AUDIO = os.path.join(GAME, 'Audio')
FFMPEG = 'C:/ffmpeg/ffmpeg.exe' if os.path.exists('C:/ffmpeg/ffmpeg.exe') else 'ffmpeg'
TMP = os.path.join(HERE, 'tmp')
FPS = 24

# Кадр и его место в монтаже, секунды.
SHOTS = [('S01', 0, 3.5), ('S02', 3.5, 3), ('S03', 6.5, 2.5), ('S04', 9, 4.5), ('S05', 13.5, 3),
         ('S06', 16.5, 6), ('S07', 22.5, 2.5), ('S08', 25, 5), ('S09', 30, 2)]
# Живая игра: файл записи (в нём по 0,5 с запаса с краёв), сколько кадров, звуки от начала куска.
# Она снята без звука, события расставлены по картинке.
LIVE = [
    ('S10_hero', 78, [(0.1, 'zombie/groan', 0.8), (0.9, 'hero/dash', 0.8), (1.33, 'tower/nail', 1), (1.42, 'tower/nail', 1),
                      (1.5, 'slam', 0.8), (1.65, 'hit/flesh', 1.2), (1.65, 'zombie/die', 0.8), (2.08, 'boom', 1),
                      (2.08, 'crash', 0.7), (2.65, 'hit/flesh', 1), (2.8, 'hero/swing', 1), (2.95, 'boom', 1)]),
    ('S10_turrets', 102, [(0.05, 'zombie/growl', 0.8), (0.25, 'hero/swing', 1), (0.3, 'hit/flesh', 1), (0.75, 'hero/hurt', 0.8),
                          (0.95, 'hero/swing', 1), (1.0, 'hit/flesh', 1), (1.25, 'zap', 1), (1.55, 'hero/hurt', 0.8),
                          (2.4, 'hero/swing', 1), (2.45, 'hit/flesh', 1), (2.9, 'hero/hurt', 0.8), (3.05, 'hit/flesh', 1.2),
                          (3.4, 'skill/rocket_cart', 0.8), (3.5, 'fire', 0.7), (3.88, 'boom', 1), (3.88, 'crash', 0.7)]
     + [(0.1 + i * 0.17, 'tower/nail', 0.7) for i in range(20)]),
    ('S10_horde', 82, [(0.05, 'zombie/roar', 0.8), (0.2, 'hit/metal', 1), (0.7, 'hit/flesh', 1), (1.05, 'fire', 0.7),
                       (1.2, 'hit/flesh', 1), (1.4, 'hit/flesh', 1), (1.7, 'boom', 0.9), (1.9, 'wood_break', 1),
                       (2.2, 'boom', 0.9), (2.55, 'slam', 0.7), (2.87, 'zombie/die', 1)]),
    ('S10_body', 144, [(0.12, 'possess', 1.2), (0.5, 'zombie/growl', 1), (0.9, 'slam', 0.4), (1.2, 'hit/flesh', 0.7),
                       (1.5, 'slam', 0.4), (1.95, 'hit/flesh', 1), (2.2, 'slam', 0.4), (2.8, 'slam', 0.8),
                       (2.9, 'wood_break', 1), (3.2, 'hit/flesh', 1), (3.7, 'slam', 0.4), (4.4, 'boom', 1),
                       (4.45, 'zombie/roar', 1)])]
LIVE_AT = 32
TOTAL = LIVE_AT + sum(piece[1] for piece in LIVE) / FPS
TITLE = 1.6  # Титр держится столько в конце.

# Замедления: здесь музыка и звуки глохнут.
SLOW = [(18.85, 20.0), (27.47, 28.26)]

GAIN = {'hit/flesh': 0.5, 'hit/metal': 0.6, 'hero/step': 0.45, 'wood_break': 0.55, 'tower/nail': 0.8, 'slam': 0.7,
        'boom': 1.3, 'crash': 0.9, 'zombie/screech': 0.6, 'zombie/growl': 0.7, 'zombie/roar': 0.9, 'boss_wave': 0.5,
        'fire': 0.6, 'skill/rocket_cart': 0.9, 'hero/swing': 0.7, 'zap': 0.4}
ALIAS = {'ui/open': 'ui/good', 'ui/star': 'rare'}

# Когда, файл, откуда, до какого момента, громкость, появление, уход.
MUSIC = [(0.5, 'fight', 0, 9.05, 0.5, 0.01, 0.12),
         (9.0, 'calm', 0, 13.55, 0.75, 0.1, 0.1),
         (14.0, 'fight', 0, 25.05, 0.62, 0.005, 0.1),
         (25.0, 'boss', 0, 30.1, 0.6, 0.02, 0.3),
         (LIVE_AT, 'fight', 5.0, TOTAL - TITLE, 0.6, 0.005, 0.03),
         (TOTAL - TITLE, 'boss', 0, TOTAL, 0.7, 0.005, 0.9)]

# Шаги до нападения.
EXTRA = [(0.04, 'hero/step', 1), (0.34, 'hero/step', 1)]


def run(args):
    subprocess.run([FFMPEG, '-y', '-loglevel', 'error'] + args, check=True, cwd=TMP)


def variants(name):
    found = [name]
    while os.path.exists(os.path.join(AUDIO, f'{name}_{len(found) + 1}.wav')):
        found.append(f'{name}_{len(found) + 1}')
    return found


def sounds():
    """Все звуки ролика: время, файл, громкость, высота."""
    rng = random.Random(7)
    row = []
    for code, start, length in SHOTS:
        with open(os.path.join(FOOT, code + '.sounds.txt'), encoding='utf-8') as f:
            for line in f:
                if not line.strip():
                    continue
                time, name, volume, pitch = line.split()
                time = float(time)
                if -0.05 < time < length:
                    row.append((max(0, start + time), name, float(volume), float(pitch)))
    row += [(time, name, volume, 1) for time, name, volume in EXTRA]
    start = LIVE_AT
    for _, frames, events in LIVE:
        row += [(start + time, name, volume, 1) for time, name, volume in events]
        start += frames / FPS
    row.sort()
    last, out = {}, []
    for time, name, volume, pitch in row:
        # Одинаковые звуки в один миг только шумят.
        if time - last.get(name, -1) < 0.045:
            continue
        last[name] = time
        name = ALIAS.get(name, name)
        out.append((time, rng.choice(variants(name)), volume * GAIN.get(name, 0.8), pitch * rng.uniform(0.96, 1.04)))
    return out


def audio():
    inputs, graph, music, effects = [], [], [], []

    def source(name):
        inputs.extend(['-i', os.path.relpath(os.path.join(AUDIO, name + '.wav'), TMP)])
        return len(inputs) // 2 - 1

    for i, (at, name, begin, end, volume, rise, fall) in enumerate(MUSIC):
        n, length = source('music/' + name), end - at
        graph.append(f'[{n}:a]atrim={begin}:{begin + length},asetpts=PTS-STARTPTS,aresample=48000,'
                     f'aformat=channel_layouts=stereo,volume={volume},afade=t=in:d={rise},'
                     f'afade=t=out:st={length - fall}:d={fall},adelay={int(at * 1000)}:all=1[m{i}]')
        music.append(f'[m{i}]')
    for i, (at, name, volume, pitch) in enumerate(sounds()):
        n = source(name)
        graph.append(f'[{n}:a]aresample=48000,asetrate={int(48000 * pitch)},aresample=48000,'
                     f'aformat=channel_layouts=stereo,volume={volume:.3f},adelay={int(at * 1000)}:all=1[e{i}]')
        effects.append(f'[e{i}]')
    deaf = '+'.join(f'between(t,{a},{b})' for a, b in SLOW)
    graph.append(''.join(music) + f"amix=inputs={len(music)}:normalize=0:duration=longest,"
                 f"lowpass=f=320:enable='{deaf}',volume=0.55:enable='{deaf}'[music]")
    graph.append(''.join(effects) + f"amix=inputs={len(effects)}:normalize=0:duration=longest,"
                 f"lowpass=f=700:enable='{deaf}',volume=1.5,asplit[fx][key]")
    # Музыка чуть уступает ударам.
    graph.append('[music][key]sidechaincompress=threshold=0.12:ratio=3:attack=4:release=160[under]')
    graph.append(f'[under][fx]amix=inputs=2:normalize=0,apad,atrim=0:{TOTAL},'
                 f'acompressor=threshold=0.25:ratio=2.5:attack=6:release=120,volume=1.3,'
                 f'alimiter=limit=0.84:level=0,afade=t=out:st={TOTAL - 0.25}:d=0.25[out]')
    with open(os.path.join(TMP, 'audio.txt'), 'w', encoding='utf-8') as f:
        f.write(';\n'.join(graph))
    run(inputs + ['-filter_complex_script', 'audio.txt', '-map', '[out]', '-c:a', 'pcm_s16le', 'sound.wav'])


def say(text, size, y, a, b, color='white'):
    alpha = f"min(1,min((t-{a})/0.08,({b}-t)/0.1))"
    return (f"drawtext=fontfile=font.ttf:text='{text}':fontsize={size}:fontcolor={color}:borderw={max(4, size // 14)}"
            f":bordercolor=0x17100D:x=(w-text_w)/2:y={y}:alpha='{alpha}':enable='between(t,{a},{b})'")


ENCODE = ['-r', str(FPS), '-c:v', 'libx264', '-preset', 'slow', '-pix_fmt', 'yuv420p',
          '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709']


def video():
    # S10 отдельным файлом, как остальные кадры. Титр на куске с вселением.
    inputs, graph = [], []
    for i, (name, frames, _) in enumerate(LIVE):
        inputs += ['-i', os.path.join(FOOT, name + '.mp4')]
        first = FPS // 2
        graph.append(f'[{i}:v]trim=start_frame={first}:end_frame={first + frames},setpts=PTS-STARTPTS,setsar=1[v{i}]')
    end = TOTAL - LIVE_AT
    band = f"drawbox=y=ih*0.36:w=iw:h=ih*0.23:color=0x17100D@0.72:t=fill:enable='gte(t,{end - TITLE})'"
    title = say('ВЫБЕРИ СТОРОНУ', 170, 'h*0.475-text_h/2', end - TITLE, end + 1, '0xFFC23D')
    graph.append(''.join(f'[v{i}]' for i in range(len(LIVE))) + f'concat=n={len(LIVE)},{band},{title}[v]')
    run(inputs + ['-filter_complex', ';'.join(graph), '-map', '[v]', *ENCODE, '-crf', '12',
                  os.path.join(FOOT, 'S10_cut.mp4')])

    with open(os.path.join(TMP, 'list.txt'), 'w', encoding='utf-8') as f:
        for code in [s[0] for s in SHOTS] + ['S10']:
            f.write("file '%s'\n" % os.path.join(FOOT, code + '_cut.mp4').replace('\\', '/'))
    line = say('О! Пригодился', 74, 'h*0.84', 11.95, 13.15)
    run(['-f', 'concat', '-safe', '0', '-i', 'list.txt', '-i', 'sound.wav', '-vf', line, '-map', '0:v', '-map', '1:a',
         *ENCODE, '-crf', '20', '-c:a', 'aac', '-b:a', '256k', '-movflags', '+faststart',
         os.path.join(FOOT, 'deadstock-trailer.mp4')])


if __name__ == '__main__':
    os.makedirs(TMP, exist_ok=True)
    shutil.copy(os.path.join(GAME, 'Art', 'UI', 'Shift.ttf'), os.path.join(TMP, 'font.ttf'))
    audio()
    video()
    shutil.rmtree(TMP)
    print('готово')
