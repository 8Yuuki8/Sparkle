# Sparkle — Full Deck Map

## 1. Snapshot

**Why 88 cards.** In Early Access (v0.100.0) the StS2 characters hold 87–88 cards each. Necrobinder, for example, is 4 Starter / 20 Common / 36 Uncommon / 26 Rare / 2 Ancient = 88 (35 Attacks, 35 Skills, 18 Powers). Sparkle copies the *reward pool* split exactly (20 / 36 / 26 = 82 cards) and swaps "4 starters + 2 Ancients" for "3 starters + 3 Additional Roles". Those numbers may drift before 1.0, but the structure rescales easily.

**Card counts by rarity and type (88 cards)**

| Rarity | Attack | Skill | Power | Role | Total |
|---|---:|---:|---:|---:|---:|
| Starter | 1 | 1 | 0 | 1 | 3 |
| Additional Roles | 0 | 0 | 0 | 3 | 3 |
| Common | 9 | 11 | 0 | 0 | 20 |
| Uncommon | 12 | 16 | 8 | 0 | 36 |
| Rare | 7 | 8 | 11 | 0 | 26 |
| **Total** | **29** | **36** | **19** | **4** | **88** |

**Cost curve of the 82-card reward pool**

| Rarity | 0 | 1 | 2 | 3 | 4 | X | Total |
|---|---:|---:|---:|---:|---:|---:|---:|
| Common | 6 | 13 | 1 | 0 | 0 | 0 | 20 |
| Uncommon | 9 | 20 | 7 | 0 | 0 | 0 | 36 |
| Rare | 1 | 7 | 11 | 5 | 1 | 1 | 26 |
| **Pool** | **16** | **40** | **19** | **5** | **1** | **1** | **82** |

---

## 2. Rules reference

### 2.1 Energy

- Base is **2/2** each turn. "Max Energy" is the turn-start refill. Effects can push current Energy above it, and unspent Energy is lost at end of turn unless a card says otherwise (overflow is allowed "under specific effects").

### 2.2 Role cards, Lv and Laugh

- **Role** is a card type. One per deck; they can morph into new forms. It always stays in hand, is never discarded, shuffled, or exhausted, and does not take part in "on play" / "on draw" counters. The card header reads **[Eternal Actor]** in-game. Its four sub-properties are dev-note shorthand only.
- Roles are obtained from **The Tavern** event right after **Act 2-3** ancients. They are never in card rewards or shops.
- Every Role except **Maestro** starts combat at **Lv 0** (a Hanabi with **Balloon Party** starts at **Lv 3**) and possesses the same Laugh value. **Maestro** has no Lv and a fixed base Laugh of 3 (see 3.3).
- Each Role except Maestro can raise or lower its **Lv**. How to do so, and what playing the Role does, are Role-specific.
- Role cards cannot be upgraded the normal way: Smith and in-combat upgrade effects skip them. The Tavern's **Upgrade** option instead applies the Role's own **enchantment**, once (see 3.6).

### 2.3 Laugh math

- **Laugh = Lv value + Laugh bonus** (Laugh bonus is internal term, not a keyword: a separate additive stat that cards raise "this turn", "next turn", "for N turns" or "this combat").
- On a Masked Kick/Defend, damage per hit = `floor((base + Strength) × Weak/Vulnerable modifiers) + Laugh`. Block works the same way with Dexterity and Frail.
- As a bonus on a card, Laugh is **not** affected by Strength, Dexterity, Weak, Vulnerable or Frail. It is a deterministic extra. When Laugh is the damage of a Pop hit, Pop's own rules apply (see 2.4).
- On multi-hit cards Laugh is added per hit, before the hit-count multiplier.

### 2.4 Pop

- Pop hits a **random enemy**, one hit at a time, re-rolling the target each hit.
- Odd hits: 1st, 3rd, 5th, … **ignore Block**; hits 2, 4, 6, … do not. Every separate Pop trigger starts its own count, and the count never carries across cards, turns or combats.
- Pop damage per hit = `Laugh`, then Vulnerable applies.
- "Pop N times" means N hits. Loud Bang (U-36) adds flat damage to each hit before multipliers.
- An **extra Pop** is a separate Pop event triggered on top of a card's own Pop (Chain Reaction, R-26). It starts its own hit count and counts toward Hanabi like any other Pop.

### 2.5 Trick

- A Trick card ignores Vulnerable on both parties and turns Weak into a **positive bonus.**
- Damage = `floor((base + Strength) × (1 + 0.25 × bool[you are Weak] + 0.25 × bool[target is Weak]))`. The two bonuses are additive: +25% with one party Weak, +50% with both.
- Trick sits mostly on high-output cards. Tentatively going to make every Trick base value a multiple of 4, to benefit from 0.25x and 0.5x bonus.

### 2.6 0-cost triggers

- Effects that care about a 0-cost card (Crowd Pleaser U-30, Chain Reaction R-26) read the card's current cost. A Kick or Defend played under Masked at Role Lv 2 or higher costs more than 0, so it does not count. At Lv 1 it still costs 0, so it does count.
- Role cards never count: they do not take part in card-play effects.

---

## 3. Role cards

### 3.1 The four Roles

| | Fool's Mask | Maestro | Hanabi | Sparxie |
|---|----------------|---------|--------|--------|
| Fantasy | The Masked Fool  | A machine that recalls growing stars | Everything becomes fireworks | The straight man is the Weak one |
| Lv rises | +1 per Kick/Defend played while not Masked | None (no Lv) | +2 per Pop a card triggers | +1 per Trick card played |
| Lv falls | Resets when all Masked are consumed | None (no Lv) | -1 at turn end if no Pop were triggered; fully when played | −1 at turn end |
| Laugh | By Lv: 2, then 4 from Lv 2 | Fixed at 3 | By Lv: 2, then 4 from Lv 2 | By Lv: 2, then 4 from Lv 2 |
| Play | Arm Masked, or disarm | Once per turn, recall a Rising Star or Comet from your Draw Pile (random) | Pop once per (Lv + Masked stacks) | Gain 1 Weak and STR equal to Laugh this turn, every other turn |
| Masked | Empowers Kick/Defend | Cannot be gained | +1 Pop hit per stack | Cannot be gained |
| Enchantment | Fool's Parade: resets to Lv 1 | Unnamed: recalls 2 cards | Balloon Party: start combat at Lv 3 | Sparxicle: Lv no longer falls |
| Source | Starter | Tavern Event | Tavern Event | Tavern Event |


### 3.2 Fool's Mask

- **Lv:** +1 per Kick or Defend played while **Masked** is not *armed*. Lv ranges from 0 to 3.
- **Play:** Arm 1 stack of **Masked**, or disarm **Masked** and preserve **Lv**.
- **Masked state:** while **Masked** is armed, preserve Role Lv. Playing Kick or Defend yields greater results and costs more Energy from Lv 2 (Lv 1 only adds Laugh). This action also removes 1 stack of **Masked**; if the final stack is removed, reset the **Role Lv**.
- **Turn End:** If Masked remains armed at turn end, reset Lv.
- **Enchantment (Fool's Parade):** Reset level to 1 instead.

#### Masked state machine

Kick and Defend bonus per Role Lv:
| Lv | Laugh | Energy Tax | Effect on the next Masked Kick/Defend |
|----|------:|---------:|--------------------------------------------|
| 0 | 2 | 0 | Unreachable/None |
| 1 | 2 | 0 | adds Laugh |
| 2 | 4 | +1 | adds Laugh |
| 3 | 4 | +2 | adds Laugh, Replay once, then Exhaust. |

Scenario breakdown:
| Situation | Event | Result |
|-----------|-------|--------|
| Not Masked, Lv n | Play Kick or Defend | Card is normal. Lv +1 (cap 3). |
| Not Masked, Lv n | Play Fool's Mask | Gain 1 Masked. It arms the current Lv n. |
| Masked ×s | Play Kick or Defend | The card gets the Lv n effect (+Laugh, Tax, Lv 3 Replay + Exhaust). Consume 1 Masked. Lv is held while any Masked remains. If that was the last stack, Lv resets to 0 (1 with Fool's Parade). |
| Masked ×s | Play Fool's Mask | Disarm: all Masked stacks removed, Lv kept. |
| Masked | End of turn | Masked is dispelled and Lv resets to 0 (1 with Fool's Parade). |
| Not Masked | End of turn | Lv persists into the next turn. |
| Any | Lv-manipulation card | Applies normally, even while Masked. |
| Any | "Masked extension" card | Only playable while Masked is active. |



### 3.3 Maestro

- **Lv:** none. Maestro does not use the leveling system. Its Laugh is a fixed base of 3, and Laugh bonuses still add to it during a combat.
- **On obtaining:** add 1 **Rising Star** and 1 **Comet** to the deck.
- **Play:** once per turn, recall a **Rising Star** or a **Comet** from your Draw Pile into your Hand, at random (not your choice). The randomness is true, with a hidden safeguard: the same card is never recalled 4 times in a row (it applies only when both cards are in the Draw Pile, and resets each combat). With neither card in the Draw Pile, Maestro can still be played and does nothing, and that play still uses the turn's play.
- **Rising Star** (Skill, 0 cost): Gain 3 Block. Raise your Comets' damage by your Laugh. Shuffle into your Draw Pile. Upgrade: 4 Block.
- **Comet** (Attack, 0 cost): Deal 3 damage. Raise your Rising Stars' Block by your Laugh. Shuffle into your Draw Pile. Upgrade: 4 damage.
- **Cross-growth:** playing one raises the other by your current Laugh, bonuses included, for the rest of the combat and on every copy of the other card. A card never raises itself: to grow Comet's damage, play a Rising Star, and the other way round.
- **Not Kick or Defend:** Rising Star and Comet are neither Kick or Defend nor Fake cards. Everveil, Thick Greasepaint (U-29), Chorus Line (R-01), Light the Fuse (U-22) and Afterglow (U-35, WIP) ignore them.
- **Example (one possible run):** with Laugh 3, Maestro recalls Comet on turn 1: 3 damage, and Rising Star's Block becomes 6. On turn 2 it recalls Rising Star: 6 Block, and Comet's damage becomes 6. On turn 3 Comet deals 6 and Rising Star goes to 9.
- **Enchantment (unnamed):** recall 2 cards instead of 1.

### 3.4 Hanabi

- **Lv:** +2 for each Pop a card triggers, extra Pops included (Slapstick with Chain Reaction is +4); Hanabi's own Pop does not count. −1 at turn end if no Pop was triggered. Lv has no upper cap.
- **Passive:** At the start of each turn, gain 1 Masked stack; at turn end, lose 1 Masked stack if any exist.
- **Play:** Pop once for each Lv and Masked stack, then reset Role Lv to 0.
- **Example:** Role Lv 3, Masked stacks 2 → play Hanabi for 3 + 2 = Pop 5 times.
- **Enchantment (Balloon Party):** Start combat at Lv 3.

### 3.5 Sparxie

- **Lv:** +1 for each Trick card played (a card that replays counts once); −1 at turn end, to a minimum of 0. Lv ranges from 0 to 3.
- **Play:** Gain 1 Weak and Strength equal to Laugh this turn. Laugh is read when Sparxie is played; at turn end, exactly that Strength is removed. Once played, Sparxie cannot be played again that turn or on the next player turn. It is unplayable at Lv 0, and playing it does not change Lv.
- **Example:** Lv 2 (Laugh 4), both parties Weak, **Rubber Hammer** (U-07): (16 + 4 Strength) × 1.5 = 30 damage.
- **Enchantment (Sparxicle):** Lv no longer falls at end of turn.

### 3.6 Acquisition and swapping

- After **Act 2 and 3** Ancients, **The Tavern** event appears. The player can choose between the **Upgrade** and **Morph** options. The first applies the Role's own **enchantment** (Fool's Parade, Balloon Party or Sparxicle; Maestro's is unnamed); the latter morphs the Role card into a random other Role, and the enchantment is not kept. If the Role card already has its enchantment, Upgrade is locked and the player can choose to skip.

### 3.7 Masked and the other Roles

- **Masked** is used by Fool's Mask (it empowers Kick and Defend) and by Hanabi (each stack is an extra Pop hit). The other Roles do not use it.
- Under **Maestro** and **Sparxie**, Masked cannot be gained: effects that gain or increase Masked do nothing, and a card that is only playable while Masked cannot be played (Hold the Pose then gives only its Block).
- Cards that mention Masked stay in the card pool. The Masked tooltip changes with the Role card in the deck and, under Maestro and Sparxie, says that Masked cannot be gained.

---

## 4 The full deck map (all 88 cards)

**How to read the tables**

- **ID prefixes:** ST starter, RL Role, C Common, U Uncommon, R Rare.
- **Effect** shows base values. **Upgrade** shows only what changes ("Cost 0" means the cost becomes 0).
- For Role cards the last column is the Role's **Enchantment**, not an upgrade: Role cards cannot be upgraded.
- **Rework target:** a card marked *(rework)* will be overhauled after player feedback. Treat its text as a placeholder.
- **WIP:** a card marked *(WIP)* is still being designed. Its text, cost and upgrade are placeholders.
- **Power upgrades:** a Power's upgrade changes one thing, its cost or its effect, never both.

### 4.1 Starter (3) and generated cards

| ID | Card | Type | Cost | Effect | Upgrade |
|----|------|------|------|--------|---------|
| ST-01 | Kick | Attack | 0 | Deal 3 damage. | Deal 4 damage. |
| ST-02 | Defend | Skill | 0 | Gain 3 Block. | Gain 4 Block. |
| ST-03 | Fool's Mask | Role | 0 | [Eternal Actor] Lv 0-3 · Laugh X. Arm Masked. If you are already Masked, disarm it. | Enchantment (Fool's Parade): Lv resets to 1 instead of 0. |
  
Generated cards (not counted in the total): Spark and Smoke potions create **Fake Kick** (0 cost, Attack, deal 5 damage, Exhaust) and **Fake Defend** (0 cost, Skill, gain 5 Block, Exhaust). Maestro (3.3) adds **Comet** (0 cost, Attack, deal 3 damage, grows) and **Rising Star** (0 cost, Skill, gain 3 Block, grows) to the deck.  
*Fool's Mask is both a Starter and a Role card.*

### 4.2 Role cards (3)

Not in card rewards or shops. Offered by The Tavern event. Fool's Mask (ST-03) is the fourth Role. Role cards cannot be upgraded: the last column is each Role's Enchantment, applied by The Tavern.

| ID | Card | Type | Cost | Effect | Enchantment |
|----|------|------|------|--------|-------------|
| RL-01 | Maestro | Role | 0 | [Eternal Actor] Laugh 3. Recall a Rising Star or Comet from your Draw Pile. Once per turn. | Unnamed: Recall 2 cards instead of 1. |
| RL-02 | Hanabi | Role | 0 | [Eternal Actor] Lv 0+ · Laugh X. Pop once for each Lv and Masked stack. Consume all. | Balloon Party: Start combat at Lv 3. |
| RL-03 | Sparxie | Role | 0 | [Eternal Actor] Lv 0-3 · Laugh X. Gain 1 Weak. Gain Strength equal to Laugh this turn. Can only be played every other turn. | Sparxicle: Lv no longer falls at end of turn. |

### 4.3 Common (20)

| ID | Card | Type | Cost | Effect | Upgrade |
|----|------|------|------|--------|---------|
| C-01 | Monodrama | Attack | 1 | Deal 7 damage. Add a Kick into your Discard Pile. | Deal 9 damage. |
| C-02 | Slapstick | Attack | 0 | Pop once. Draw 1 card. | Pop twice. |
| C-03 | Cream Pie | Attack | 1 | Deal 6 damage. Apply 1 Weak. | Apply 2 Weak. |
| C-04 | Firecracker | Attack | 1 | Pop 2 times. | Pop 3 times. |
| C-05 | Confetti Burst | Attack | 1 | Deal 7 damage to ALL enemies. | Deal 10 damage to ALL enemies. |
| C-06 | Trapdoor | Attack | 2 | Deal 12 damage. Trick. | Deal 16 damage. |
| C-07 | Upvote | Attack | 0 | Lose 3 HP. Deal 10 damage. | Lose 1 HP |
| C-08 | Double Take | Attack | 1 | Deal 4 damage twice. | Deal 5 damage twice. |
| C-09 | Hype Farming | Attack | 1 | Deal 4 damage. Deals 2 additional damage for each card played this turn. | Deal 6 damage. |
| C-10 | Quick Change | Skill | 1 | Gain 5 Block. Draw 2 cards. | Gain 8 Block. |
| C-11 | Curtain Cover | Skill | 1 | Gain 8 Block. | Gain 11 Block. |
| C-12 | Prop Box | Skill | 1 | Add a Kick and a Defend into your Hand. | The added cards are upgraded. |
| C-13 | Pratfall | Skill | 0 | Gain 6 Block. Gain 1 Weak. | Gain 8 Block. |
| C-14 | Whoopee Cushion | Skill | 1 | Gain 5 Block. Apply 1 Weak to ALL enemies. | Gain 8 Block. |
| C-15 | Burn the Script | Skill | 0 | Exhaust a card from your Hand. Gain 1 Energy. Exhaust. | Gain 2 Energy. |
| C-16 | Backstage Pass | Skill | 1 | Gain 5 Block. Put a card from your Discard Pile into your Hand. | Gain 8 Block. |
| C-17 | Rehearse | Skill | 0 | Raise Role Lv by 1. Exhaust. | Raise Role Lv by 2. |
| C-18 | Layaway | Skill | 1 | Gain 5 Block. Next turn, gain 1 Energy. | Gain 8 Block. |
| C-19 | Spotlight | Skill | 1 | Gain 5 Block. Apply 2 Vulnerable. | Gain 8 Block. |
| C-20 | Giggle | Skill | 0 | Laugh +2 this turn. | Laugh +3 this turn. |

**Card notes**

- **C-17** raises Role Lv, and Maestro has no Lv, so under Maestro it does nothing. It needs a level-free fallback (see the DevNotes, section 8).

### 4.4 Uncommon (36)

| ID | Card | Type | Cost | Effect | Upgrade |
|----|------|------|------|--------|---------|
| U-01 | Bring Down the House | Attack | 2 | Deal 12 damage to ALL enemies. | Deal 16 damage to ALL enemies. |
| U-02 | Shoulder Check | Attack | 1 | Deal 4 damage. Gain 1 Strength.| Cost 0. |
| U-03 | Heckle Back | Attack | 1 | Deal 9 damage. Apply 1 Vulnerable. | Deal 12 damage. |
| U-04 | Take a Bow | Attack | 1 | Deal 4 damage; next turn, gain 1 extra Energy. | Deal 5 damage. |
| U-05 | Reprise | Attack | 1 | Pop 2 times. Gain 6 Block. | Pop 3 times. Gain 9 Block. |
| U-06 | Sparkler | Attack | 1 | Pop 2 times. If you have Exhausted a card this turn, gain 2 Energy. | Pop 3 times. |
| U-07 | Rubber Hammer | Attack | 2 | Deal 16 damage. Trick. | Deal 20 damage. |
| U-08 | Pie Storm | Attack | 2 | Deal 8 damage to ALL enemies. Trick. | Deal 12 damage to ALL enemies. |
| U-09 | Prank Call | Attack | 1 | Apply 1 Weak. Deal 8 damage. Trick. | Deal 12 damage. |
| U-10 | Roman Candle | Attack | 2 | Pop 4 times. | Pop 5 times. |
| U-11 | Bottle Rocket | Attack | 0 | Pop once. Pop once more for each card Exhausted this combat. | Pop twice, then once more for each card Exhausted this combat. |
| U-12 | Build-Up | Attack | 1 | Laugh +2 for 2 turns. Pop 2 times.|  Laugh +3 for 2 turns. Pop 3 times. |
| U-13 | Fourth Wall | Skill | 1 | Gain 11 Block. Exhaust. | Gain 15 Block. |
| U-14 | Crowd Control | Skill | 1 | Gain 5 Block. Apply 1 Weak and 1 Vulnerable to ALL enemies. | Gain 8 Block. |
| U-15 | Hold the Pose | Skill | 1 | Gain 6 Block. Increase Masked stacks by 1. | Gain 9 Block. |
| U-16 | Encore | Skill | 0 | Only playable while Masked. Gain 1 Masked. Exhaust. | Gain 2 Masked. |
| U-17 | Comp Ticket | Skill | 0 | Next card played generates 1 Energy. Exhaust. | Generate 2 Energy. |
| U-18 | Understudy | Skill | 1 | Put a card from your Exhaust Pile into your Hand. | Choose up to 2 cards. |
| U-19 | Prop Closet | Skill | 1 | Put 2 0-cost cards from your Draw Pile into your Hand. | Put 3 0-cost cards. |
| U-20 | Intermission | Skill | 1 | Shuffle your Discard Pile into your Draw Pile. Draw 2 cards. | Draw 3 cards. |
| U-21 | Wait in the Wings | Skill | 2 | Gain 11 Block. Retain your Hand this turn. | Gain 15 Block. |
| U-22 | Light the Fuse | Skill | 0 | Exhaust a Kick or Defend from your Hand. Gain 3 Energy. Pop once. | Pop twice. |
| U-23 | Rain Check | Skill | 0 | Gain 3 Energy. | Gain 4 Energy. |
| U-24 | Fire Sale | Skill | 1 | Generate 3 Kick and 3 Defend in each of your Draw Pile and Discard Pile. | Cost 0. |
| U-25 | Advance Payment | Skill | 0 | Gain 2 Energy. Next turn, gain 1 less Energy. Exhaust. | Retain. |
| U-26 | Mutual Embarrassment | Skill | 0 | Apply 1 Weak to ALL entities. | Retain. |
| U-27 | Sleight of Hand | Skill | 0 | Choose a card in your Hand. It gains Trick this turn. Exhaust. | Cost 0. |
| U-28 | Tickle | Skill | 0 | Exhaust a card from your Hand. Laugh +2 this combat. Exhaust. | Laugh +3 this combat. |
| U-29 | Thick Greasepaint | Power | 1 | Every 4th Kick or Defend you play, add a copy of it into your Hand without Exhaust. | Innate. |
| U-30 | Crowd Pleaser | Power | 2 | Whenever you play a 0-cost card, deal damage to the leftmost enemy equal to the number of 0-cost cards you have played this turn. | Cost 1. |
| U-31 | Opening Night | Power | 1 | At the start of your turn, gain Block equal to your Laugh. | Innate. |
| U-32 | Second Act | Power | 1 | Draw 1 card. Whenever you play a Trick card, draw 1 card. | Cost 0. |
| U-33 | Dark Comedy | Power | 1 | Whenever you are attacked, Laugh +1 next turn. | Cost 0. |
| U-34 | Stage Crew | Power | 2 | A Skill played right after an Attack: Laugh +1 this turn. An Attack played right after a Skill: gain 2 Block. | Cost 1. |
| U-35 | Afterglow *(WIP)* | Power | 1 | Add a Fake Kick and a Fake Defend to your Hand. Whenever a Kick or Defend is Exhausted, add a matching Fake Kick or Fake Defend to your Hand. | Cost 0. |
| U-36 | Loud Bang | Power | 1 | Pop deals 2 additional damage. | Pop deals 3 additional damage. |

**Card notes**

- **U-29** counts Kick and Defend together. It triggers on the 4th, 8th, 12th and so on card played, and adds a copy of that card to your Hand. The copy is an exact copy except that it has no Exhaust, even if Everveil had given the original Exhaust. The count carries over between turns and starts at 0 each combat. Fake Kick and Fake Defend do not count. Everveil applies to the copy when it is played.
- **U-30** counts the 0-cost cards you play each turn (see 2.6) and resets at the start of each turn. Each one deals damage to the leftmost enemy equal to that count, with no cap: 1, 2, 3, 4, 5 and so on, so n cards deal 1 + 2 + ... + n in total. The damage is unpowered, so Strength does not add to it and Weak does not reduce it.
- **U-31** reads Laugh at the start of your turn, so only lasting Laugh counts: the Lv value plus "this combat" and "for N turns" bonuses. "This turn" bonuses have expired by then. U-33's bonus applies first.
- **U-32** counts once per card played, so a replayed Trick card does not draw again. A card that gains Trick this turn (Sleight of Hand, Double Act) counts.
- **U-33** triggers on each enemy attack that targets you, even if Block absorbs all of it. For now, an attack counts once however many hits it has. The bonus applies on your next turn only and before other start-of-turn effects, so it also raises U-31's Block.
- **U-34** looks at the card played right before the current one. A Skill right after an Attack gives Laugh +1 this turn, and an Attack right after a Skill gains Block. Any other card in between, including a Power, breaks the chain. Role cards neither trigger it nor break it. A replayed card counts once, and the tracker resets at the start of each turn.
- **U-35** is work in progress, and its text, cost and upgrade are placeholders. Working direction: on play it adds a Fake Kick and a Fake Defend, so it is never a dead draw. The trigger alone fires late, because with Everveil a basic only exhausts on its second play, after the first reshuffle (in a rough simulation of a 27-card deck, about 1 had exhausted by turn 6 and about 4 by turn 8). Then, when a Kick or Defend is Exhausted (including a Lv 3 Masked Kick or Defend, which exhausts on its first play), add the matching Fake to your Hand; if your Hand is full, it goes to the Discard Pile. Fake Kick and Fake Defend are not Kick or Defend, so they cannot trigger it again, and neither can Comet or Rising Star. Watch Light the Fuse (it refunds its own cost), Cheat, and free-card volume with Crowd Pleaser and Chain Reaction. The earlier versions (gain 2 Block per exhaust, and draw 1 card per exhaust, which matched Dark Embrace) were set aside.

### 4.5 Rare (26)

| ID | Card | Type | Cost | Effect | Upgrade |
|----|------|------|------|--------|---------|
| R-01 | Chorus Line | Attack | 2 | Deal 2 damage for each Kick and Defend you have played this combat. | Deal 3 damage for each. |
| R-02 | Burn It Down | Attack | 3 | Deal 36 damage. This card costs 1 less for each card Exhausted this turn. | Deal 44 damage. |
| R-03 | Ash Heap | Attack | 2 | Deal 2 damage for each card in your Exhaust Pile. | Deal 3 damage for each card. |
| R-04 | Custard Cannon | Attack | 3 | Deal 28 damage. Trick. | Deal 36 damage. |
| R-05 | Banana Split | Attack | 2 | Apply 1 Weak to ALL enemies. Deal 12 damage to ALL enemies. Trick. | Deal 16 damage to ALL enemies. |
| R-06 | Curtain Fall | Attack | X | Pop X times. | Pop X+1 times. |
| R-07 | The End | Attack | 4 | Pop 2 times. If fatal, this card gains +1 Pop. Exhaust. | Cost 3. |
| R-08 | The Hero with a Thousand Faces | Skill | 2 | Gain 4 Energy. Gain Cipher: your Laugh is doubled this turn. Exhaust. | Cost 1. |
| R-09 | Dreamdiver | Skill | 1 | This turn, Laugh +4. | Laugh +6. |
| R-10 | Suspension of Disbelief | Skill | 1 | Gain 8 Block. Masked has a 50% chance to not be reduced when consumed this turn. | Gain 12 Block. |
| R-11 | Curtain Call | Skill | 2 | Shuffle all cards into draw pile. Draw 5. Exhaust. | Cost 1. Draw 8. |
| R-12 | All Access | Skill | 1 | Put every 0-cost card from your Draw Pile into your Hand (up to the hand limit). Exhaust. | Cost 0. |
| R-13 | Box Office | Skill | 0 | Gain Energy equal to Laugh. | Laugh +1 |
| R-14 | Double Act | Skill | 1 | Choose an Attack in your Hand. It gains Trick and is played twice this turn. Exhaust. | Cost 0. |
| R-15 | Deadpan | Skill | 1 | Set your Laugh to 0 for the rest of the combat. Gain 8 Strength. Exhaust. | Gain 10 Strength. |
| R-16 | Red Herring | Power | 3 | Your maximum Energy is increased by 1 this combat. | Cost 2. |
| R-17 | Party Pop | Power | 2 | Pop hits in AoE. | Innate. |
| R-18 | Extended Run | Power | 3 | Laugh yields an equal amount of Strength. | Cost 2. |
| R-19 | Stage Manager | Power | 3 | At the start of your turn, 50% chance to gain 2 Strength, otherwise +2 Laugh. | 3 Strength, otherwise 3 Laugh. |
| R-20 | Prop Master | Power | 2 | At the start of your turn, add a Kick or a Defend into your Hand. | Innate. |
| R-21 | Cheat | Power | 2 | Whenever a card is Exhausted, gain 1 Energy. | Innate. |
| R-22 | Season Ticket *(WIP)* | Power | 2 | At the end of your turn, Pop once per unspent energy. | Cost 1. Pop twice per unspent energy. |
| R-23 | Red Nose | Power | 1 | At the start of your turn, gain 1 Weak and draw 1 card. | Cost 0. |
| R-24 | Frozen Smile | Power | 1 | Weak on you does not decrease at the end of your turn. | Innate. |
| R-25 | Running Gag | Power | 2 | At the start of your turn, Laugh +1 this combat. | Innate. |
| R-26 | Chain Reaction | Power | 2 | Whenever you play a 0-cost Attack, extra Pop once. | Cost 1. |

**Card notes**

- **R-22** is work in progress. Its upgrade currently changes two things (Cost 1 and Pop twice per unspent Energy), which breaks the Power upgrade rule in the reading guide, and its payoff turns unspent Energy into damage.
