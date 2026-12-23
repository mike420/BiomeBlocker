![](https://i.ibb.co/Kpjt8hNw/magicmikemods.png)


# 🛡️ Biome Blocker

Puts a glowing force field around every biome you haven't unlocked yet. You can walk along it, but not through it, until the right boss is dead.

It works with **BiomeLock**, which then decides which biomes are sealed, and just as well without it.

<br>

## 🔥 Features:

  * **A real wall**: it stops you, the mount you ride and the ship you steer. Portals into a sealed biome won't take you.
  * **Force field**: blue hexagons that scroll upwards and fade in as you get close. Color, brightness, speed, height and distance are up to you.
  * **Hits show**: the wall ripples and bends the view where a player, tame, creature or ship hits it.
  * **On the map**: sealed biomes are marked on the map and the minimap, only where you have explored.
  * **Sounds**: the zap of a ward when it stops you, and an electric hum when you are near.
  * **Never stuck**: if you end up inside a sealed biome, the barrier moves you to the nearest open ground.
  * **Deep water stays open**: sail past a sealed biome, but don't try to land.
  * **Per player**: each player sees and feels the barrier for their own progress.

<br>

## 🔒 With BiomeLock:

Install [BiomeLock](https://thunderstore.io/c/valheim/p/Radamanto/BiomeLock/) next to this mod and its settings decide everything: its list of blocked biomes, its private keys and its admin bypass.

  * **No wall? You are probably an admin.** BiomeLock's **AdminBypass** is on by default, and the host of a game (single player too) counts as an admin. Turn it off in BiomeLock's settings to get the barrier yourself.
  * BiomeLock's penalties for being in a locked biome still work, but the barrier keeps you from getting there.

<br>

## 🗝️ Without BiomeLock:

| Biome | Opens after |
| --- | --- |
| Black Forest | Eikthyr |
| Swamp | The Elder |
| Mountain | Bonemass |
| Plains | Moder |
| Mistlands | Yagluth |
| Ashlands | The Queen |
| Deep North | Fader |

<br>

## ⚙️ Configuration:

Press **F7** for the Mod Settings panel, or edit `BepInEx/config/MagicMike.BiomeBlocker.cfg`. Settings marked 🌐 are set by the server.

  * **General Settings**:
    * 🌐 **Enable Plugin** (on).
    * 🌐 **Deep Water Stays Open** (on): deep water next to a sealed biome is never sealed. The Ocean itself is only sealed if you add it to BiomeLock's list.
  * **Rules Without BiomeLock**:
    * 🌐 **Unlock Mode** (Either): **World**, a boss killed in this world opens the biome for everyone. **Personal**, your character must have been there. **Either**, one of the two is enough.
    * 🌐 **Biomes Ahead** (0): how many biomes past your progress stay open, up to 3.
    * 🌐 **Admin Bypass** (off): admins and the host walk through.
  * **Wall**:
    * **Show Wall** (on): off, it still stops you.
    * **View Distance** (24): how close you have to be before it shows, in metres.
    * **Height** (14): how high it is drawn. It stops you at any height.
    * **Color**, **Brightness** (0.5).
    * **Scroll Speed** (0.5): how fast the hexagons move up, in metres per second. 0 keeps them still.
    * **Hit Distortion** (1): how strongly the wall ripples where something hits it. 0 turns it off.
  * **Map**:
    * **Show On Map**, **Show On Minimap** (on).
    * 🌐 **Show Unexplored** (off): also marks what you haven't explored.
    * **Sealed Color**, **Barrier Color**.
  * **Messages**:
    * **Show Messages** (on): says which boss to defeat.
  * **Sounds**:
    * **Hit Sound** (Ward): Ward, Shield or Off.
    * **Hum** (on), **Hum Volume** (20).

<br>

## 📌 Good to know:

  * Everyone on the server needs the mod, and so does the server.
  * It doesn't run together with BiomeBarrier, which does the same job.
  * On a ship, the barrier goes by whoever steers it. A captain who has unlocked a biome can take you there, but you are moved out when you leave the ship.
  * Dungeons are never sealed inside.

<br>

## 🌍 Translations:

English, Chinese, French, German, Korean, Polish, Portuguese (Brazilian), Russian, Spanish and Turkish. The mod follows the game's language. The files are in `BepInEx/config/BiomeBlocker/Translations`, and changes to them show without a restart.

<br>

## 🙏 Credits:

  * Based on the idea of **BiomeBarrier** 1.0.0 by **YouDied**, with new code.
  * **BiomeLock** and its API by **Radamanto**.
  * The force field is made from **Mobile Force Field** by **Isle of Assets**.

<br>

## 💥 Mods Created by Magic Mike:

<table>
<tbody>
  <tr>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/AuroraBorealis"><img src="https://i.ibb.co/BHyB6rmd/Aurora-Borealis.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/BetterBuildMenu"><img src="https://i.ibb.co/wrK5b79f/better-build-menu.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/BetterEquipSlots"><img src="https://i.ibb.co/qY4gnPLt/bes.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/ChestPreview"><img src="https://i.ibb.co/tMx9wHw3/chest-preview.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/ChristmasCheer"><img src="https://i.ibb.co/Kxnccgkk/Christmas-Cheer.png" width="150" height="150"></a></td>
  </tr>
  <tr>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/CorewoodAdditions"><img src="https://i.ibb.co/tPzPjK0Z/cwa.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/CoreWoodExtras"><img src="https://i.ibb.co/mFgjVbTB/corewood-extras.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/CorewoodFortified"><img src="https://i.ibb.co/tpRJVS1Z/corewood-fortified.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/CraftyCrafter"><img src="https://i.ibb.co/cHMDXGy/crafty-crafter.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/DestroyIt"><img src="https://i.ibb.co/tw2Frtc4/Destroy-It.png" width="150" height="150"></a></td>
  </tr>
  <tr>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/ExtraInventorySlots"><img src="https://i.ibb.co/HfX606jM/eis.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/FalconHunter"><img src="https://i.ibb.co/yFhQTRzj/Falcon-Hunter.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/LazyGit"><img src="https://i.ibb.co/RTFsdKMt/lazy-git.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/MyDirtyHoe"><img src="https://i.ibb.co/mCcQ7k0f/my-dirty-hoe.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/PickThatUp"><img src="https://i.ibb.co/sdqnNV9q/pickthatup.png" width="150" height="150"></a></td>
  </tr>
  <tr>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/ValheimSkies"><img src="https://i.ibb.co/TB8Gj6s4/Valheim-Skies.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/VanityWardrobe"><img src="https://i.ibb.co/xtgd6T6X/Vanity-Wardrobe.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/VillagePlebs"><img src="https://i.ibb.co/FkkY6R8r/village-plebs.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/WeedheimReloaded"><img src="https://i.ibb.co/v4Zn4vXj/Weedheim-2-0.png" width="150" height="150"></a></td>
    <td><a href="https://valheim.hexium.gg/mods/MagicMike/YabbaDabbaDoo"><img src="https://i.ibb.co/QvyzR7M0/yabba-doo.png" width="150" height="150"></a></td>
  </tr>
</tbody>
</table>

<br>
<br>

  
## 💬 Comments/Suggestions/Help: <a href="https://discord.gg/mnr36G6J4x">![](https://i.ibb.co/b524Sq2d/Discord-Button.png)</a>

<br>
<br>
