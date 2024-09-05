# Game Design Document (GDD)

### Table of contents
* [Overview](#overview)
* [Story and Narrative](#story-and-narrative)
* [Levels and World Design](#levels-and-world-design)
* [Art and Audio](#art-and-audio)
* [User Interface](#user-interface)
* [Technology and Tools](#technology-and-tools)
* [Possible Challenges](#possible-challenges)


## Overview
### Concept
The core concept of our game is a puzzle-solving mystery with integrated shooting elements, creating a unique and engaging gameplay experience. The player will uncover their identity and the secrets surrounding them through a combination of puzzles and action sequences. The game maintains a tight progression, emphasizing both puzzle-solving and shooting gameplay while delivering a compelling narrative.

### Player Role
In this game, the player takes on the role of a human test subject. The game begins with the player awakening in an experiment space, initially unaware of their situation. Under the watchful eyes of the experiment researchers, the player's actions will unknowingly fulfill the experiment's objectives. Through clues and information found within the experiment space, the player will realize their status as an observation subject and will cleverly devise a plan to escape the facility.

### Related genre(s)
Our game falls into the puzzle solving and shooting genres.Our game differentiates itself through a tightly knit progression that emphasizes puzzle-solving elements and a compelling narrative. The unique integration of story and gameplay ensures a cohesive and immersive experience for the player.

#### Inspirations
Resident Evil: Predetermined camera positions give artists control over framing, and also offer narrative controls similar to traditional cinemas.  
Portal: the narrative and player guidance provided by GLaDOS is marvelous and genius.


### Target Audience
Our target audience consists of individuals who enjoy puzzle-solving games with action elements. These players appreciate challenging puzzles, engaging shooting mechanics, and an immersive storyline that keeps them intrigued and invested in uncovering the mysteries of the game. Additionally, they enjoy making choices that influence the direction and outcome of the story.

### Unique Selling Points (USPs)
- Puzzle-solving: The game offers a variety of challenging and thought-provoking puzzles that require careful analysis and creativity to solve.
- Shooting Gameplay: Integrated shooting mechanics provide an additional layer of excitement and challenge, blending seamlessly with puzzle elements.
- Eerie Atmosphere: The game provides a uniquely eerie and mysterious ambiance that enhances the overall experience.
- Narrative Focus: A strong emphasis on storytelling ensures that players are deeply engaged in the plot, creating a memorable and captivating experience.

## Story and Narrative
### Backstory
The 'Exploring Extremes' Experimental Institution focuses on studying the attention and manual dexterity of Mushroom People. Researchers invite both voluntary and involuntary participants to partake in their studies and undergo modifications. These modified test subjects gain special abilities to catalyze mushrooms. Unbeknownst to the player, they become a test subject in this experiment space, losing their memory due to the experiments. Through clues left in the experimental environment, the player uncovers the truth.

### Endings:

### Normal ending:
In the surface ending, the player either fails to discover the truth or chooses to cooperate with the experiment researchers, providing them with the key item they desire. Deemed no longer valuable for further experimentation, the player is ultimately transformed into a mushroom by the researchers.

### True ending:
the player uncovers the truth about the experiment and decides to resist. The player successfully obtains a crucial item capable of sabotaging the experimental apparatus and hands it over to the researchers. Unaware of its true nature, the researchers use the item, causing permanent damage to the experimental equipment. The experiment collapses, and the player escapes the experiment institution.


### Characters

- Player:
<p>The player character is a modified humanoid with the ability to catalyze spore. </p>
<img src="Images/player.jpg" height=50% width=50%>

- Researchers:
Although the researchers never physically appear in the game, their presence is felt through intermittent broadcasts and conversations. They are aware of the experiment's true nature and monitor the player's every move from the control room. Researchers issue directives to the player through broadcasts or written notes, instructing them to use their special abilities to obtain experimental items.









## Gameplay and Mechanics
### Player perspective

- Camera: We have cameras fixed to the wall or other objects, and make them entities as surveillance cameras in the game world. To support the underneath story that the character is being monitored and the character is doing ‘experimentations’ under supervision, this camera choice can enhance the story we are trying to tell.

  - Pros: manageable camera positions, cinematic-like behaviours, coherent with story.
  - Cons: transition between different cameras, input mapping, limited player vision.

  <p align="center">
    <img src="Images/camera position.png" width="300">
    <div align="center"><i>Camera Position</i></div>
  </p>

### Controls
|Player Action | Keyboard & Mouse | Controller (xbox layout) |
|--|--|--|
|Move|WASD|Left Stick|
|Speed Up|Shift|Right Bumper|
|Look around|Mouse|Right Stick|
|Examine (Change FoV)|Mouse Button 2|Left Trigger|
|Interact/Confirm|E|A Button|
|Back/Cancel|Q|B Button|
|Menu|Esc|Menu|
|Item Select|WASD/Mouse|Left Stick/DPAD|
|Item Confirm|E/Mouse Button 1|A Button|
|Charge projectile|Long press Mouse Button 1|Long press Right Trigger|
|Shoot projectile|Release Mouse Button 1|Release Right Trigger|
|Change Projectile|Space|Left Bumper|
|Aim Projectile|Mouse|Right Stick|

### Progression
#### Narrative offering:
The narrative structure of the game is composed of three key elements: scripts, notes, and level mansions. These elements work together to immerse the player in the story and provide crucial information as they progress through the game.
- Scripts
Upon entering a new level (or room), players will encounter scripted sequences that reveal the player character's inner thoughts and advance the story. These scripts are primarily conveyed through a dialogue between the player and a broadcast from the researchers, creating a dynamic interaction that deepens the narrative experience.
- Notes
Scattered throughout the rooms, hidden notes provide additional layers to the story and the game world. Players can discover these notes to gain insights, uncover hints that improve gameplay, and learn more about the overarching plot. The notes serve dual purposes: enhancing the player’s understanding of the narrative and offering strategic clues to navigate the challenges ahead.
- Level Mansions
Each level is associated with a unique "mansion" or thematic environment that increasingly ties into the core narrative as the player progresses. The first level serves as a tutorial, introducing basic mechanics and setting the stage. The second level ramps up the difficulty while revealing more of the story. By the third level, the narrative comes into full focus, culminating in significant story revelations. Players will face critical choices related to the level mansions, with their decisions directly influencing the story’s outcome, allowing for multiple endings.

Here are the samples for the scripts and notes:
##### Level One (Tutorial)

- Script

*Sam awakens in a sterile environment. His head throbs, his vision blurry as he tries to make sense of his surroundings. The lights above flicker. He touches his head, trying to remember, but everything is blank.*

**SAM**  
(Confused, groggy)  
Where… am I?

*Suddenly, a loudspeaker crackles to life, filling the room with an authoritative, emotionless voice.*

**BROADCAST VOICE**  
(Calm, clinical)  
Subject Sam, you have been selected for a unique opportunity. Listen carefully.

*Sam looks around, startled, searching for the source of the voice, but he finds nothing.*

**BROADCAST VOICE**  
You have undergone significant enhancement. Your body now produces spores with the ability to influence and control various species of mushrooms. These abilities are vital to your survival.

*Sam raises his hand instinctively, noticing a faint glow as he releases a cloud of spores. The nearby mushrooms respond, pulsing and shifting in reaction.*

**BROADCAST VOICE**  
(Testy)  
Good. Your spore emission is functioning as expected. Now, observe the mushrooms around you.

*Sam hesitates, unsure of what to do.*

**BROADCAST VOICE**  
(Direct)  
Focus, Sam. Release your spores towards the larger mushrooms. They will produce specific spores or items critical to your progression.

*Sam focuses, releasing more spores. The larger mushrooms respond, emitting a strange spore that Sam instinctively absorbs.*

**SAM**  
(Amazed)  
What… what is happening to me?

**BROADCAST VOICE**  
(Stern)  
Do not waste time questioning. Your purpose here is to assist us in our research. Use your abilities to gather the required spores and items. Fail, and there will be consequences.

**SAM**  
(Resolute)  
I don’t know who I was… but I’ll do whatever it takes to survive this.

---

##### Level Two

- Script

*Sam has been navigating the testing grounds for what feels like days. He’s grown stronger, more confident in his abilities. But doubt and curiosity gnaw at him.*

**SAM**  
(Whispering to himself)  
Why am I really here? What’s the purpose of all this?

*The broadcast voice crackles to life again, as if responding to his thoughts.*

**BROADCAST VOICE**  
(Asserting control)  
Focus, Sam. You have one final task. Proceed to the central chamber.

**SAM**  
(Skeptical)  
And what’s in the central chamber? More mushrooms to test? More tasks to complete?

**BROADCAST VOICE**  
(Slight pause, almost hesitant)  
Your final challenge awaits. Complete it, and you will be rewarded.

*Sam hesitates, then follows the voice’s instructions.*

---

#### Notes

##### Level One
1. This place is more than it seems—a research facility shrouded in secrecy. They will demand your obedience, forcing you into tasks that serve their twisted agenda. Stay vigilant.
2. Both you and these mushrooms can emit spores.
3. Do not limit yourself. Every possibility, no matter how improbable, could be the key to your survival. Experiment, adapt, and evolve.
4. This place mysteriously appears to certain people, drawing them into research for reasons unknown.

##### Level Two
5. What truly separates you from the mushrooms? Reflect on this question—it may be the key to understanding your own nature and purpose.
6. Trust is a luxury you cannot afford. Those who command you have their own motives, and they are not to be trusted. Question everything.
7. Listen to the voice within. In this place of lies, only the thoughts that arise from the depths of your heart can guide you to the truth.
8. St Quentin’s Elixir: A grey potion that grants the strength to face your deepest fears, though it should be considered beforehand that fear is not always a bad thing.
9. Baylock’s Elixir: Almost indistinguishable from St Quentin’s, but its effects are sinister. It will lull you into unconsciousness and sap your intellect. Beware of false comforts.
10. How can they know your actions?

##### Level Three
11. Ready for your choice?
12. Ask yourself, who are you?
13. There are more places than you think.
- Mechanics tutorial:
In the first level, players will be introduced to the game’s core mechanics and gameplay. The mushrooms in this level are deliberately limited in their interactions, significantly reducing the difficulty and making it easier for players to grasp the basics. For more details on the specific content, please refer to the description of the first level.

### Gameplay Elements
- Mushrooms: 
  Player can shoot spore bullets to the mushroom, this will change the status of mushroom.
- Potions: 
  Potions can be crafted using spores and mushrooms. Player can throw potions to mushrooms or drink potions, different potions would have different effects. 
- Key items: 
  Players would be required to provide key items(specific potions) to lab researchers, the recipe of the potions will be given in the game.
- Key notes: 
  Drawing/messages on the wall: player’s former colleagues who found out the truth and left messages on the wall.
- Camera: 
  Depicted as monster's eyes or surveillance cameras.
- Broadcast from researcher:
  Researcher will give instructions to the player.




## Levels and World Design
### Game World
The game features a total of three levels, each progressively increasing in difficulty. The first level serves as a tutorial, gently introducing players to the game’s mechanics and setting the stage for the challenges ahead. As players advance, they will face increasingly complex puzzles and decisions, culminating in a final level where their mastery of the game’s mechanics and their choices will determine the outcome.
#### First level: 
  - Level design:
The first level acts as a tutorial, gently guiding players into the mysterious world of the game while introducing them to the core mechanics. Though the challenges are straightforward, the level is rich with atmosphere, offering glimpses into the game’s deeper lore. This level sets the stage, inviting players to explore, experiment, and understand the basics of their abilities without overwhelming them.
  - Level Structure:
This level is set in a single, compact room, deliberately designed to focus the player’s attention on learning. Within this room, four distinct types of mushrooms are scattered, each offering unique interactions. The player begins the game with a rudimentary ability—one that allows them to alter the mushrooms' states. Through trial and error, players will learn to harness this power, transforming mushrooms’ states which they need to progress. The room's layout is carefully crafted to encourage experimentation, making it clear that the key to success lies in mastering these transformations.
  - Level Mansions:
The core lesson of this level is transformation. To ensure that players have fully grasped the mechanic, they are required to create and submit a potion that changes the mushrooms' state. As players manipulate the mushrooms, they will use this potion, solidifying their understanding of how their abilities can be used to their advantage. The act of submitting the potion serves as proof that the player is ready to move forward, having learned the essential skill that will be vital in the levels to come.
<p align="center">
      <img src="Images/level1Up.jpeg" width="400">
      <div align="center"><i>level 1 top view</i></div>
    </p>
<p align="center">
      <img src="Images/level1Left.jpeg" width="400">
      <div align="center"><i>level 1 horizontal view</i></div>
    </p>

#### Second level:
  - Level Design:
In this level, players will dive deeper into the game’s unique blend of puzzles and mystery, moving beyond the foundational skills they learned in the first level. The challenges are ramped up, requiring players to think creatively as they manipulate spores and mushrooms in intricate ways to unlock the level’s secrets. The narrative intensifies as players begin to piece together the true nature of the experiment they’re trapped in. Every puzzle solved and item obtained will not only bring them closer to escape but also deepen their understanding of the dark forces at play. This level serves as a crucial bridge to the third level, setting the stage for the pivotal choices that will shape the game’s outcome.
  - Level Structure: 
The second level is a labyrinthine series of two to three interconnected rooms, each filled with its own fiendish mechanisms. Players will navigate through these rooms in a linear fashion, with each space presenting a unique puzzle that must be conquered to advance. The challenges are designed to test the player's mastery of the game’s mechanics, particularly the use of spores and mushrooms. Scattered throughout the level are cryptic notes that reveal fragments of the story, urging the player to piece together the truth as they progress. The sense of discovery is constant, with each solved puzzle bringing a new layer of depth to the narrative.
  - Level Mansions: 
Spores take centre stage as the essential items of this level. Each room challenges the player to acquire these vital resources, ensuring they are fully equipped for the trials that lie ahead in the third level. The spores aren’t just keys to progress—they are the tools that will ultimately empower the player to determine their own fate in the game’s climax. This design not only ensures that players collect what they need but also encourages them to engage deeply with the mechanics, setting the stage for a truly personalised and impactful ending.
<p align="center">
    <img src="Images/level2battleroomTop.png" width="400">
    <div align="center"><i>level 2 battle room top view</i></div>
  </p>
<p align="center">
    <img src="Images/level2battleroom.png" width="400">
    <div align="center"><i>level 2 battle room horizontal view</i></div>
  </p>
<p align="center">
    <img src="Images/level2forestTop.png" width="400">
    <div align="center"><i>level 2 forest room top view</i></div>
  </p>
<p align="center">
    <img src="Images/level2forest.png" width="400">
    <div align="center"><i>level 2 forest room horizontal view</i></div>
  </p>

#### Third level:
- Level Design:
In the final level, players must use the abilities, items, and clues they’ve gathered throughout the game to make a pivotal decision. The stakes are high as the player uncovers two identical key items—one designed to further the research facility's sinister agenda, and the other crafted to sabotage the experiment from within. The choice is theirs: which item to create and submit. This decision will shape the ending, determining whether they escape or become a pawn in the facility’s plans.
- Level Structure:
While this level may not offer as much new information as the second, it matches its predecessor in difficulty. The entire game culminates in a single, challenging room where every type of mushroom encountered thus far reappears. With all abilities unlocked, the player is free to explore every possible combination, testing their wits against the game’s most complex puzzles. The room is a crucible for the player’s intelligence and creativity, pushing them to fully utilise everything they’ve learned.
- Level Mansions:
The central task of this level is simple yet profound: create and submit one of the two key items. This choice will directly trigger the game’s ending, making it the most critical decision the player will face. Every action taken in this level leads to this moment, where the player’s fate—and the fate of the facility—hangs in the balance.


### Objects:
- Mushrooms
  - Ladybug Mushroom
    <p align="center">
      <img src="Images/ladybug.png" width="300">
      <div align="center"><i>Ladybug Mushroom</i></div>
    </p>
    A type of fungus that parasitizes ladybugs will replace the ladybug's shell once it is fully grown, causing the ladybug to lose its ability to fly. At the same time, this fungus controls the actions of the parasitized ladybug, using other fungi as food. When other species approach, it will control the ladybug to quickly move away, and if necessary, it will use the ability to play dead. Consuming this fungus can maintain the death-like state until it is strongly stimulated. 
  - Cerebral Research Fungus
      <p align="center">
        <img src="Images/eyeballFungus.png" width="300">
        <div align="center"><i>Cerebral Research Fungus</i></div>
      </p>
    A special strain of fungus created in a laboratory possesses high intelligence and learning ability, and it can cause hallucinations in surrounding living organisms. The reason this fungus cannot reproduce on a large scale is that it must parasitize humans. Once fully grown, the fungus absorbs the eyeballs and brain of the parasitized human, ultimately leading to the person's death.
  - Warrior Mushroom
    <p align="center">
      <img src="Images/warrior.png" width="300">
      <div align="center"><i>Warrior Mushroom</i></div>
    </p>
    This type of mushroom has many eyes to observe its surroundings. No one knows when these mushrooms first appeared, but they can always be found around battlefields or ruins. The spores of this fungus seek out and parasitize the bodies of fallen warriors, inheriting some of the warriors' abilities and physical attributes. These mushrooms possess a certain level of combat ability and have high medicinal value. 
  - Hornshroom
    <p align="center">
      <img src="Images/hornshroom.jpg" width="300">
      <div align="center"><i>Hornshroom</i></div>
    </p>
    This type of mushroom has many horns and a very long growth cycle, with only two stages: juvenile and elderly. In its juvenile state, the mushroom is very weak, agile, and enjoys provoking creatures stronger than itself before fleeing. After accumulating enough experiences, it undergoes a certain transformation that leads it to enter its elderly state. Experiments have shown that this transformation can be accelerated through certain methods. Consuming the horns of the elderly mushroom can invigorate cellular activity and extend lifespan. 
  - Invershroom
    <p align="center">
      <img src="Images/invershroom.png" width="300">
      <div align="center"><i>Invershroom</i></div>
    </p>
    A type of mushroom with an inverted cap that resembles a signal receiver, emits faint sounds when approached. Who could know where the signals it's receiving are coming from?
  - Properties of mushrooms
    <p align="center">
      <img src="Images/Mushroom property.png" width="300">
      <div align="center"><i>mushroom properties</i></div>
    </p>
  - Mushroom Spores
    The number of spores generated by mushrooms at each statue. 
    Mushrooms will become gray, have no attack power and not generate spores when entering a death like status.
    <p align="center">
      <img src="Images/Mushroom spores.png" width="300">
      <div align="center"><i>mushroom spores number</i></div>
    </p>

- Interaction Between Player and Mushrooms:  

|S\M| Ladybug Mushroom | Cerebral Research Fungus | Warrior Mushroom | Hornshroom | Invershroom |
|---|---|---|---|---|---|
| Hypnosis |  Enter death-like state | Sleep | Sleepy, moving slower  | Sleep  |  Sleep |
| Nourishment | Bigger, faster  | Can hypnotize player  | More aggressive  | Become old or not changed  | Can receive signals from further places  |
| Inverse | Withered  | Intellectual retardation  | Fear | Become young or old based on current age  | Can send signal  |
| Catalysis | Generate spore  | Generate spore  | Generate spore  | Generate spore  | Generate spore  |
  <p> 
    S-spore bullet, which something the player can shoot, M-mushroom. The first three rows of the table describes the status of mushrooms after the player shot mushrooms with different kinds of spore bullet. Shoot a mushroom twice continuously using Catalysis bullets will make the mushroom change back to its initial state. For example, a hornshroom is in its initial state (assume young), the player shoots it with Inverse spore bullet, it will become old (the current status is Inverse-affected). Then if the player shoots it using Nourishment spore bullet, the status will change to Nourishment-affected but still old. If the player then shoots it with Catalysis bullet, it will generate the specific spore in current status(Nourishment-affected). Finally the player wants to change it back to initial status, the player should shoot the hornshroom again with Catalysis spore bullet(it is shot with Catalysis spore bullet when generating spore), this shot will not generate spore. The spore may change the appearance of hronshroom, but the appearance will not affect what spore it can generate.
  </p>

- Different Spores Generated in Different Status
  <img src="Images/sporeTable.png">
<p>
This table describes the resul spore generated in specific status when player shoots Catalysis spore bullets on mushrooms. The colour of the text indicates the colour of the spore.
</p>
- Potions
  <table border="1" >
  <thead>
    <tr>
      <th>Name</th>
      <th>Recipe</th>
      <th>Effect</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td>Healing Potion</td>
      <td>3 x spore of invershroom, 1 x spore of hornshroom</td>
      <td>heal 1 HP</td>
    </tr>
    <tr>
      <td>Poison Potion</td>
      <td>2 x hunter (cerebral - nourishment)</td>
      <td>Decrease the attack damage by half (for warrior, decrease 1),
          Duration : 5 mins</td>
    </tr>
    <tr>
      <td>St Quentin's Elixir</td>
      <td>1 x the fraudster’s negligence (cerebral - hypnosis), 3 x spore of warrior, 2 x router (invershroom - inverse)</td>
      <td>grants the strength to face human’s deepest fears</td>
    </tr>
    <tr>
      <td>Baylock's Elixir</td>
      <td>1 x the fraudster’s negligence (cerebral - hypnosis), 2 x anger (warrior- nourishment), 4 x spore of invershroom</td>
      <td>lull humans into unconsciousness and sap human’s intellect</td>
    </tr>
    <tr>
      <td>Freezing Potion</td>
      <td>1 x herbicide (ladybug- inverse)</td>
      <td>Mushroom would not move and attack during the duration,
      Duration : 3 mins</td>
    </tr>
    <tr>
      <td>Fear Potion</td>
      <td>2 x spore of warrior</td>
      <td>Make mushroom move away from you</td>
    </tr>
    <tr>
      <td>Taunt Potion</td>
      <td>1*Spore of Warrior Mushroom + 1*Heavy Metal</td>
      <td>Make mushrooms come to you</td>
    </tr>
    <tr>
      <td>Hunter Potion</td>
      <td>1*Hunter + 1*Wisdom + 1*Router</td>
      <td>Your bullets can track enemy</td>
    </tr>
    <tr>
      <td>Fear Potion</td>
      <td>1*Deserter + 1*Debris</td>
      <td>Cannot move when there is mushroom around</td>
    </tr>
  </tbody>
</table>
<p>The above table shows some potions and their recipes which player can craft in the game, including two key items</p>


- Physics
  - Gravity:
Potion thrown in parabola.
Mushrooms will grow in the room in random places.
The grown mushrooms will float vertically or horizontally depending on different levels to increase the difficulty for shooting.
  - Lighting: For hard levels, the lighting in the room sometimes trips to increase difficulty. From player perspective the world will be completely dark for a few seconds and back to normal, so they have to memorize objects when the light is available.

## Art and Audio
### Art
- Minimalistic design featuring 3D Nendoroid style characters and simple geometries
<p align="center">
  <img src="Images/corpse-party-screenshot.jpg" width=500/>
  <div align="center">Credit: <i>Corpse Party Blood Drive</i></div>
</p>

- Greyish colour scheme for environmental elements with game play elements pop-out with high saturated colours.
- Laboratory (level):
Possible art inspriation and design are shown below.
https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-laboratory-modular-interior-and-props-127564
https://assetstore.unity.com/packages/3d/environments/laboratory-complex-set-178318


### Audio
- **Sound Effects**:
  - **Potion Throwing and Interaction**: The sound of potions being thrown, shattering, or interacting with objects (like mushrooms).
  
    Suggestion: use only a few seconds (2-3 seconds) from the source to represent potion throwing.
    
    Source: https://www.soundsnap.com/designed_sound_of_sizzling_potion_with_rattling_glass-2-2
  - **Mushroom Reactions**: The mushrooms reacting to potions to grow or turn to different status.
    
    Suggestion: Organic, plant growing sounds.
    
    Source: https://www.soundsnap.com/efx_sd_organic_grow_03_wav
  - Find the notes in the room: A sounds like peeling off the sticky notes when the player finds some notes and interacts with the game.
    
    Source: https://www.soundsnap.com/sticker_remove_peel_price_tag_blastwavefx_23123
  - **Player Movement**: The sound of footsteps like the player is walking on dirt, interacting with the environment should be subtle, perhaps   with an echo to emphasize the isolation in the experimental space.
    
    Suggestion: Use footsteps on various surfaces.
    
    Source: https://www.soundsnap.com/footsteps_shoes_dirt_walk_1
- **Background Music**:
  - **Lab Background Music**: The lab noise act as the foundational background music for the game, which is align with the background story.
    
    Source: https://www.soundsnap.com/amb_coh_lab_with_steam_release_crussomfx_wav_tmp
- **Atmospheric Sounds**:
  - **TV white noise**: adding this TV white noise when the player walks to a certain area inside the room. The sounds may enhance the eerie  atmosphere if they appear suddenly when the player is exploring the room.
    
    Source: https://www.soundsnap.com/tv_white_noise
  - **Water dripping sound**: Add water dripping sound based on the lab background sound to generate an eerie atmosphere, which indicates the lab is abandoned and makes the player feel wierd.  
    
    Source: https://www.soundsnap.com/water_drop_splash_small_fizz_01
  - **Broadcast Messages**: When playing broadcast messages, consider using the following style of broadcast sounds as example when editing the audio broadcast message.
    
    Source: https://www.soundsnap.com/efx_int_emergency_radio_broadcast_02





## User Interface
### Main menu 
Buttons for new game, resume, level selection, settings and quit. Inside the settings tab, there are options for camera sensitivity, camera control inverse, controller type (keyboard and mouse, xbox controller, ps4/5 controller), sound level, brightness. In the level selection tab, only levels which are cleared previously are shown. 

<p align="center">
  <img src="Images/ui_main_menu.png" width=300>
  <div align="center"><i>Main Menu UI (Resume, New Game, Level Selection, Settings, Quit)</i></div>
</p>

<p align="center">
  <img src="Images/ui_main_menu_example.png" width=500>
  <div align="center"><i>Main Menu Example</i></div>
</p>


### Settings
<p align="center">
  <img src="Images/ui_settings_menu.png" width=300>
  <div align="center"><i>Settings Menu Icons (Resume/Back, Camera, Graphics, Controller, Sound)</i></div>
</p>

### Level Selection
Level selection menu imitates a media player as the action of ‘selecting level’ can also be viewed as selecting a video.
<p align="center">
  <img src="Images/ui_level_selection.png" width=300>
  <div align="center"><i>Level selection UI (Start, Left, Right, Info, Return to menu)</i></div>
</p>

<p align="center">
  <img src="Images/ui_level_selection_example.png" width=400>
  <div align="center"><i>Level selection Example</i></div>
</p>

### Pause Menu
To enhance the impression of the main character being monitored, the pause UI imitates the button layout of a recorder.
<p align="center">
  <img src="Images/ui_pause_menu.png" width=300>
  <div align="center"><i>Pause menu UI (Resume, Restart, Options, Return to main menu, Quit)</i></div>
</p>

<p align="center">
  <img src="Images/ui_pause_menu_example.png" width=400>
  <div align="center"><i>An example of pause menu. <br />Background credit: https://i.ytimg.com/vi/-9P7_qMxr5k/maxresdefault.jpg
</i></div>
</p>


### Game HUD
#### Interaction Hint
A red spinning mushroom near the interactable when player is near.

#### Current Objective
Mushroom Icons and collection goals under the window.

#### Current Projectile type
Defferent mushroom types are on the right side of character's arm, when switching types, the right side of character's body change to target type color.

<p align="center">
  <img src="Images/ui_sketch.png" width=400>
  <div align="center"><i>HUD with gameplay elements in the scene</i></div>
</p>

#### Potion Synthesis
Using a hybrid method to present potion synthesis UI: a chemical workbench inside the scene, when player interact with it, it will bring up a synthesis overlay menu.

<p align="center">
  <img src="Images/ui_potion_sketch.png" width=400>
  <div align="center"><i>Potion Synthesis UI</i>
  <br /><i>Left to Right: Slowing, Healing, Taunt, Drunk, Hunter, Feign, Fear, St Quentin's Elixir, Baylock's Elixir</i>
  </div>
</p>



## Technology and Tools
In developing our game, we will use a range of softwares to ensure an immersive experience. Below is a list of the key technologies and tools we will be using:
1. Unity (Version 2022.3.42f1)
Unity will be our primary game engine. It provides features for creating the targeted 2.5D games, including physics simulation, animation, and rendering. Unity’s Asset Store offers a wide variety of resources, such as character models and animations, which will be useful in our development process. Additionally, its IDE supports C#, which allows us to script complex game mechanics efficiently.
2. GitHub
We will use GitHub for version control and collaboration. It will allow us to manage our project's codebase, track changes, and collaborate as a team. GitHub ensures our project is well-organized and any changes can be easily reviewed and merged. It also serves as a backup for our project files, reducing the risk of data loss.
3. Blender (Version 3.5)
Blender will be our primary tool for 3D modeling. We plan to create custom models for key elements by ourselves instead of finding resources from the Unity Asset Store to make sure it is more relevant to our game’s environment, such as mushrooms and other decorations. Blender offers a wide range of tools for modeling, texturing, and rigging makes it a choice for creating the custom assets. Additionally, various tutorials are available that will assist us in overcoming any challenges we encounter.
4. Unity Asset Store
We will utilize assets from the Unity Asset Store, particularly for character animations, such as shooting poses, and for additional environmental elements like houses or rooms. The Unity Asset Store offers many resources that can save development time from building everythings our own and ensure the quality of our game. By using pre-made assets, we can focus our efforts on custom elements and gameplay mechanics. 
5. Audacity (Version 3.3.2)
Audacity will be used for recording and editing audio files. We will record broadcast messages, which will be a key narrative device in our game, and edit them to fit the eerie atmosphere, or integrated with other sound effects. Audacity is a free tool that provides features for recording, editing, and exporting audio files. It is suitable for creating audio content that will enhance the immersive experience of our game.
6. Visual Studio Code (Version 1.82)
Visual Studio Code will be our primary text editor for writing C# scripts used in Unity.
7. Trello
Trello will be used for project management and task tracking. Trello’s features for organizing tasks into boards, lists, and cards will help our team stay on track and manage our development process effectively.
8. Photoshop (Version 25.0)
Adobe Photoshop will be used for any 2D artwork required, such as textures for our 3D models or UI elements. 

### Team Communication 
Team Meetings:
Our team will meet at least once each week during the workshop time on Wednesday.
During each meeting, we will review the work completed individually, discuss current tasks, address any problems or technology blockers, and work together to resolve any conflicts or issues that arise.
Task Assignment Using Trello:
We will use Trello to manage and organize our tasks. Tasks will be listed according to their modularity, and each team member will be assigned to the tasks based on their interest and expertise.
 
### Timelines and Task Assignment
1. Player Mechanics & Core Gameplay (Person A)
Tasks:
Develop player movement, shooting mechanics, and interaction with objects (e.g., throwing potions at mushrooms).
Implement the basic potion functionality and different potion effects.
Collaborate with others to integrate mechanics with the storyline and puzzles.
Timeline: Weeks 7-9 (development), Week 10 (testing and refinement).
2. 3D Modeling & Environment Design (Person B)
Tasks:
Create 3D models for mushrooms, key items, key notes, and other simple environmental elements using Blender.
Design and implement the game environment within Unity, including the experimental space and any interactive elements.
Source additional assets from the Unity Asset Store and adapt them to the game’s style.
Timeline: Weeks 7-10 (modeling and environment setup), Week 11 (integration with gameplay).
3. Narrative & Puzzle Design (Person C)
Tasks:
Develop the game's storyline, including the narrative around the player’s identity and the experiment’s purpose.
Design puzzles that integrate with the gameplay, such as finding key items and deciphering notes on the wall.
Write and implement the in-game notes, drawings, and messages left by former colleagues.
Timeline: Weeks 7-8 (storyline and puzzle design), Weeks 9-12 (implementation and testing).
4. Audio Design & Integration (Person D)
Tasks:
Record and edit broadcast messages using Audacity.
Design and implement sound effects and background music that match the eerie theme of the game.
Integrate all audio elements into the game, ensuring they enhance the atmosphere and narrative.
Timeline: Weeks 7-9 (audio production), Week 10 (integration and testing).

<img src="Images/chart.png">

## Possible Challenges
### Technical Challenges:
Integration of 3D Models with Gameplay Mechanics: Ensuring that the 3D models, such as mushrooms and environmental elements, integrate with the gameplay mechanics could be challenging. There might be difficulties in matching animations, hitboxes, or physics behavior with the player’s interactions. To address this, we plan to prototype these interactions early in the development process. Regular testing and adjustments are necessary as new models and mechanics are introduced.
Audio and Atmospheric Consistency: Creating an immersive sound environment that aligns with the eerie theme can be technically demanding, especially when synchronizing broadcast messages and sound effects with in-game events. We plan to start working on audio design early and conduct regular playtests to ensure that the audio elements fix the atmosphere.
### Time Constraints:
Balancing Workloads and Timely Task Completion: With only eight weeks to complete the project and multiple team members working on different aspects, managing time effectively is important. Delays in one area could impact the overall timeline. To mitigate this, we will use Trello to closely monitor task progress and ensure that tasks are being completed on time. Frequent and effective meetings will also help us identify any blockers early and redistribute workloads if necessary.
Complexity of Puzzle Design and Testing: The puzzles in our game need to be interesting yet solvable to limit the total game experience in 10 minutes. However, designing, testing, and refining these puzzles could take longer than expected. To avoid falling behind, we plan to prototype the puzzles early, making adjustments as needed to ensure they fit well within the game’s flow.
### Communication Challenges:
Ensuring Consistent Team Communication: As our team members are working on different aspects of the game, communication and coordination will be key to ensuring that all elements come together smoothly. We will maintain clear and open communication channels, using group chat for instant messaging, Trello for task management and weekly meetings to discuss progress, issues, and plans.
### Prototyping and Testing:
Iterative Testing: Continuous prototyping and testing will be essential in identifying issues early, particularly in complex areas like player mechanics and puzzle integration. However, balancing the need for thorough testing with the tight development schedule may be challenging. To manage this, we will adopt an iterative approach, with each milestone serving as an opportunity to test and refine key elements of the game. 
### Asset and Resource Management:
Balance between Unity Asset Store and Custom Assets: While the Unity Asset Store provides resources, relying too heavily on external assets could lead to inconsistencies in visual or gameplay quality. Additionally, creating custom assets, such as models or audio files, might take longer than anticipated. To balance this, we plan to prototype with placeholder assets while custom models and audio are being developed, ensuring that delays in asset creation do not stall overall progress.


