# Design rules

How Postern's screens are laid out, on every platform. The point is that nothing is placed by eye:
distances, lines, corners and colours come from the small sets below. Swift reads them from
`apps/mac/PosternKit/Sources/Design.swift`, the web from `apps/web/src/styles/tokens.css`. Windows uses
WinUI's own type styles and theme colours with the same distances.

## 1. Draw the lines first

Before placing anything, decide which lines the screen has. Then every element sits on them.

**Vertical lines** (where things start and end):

- the **page edge**, left and right: what stands alone, cards, banners and the message itself;
- the **text line**: where the main text starts beside a picture or symbol. In a message that is the
  sender's name. Everything between subject and message starts on the page edge or on this line.
- Symbols that belong to a text line stand centred in the column between the two.

**Horizontal lines** (what is read together):

- Texts in one row share a **baseline**, whatever their size.
- Symbols and buttons share the **middle** of that row's main text.
- A row's last symbol ends on the page edge. Its tap area may reach further; its picture may not.

```
|edge        |text line                              edge|
| (picture)  Meta Horizon                    3:03   (…)  |  ← one line: name, date, button
| (picture)  to Philipp                                  |
|     v      Details                                     |
|     #      Blocked 1 tracker · 10 links cleaned        |
```

If something needs a third line, the layout is wrong more often than the rule.

## 2. Distances

2, 4, 8, 12, 16, 24, 32 (`Gap.xxs` … `Gap.xxl`, `--space-1` … `--space-7`). Nothing between.

| Use | Distance |
|---|---|
| lines of one text block | 2 |
| symbol and its word, chips in a row | 4 or 8 |
| rows of one group, picture and text, inside a card | 12 |
| page edge, between groups | 16 |
| between sections | 24 or 32 |

The space around a group is always larger than the space inside it.

## 3. Corners

Control 8, card 12, large surface 20 (`Radius`). Capsules for chips. A shape inside another has the
smaller corner.

## 4. Colour says what something does

- **Accent, full strength: you can tap it.** Never a faded accent. It reads as switched off.
- **Grey: you can only read it.** Two greys, no more (`secondary`, and `tertiary` for hints).
- **Neutral symbols** (close, disclosure arrows, tool bars of the desktop apps) may be grey when their
  shape and place make clear that they are buttons; they get a hover or press state.
- **Hover shows.** Whatever the pointer is on and can click gets a soft, rounded fill that is plain to see on
  its surface: at least 9 % black in light mode, 14 % white in dark mode. Set once for the whole app.
- **Switched off**: the system's disabled look, only for things that really are.
- Red, orange and green keep their meaning: danger, attention, done.
- SwiftUI: `.secondary` inside a `Button` or `Menu` label is a faded accent. Use `Ink.quiet`.

- **One mark, one meaning, one place.** The bar at the start of a list row is the mailbox's colour and
  nothing else. The open or selected row has a tinted background, never a second bar beside it.

## 5. Say it once

- One fact, one line. Before adding a line, check whether the screen already says it.
- The more precise line wins, the general one goes.
- Numbers go through the plural rules ("1 tracker", "2 trackers"), in English and German.

## 6. Dialogs

- **The thing you came to do, on its own, is always there.** When a button does more ("Unsubscribe and
  archive"), a second one does only what was asked ("Unsubscribe only"). The sensible choice is the main
  button; the other stands beside it.
- An extra is only offered where it makes sense (no "archive" for mail in Trash).
- The main action has the accent, never Cancel. What can't be undone is red, and Enter then cancels.
- Buttons are as wide as their words need, in German too.

## 7. Sizes

- Tap area at least 44 × 44 on phones and iPad, 32 × 32 on the web, 28 × 28 in the desktop apps, also
  when the symbol is smaller.
- Text only in the platform's text styles, so it follows the reading size the user chose. At most
  three sizes in one block.

## 8. Before it is done

1. Take a picture. Draw the vertical and horizontal lines through it. Everything must sit on one.
2. Name every coloured thing: can it be tapped? Name every grey one: can it not?
3. Read every line. Does another one say the same?
4. Again in German, in dark mode, with the largest text and the smallest window.
5. `python3 scripts/design-check.py`: the number of values outside these sets may only go down.
