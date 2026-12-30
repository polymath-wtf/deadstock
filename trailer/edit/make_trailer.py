"""Собирает трейлер: кадры S01–S10 + титры + звук -> trailer/3d-footage/deadstock-trailer.mp4.
Запуск из любой папки: python trailer/edit/make_trailer.py. Нужен ffmpeg.
С аргументом sound меняет только звук: картинка из deadstock-trailer-v1-final.mp4 -> deadstock-trailer-v1-scream4.mp4.
Звуки прежние, из TD-opus/old_sound, кроме замен в SWAP.
Звуки кадров пишет сам рендер Unity (S0X.sounds.txt), здесь только громкость, музыка и S10."""
import os
import random
import shutil
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
FOOT = os.path.abspath(os.path.join(HERE, '..', '3d-footage'))
GAME = os.path.abspath(os.path.join(HERE, '..', '..', 'TD-opus', 'Assets', '_Game'))
AUDIO = os.path.abspath(os.path.join(GAME, '..', '..', 'old_sound', 'Audio'))
NEW = os.path.join(GAME, 'Audio')
FFMPEG = 'C:/ffmpeg/ffmpeg.exe' if os.path.exists('C:/ffmpeg/ffmpeg.exe') else 'ffmpeg'
TMP = os.path.join(HERE, 'tmp')
FPS = 24

# Кадр и его место в монтаже, секунды.
SHOTS = [('S01', 0, 3.75), ('S02', 3.75, 3), ('S03', 6.75, 3.2), ('S04', 9.95, 4.5), ('S05', 14.45, 3),
         ('S06', 17.45, 6.5), ('S07', 23.95, 7.5), ('S09', 31.45, 2.3)]
# Живая игра: файл записи, с какого кадра, сколько кадров, звуки от начала куска.
# Она снята без звука, события расставлены по картинке. У вставки S08 звуки свои, из её файла.
LIVE = [
    # Выстрел на бегу, удары, рывок сквозь толпу и вихрь.
    ('S10_katana', 0, 100, [(0.02, 'zombie/groan', 0.8), (0.08, 'hero/bow', 1), (0.25, 'boom', 0.6), (0.27, 'fire', 0.6),
                           (0.36, 'hero/swing', 1), (0.4, 'hit/flesh', 1.2), (0.85, 'hero/swing', 1), (0.89, 'hit/flesh', 1.2),
                           (1.05, 'hero/dash', 1), (1.2, 'hero/swing', 1), (1.24, 'hit/flesh', 1.2), (1.3, 'zombie/die', 0.8),
                           (1.48, 'skill/whirl', 1.2), (3.42, 'boom', 1)]
     + [(1.5 + i * 0.25, 'hero/swing', 0.8) for i in range(8)] + [(1.55 + i * 0.25, 'hit/flesh', 0.9) for i in range(8)]
     + [(1.9, 'zombie/die', 0.8), (2.6, 'zombie/die', 0.8), (3.45, 'zombie/die', 1)]),
    # Бегуны падают под катаной, тележка сносит толпу и взрывается в холодильниках, те валятся домино.
    ('S10_cart', 0, 82, [(0.02, 'zombie/screech', 0.9), (0.33, 'hero/swing', 1), (0.37, 'hit/flesh', 1.2),
                         (0.42, 'zombie/screech', 0.7), (0.72, 'hero/swing', 1), (0.76, 'hit/flesh', 1.2), (0.83, 'zombie/die', 0.8),
                         (0.98, 'skill/rocket_cart', 1), (1.0, 'fire', 0.8), (1.08, 'hit/flesh', 1), (1.17, 'hit/flesh', 1),
                         (1.29, 'hit/flesh', 1), (1.56, 'boom', 1.1), (1.58, 'crash', 0.9), (1.7, 'zombie/die', 0.8),
                         (1.8, 'slam', 0.8), (1.86, 'wood_break', 1), (1.93, 'hero/swing', 0.6), (1.98, 'hit/flesh', 0.6), (2.05, 'slam', 0.8), (2.1, 'crash', 0.6),
                         (2.26, 'hero/swing', 0.5), (2.33, 'hit/flesh', 0.5), (2.3, 'slam', 0.9), (2.36, 'wood_break', 1), (2.6, 'slam', 0.9), (2.65, 'crash', 0.6),
                         (2.9, 'slam', 0.9), (2.95, 'wood_break', 0.9)]),
    # Генератор в кольце башен, герой носится между толпами.
    ('S10_defence', 0, 124, [(0.02, 'zombie/growl', 0.8), (0.14, 'hero/bow', 1), (0.2, 'hit/flesh', 1), (0.6, 'hero/dash', 1),
                             (0.8, 'hero/swing', 1), (0.85, 'hit/flesh', 1.1), (1.33, 'hero/hurt', 0.8), (1.3, 'hero/swing', 1),
                             (1.35, 'hit/flesh', 1), (1.4, 'zap', 1), (1.65, 'hero/swing', 1), (1.7, 'hit/flesh', 1.1),
                             (1.92, 'hero/hurt', 0.8), (2.1, 'hero/swing', 1), (2.15, 'hit/flesh', 1), (2.55, 'hero/swing', 1),
                             (2.6, 'hit/flesh', 1), (2.8, 'zap', 1), (2.9, 'skill/whirl', 1.2), (3.3, 'zombie/die', 0.8),
                             (3.8, 'zap', 1), (4.2, 'zombie/die', 0.8), (4.83, 'boom', 1.1), (4.85, 'zombie/die', 1)]
     + [(2.95 + i * 0.25, 'hero/swing', 0.8) for i in range(8)] + [(3.0 + i * 0.25, 'hit/flesh', 0.9) for i in range(8)]
     + [(0.1 + i * 0.19, 'tower/nail', 0.6) for i in range(26)]),
    # Все буквы PLAY AS ZOMBIE разом: дальше играет орда.
    ('S08_cut', 0, 38, []),
    # Громила: вселение и таран.
    ('S10_body', 12, 120, [(0.12, 'possess', 1.2), (0.5, 'zombie/growl', 1), (0.9, 'slam', 0.4), (1.2, 'hit/flesh', 0.7),
                           (1.5, 'slam', 0.4), (1.95, 'hit/flesh', 1), (2.2, 'slam', 0.4), (2.8, 'slam', 0.8),
                           (2.9, 'wood_break', 1), (3.2, 'hit/flesh', 1), (3.7, 'slam', 0.4), (4.4, 'boom', 1),
                           (4.45, 'zombie/roar', 1)]),
    # Директор: тележка, удар по полу, пожирание и драка с героем.
    ('S10_boss', 4, 144, [(0.05, 'zombie/roar', 1), (0.25, 'crash', 0.6), (0.5, 'hit/metal', 1), (0.55, 'hero/hurt', 1),
                          (1.0, 'hero/swing', 1), (1.05, 'hit/flesh', 1), (1.25, 'hero/hurt', 0.8), (1.4, 'hero/swing', 1),
                          (1.45, 'hit/flesh', 1), (1.85, 'hero/swing', 1), (2.0, 'hero/dash', 1), (2.38, 'slam', 1.3),
                          (2.4, 'boom', 1), (2.88, 'slam', 1.2), (3.25, 'zombie/roar', 1), (3.27, 'zombie/die', 1),
                          (3.6, 'hero/swing', 1), (3.65, 'hit/flesh', 1), (4.0, 'hero/swing', 1), (4.25, 'hit/flesh', 1.3),
                          (4.27, 'hero/hurt', 1), (4.5, 'hero/swing', 1), (4.9, 'hero/swing', 1), (5.35, 'hero/swing', 1),
                          (5.75, 'hit/flesh', 1.3), (5.76, 'boom', 0.8)])]
LIVE_AT = 33.75
TOTAL = LIVE_AT + sum(piece[2] for piece in LIVE) / FPS
# Начало вставки: здесь музыка героя уступает музыке орды.
CARD_AT = LIVE_AT + sum(piece[2] for piece in LIVE[:3]) / FPS
FADE = 0.4  # Уход в чёрный в самом конце.

# Замедления: здесь музыка и звуки глохнут.
SLOW = [(19.8, 20.95), (28.92, 29.71)]

GAIN = {'hit/flesh': 0.5, 'hit/metal': 0.6, 'hero/step': 0.45, 'wood_break': 0.55, 'tower/nail': 0.8, 'slam': 0.7,
        'boom': 1.3, 'crash': 0.9, 'zombie/screech': 0.6, 'zombie/growl': 0.7, 'zombie/roar': 0.9, 'boss_wave': 0.5,
        'fire': 0.6, 'skill/rocket_cart': 0.9, 'hero/swing': 0.7, 'zap': 0.4}
ALIAS = {'ui/open': 'ui/good', 'ui/star': 'rare'}

# Когда, файл, откуда, до какого момента, громкость, появление, уход.
MUSIC = [(0.5, 'fight', 0, 10, 0.5, 0.01, 0.12),
         (9.95, 'calm', 0, 14.5, 0.75, 0.1, 0.1),
         (14.95, 'fight', 0, 24, 0.62, 0.005, 0.1),
         (23.95, 'boss', 0, 31.55, 0.6, 0.02, 0.3),
         (LIVE_AT, 'fight', 5.0, CARD_AT + 0.06, 0.6, 0.005, 0.06),
         (CARD_AT + 0.36, 'boss', 0, TOTAL, 0.65, 0.005, 0.9)]

# Шаги до нападения.
EXTRA = [(0.04, 'hero/step', 1), (0.34, 'hero/step', 1)]

# Правки отдельных звуков: примерное время и имя -> новый файл из игры или None, если только громкость; громкость.
SWAP = [(0.5, 'zombie/screech', 'zombie/screech', 0.27),     # S01, бегун сбивает прохожего.
        (0.72, 'zombie/growl', None, 0.35),                  # S01, ходок: тише.
        (19.15, 'zombie/screech', 'zombie/groan_3', 0.85)]   # S06, прыжок бегуна, дальше глохнет в замедлении.
# S07, выход орды: рёв и сирена вместе скрипели. Вместо них толпа из новых голосов: время, файл, громкость, высота.
DROP = [(24.0, 'zombie/roar'), (24.0, 'boss_wave')]
CROWD = [(23.97, 'zombie/growl_3', 0.42, 1), (24.12, 'zombie/groan_3', 0.6, 1),
         (24.6, 'zombie/growl_3', 0.2, 0.88), (24.85, 'zombie/groan_3', 0.32, 1.1),
         # Тележка сбивает зомби, голоса между ударами. Последний стон глохнет в замедлении.
         (27.12, 'zombie/attack_3', 0.85, 1), (27.5, 'zombie/growl_2', 0.5, 1), (27.88, 'zombie/attack_2', 0.85, 1),
         (28.1, 'zombie/groan', 0.65, 1), (28.55, 'zombie/attack_3', 0.7, 0.92)]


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
    for code, start, length in SHOTS + [('S08', CARD_AT, LIVE[3][2] / FPS)]:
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
    for _, _, frames, events in LIVE:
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
        file, volume, pitch = rng.choice(variants(name)), volume * GAIN.get(name, 0.8), pitch * rng.uniform(0.96, 1.04)
        for at, old, new, loud in SWAP:
            if name == old and abs(time - at) < 0.03:
                volume = loud
                if new:
                    file, pitch = os.path.join(NEW, new), 1
                    time -= 0.1  # Голос в новых записях вступает не сразу.
        if not any(name == gone and abs(time - at) < 0.03 for at, gone in DROP):
            out.append((time, file, volume, pitch))
    out += [(time, os.path.join(NEW, name), volume, pitch) for time, name, volume, pitch in CROWD]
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
                 f'aresample=192000,alimiter=limit=0.76:level=0,aresample=48000,afade=t=out:st={TOTAL - 0.25}:d=0.25[out]')
    with open(os.path.join(TMP, 'audio.txt'), 'w', encoding='utf-8') as f:
        f.write(';\n'.join(graph))
    run(inputs + ['-filter_complex_script', 'audio.txt', '-map', '[out]', '-c:a', 'pcm_s16le', 'sound.wav'])


def say(text, size, y, a, b, color='white'):
    alpha = f"min(1,min((t-{a})/0.08,({b}-t)/0.1))"
    return (f"drawtext=fontfile=font.ttf:text='{text}':fontsize={size}:fontcolor={color}:borderw={max(4, size // 14)}"
            f":bordercolor=0x17100D:x=(w-text_w)/2:y={y}:alpha='{alpha}':enable='between(t,{a},{b})'")


ENCODE = ['-r', str(FPS), '-c:v', 'libx264', '-preset', 'slow', '-pix_fmt', 'yuv420p',
          '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709']


def resound():
    run(['-i', os.path.join(FOOT, 'deadstock-trailer-v1-final.mp4'), '-i', 'sound.wav', '-map', '0:v', '-map', '1:a',
         '-c:v', 'copy', '-c:a', 'aac', '-b:a', '320k', '-movflags', '+faststart',
         os.path.join(FOOT, 'deadstock-trailer-v1-scream4.mp4')])


def video():
    # S10 отдельным файлом, как остальные кадры: герой, вставка, орда.
    inputs, graph = [], []
    for i, (name, first, frames, _) in enumerate(LIVE):
        inputs += ['-i', os.path.join(FOOT, name + '.mp4')]
        graph.append(f'[{i}:v]trim=start_frame={first}:end_frame={first + frames},setpts=PTS-STARTPTS,setsar=1[v{i}]')
    graph.append(''.join(f'[v{i}]' for i in range(len(LIVE)))
                 + f'concat=n={len(LIVE)},fade=t=out:st={TOTAL - LIVE_AT - FADE}:d={FADE}[v]')
    run(inputs + ['-filter_complex', ';'.join(graph), '-map', '[v]', *ENCODE, '-crf', '18',
                  os.path.join(FOOT, 'S10_cut.mp4')])

    with open(os.path.join(TMP, 'list.txt'), 'w', encoding='utf-8') as f:
        for code in [s[0] for s in SHOTS] + ['S10']:
            f.write("file '%s'\n" % os.path.join(FOOT, code + '_cut.mp4').replace('\\', '/'))
    line = say('Yeah, Useful!', 74, 'h*0.84', 12.9, 14.1)
    run(['-f', 'concat', '-safe', '0', '-i', 'list.txt', '-i', 'sound.wav', '-vf', line, '-map', '0:v', '-map', '1:a',
         *ENCODE, '-crf', '20', '-c:a', 'aac', '-b:a', '256k', '-movflags', '+faststart',
         os.path.join(FOOT, 'deadstock-trailer.mp4')])


if __name__ == '__main__':
    os.makedirs(TMP, exist_ok=True)
    shutil.copy(os.path.join(GAME, 'Art', 'UI', 'Shift.ttf'), os.path.join(TMP, 'font.ttf'))
    audio()
    if sys.argv[1:] == ['sound']:
        resound()
    else:
        video()
    shutil.rmtree(TMP)
    print('готово')
