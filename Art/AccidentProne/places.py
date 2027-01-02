"""Where everything is, for the rules and for the mouse: python places.py, after render.py. Writes Assets/Scripts/Scenarios/AccidentProne/Sim/Places.cs."""
import json, os
HERE = os.path.dirname(os.path.abspath(__file__)); DIR = os.path.join(os.environ.get('PRONE_WORK', os.path.join(HERE, 'work')), 'house')
ROOMS = ['bath', 'bed', 'kitchen', 'hall']
THINGS = {'bath': ['soap', 'dryer', 'cabinet', 'heater', 'candle', 'bleach'], 'bed': ['case', 'fan', 'lamp', 'iron', 'marbles', 'dumbbell'], 'kitchen': ['stove', 'ball', 'knives', 'kettle', 'pan', 'banana'], 'hall': ['skate', 'sword', 'clock', 'umbrella', 'lead', 'fuses']}
MESS = {'bath': ['rack', 'roll', 'mat'], 'bed': ['picture', 'teddy', 'slippers'], 'kitchen': ['picture', 'drawer', 'cereal'], 'hall': ['mat', 'picture', 'boots']}


def spot(a): return f'new Spot({(a[0] + a[2]) / 2 / 3600 * 200 - 100:.1f}f, {38 - (a[1] + a[3]) / 2 / 1728 * 96:.1f}f, {max(2, (a[2] - a[0]) / 2 / 3600 * 200):.1f}f, {max(2, (a[3] - a[1]) / 2 / 1728 * 96):.1f}f)'


def main():
    out = ['// Made by Art/AccidentProne/places.py: where everything is from where you stand. Don\'t edit this by hand.', 'namespace Prone.Sim', '{', '    public static class Places', '    {',
           '        /// <summary>A thing in one of its two places is four of them: as it should be in the first, nudged in the first, and the same for the second.</summary>', '        public static readonly Spot[] Things =', '        {']
    for r in ROOMS:
        J = json.load(open(os.path.join(DIR, f'{r}-room.json')))
        for t in THINGS[r]: out.append(f'            ' + ', '.join(spot(J[f'{t}{i}{k}']) for i in (0, 1) for k in (0, 1)) + f', // {r}: {t}')
    out += ['        };', '        /// <summary>What may lie about and harms nobody, neat and crooked.</summary>', '        public static readonly Spot[] Mess =', '        {']
    for r in ROOMS:
        J = json.load(open(os.path.join(DIR, f'{r}-room.json')))
        for t in MESS[r]: out.append('            ' + ', '.join(spot(J.get(f'{t}-{k}') or J[f'{t}-1']) for k in (0, 1)) + f', // {r}: {t}')
    out += ['        };', '    }', '}', '']
    open(os.path.join(HERE, '../../Assets/Scripts/Scenarios/AccidentProne/Sim/Places.cs'), 'w').write('\n'.join(out))


if __name__ == '__main__': main()
