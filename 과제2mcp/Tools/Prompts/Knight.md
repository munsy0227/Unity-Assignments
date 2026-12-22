# 장송기사 그림 제작 프롬프트

게임에 사용한 장송기사의 스프라이트 시트는 8장, 동작은 10종, 프레임은 총 36개다. 기본 이미지 생성 도구 imagegen으로 배경이 투명한 PNG를 만들었다. 시트마다 발 위치와 키를 맞추는 좌표를 지정해 Unity에서 원본을 나누어 읽는다.

아래는 제작 순서에 따른 요청 원문이다. 달리기 시트는 팔과 다리의 위치를 비교한 뒤 13번 결과를 채택했다. 중간 시안은 게임에 포함하지 않았다.

## 1. Idle.png · 대기 4프레임

화풍 비교 시안의 가운데 장송기사를 참고했다.

```text
Use case: identity-preserve. Image 1 is the reference. Extract and re-illustrate ONLY the silver funeral knight in the MIDDLE of the three strips, as a production-ready transparent 2D action game sprite atlas. This is a single image containing 4 frames of a breathing animation in an EXACT 2 column × 2 row layout. Wide landscape canvas, approximately 3:2 aspect. Each half-width, half-height cell contains ONLY ONE of the same full-body knight, all facing RIGHT in perfect side view, seen head to toe. Uniform scale in all cells, generous clear transparent gutters and margins. No guides or grid rendered.
Character consistency is critical. Study the MIDDLE knight carefully and retain his proportions: compact, sturdy, about four and a half helmet heights tall. Big closed silver medieval sallet helmet with horizontal pitch-black eyeslit, pointed trailing nape, three narrow vertical black vents below the eyeslit, gold hinge. No eyes or face visible. No crest, no horns. Silver tactile hammered steel plate armor over dark undergarments, distinct worn silver rounded shoulder plate, forearm gauntlet, brown leather belt, knee and shin plates and steel boots. Long flowing ragged deep carmine torn cape flutters out behind him towards the LEFT, split ends held high by a breeze. One bright cyan straight double-edged spectral longsword, white shining core and crisp turquoise edge, simple steel crossguard. No shield, no other weapon. Precisely ONE hand holds the single sword at hip height pointing toward the lower RIGHT, the other hangs behind him. Both boots planted shoulder-width apart. Keep the exact same boots positions, helmet and stance in all four cells.
Four consecutive keyframes of a subtle idle animation. Top left: neutral stance, cape billowing high. Top right: inhale, armored chest a fraction higher, cape rolls outward with a wave. Bottom left: exhale, shoulder settles and cape folds lower. Bottom right: breath settling, the cape catches wind and lifts at its tips. Minimal motion except the cloth.
Match the gorgeous classical hand-painted gouache storybook rendering of the center panel, cool silver-blue metals with warm silver moonlit rim highlights. Dark clean contour. Sharp silhouette. Readable at small size. Clean high definition smooth edges, no pixels. All 4 sprites FULLY isolated against genuine transparent alpha. No background, no scene, no ground, no glow spilling beyond the blade itself, no shadow, no debris, no ghosts, no effects, no text, no frames, no numbers, no watermark. Keep every sword tip and cape tip entirely within its cell.
```

## 2. Run.png · 원안 8프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Animate a FAST RUN, not walking. Portrait canvas, 2 COLUMNS by 4 ROWS. Exactly EIGHT full body separate animation cels of the running knight. Arc of bouncing weight. Always looking right, torso leaning forward, agile, cape flowing horizontally left in long changing waves. Sword held out forward and a little downward, bent elbow. Keep helmet and sword size constant throughout. The sequence must show clear leg alternation.
First row left: Near leg extended all the way forwards to the right heel hitting ground, far leg extended all the way back in a long stride. First row right: Near leg bent bearing weight, rear foot lifting toward hip, overloaded crouching pose.
Second row left: Passing frame. Near leg straight down, far knee tucked high and forward, legs cross over. Second row right: Launch into the air, far knee leads up, rear foot extending left, both feet raised.
Third row left: Far leg extended all the way forwards, near leg stretched behind. Third row right: Far leg bent bearing weight, near leg swept behind with heel raised.
Fourth row left: Passing frame. Far leg straight down balancing, near knee high and forward, legs cross over. Fourth row right: Full flight, near knee up and forward and far leg kicking off the ground trailing left.
Ensure all 8 different running poses show clearly different legs. All face right. Consistent body and proportions. High definition handpainted smooth textures.
```

## 3. Flight.png · 점프 2프레임과 낙하 2프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Wide LANDSCAPE canvas 3:2. Arrange exactly FOUR unique full body sprites in an even, pure 2 column × 2 row layout. The knight executes a high aerial JUMP and descends with realistic weight. Show four completely different successive airborne poses, never standing, NEVER riding or shield. Keep the silver plate, helmet, gauntlets, boots, torn cape, sword and their scale and color identical to reference; only his pose and cape flowing physics change.
Top LEFT: UPWARD LAUNCH. Drive one knee up in front nearly level with hips; the other leg reaches downward and a little behind, toes pointed down and back. Cape streams diagonally down-left, torso angled forward. The bright sword is held forward nearly level with the ground to the right.
Top RIGHT: WEIGHTLESS APEX. Both knees lifted and tucked in a high leap, chest tipped slightly forward, one knee forward and one foot tucked back; cape streams horizontally to the left; sword poised forward.
Bottom LEFT: BEGIN DESCENT. The knight has stretched a leading foot down to reach for a landing and both knees are flexed; helmet looking lower-right toward possible landing; cape beginning to billow upwards. Sword tip is below hand but above the toes.
Bottom RIGHT: FALLING FAST. The knight faces right as he falls, one leg reaching down and the other bent in front, elbow back, broadsword pointing out level to the right, cape blowing dramatically upwards behind him in a billowing arc.
Entire gesture of each pose contained in its own generous rectangle, consistent scale and head size. Keep some blank space at top and bottom and in between. No ground or jumping wind streaks.
```

## 4. Downcut.png · 내려 베기 4프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Create 4 DIFFERENT sequential hand-drawn action poses of one forceful descending sword cut from overhead to down low, like frames of 2D animation. STRIKE TOWARD THE RIGHT. Only one blade in each frame. The blade sweeps clockwise from nearly twelve o'clock to five o'clock in a wide arc. No slash trail or movement lines, draw only the sword. Different weapon angles and distinct silhouettes in each. Torso twists, boots planted wide and cape reacting.
Landscape 3:2 sheet, EXACT 2 columns × 2 rows pure transparent background. All FOUR frames must fit.
TOP LEFT: Wind-up. Leaning back on rear foot and bending both knees, brings his sword HIGH above his head, sword hilt raised above forehead, blade pointing diagonally to the upper LEFT behind him like a coiled spring. Cape going down to his left. Facing right.
TOP RIGHT: Sword cut begins. The knight takes a long step right, swinging that sword forward from above his head. Sword hilt reaches forward above his face, blade points DIAGONALLY UP AND RIGHT (toward two o'clock). Cape rising behind him.
BOTTOM LEFT: Impact. Deep forward lunge, rear foot straight behind, front knee bent. Forearm and sword stretch completely HORIZONTALLY forward ahead of him toward the right at chest height with blade parallel to floor. Maximal reach. Cape flares behind him from the kick. This is a committed swing.
BOTTOM RIGHT: Follow through. The knight is in deep crouch, body bent forward, knee close to ground. His arm follows through low, the sword pointing down and forward to bottom right at four o'clock and the sword tip just touches the ground to the right, safely ahead of the front boot. Cape floats up behind.
Clear distance between every sprite including his lifted sword and cape. Keep same individual knight scale in every frame allowing ample margin all around. No white stroke or border, no extra objects.
```

## 5. Upcut.png · 올려 베기 4프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Create 4 DIFFERENT sequential hand-drawn action poses of a low to high RISING SWORD UPPERCUT. The knight starts down low and finally stands tall in his last pose. STRIKE TOWARD THE RIGHT. Only one blade in each frame. Sword tip sweeps from low at his feet up to the upper RIGHT in a wide counter-clockwise arc. No slash trail. Keep feet planted on same imaginary baseline. Cape reacting to a rapidly rising figure.
Landscape 3:2 sheet, EXACT 2 columns × 2 rows pure transparent background. Each cell shows one distinct action. All four frames must fit. Follow this storyboard:
TOP LEFT: WIND-UP. Knight kneels LOW on one knee, elbows pulled close, both hands gripping the hilt near his own front knee. Sword tip pointing diagonally DOWN and to the right, near his toes; helmet lowered, cape floats high behind.
TOP RIGHT: LOW STRIKE. Knight extends his arms and surges forward in a broad low lunge. Hilt at upper thigh level and sword reaching out, its point angled a little downward toward bottom RIGHT, just above ground. Cape billowing outward.
BOTTOM LEFT: RISING CUT. Legs extend to raise his body, arms reach far forward, cyan blade at his chest level extended almost horizontally toward the right, pointing slightly upwards (10 degrees), dynamic power.
BOTTOM RIGHT: FINISH. Chest pulled upright. Both hands high ABOVE HIS HEAD lifting the sword skyward. Bright cyan sword pointing steeply up and to the right toward one o'clock, both arms extended. Knee in front partially bent, back boot up on its toes. Cape tails lower than before.
Keep every pose at a consistent scale. Distinct changes between every pose. Clear distance between figures. One hero per cell, one sword only.
```

## 6. Dodge.png · 대시 2프레임과 피격 2프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Use a wide LANDSCAPE sheet 3:2 ratio with exactly 4 separate poses arranged as a symmetrical two-column TWO ROW atlas of equally sized cells, no lines or labels. TOP ROW is a fast dash to the right, BOTTOM ROW reacts to being hit from an off-screen enemy on the right.
Upper left: The knight launches a quick dash to the right, leaning forward deeply, front knee very bent driving off his toes, helmet racing ahead, torso almost horizontal, cape streams behind him to the left, low sword pointing ahead toward lower right.
Upper right: Fully extended high speed horizontal dashing pose, shoulder charging toward the right. His torso almost parallel to the ground and both legs extend behind, right foot reaching ahead, cape streaming straight horizontally behind him, blade carried out in front parallel to the ground. An explosive horizontal motion, as sleek as a diving falcon.
Bottom left: Knight is recoiling from being hit in the chest by an unseen impact coming from the RIGHT. His torso bends BACKWARDS dramatically, helmet knocked back toward the upper LEFT with visor aiming up and right, arms thrown open, still holding his sword loosely, one knee wobbling ahead, toes off the ground, his cape fluttering low behind and underneath him.
Bottom right: Aftermath of being shoved back, landing in a pained crouch. Helmet dipped down, one gauntlet clutching his breastplate. The other arm holds his lowered sword pointing down toward the bottom right. Bent over in pain.
All sprites of the exact same right-facing knight with the same size helmet. Clean silhouette. No extra lines, no shadows, no other surroundings or props, no effect marks, no blood. Ample padding between each figure.
```

## 7. Prayer.png · 회복 4프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Create FOUR clearly different full body keyframe sprites for a sacred healing prayer animation. Landscape canvas 3:2, TWO COLUMNS by TWO ROWS, lots of transparent space between the four figures. The knight looks right, all four poses holding a single cyan broadsword HILT UP, POINT DOWN, blade VERTICAL in front of him. Both hands together on the pommel as if in prayer. All poses retain his same boots, armor, sallet helmet, scale and proportions, cape blowing left, bright turquoise spectral blade. The weapon tip points directly downward throughout.
Upper left: Knight standing upright, hilt before heart, both hands on it, sword now vertical in front of him. Cape billows.
Upper right: He bends his knees and lowers his head forward in reverence. Hands remain on the end of hilt as he starts to kneel.
Bottom left: NOW ON ONE KNEE with the other foot forward, helmet bowed down, both hands resting upon pommel, bright cyan sword pointed straight down and planted vertically in ground ahead of him and the cape falling low behind him.
Bottom right: He is still on one knee holding sword vertically down before him, but now chest is lifted, visor looking up to the sky, cape whipping upwards, turquoise light reflecting off his breastplate as the latent energy of his blade awakens.
Dynamic different poses. No visible environment, no actual ground drawn, no effects beyond reflections, no flourishes, no graphic glows. Each separate sprite fits fully in each cell. Nothing clipped.
```

## 8. Defeat.png · 쓰러지기 4프레임

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Create FOUR clearly different consecutive full body keyframes of a defeated knight collapsing from standing to lying flat. Non-graphic and bloodless: showing the weight of the armor as he faints from exhaustion. Landscape canvas 3:2 ratio, arranged in TWO COLUMNS by TWO ROWS. Ample transparent space between and around each cel. All four figures point right in strict side view as if lit in a stage play; no camera perspective changes.
Upper Left: The exhausted knight staggers, looking down, his knees buckle, sword hangs loosely in his hand at his side, left hand holding chest.
Upper Right: The knight falls to BOTH knees, helmet and shoulders slumped forward in defeat, sword falling diagonally down to the bottom right.
Bottom Left: The knight is weak on hands and knees, bracing with his hand, tipping forward, his head bowed low toward the right, legs on ground behind, cape slides forward on top of him. Sword dropped on ground partially in front of him, blade horizontal with tip pointing RIGHT and now glowing only faintly.
Bottom Right: Knocked unconscious, knight is lying completely FLAT face down horizontally on the ground. Both boots far left, helmet resting on ground to the right, chest down. Cape hangs loosely on top of him. Sword lying beside the fallen knight, blade flat and pointing right, no glow.
All FOUR frames show this exact same identical character in different poses. Keep the shape of this polished detailed silver armor and helmet; expressive variations in posture. No ground lines. Fully isolated, beautiful hand-painted crystal clear sprites on transparent background, no visual effects.
```

## 9. Run.png · 달리기 뒷동작 대안 시안 A. 검을 든 손이 바뀌어 제외

`Idle.png`를 참고했다.

```text
Use case: identity-preserve. Image 1 is the model sheet for the ORIGINAL hand-painted funeral knight. Create a new production-ready Unity 2D side-scroller sprite atlas. Strictly preserve this exact hero, character design, proportions, colors, material highlights and brushwork across every cel: same silver medieval sallet with raised rim, black slit, gold circular brass rivet and three vertical black vents, dark undergarments, complete silver plate armor over short tassets and sturdy boots, one long deep red torn cape waving behind towards LEFT, one straight radiant cyan spectral broadsword with bright core and steel crossguard. The same compact knight is 4.25 helmet heights tall standing upright. Fully closed helmet; no face or eyes, no shield, horns or crest. Strict side orthographic profile, knight faces RIGHT at all times. Exactly one sword held in right hand, bright cyan blade 0.58 of standing height. Distinct clear readable silhouette, no environmental lighting, transcribe the same hand-rendered painted game card quality as image 1. Generate true transparent alpha pixels everywhere outside sprites, zero cast shadows, no floor, no glow outside blade, no scenery, no FX or particles, no streaks or motion blur, no words, no numbers, no borders. Each full-body sprite, including cape tips, sword, legs and feet, stays entirely in its own invisible equal-size cell with ample transparent space around all edges. Uniform scale, same helmet size in each frame. No touching or overlaps.
Create four successive key poses of a powerful run from side-on, emphasizing that the bright silver leg closest to viewer is the FREE LEG, NOT carrying weight. Show this leg coming forward, knee high to launch right. The other leg behind in shadow propels the running knight off the ground. Two columns and two rows, wide 3:2 landscape. Same knight, inclining forward, chin down, moving to the right and always looking right, cape streaming left. Hold the cyan sword out to the right in the knight's far hand, angled a little downward. The other fist pumps forward at the same time. Make a unique pose in each cell, steady head size and single, complete isolated sprite in each.
Top LEFT: The knight running with the leg closest to viewer stretched back toward LEFT almost horizontal, heel lifted high, toes nearly off ground, the far leg to the RIGHT bent with shin vertical contacting ground.
Top RIGHT: Continuing to run close to ground with deeply bent knees, the bright leg nearest to viewer has its foot tucked up high beneath the hip and toes downward, knee pointed forward. The dark leg behind him bears the entire weight.
Bottom LEFT: Passing pose of running stride, nearest arm pumped back, the bright thigh closest to viewer raised high and now nearly horizontal, knee forward bent at 90 degrees, foot off the ground. The dark far leg extended vertically down toes on ground, with some occlusion behind foreground leg.
Bottom RIGHT: Full flight pose leaping forward running, elbows and knees pumping, NEAR leg HIGH, knee out toward right, shin angled forward, ready to extend foot. Back leg trailing far out behind almost horizontal, toe lifted off ground. Full sprint toward right.
White bright rim highlights on front nearest knee, details on greaves. Do not crop, do not touch edges, no shadow, no streaks, no words.
```

## 10. Run.png · 손 위치 수정 시안 B. 원안과 팔의 높이가 달라 제외

시안 A와 `Idle.png`를 함께 참고했다.

```text
Image 1 is the source sprite sheet, Image 2 is the target for the shape and color of the armor and helm. Exact master art edit. Preserve the entire sheet of Image 1 except the following change: SWAP WHICH ARMORED ARM CARRIES THE SWORD. Put the bright turquoise sword into the knight's FAR forward fist at his right edge in ALL FOUR poses as it is in image 2. Have the cyan blade extend in front to the right, 20 degrees below horizontal, beyond his forward hand. His trailing arm closest to the camera (the one swinging backwards over the red cape) must be EMPTY with fist clenched. Do not change any leg poses, keep the run animation, proportions and the exact 2 by 2 grid, facing right. Fit sword by including a little more space at right of each figure. Entire blade and cape visible in each cel. Fully transparent alpha background. No shadows, no words, no numbers, no extra objects.
```

## 11. Run.png · 반대쪽 보폭 시안 C. 검의 방향이 바뀌어 제외

시안 B를 참고했다.

```text
Image 1 is the SOURCE body silhouette and four running knight poses. EDIT ONLY THE POSES OF THE LEGS AND ARM SWING to complete the opposite stride of the run cycle. Keep the same RIGHT facing knight, same design, cape, colors, dark outline, steel highlights, helmet size, sword, anatomical proportions, same lighting and drawing style as image 1. Keep sword in outstretched far hand pointed forward and slightly downward to the RIGHT. Closest gauntleted fist swings forward near his chest and torso now. The legs of the sprite must visibly change phase. In this set of four sprites, the NEAR LEG closest to viewer is the SUPPORTING LEG: it starts stretched out in front and then swings back in the last pose.
TOP LEFT: Full running stride, nearest leg fully extended straight out forward, heel contacts the ground far in front of him toward the RIGHT, the dark far leg fully extended behind pointing down-left in a dynamic broad stride.
TOP RIGHT: Near leg is compressing bent with weight, foot to the right of his hip, lower leg vertical and foot flat down in front. Far leg tucked up behind. Torso down.
BOTTOM LEFT: Near leg closest to viewer is now perfectly straight down from hip, knee extended vertically and toes planted, while the far knee behind it is tucked up in front. Pump of front fist.
BOTTOM RIGHT: Near leg is now behind the knight, stretching out behind him to the LEFT as the other leg swings forward bent at knee, preparing to kick out. Arms in mid-pump.
Consider the knight as a real running person, dynamic momentum and distinctive motion in the cape, no two frames the same. Four poses in 2x2 atlas like reference. Entirely transparent alpha background. Strict side profile facing right. No markings, no shadows. Each sprite must fit, original centered composition in each cell. No cropping.
```

## 12. Run.png · 원안 수정 1. 마지막 두 동작에서 앞다리와 뒷다리 교정

처음 만든 달리기 8프레임을 참고했다.

```text
Image 1 is the exact original animation sheet to correct. All artwork of the 8 frames of this running knight must remain intact, including the 2 column by 4 row portrait layout, scale, color, knight and weapon, spacing, alpha and proportions. ONLY adjust the lower body and legs in THE LAST ROW of the four rows to show that opposite leg coming forward. Make the lit silver RIGHT foreground leg be the one lifted UP in front of the figure, knee bent forward, and make the dimmer gray leg on the left be the supporting leg planted on the ground in the LAST row. The bright silver leg nearest to the viewer should lift up, not stay planted. That foreground knee UP in front of the torso, shin plates vertical and foot high just under the knee as he runs. The dim leg behind extends further backwards and touches the ground with its toe. Copy all 8 poses, each unique as in the reference, keep exact 4 rows × 2 columns, unchanged facing RIGHT. True transparency. Keep the generous spacing at every side, no cropping.
```

## 13. Run.png · 최종 8프레임. 지지하는 다리와 도약 동작 보완

첫 번째 수정 결과를 참고했다.

```text
Use case: precise-object-edit. Image 1 is the source sprite sheet. Only edit the very bottom row in the portrait sheet. Leave the 6 sprites in the top three rows unchanged. Retain the same high-quality art and matching layout, run poses, 8 frames in a 2 by 4 portrait grid, transparent background and no effects.
Only the bottom LEFT sprite: Bring the rear leg directly under the hips. It is the weight-bearing leg and MUST be perfectly vertical all the way down from pelvis to the toe, knee very straight. Its toe contacts the floor directly underneath the pelvis. The bright leg stays in front of this dark leg with the shin pointing backwards.
Only the bottom RIGHT sprite: a powerful flying leap, rear leg stretches far behind toward left, straight from hip to toe entirely HORIZONTAL parallel with the cape. Front knee extended much higher than behind. Front shin directly under knee and front foot is flexed upwards, projecting toward right.
Maintain exact linework, detail, torso, helmet, cape and sword in every single pose. All figures fully contained, no changes to the first three rows and original composition, no marks or text.
```
