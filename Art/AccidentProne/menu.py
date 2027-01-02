#!/usr/bin/env python3
"""Accident Prone's pictures for the menu: the bedroom as Death sees it, the same with its fan nudged, and Death's hand.

    python3 Art/AccidentProne/menu.py      into Assets/Resources/AccidentProne/Menu0.png to Menu2.png

The game's own view draws the rooms: needs what Tools/ApexPress/draw.js says, and Pillow. Then: python3 Art/Den/tv.py covers
"""
import os, subprocess, sys
from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); PRESS = os.path.join(ROOT, 'Tools', 'PronePress'); INTO = os.path.join(ROOT, 'Assets', 'Resources', 'AccidentProne')
FAN, TOUCH = (430, 205), (.2981, .2054)  # where its hand goes, and with which spot of it (ProneBoxes.Touch)
for i, off in enumerate(('', 'fan')):
    subprocess.run(['node', os.path.join(PRESS, 'press.js'), f'menu{i}', '1024', '1024', '1', '5', '0.5'], env={**os.environ, 'PRONE_SHOW': 'bed', 'PRONE_ALL': '1', 'PRONE_MESS': '0', 'PRONE_OFF': off}, check=True, stdout=subprocess.DEVNULL)
    Image.open(os.path.join(PRESS, 'out', f'menu{i}', '0.5.png')).convert('RGB').save(os.path.join(INTO, f'Menu{i}.png'), optimize=True)
hand = Image.open(os.path.join(INTO, 'Hud', 'Hand1.png')).convert('RGBA').resize((820, 820), Image.LANCZOS); all_ = Image.new('RGBA', (1024, 1024))
all_.paste(hand, tuple(int(a - 820 * t) for a, t in zip(FAN, TOUCH))); all_.save(os.path.join(INTO, 'Menu2.png'), optimize=True)
