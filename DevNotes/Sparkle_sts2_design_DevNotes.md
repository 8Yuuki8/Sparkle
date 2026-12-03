# Sparkle — StS2 Custom Character Design Dev notes

- **Author:** Yumi
- **Version:** v0.0.26
- **Last updated:** 2026-12-01
- **Inspired by:** Sparkle from *Honkai: Star Rail*

*Version and date match the newest changelog entry (section 9).*

> **Scope:** Character mechanics, starter setup, Role cards, keywords, and their hover tip text. Anything not yet decided is listed under **Open** (section 8).

## 1. Character identity

Sparkle is a custom character for *Slay the Spire 2*, inspired by Sparkle from *Honkai: Star Rail*.

The core design direction is not simply “a 0-cost character.” Sparkle manipulates disposable cards and changes the rules under which those cards are played. Her gameplay should reward sequencing, card access, resource conversion, and interactions between cards more than relying only on individually powerful cards.

The Fool's Mask / 0-cost engine is **one archetype**, not the entirety of Sparkle's identity.

## 2. Core resources and energy

- Sparkle has a starter maximum HP of **70**.
- Sparkle has a base Energy of **2**. Her default turn begins with **2/2 Energy**. Relics and specific effects can raise Energy above 2 (overflow is allowed).

The intended design is for Energy to remain a meaningful constraint. Sparkle's 0-cost engine should not automatically make every expensive card effortless to play.

## 3. Starter deck

Current intended starter deck:

| Quantity | Card | Cost | Base effect | Notes |
| ----: | :---- | ----: | :---- | :---- |
| 5 | **Kick** | 0 | Deal 3 damage | Sparkle's basic Attack |
| 4 | **Defend** | 0 | Gain 3 Block | Basic defensive card |
| 1 | **Fool's Mask** | 0 | Arms **Masked** | Role card; see section 4 |

The starter deck contains **10 cards**.

The 3-damage / 3-Block baseline was chosen as a starting point because it roughly mirrors the familiar idea of a 1-cost card's value divided across a 0-cost card. The values remain subject to playtesting, particularly during the first two encounters. Their upgraded form adds +1 to their base values.

## 4. Role cards, Fool's Mask and Hanabi

### 4.1 Role cards

A Role card is a **switch**: an activation button / arm-disarm stance rather than a card that is spent. Fool's Mask is Sparkle's persistent, repeatedly usable signature card and a Role card. It is one engine for exploiting Kick and Defend, not a universal requirement for every Sparkle archetype.

Every Role card except **Maestro** shows a **Role level**, which is the number displayed on the card, and reads **Laugh** from it (see 6.1). Role level and Laugh are role-agnostic wording; what each level does belongs to the specific Role card. Maestro has no levels and a fixed base Laugh of 3 (see 4.9).

**Eternal Actor** is the only keyword displayed on a Role card. It means:

- **Innate:** the Role card starts each combat in hand and takes 1 draw slot on the first turn. From Act 2, Everveil's extra first-turn draw offsets this (see 5.4).
- It cannot be removed (at the shop or from any other source), transformed, or duplicated.
- It cannot be discarded from hand (it is retained at turn end) and it cannot be exhausted.
- After being played, it stays in hand.
- It does **not** trigger “card play” or “card draw” effects that other relics or enemy mechanics could see.

Implementation note: discard protection is Retain under the hood; the Retain line is hidden by `RoleCardPatches.HideRetainTextOnRoleCards` so the card shows only Eternal Actor.

Other Role card rules:

- A Role card **cannot be played while its Role level is 0**. Maestro has no levels, so this rule does not apply to it (see 4.9).
- A deck holds exactly **one** Role card. Sparkle starts with Fool's Mask.

### 4.2 Changing the Role card: Upgrade and Morph

- After the **Act 2 Ancient** and after the **Act 3 Ancient**, a special event (**The Tavern**) forces the player to choose between **Upgrade** and **Morph** for their Role card.
  - **Upgrade** applies the Role card's own enchantment (it can only be applied once; see below).
  - **Morph** turns the Role card into a random Role card. For now, Morph does not retain the enchantment: the new Role card starts without one.
  - If the Role card already has its enchantment, Upgrade is unavailable and the player may skip the event.
- Role cards cannot be upgraded the normal way: Smith and in-combat upgrade effects (for example Armaments) skip them, and they never show a “+”. The enchantment from The Tavern is their only upgrade.
- Each Role has its own enchantment, and it fits only that Role: **Fool's Parade** for Fool's Mask, **Balloon Party** for Hanabi and **Sparxicle** for Sparxie. Maestro's is unnamed for now (see 4.9). The enchantment replaces the old upgrade effect (see 4.4 and 4.6) and prints it as an extra line on the Role card (see 6.5).

### 4.3 Fool's Mask: Role level effects

Fool's Mask can only empower **Kick** and **Defend**. Its Role level determines the effect on the next affected card.

| Role level | Effect on the next affected card |
| :---- | :---- |
| **Lv 1** | Adds Laugh to the card's relevant numerical value, with no increase to the Energy cost |
| **Lv 2** | Adds Laugh to the card's relevant numerical value and increases the Energy cost by 1 |
| **Lv 3** | Adds Laugh to the card's relevant numerical value, increases the Energy cost by 2, and replays the card once; the card gains Exhaust and goes to the Exhaust pile instead of the Discard pile |

Fool's Mask cannot be played at Role level 0, so Masked is never armed at level 0.

Examples for the starter cards:

- **Kick:** base 3 damage → 5 damage at Lv1 (no extra cost) → 7 damage at Lv2 (+1 Energy).
- **Defend:** base 3 Block → 5 Block at Lv1 (no extra cost) → 7 Block at Lv2 (+1 Energy).
- **Lv3:** the +4 value is applied and the card is replayed once, so a Kick deals two instances of the boosted effect. The card gains Exhaust and goes to the Exhaust pile instead of the Discard pile.

Level 1 is the cheap payoff (Laugh only, no extra cost), Level 2 is the reasonable middle (+1 Energy, and its Laugh is higher than Level 1's), and Level 3 is the big payoff. The progression was changed after feedback that the old one was too skewed and restrictive.

### 4.4 Fool's Mask: state and reset behavior

- Fool's Mask begins combat at **Role level 0**, so it is unplayable until a Kick or Defend raises the level.
- Each Kick or Defend played while Masked is not active raises Role level by 1, capped at 3. Playing a Kick or Defend at max level does not change the level.
- Playing Fool's Mask (at Role level 1 or higher) grants 1 stack of the status effect **Masked**.
- Playing Fool's Mask while Masked dispels Masked (all stacks) and retains the current level.
- Playing a Kick or Defend while Masked triggers the Role level effect on that card and consumes 1 stack of Masked. If this consumes the final stack, Masked is dispelled and Role level resets to its base level.
- While Masked has at least 1 stack, Role level does not change.
- At turn end, if Sparkle is Masked, Masked is dispelled (all stacks are lost) and Role level resets to its base level.
- Role level persists between turns otherwise.
- The base level is 0. A Fool's Mask with **Fool's Parade** has a base level of 1, so resets return it to Lv1 instead of Lv0. Combat still begins at Role level 0 either way.
- Fake Kicks and Fake Defends (see 5.2) cannot raise Role level or benefit from Masked.

### 4.5 UI design for Role cards

Role cards display the **Eternal Actor** keyword first, followed by `Lv {MaskLevel:diff()} · [gold]Laugh[/gold] {Laugh:diff()}` on one line. The Lv token shows Role level (the token keeps its code name, `MaskLevel`). Maestro has no levels, so its line shows only `[gold]Laugh[/gold] {Laugh:diff()}`. Card text states only the immediate effect and play condition; the Role level, Masked, Laugh, Pop, and Trick rules live in their hover tips (wording in 6.5). The Masked hover tip depends on the Role card in the deck: it describes what Masked does for that Role, and under Maestro and Sparxie it says that Masked cannot be gained.

### 4.6 Hanabi

Hanabi is a canon Role card, subject to playtesting for balance patches. A player gets it by Morphing into it (see 4.2).

- Hanabi has no Energy cost. Its Role level starts at 0 at the beginning of each combat (3 with **Balloon Party**) and has no upper limit. Like every Role card, it is unplayable while its Role level is 0.
- At the start of each player turn, gain 1 Masked stack. At turn end, remove 1 stack if any remain; this cannot reduce the count below 0.
- While Hanabi is the active Role, Masked does not give Kicks or Defends Fool's Mask's effect; those cards remain in their normal form. Other powers may still check Role level directly.
- Hanabi's Laugh reads its Role level alone (see 6.1). Masked stacks add hits, not Laugh.
- **Progression:** during the active player turn, each Pop event that resolves during another card's play and deals HP damage to at least one target raises Hanabi's Role level by 2, after that Pop event. Any card that Pops counts, whatever its type. Replays count as separate play resolutions. An extra Pop (see 6.2) is its own Pop event, so a card that Pops while an extra Pop triggers raises the level by 4. A card that only adds a future Pop instance does not count. Hanabi's own Pop does not raise its level.
- If no qualifying Pop resolves during the player turn, lower Hanabi's Role level by 1 at turn end, to a minimum of 0. Its uncapped level and per-turn Pop tracking start fresh each combat.
- **Playing Hanabi** consumes its Role level and all current Masked stacks, then triggers one Pop event with one hit per consumed level and stack. Each hit deals the Laugh value, read before the level is consumed. Example: Role level 2 and 1 Masked stack gives 3 hits × Laugh 4 = 12 base damage.
- A Hanabi with **Balloon Party** starts each combat at Role level 3 instead of 0. Playing it still resets Role level to 0, with or without the enchantment.
- Vulnerable affects those hits; Weak and Strength do not. If Hanabi has the Trick keyword when played, its Pop uses Trick's rules instead (see 6.2 and 6.3).
- All hits resolve as one Pop event. Targeting, AoE, and the Block-ignore sequence follow 6.2.

### 4.7 Masked and the other Roles

Masked is used by Fool's Mask (see 4.3 and 4.4) and by Hanabi (see 4.6). The other Roles do not use it.

- Under **Maestro** and **Sparxie**, Masked cannot be gained: effects that gain or increase Masked do nothing, and a card that is only playable while Masked cannot be played.
- Cards that mention Masked stay in the card pool; their Masked part simply does nothing.
- The Masked hover tip depends on the Role card in the deck (see 4.5). Under Maestro and Sparxie it states that Masked cannot be gained, so the player sees it before picking or playing a Masked card.

### 4.8 Sparxie

Sparxie is a canon Role card, subject to playtesting for balance patches. A player gets it by Morphing into it (see 4.2).

- Sparxie has no Energy cost. Its Role level starts at 0 at the beginning of each combat and ranges from 0 to 3. Like every Role card, it is unplayable while its Role level is 0.
- **Progression:** each Trick card the player plays raises Sparxie's Role level by 1. A card that replays counts once.
- At turn end, lower Sparxie's Role level by 1, to a minimum of 0.
- **Playing Sparxie** gives the player 1 Weak and Strength equal to the Laugh value (see 6.1), read when it is played. It does not change Role level.
- **Strength this turn:** at turn end, remove the Strength Sparxie gave. Strength from other sources is untouched.
- **Every other turn:** once played, Sparxie cannot be played again that turn or on the next player turn.
- Weak on the player makes Trick cards stronger (see 6.3), and weakens other attacks as usual.
- Masked cannot be gained while Sparxie is the Role, and Sparxie does not use Kick and Defend progression (see 4.7).
- A Sparxie with **Sparxicle** no longer loses Role level at turn end.

### 4.9 Maestro

Maestro is a canon Role card, subject to playtesting for balance patches. A player gets it by Morphing into it (see 4.2). It is the one Role that does not use the leveling system: it is a machine that recalls a card that grows during the combat.

- Maestro has no Energy cost, no Role level, and no level rules. Its Laugh is a fixed base of **3**. It is a base value on purpose, so Laugh bonuses (for example Giggle or Dreamdiver) still add to it during a combat (see 6.1).
- **On obtaining Maestro**, add 1 **Rising Star** and 1 **Comet** to the deck.
- **Playing Maestro** recalls a Rising Star or a Comet from the Draw Pile into the hand, chosen at random (the player does not choose). It can be played once per turn. The randomness is true, with a hidden safeguard: the same card is never recalled 4 times in a row. The safeguard applies only when both cards are in the Draw Pile, resets each combat, and is not shown on the card or in any tooltip. If neither card is in the Draw Pile, Maestro can still be played and resolves to nothing, and that play still uses the turn's play.
- Masked cannot be gained while Maestro is the Role, and Maestro does not use Kick and Defend progression (see 4.7).
- A Maestro with its enchantment recalls 2 cards instead of 1. The enchantment is unnamed for now.

**Rising Star and Comet** are generated cards: not part of the 88, and never in rewards or shops.

| Card | Type | Cost | Effect | Upgrade |
| :---- | :---- | ----: | :---- | :---- |
| **Comet** | Attack | 0 | Deal 3 damage. Raise your Rising Stars' Block by your Laugh. Shuffle into your Draw Pile. | Deal 4 damage. |
| **Rising Star** | Skill | 0 | Gain 3 Block. Raise your Comets' damage by your Laugh. Shuffle into your Draw Pile. | Gain 4 Block. |

- **Cross-growth:** playing one raises the other by your current Laugh, bonuses included, for the rest of the combat, on every copy of the other card. A card never raises itself: to grow Comet's damage, play a Rising Star, and the other way round.
- **Return:** they are shuffled into the Draw Pile instead of going to the Discard Pile after being played. A copy left in hand at turn end is discarded as usual.
- **Not Kick or Defend:** they are neither Kick or Defend nor Fake cards. Everveil, Thick Greasepaint, Chorus Line, Light the Fuse and Afterglow (WIP) all mean the starter Kick and Defend only, so they ignore them.
- They are 0-cost cards, so they count for Crowd Pleaser and Chain Reaction (see 2.6 of the Full Deck Map).

## 5. Starter relic and starting setup

The starter relic, **Everveil**, establishes Sparkle's 0-cost-card economy. Every effect of the relic is a priority target in playtesting (see section 8). Its effect is being reworked into an Act × Role matrix (see 5.5, WIP).

### 5.1 Kick and Defend lifecycle

The intended relic effect is:

> After one of Sparkle's Kick or Defend cards is played, it gains Exhaust for that combat.

The intended lifecycle is:

1. A Kick or Defend is played.
2. As it leaves play for the Discard pile, it gains Exhaust for the rest of combat.
3. When it is played again and would leave play, it exhausts instead.

A Kick or Defend played at Role level 3 (see 4.3) still gains Exhaust, but goes to the Exhaust pile instead of the Discard pile.

This makes the starter 0-cost cards usable twice before they are removed for the combat, so timing matters.

### 5.2 Starting potions

- She starts with two potions, **Spark** and **Smoke**:
  - **Spark** generates **two Fake Kicks**: 0 cost, Deal 5 damage, Exhaust.
  - **Smoke** generates **two Fake Defends**: 0 cost, Gain 5 Block, Exhaust.
- Fake Kicks and Fake Defends cannot interact with Fool's Mask or Masked. They still take Strength/Dexterity and Weak/Vulnerable.

### 5.3 Act 1 post-combat reward

Everveil also provides a random post-combat reward during **Act 1**: the reward screen includes one of the two starting potions above (Spark, which generates Fake Kicks, or Smoke, which generates Fake Defends). It is offered after the **1st combat node, then every other combat node** (1st, 3rd, 5th…). Every Act 1 combat that offers rewards counts toward this cycle, including Elites and the Act 1 boss, and the position in the cycle is saved with the run.

The potion/reward setup is the current design for Act 1. Its replacement from Act 2 is in 5.4.

### 5.4 Everveil from Act 2

From Act 2, Everveil stops offering potion rewards and instead makes the player **draw 1 additional card on the first turn** of each combat. This offsets the draw slot the Role card takes on the first turn (see 4.1), so the opening hand keeps its usual number of other cards.

### 5.5 Everveil as an Act × Role matrix (WIP)

Everveil is being reworked so that its effect changes with the Act and with the Role card in the deck. The relic is an actor whose face keeps changing, and its true identity morphs too, so the person behind the relic stays veiled.

- **Structure:** each Act has its own independent effect, and each Role has its own independent effect. The relic gives the effect of the current Act together with the effect of the current Role. This is read as additive for now (3 Act effects and 4 Role effects to define, not 12 separate cells).
- **Valid pairs:** Roles change at The Tavern, after the Act 2 and Act 3 Ancients (see 4.2), so Act 1 is always Fool's Mask. Act 2 and Act 3 can have any Role.
- **Interim:** until the matrix is filled in, 5.1 to 5.4 are the working effects: the Kick and Defend lifecycle, Act 1's potion rewards, and the extra draw from Act 2, which currently also covers Act 3. No Role has an effect of its own yet.
- **Hover tip:** shows the line for the current Act and Role, and the Act 1 with Fool's Mask line outside a run.

## 6. Keywords

Keywords/tags that will appear on cards and give flavor and identity to the character.

### 6.1 Laugh

**Laugh** is a keyword that defines the value points represented by each Role level. It is role-agnostic: every Role card reads the same numbers.

| Role level | Laugh value |
| :---- | ----: |
| **Lv 0–1** | 2 |
| **Lv 2+** | 4 |

**Maestro** is the exception: it has no levels, and its Laugh is a fixed base of 3. Laugh bonuses still add to it.

- When Laugh is a bonus on a card (for example Fool's Mask on a Kick or Defend), it is a fixed number: it is not multiplied by Weak or Vulnerable. The base card goes through modification first, and then Laugh points are added.
- For multi-hit cards (e.g., “hit twice”), Laugh applies to the number before the hit multiplier.
- Strength and Dexterity apply to the card's base value, never to Laugh.
- When Laugh is the damage of a Pop hit, Pop's own rules apply (see 6.2).

### 6.2 Pop

**Pop** is a keyword-tag for an effect that hits based on Laugh. It only reads the current Laugh value, which comes from Role level, whether or not Masked is active. Pop does not raise Role level or consume Masked. Because Laugh is never below 2, Pop still deals damage at Role level 0.

- **Targeting:** by default, every hit rolls a random enemy. An active player power can change each hit to AoE, targeting all current opponents in one attack.
- **Block bypass:** the first, third, fifth, and subsequent odd-numbered hits in each Pop event ignore Block. An AoE strike counts as one Pop hit no matter how many enemies it targets, and all targets of that strike share the same Block-ignore result. The sequence starts at the first hit of each Pop event and resets for every new event; it does not carry over between Pop events, cards, turns, or combats.
- **Damage modifiers:** Pop does not benefit from Strength and is not affected by Weak, but it is affected by Vulnerable. If a Pop attack is also a Trick, it follows Trick's rules instead (see 6.3).
- **Extra Pop:** a separate Pop event triggered on top of a card's own Pop by another effect. It is its own Pop event, so it starts its own hit count and Block-ignore sequence, and it counts toward Hanabi's progression like any other Pop (see 4.6).

### 6.3 Trick

**Trick** is a keyword that modifies the interaction of a card with the debuffs Weak and Vulnerable.

Rules:

- A Trick card cannot benefit from Vulnerable.
- Trick cards benefit from both character and enemy Weak.

Intended behavior:

- A Trick card is not affected by Weak's original effect of reduced damage.
- If you are under Weak, you deal +25% damage (the Weak multiplier).
- If the enemy is Weak, you deal +25% damage (the Weak multiplier).
- Vulnerable on both parties is completely ignored by Trick.
- If you are Weak and your enemy is Weak, the bonuses stack additively (+50%).
- Trick is a selective tag rather than a property of every Sparkle card. Trick cards are usually authored in multiples of 4 and larger numbers so the percentages land on whole numbers.

### 6.4 Rounding

All percentage damage modifiers (Weak, Vulnerable, Trick) floor the result to a whole number.

### 6.5 Hover tip text

Player-facing wording for hover tips and the starter relic. It follows the rules in sections 4 to 6: when a rule changes, the wording changes with it. Style: short sentences, one concept per tip, keyword names in gold, numbers filled in live. Edge rules (for example that a Role card cannot be removed or transformed) stay out of the tips.

**Fixed tips** (the same under every Role, except the two noted below for Maestro):

| Tip | Text |
| :---- | :---- |
| **Eternal Actor** | Role card. Starts each combat in your hand and never leaves it. Cannot be played at Lv 0. Does not count as a card played. |
| **Laugh** | Set by your Role level: 2 at Lv 0–1, 4 at Lv 2+. Added to damage or Block after all other modifiers. |
| **Pop** | Hit a random enemy for Laugh damage. Every other hit, starting with the first, ignores Block. Strength and Weak do not apply. |
| **Extra Pop** | A separate Pop on top of a card's own, with its own hit count. Counts toward Hanabi's Lv. |
| **Trick** | Ignores Vulnerable. Weak on you and on your target each add 25% damage instead of reducing it. |

**Role-owned tips.** Role Level and Masked take their text from the Role card in the deck (see 4.5 and 4.7), so they show that text on any card that mentions Lv or Masked. A Role card shows Eternal Actor, Role Level and Laugh, plus Masked when its text names it. Maestro has no levels, so it shows only Eternal Actor and Laugh.

| Role | Role Level | Masked |
| :---- | :---- | :---- |
| Fool's Mask | Rises by 1 when you play a Kick or Defend, up to 3. Holds while Masked. Resets to {Base} when Masked ends. | Each stack empowers your next Kick or Defend: it gains Laugh, and from Lv 2 it costs {Tax} more. At Lv 3, it also replays once, then Exhausts. Ends at end of turn. |
| Maestro | None: Maestro has no levels. | Not used by your Role. You cannot gain it. |
| Hanabi | Rises by 2 for each Pop another card triggers. Falls by 1 at end of turn if none did. No limit. | Adds 1 hit to Hanabi per stack. Gain 1 at the start of your turn. Lose 1 at end of turn. |
| Sparxie | Rises by 1 when you play a Trick card, up to 3. Falls by 1 at end of turn. | Not used by your Role. You cannot gain it. |

{Base} is 0, or 1 if Fool's Mask has Fool's Parade. {Tax} is the Energy added at the current Role level (0 at Lv 1, 1 at Lv 2, 2 at Lv 3). Enchantments only change a number or drop a sentence: a Sparxie with its enchantment loses its “Falls by 1” sentence, and a Maestro with its enchantment recalls 2 cards instead of 1. Maestro's rules are in 4.9, and Sparxie's are in 4.8.

**Under Maestro,** two fixed tips change because it has no levels. Eternal Actor drops “Cannot be played at Lv 0”. Laugh reads “Fixed at 3, plus any bonuses. Pop hits for it, and Rising Star and Comet raise each other by it.”

**Role card text.** Each Role card prints Eternal Actor, then the stat line (see 4.5), then this text. The enchantment line is added only when the card carries its Role enchantment; it is the enchantment's extra card text, which the game prints below the card text.

| Role | Card text | Enchantment adds |
| :---- | :---- | :---- |
| Fool's Mask | Arm Masked. If you are already Masked, disarm it. | Lv resets to 1 instead of 0. |
| Maestro | Recall a Rising Star or Comet from your Draw Pile. Once per turn. | Recalls 2 cards instead of 1. |
| Hanabi | Pop once for each Lv and Masked stack. Consume all. | Starts each combat at Lv 3. |
| Sparxie | Gain 1 Weak. Gain {Laugh} Strength this turn. Can only be played every other turn. | Lv no longer falls. |

**Starter relic and potions:**

| Item | Text |
| :---- | :---- |
| **Everveil** (Act 1) | After you play a Kick or Defend, it gains Exhaust this combat. Every other combat, starting with the first, adds a Spark or Smoke to the rewards. |
| **Everveil** (Act 2+) | After you play a Kick or Defend, it gains Exhaust this combat. At the start of each combat, draw 1 additional card. |
| **Spark** | Add 2 Fake Kicks to your hand. |
| **Smoke** | Add 2 Fake Defends to your hand. |

Everveil's tip shows the line for the current act, and the Act 1 line outside a run. With the Act × Role matrix (5.5) it will also depend on the Role card. The relic is a priority playtesting target, so this text may change (see section 8).

## 7. Design principles currently established

1. **Fool's Mask is a signature card, not the whole character.**
2. **Kick/Defend cards are a shared resource and design foundation, not a single mandatory archetype.**
3. **Role level management should create meaningful sequencing decisions.**
4. **Energy remains constrained by Sparkle's base of 2 Energy.**
5. **Trick is a selective card tag with a Weak/Vulnerable interaction, not a universal rule for Sparkle.**
6. **The starter deck should be tuned to handle early encounters reliably without being overpowered.**
7. **Energy is one of Sparkle's identities.** She is the support who cheats the Skill Point system, so Energy manipulation lives on her cards. Role cards do not need to carry it.
8. **Core gameplay is tuned against the StS2 beta branch at Ascension 7 and 10.** Ascension 7 lowers rare drops, and Ascension 10 is the gold standard.
9. **A Power's upgrade changes one thing.** Its cost or its effect, never both, because StS2 mostly does not give Powers both.

## 8. Open

Details that are not decided yet and are subject to playtesting:

- **Morph:** the random pool and odds (including whether the current Role can be rolled again).
- **Morph and Upgrade:** Morph does not retain the enchantment for now; this may change after playtesting.
- **Role enchantment text:** the title and hover tip wording for Fool's Parade, Balloon Party, Sparxicle and Maestro's unnamed enchantment is not written yet. Until it is, the “Enchantment adds” lines in 6.5 are their extra card text.
- **“When gaining Masked” hooks:** no safeguard is planned. Arming Masked too early and triggering a hook early is left as player micro-skill.
- **Hanabi balance:** subject to playtesting for balance patches, including its uncapped Role level and the Lv 3 combat start from Balloon Party.
- **Sparxie balance:** subject to playtesting, including the every-other-turn rule and the Strength it gives. Whether each replay of a Trick card raises Role level is not decided; for now a card counts once.
- **End-of-turn Pops and Hanabi:** whether a Pop that triggers outside a card's play (for example at the end of the turn) feeds Hanabi, and whether it prevents the end-of-turn level loss, is not decided. For now only Pops that resolve during a card's play count.
- **Everveil:** every effect of the relic (Exhaust after one play, the Act 1 potion rewards, the extra draw from Act 2) is a priority target for playtesting. It may change a lot after more feedback, especially from different types of players and skill levels.
- **The Tavern in co-op:** the first implementation enters The Tavern directly after the Ancient event and works in single player only. Co-op support is not decided.
- **Rising Star and Comet:** because they are shuffled in, natural draws add plays on top of Maestro's recall, so the growth speed needs rechecking in playtests. If one of the two is Exhausted, the other never grows; that is accepted for now, with a lone card growing itself as the possible fallback. Tutors such as Prop Closet and All Access fetch them by choice and need playtesting, and so does the enchantment, which recalls both cards every turn.
- **Maestro and Morph:** whether Rising Star and Comet stay in the deck as free cards after a later Morph or leave with the Role, and not adding duplicates if Morph can roll Maestro again.
- **Rehearse (C-17):** “Raise Role Lv by 1” does nothing under Maestro, so it needs a level-free fallback.
- **Afterglow (U-35):** work in progress. Working direction: on play, add a Fake Kick and a Fake Defend to the hand; whenever a Kick or Defend is Exhausted, add a matching Fake Kick or Fake Defend to the hand. Cost 1 and a cost 0 upgrade are placeholders. The trigger alone fires late (a basic only exhausts on its second play), which is why it has an on-play effect. See the Full Deck Map.
- **Everveil matrix (WIP):** the Act × Role rework (5.5) is only a framework so far. Still to decide: the Act 3 effect and each Role's effect; whether the Kick and Defend lifecycle (5.1) stays constant or is one of the things that morphs, since Afterglow, Thick Greasepaint, Chorus Line, Light the Fuse, Prop Box and Monodrama all rely on it; and whether the matrix is additive (assumed) or has 12 separate cells. Proposed, not canon: lock the Kick and Defend lifecycle to Fool's Mask as its Role effect. That would make the exhaust cluster (Afterglow's trigger, Cheat, Ash Heap, Bottle Rocket, Burn It Down, Sparkler) lean on Fool's Mask, leave the other Roles with an immortal-basics question to answer, and turn every note that says “Everveil” for the lifecycle into “Fool's Mask's Everveil effect”.
- **Fool's Mask progression:** after the change in 4.3, recheck Fool's Parade in playtests. It resets to Lv 1, which now costs no Energy, so every Kick or Defend can be Masked for free with one extra Mask play before it. Lv 1 Masked cards also count as 0-cost cards for Crowd Pleaser and Chain Reaction.

## 9. Changelog

Newest entries first.

### v0.0.26 — 2026-12-01

**Design principles recorded, Power upgrade rule**

- **Principles:** section 7 now records three stated pillars: Energy is one of Sparkle's identities (she is the support who cheats the Skill Point system) and it lives on cards, not on Role cards; core gameplay is tuned against the StS2 beta branch at Ascension 7 and 10; and a Power's upgrade changes one thing, never both its cost and its effect.
- **Open:** the Everveil matrix item now notes the proposal to lock the Kick and Defend lifecycle to Fool's Mask. It is a proposal, not canon.
- **Full Deck Map:** R-22 Season Ticket is flagged work in progress, because its upgrade still changes two things. The Deck Map's reading guide carries the Power upgrade rule.
- **Header:** version and last-updated date bumped to v0.0.26 and 2026-12-01.

### v0.0.25 — 2026-11-22

**Fool's Mask progression, Everveil matrix, Afterglow still WIP**

- **Fool's Mask:** the Masked progression changes after Discord feedback that the old one was too skewed and restrictive. Lv 1 adds only Laugh and no Energy cost (the cheap payoff). Lv 2 adds Laugh and 1 Energy; its Laugh is innately higher than Lv 1's (4 against 2), a reasonable degree of power by the vanilla formula. Lv 3 is unchanged: +2 Energy, Laugh, one replay, then Exhaust. 4.3 and the Masked tip in 6.5 are updated, and a Lv 1 Masked Kick or Defend now counts as a 0-cost card (Full Deck Map, 2.6).
- **Everveil:** being reworked into an Act × Role matrix (new 5.5, WIP). Each Act has its own independent effect and each Role has its own, so the relic's face keeps changing while the person behind it stays veiled. Only the framework is written; the effects are open (section 8), and 5.1 to 5.4 stay as the interim effects.
- **Maestro:** the two edge assumptions are confirmed and moved into 4.9: the safeguard applies only when both cards are in the Draw Pile and resets each combat, and a play that resolves to nothing still uses the turn's play.
- **Afterglow (U-35):** still work in progress. The Full Deck Map now carries the working text (an on-play Fake Kick and Fake Defend, plus a matching Fake whenever a Kick or Defend is Exhausted), with cost 1 and a cost 0 upgrade as placeholders.
- **Open:** section 8 drops Maestro's confirmed details and updates Afterglow. Added: the Everveil matrix and the Fool's Mask progression recheck (Fool's Parade).
- **Implementation:** the code needs to match: Masked Energy tax of 0, 1 and 2 at Lv 1, 2 and 3. Everveil and Afterglow wait until their designs are final.
- **Header:** version and last-updated date bumped to v0.0.25 and 2026-11-22.

### v0.0.24 — 2026-11-21

**Maestro: shuffle, pity and playability**

- **Return:** Rising Star and Comet are now shuffled into the Draw Pile after being played, instead of going to the bottom. It feels nicer to play, because they can come back on their own as well as through Maestro.
- **Recall:** Maestro's recall is truly random, with a hidden safeguard: the same card is never recalled 4 times in a row. The safeguard is not shown on the card or in any tooltip.
- **Playability:** Maestro stays playable when neither card is in the Draw Pile. It then resolves to nothing.
- **Scope:** Role cards do not carry an Energy identity; it stays on the cards.
- **Open:** section 8 drops the recall and playability items, and Rising Star and Comet no longer list the return position. Added: how the safeguard behaves at the edges, and rechecking the growth speed now that natural draws add plays.
- **Implementation:** the code needs to match: shuffle Rising Star and Comet into the Draw Pile after play, add a hidden streak counter to the recall, and let Maestro's play resolve to nothing when neither card is in the Draw Pile.
- **Header:** version bumped to v0.0.24; the last-updated date stays 2026-11-21.

### v0.0.23 — 2026-11-21

**Maestro replaces Voracity**

- **Roles:** Voracity is retired: its Bank was the vanilla Ice Cream relic with extra steps. The new Role card is **Maestro**, with its rules in the new section 4.9. The Morph pool is Fool's Mask, Hanabi, Sparxie and Maestro.
- **Rules:** Maestro is the one Role without levels. Its Laugh is a fixed base of 3 that bonuses still add to (see 6.1). On obtaining it, add 1 Rising Star and 1 Comet to the deck. Playing it, once per turn, recalls one of them from the Draw Pile at random. Its enchantment, still unnamed, recalls 2 cards.
- **Cards:** **Comet** (Attack, 0 cost, 3 damage, upgrade 4) and **Rising Star** (Skill, 0 cost, 3 Block, upgrade 4) raise each other by Laugh when played, for the rest of the combat, and return to the bottom of the Draw Pile instead of the Discard Pile. They are not Kick or Defend and not Fake cards.
- **Masked:** under Maestro and Sparxie, Masked cannot be gained (see 4.7). Voracity's mentions are replaced in the body; older changelog entries keep the name as history.
- **UI:** Maestro's stat line shows Laugh only (see 4.5). Under Maestro the Eternal Actor and Laugh tips change, and the Bank tip is removed (see 6.5).
- **Open:** added to section 8: Maestro's recall and playability, the Rising Star and Comet details, Maestro and Morph, Rehearse's fallback, and Afterglow (U-35), which is work in progress.
- **Implementation:** the code needs to match: replace the Voracity Role card with Maestro (no levels, fixed base Laugh), add Comet and Rising Star with cross-growth and the return to the Draw Pile, add the once-per-turn random recall, and choose the Eternal Actor and Laugh tip text by the Role card in the deck.
- **Header:** version and last-updated date bumped to v0.0.23 and 2026-11-21.

### v0.0.22 — 2026-11-06

**Sparxie, Sparxicle and Balloon Party**

- **Roles:** Sparxie is now a canon Role card, with its rules in the new section 4.8. The Morph pool is Fool's Mask, Hanabi and Sparxie.
- **Rules:** where the Full Deck Map (3.5) was silent, Sparxie's Role level rises once per Trick card even if that card replays; it cannot be played again that turn or on the next player turn; and the Strength it gives is removed at turn end, only that amount.
- **Masked:** whether Masked can be gained is now decided per Role. Under Sparxie it cannot (see 4.7): gains do nothing. Voracity will follow the same rule.
- **Enchantments:** Sparxie's is **Sparxicle**: Role level no longer falls at turn end. Voracity gets its own when it is implemented.
- **Naming:** the enchantment **Streamer Prep** is renamed **Balloon Party**. 4.2, 4.6 and section 8 use the new name; older changelog entries keep the old one as history.
- **Wording:** 6.5 now points to 4.8 for Sparxie's rules.
- **Implementation:** the code needs to match: Sparxie joins The Tavern's Morph pool; Sparxie reads Sparxicle from its own enchantment; each Role says whether Masked can be gained, and Masked gains do nothing when it cannot.
- **Open:** Sparxie balance and the replay rule are added to section 8.
- **Header:** version and last-updated date bumped to v0.0.22 and 2026-11-06.

### v0.0.21 — 2026-11-05

**Role cards: Upgrade becomes an enchantment**

- **Rules:** Role cards can no longer be upgraded. Smith and in-combat upgrade effects (for example Armaments) skip them, so a Role card never shows a “+” and cannot be upgraded in combat (see 4.2). The only way to improve a Role card is the **Upgrade** option of The Tavern, which now applies that Role's enchantment instead of upgrading the card.
- **Enchantments:** each Role has its own, and it fits only that Role. **Fool's Parade** is Fool's Mask's: resets return it to Lv 1 instead of Lv 0. **Streamer Prep** is Hanabi's: it starts each combat at Lv 3. These are the old upgrade effects, unchanged. Voracity and Sparxie get theirs when they are implemented (“Skills no longer lower Lv” and “Lv no longer falls”). A Role card holds at most one.
- **The Tavern:** “already upgraded” now means the Role card has its enchantment. Upgrade is then locked and Skip is offered, as before. Morph still does not retain the upgrade: the new Role card starts without an enchantment.
- **UI:** the line an upgrade used to add to the Role card text is now the enchantment's extra card text (the “Upgrade adds” column in 6.5 is now “Enchantment adds”).
- **Wording:** 4.2, 4.4, 4.6, 6.5 and section 8 say “enchantment” where they said “upgraded”. Removed: the 4.2 line saying in-combat upgrade effects do affect Role cards, and the 4.4 and 4.6 sentences about upgrading a Role card in combat. Older changelog entries keep “upgrade” as history.
- **Implementation:** the code needs to match: Role cards stay unupgradable; each Role names its own enchantment, and each enchantment fits only that Role; The Tavern's Upgrade applies the enchantment instead of upgrading the card; The Tavern treats a Role card that has its enchantment as already upgraded; Fool's Mask's reset level and Hanabi's starting level are read from the enchantment on the Role card itself.
- **Open:** the title and hover tip wording for the two enchantments is not written yet (added to section 8).
- **Header:** version and last-updated date bumped to v0.0.21 and 2026-11-05.

### v0.0.20 — 2026-10-30

**The Tavern implementation**

- **Implementation:** The Tavern is built as its own event room, entered right after the Act 2 and Act 3 Ancient events (see 4.2). The code needs to match: trigger it from the Ancient room's Proceed once per act, mark the act handled only when a choice commits, and roll Morph from the run seed so a reload cannot reroll it.
- **Open:** the first implementation works in single player only; co-op support is added to section 8.
- **Header:** version and last-updated date bumped to v0.0.20 and 2026-10-30.

### v0.0.19 — 2026-10-28

**Consume wording**

- **Wording:** Hanabi's card text now ends “Consume all” instead of “Lose them all” (see 6.5), matching the rules text, where playing Hanabi consumes its Role level and Masked stacks (see 4.6). “Consume” is for stacks used up by an effect; “lose” stays for passive decay, such as the end-of-turn loss of a Masked stack.
- **Header:** version bumped to v0.0.19; the last-updated date stays 2026-10-28.

### v0.0.18 — 2026-10-28

**Role card text and Everveil from Act 2**

- **Starter relic:** from Act 2, Everveil stops offering potion rewards and instead draws 1 additional card at the start of each combat. This offsets the draw slot the Role card takes on the first turn (see 4.1 and 5.4). New section 5.4; 5.3 no longer calls the Act 1 setup “locked in”.
- **Open:** every Everveil effect is a priority playtesting target and may change a lot after more feedback, especially from different types of players and skill levels (see section 8).
- **Wording:** 6.5 now holds the Role card text (the description and the line an upgrade adds), a Bank tip for Voracity, and the Everveil tip for Act 1 and for Act 2 and later. The tip shows the line for the current act, and the Act 1 line outside a run.
- **Implementation:** the code needs to match: draw 1 additional card at combat start from Act 2, and pick the Everveil tip text by act.
- **Header:** version and last-updated date bumped to v0.0.18 and 2026-10-28.

### v0.0.17 — 2026-10-27

**Hover tip text**

- **Wording:** added section 6.5 with the player-facing text for the hover tips (Eternal Actor, Laugh, Pop, extra Pop, Trick, and Role Level and Masked for each Role) and for Everveil, Spark and Smoke.
- **UI:** Role Level and Masked are Role-owned tips whose text comes from the Role card in the deck. A Role card shows Eternal Actor, Role Level and Laugh, plus Masked when its text names it. Edge rules such as “cannot be removed or transformed” stay out of the tips.
- **Implementation:** the code needs to match: choose the Role Level tip text, like the Masked tip, by the Role card in the deck.
- **Scope:** the header scope now includes hover tip text, and section 4.5 points to 6.5.
- **Header:** version bumped to v0.0.17; the last-updated date stays 2026-10-27.

### v0.0.16 — 2026-10-27

**Masked scope and Voracity**

- **Rules:** Masked belongs to Fool's Mask and Hanabi only. Under Voracity and Sparxie it cannot be gained: effects that gain or increase Masked do nothing, and a card that is only playable while Masked cannot be played (see 4.7).
- **UI:** the Masked hover tip now depends on the Role card in the deck; under Voracity and Sparxie it states that Masked cannot be gained (see 4.5).
- **Naming:** the Role card Glutton is renamed **Voracity**. Older changelog entries keep the old name as history.
- **Implementation:** the code needs to match: block every Masked gain under Voracity and Sparxie, and choose the Masked tip text by the Role card in the deck.
- **Header:** version and last-updated date bumped to v0.0.16 and 2026-10-27.

### v0.0.15 — 2026-10-26

**Hanabi progression and extra Pop**

- **Rules:** Hanabi's Role level now rises by 2 for each Pop event that resolves during another card's play (see 4.6). Any card that Pops counts, whatever its type, so this widens the earlier “Pop attack” trigger. The end-of-turn loss of 1 level checks for any qualifying Pop in the same way.
- **Pop:** added **extra Pop** (see 6.2), a separate Pop event triggered on top of a card's own Pop. Chain Reaction's wording becomes “extra Pop” and it feeds Hanabi like any Pop, so Slapstick with Chain Reaction raises the level by 4: +2 for Slapstick's own Pop and +2 for the extra Pop.
- **Open:** Pops that trigger outside a card's play (for example at the end of the turn) are added to section 8; for now they do not feed Hanabi.
- **Implementation:** the code needs to match: count every Pop event resolved during another card's play, extra Pops included, for +2 each, and keep excluding Hanabi's own Pop.
- **Header:** version bumped to v0.0.15; the last-updated date stays 2026-10-26.

### v0.0.14 — 2026-10-26

**The Tavern**

- **Naming:** **The Tavern** is now the canonical name of the special event after the Act 2 Ancient and the Act 3 Ancient, where the player chooses between Upgrade and Morph for their Role card. It replaces “pseudo campfire” in the body (see 4.2); older changelog entries keep the old name as history.
- **Header:** version and last-updated date bumped to v0.0.14 and 2026-10-26.

### v0.0.13 — 2026-10-25

**Hanabi upgrade and canon check**

- **Balance:** the upgraded Hanabi no longer gains one extra free hit per trigger (the “X+1” upgrade from v0.0.11). It now starts each combat at Role level 3 instead of 0 (see 4.6).
- **Rules:** playing an upgraded Hanabi still resets its Role level to 0. The upgrade only sets the combat-start level, so upgrading Hanabi in combat (for example with Armaments) does not change its current level.
- **Open:** the upgraded Lv 3 start is added to the Hanabi balance item in section 8.
- **Implementation:** the code needs to match: remove the free extra hit from the upgrade and start an upgraded Hanabi at Role level 3.
- **Confirmed:** no rule change here, but restated as canon so the Full Deck Map and other documents follow these notes: Defend is the card name (Block is the value), Eternal Actor is the displayed keyword, Weak does not affect Pop, and Hanabi loses 1 Role level at turn end only if no Pop triggered.
- **Header:** version and last-updated date bumped to v0.0.13 and 2026-10-25.

### v0.0.12 — 2026-10-23

**Potion naming**

- **Naming:** the starting potions are rebranded from the Red potion and Blue potion to **Spark** (generates two Fake Kicks) and **Smoke** (generates two Fake Defends). Section 5.2 and the Act 1 reward wording in 5.3 use the new names.
- **Header:** version and last-updated date bumped to v0.0.12 and 2026-10-23.

### v0.0.11 — 2026-10-22

**DevNotes cleanup and Role card rules**

- **Scope:** removed speculative design so the core is clear: the archetype directions, the Uncommon and Rare card concepts, Mask-related future card effects, example cards, potential Laugh effects, the Curtain Fall showcase, the Glutton example, and the energy-engine lists.
- **Naming:** **Fool's Mask** is the canonical name; the “Mask” abbreviation is retired in the body (older changelog entries keep it as history). **Role level** replaces “Mask level.”
- **Role cards:** Eternal Actor is now defined by its behaviors, including Innate. Role cards are unplayable at Role level 0. Upgrade and Morph happen in a “pseudo campfire” after the Act 2 and Act 3 Ancients; this replaces the overwrite-on-new-Role rule. Smith cannot upgrade Role cards, and in-combat upgrade effects can.
- **Laugh:** Role level 0 now has Laugh 2 (Lv 0–1: 2, Lv 2+: 4). The Lv0 effect row for Fool's Mask is removed because it is unreachable. Laugh never takes Strength or Dexterity.
- **Pop:** reads Laugh only, even at Role level 0 or without Masked. Vulnerable affects it; Weak and Strength do not. A Trick Pop uses Trick's rules.
- **Hanabi:** now canon. Laugh reads Role level alone, so the Masked-stack workaround is removed. Hits are Role level + Masked stacks. The upgraded form adds one free hit. The “positive Laugh” qualifier is dropped because Laugh is never 0; the HP-damage check now lives in 4.6.
- **Fix:** a Kick or Defend played at Role level 3 now gains Exhaust and goes to the Exhaust pile instead of the Discard pile. This supersedes the “no permanent Exhaust keyword” wording in v0.0.8 and v0.0.10, so the code needs to match.
- **Starter relic:** the “qualifying 0-cost card” wording is removed (Kick and Defend only). Everveil is named in section 5, and the potion cards have literal stat lines (Fake Kick, Fake Defend).
- **Wording:** base Energy 2 with overflow allowed; Trick's +25% per Weak source; rounding floors everywhere.
- **Structure:** section numbering fixed, an **Open** section added, and the changelog is now section 9.
- **Header:** added author (Yumi), version, last-updated date, and the inspiration credit at the top of the notes.

  ### v0.0.10 — 2026-10-19

**Role stat line and Mask replay**

- **Layout:** confirmed the Role card stat line as `Lv {MaskLevel:diff()} · [gold]Laugh[/gold] {Laugh:diff()}` on one line beneath **Eternal Actor**.
- **Fix:** a card that receives Masked's Lv3 replay now goes to Exhaust after its play resolves, without gaining a permanent Exhaust keyword.

  ### v0.0.9 — 2026-10-19

**Role and keyword localization**

- **Layout:** standardized Role cards on the **Lv · Laugh** stat line beneath **Eternal Actor** and shortened their card text to the immediate condition and effect.
- **Tooltips:** moved Pop's damage, targeting, Block bypass, AoE, and damage-modifier rules into the Pop keyword tooltip; clarified that Hanabi creates one Pop event with multiple hits.
- **Wording:** aligned the Mask, Masked, Laugh, Trick, and Eternal Actor descriptions with their current rules.

  ### v0.0.8 — 2026-10-19

**Mask and replay fixes**

- **Fix:** aligned the Role card mask-target method with the game's `MegaCrit.Sts2.Core.Models.CardModel` type, resolving the MaskSystem argument-type compiler error.
- **Fix:** the final Lv3 replay now moves to Exhaust for that play without adding a lasting Exhaust keyword to the card.
- **Hardening:** the Laugh damage patch now finds `ValueProp` and `CardModel` arguments from the hooked method signature instead of fixed parameter positions.
- **Fix:** Hanabi progression requires a Pop hit to deal positive unblocked damage. The first hit remains Unblockable and damage caps still apply.

  ### v0.0.7 — 2026-10-19

**Pop resolution**

- **Fix:** Pop only counts as a resolved damaging event when at least one target receives nonzero unblocked damage. This prevents post-play hooks that finish a card after its final kill, or hits that deal no HP damage, from granting Hanabi progression.

  ### v0.0.6 — 2026-10-19

**Pop event bookkeeping**

- **Fix:** starting a nested or overlapping card play now clears only that play's stale Pop result, preserving other pending results until their own role-progression hooks consume them.

  ### v0.0.5 — 2026-10-19

**Pop targeting**

- **Targeting:** each single-target Pop hit rerolls a random enemy. Active powers can switch Pop to AoE, where each hit targets all current enemies in one attack.
- **Block:** AoE strikes count as one Pop hit regardless of the number of enemies hit, so every other strike starting with the first ignores Block on all its targets. The sequence remains shared across each Pop event.

  ### v0.0.4 — 2026-10-19

**Hanabi Role**

- **Implementation:** added Hanabi as a draft Role with an uncapped Mask level, a level-gated play condition, and one random-target Pop event that consumes its level and Masked stacks.
- **Progression:** Hanabi gains 2 levels after each other card play that resolves a Laugh-based Pop attack, including replays. A turn with no qualifying Pop loses 1 level. Hanabi gains and removes one Masked stack at player turn start and end.
- **Damage:** Hanabi's Pop uses current Laugh per hit and standard Weak/Vulnerable handling. Trick keyword changes use the existing Trick damage handling; alternating Block bypass uses the one-event hit sequence.

  ### v0.0.3 — 2026-10-19

**Localization**

- **Terminology:** standardized **Defend** as the card name and **Block** as the defensive value; potion-generated cards retain their canonical names, **Fake Kick** and **Fake Defend**.
- **Wording:** clarified Laugh, Pop, Trick, Mask, and Masked text. Pop's Block-bypass pattern now states that every other hit, starting with the first, ignores Block.
- **Character text:** replaced scaffold copy in Sparkle's character description, co-op barks, and Architect dialogue.
- **Token cards:** replaced the Pop and Trick mockup labels with player-facing names and removed the mockup description from Misdirection.

**Design notes**

- Added the draft Hanabi Role rules: its uncapped level, Masked stack cadence, Pop-based level progression, play condition, and single-event Pop resolution.

### v0.0.2 — 2026-10-18

**Starter relic — Everveil**

- **Balance:** the Act 1 potion reward now appears on the **1st combat node, then every other combat node** (1st, 3rd, 5th…) instead of after every combat. Elites and the Act 1 boss count as combat nodes. The relic's Act 1 hover text describes the new cadence (see 5.3).  
- **Fix:** the Act 1 potion reward stopped the reward screen from opening after combat. The reward was built from a shared (canonical) potion model, which the game rejects. It now uses a fresh potion and is added through the standard reward-modification hook, so it appears in the normal potion slot of the reward screen.  
- **Fix:** Everveil's hover tip threw an error when previewed outside a run (for example the Touch of Orobas option). It now falls back to the Act 1 text there.

**Role cards**

- **UI:** Role cards no longer print the Retain keyword text. Eternal Actor still forces Retain; see 4.1.
