Modified version to add more features and fixes. 
## Mod: Normal NPC

This is an NPC-focused utility mod for [**tModLoader**](https://store.steampowered.com/app/1281930/tModLoader/) on Steam.
> [!TIP]
> Originally created for personal use, this mod aims to:
> • Make the unlock timing for items sold by NPCs more logical and accurate.
> • Provide support and compatibility for other mods found on the tModLoader Workshop.

> **Currently under development...**

——————————————————————————————
### Download and Installation
- **Subscribe via the Steam Workshop page for automatic installation👉** [Normal NPC](https://steamcommunity.com/sharedfiles/filedetails/?id=3843599832)

- **Download manually here👉** [LaziestNPC.tmod (Mod file)](https://github.com/yitang1/LaziestNPC/releases)

<details>
<summary><b>📥【Manual Installation Instructions】(Must Read)</b></summary>

- **Prerequisite:** You must first install [Shop Extender](https://steamcommunity.com/sharedfiles/filedetails/?id=3012051615), a mod that adds page navigation to NPC shops. **
Alternatively, while Steam is running, press the Win + R keys, paste the following command, and hit Enter:
steam://openurl/https://steamcommunity.com/sharedfiles/filedetails/?id=3012051615

- **Installation Method ①**
Launch tModLoader via Steam.
On the main menu, navigate to "Workshop" -> "Manage Mods" (the screen where you view your installed mods).
At the bottom center, click "Open Mods Folder." Place the downloaded mod file into this folder.
Ensure you are using the folder located at `My Games\Terraria\tModLoader\Mods`—do not use the Steam Workshop directory.
Finally, remember to enable the mod within the "Manage Mods" menu.

- **Method ②**
Place the file directly into the `My Games\Terraria\tModLoader\Mods` folder, located within your computer's "Documents" (My Documents) directory.
(This is the same location as mentioned above.)

- **Method ③**
Press Win + R and enter `shell:Personal`.
Then, navigate through the folders: `My Games\Terraria\tModLoader\Mods`.
Place the downloaded mod file into this folder.

</details>
——————————————————————————————

### Core Objective of the Mod
Adds several NPC merchants who sell a wide variety of items, including both vanilla (base game) and modded content. ### Compatible Mods
<details>
<summary><b>⚙【Click to Expand】</b></summary>

- **Calamity Mod**
- **Catalyst Mod**
- **Fargo's Mutant Mod**
- **Fargo's Souls Mod**
- **Thorium Mod**
- **LuiAFK Reborn**
- **LuiAFK Reborn DLC**
- **AlchemistNPC Lite**
- **Homeward Journey**
- **……**

</details>
——————————————————————————————  

### 内容概述
> [!IMPORTANT]
> - **试炼官**：售卖原版和模组的Boss宝藏袋，以及Boss、敌怪和事件的召唤物品。
> - **酿灵师**：售卖原版和模组的各种药水和食物。
> - **星海商人**：售卖原版和模组的各种材料。
> - **机枢学者**：售卖原版和模组的各种物块、制作站和功能性家具。
> - **采花匠**：售卖原版和模组的动植物、渔获物品、宝匣和渔夫任务奖励。
> - **收藏家**：售卖原版和模组的矿物和配饰。 
> - 添加了原版和模组内大量物品的**合成配方**。
> - 添加了一些提高游戏体验的**新物品**。

——————————————————————————————  
### Mod设计原则
<details>
<summary><b>【点击展开】(非必看)</b></summary>
 <br>
 
**🗝️ 商品的解锁条件，遵循该物品在游戏流程中最早可正常获取或触发的时期。**  
<br>
<details>
<summary><b>📌【Mod设计原则：一些示例】</b></summary>

- **示例①**  
[血月](https://terraria.wiki.gg/zh/wiki/%E8%A1%80%E6%9C%88?variant=zh-hans#%E6%9D%A1%E4%BB%B6)事件的触发条件，理论上，在玩家击败任意Boss和事件前就能满足，  
因此，召唤血月事件的[物品](https://terraria.wiki.gg/zh/wiki/%E8%A1%80%E6%B3%AA?variant=zh-hans)会在初期“试炼官”到来后默认直接可购买。[哥布林战旗](https://terraria.wiki.gg/zh/wiki/%E5%93%A5%E5%B8%83%E6%9E%97%E5%86%9B%E9%98%9F#%E5%8F%AC%E5%94%A4)同理。  

- **示例②**  
假如同时加载了灾厄Mod，这个Mod设定月亮事件中的所有敌怪都会掉落四柱碎片，  
理论上，玩家在击败Boss拜月教邪教徒后触发的月亮事件期间，就算没有击败任何一个天界柱也能获得四柱碎片，  
因此，在加载灾厄Mod时，玩家在击败Boss拜月教邪教徒后，“星海商人”会直接售卖四柱碎片。  

- **示例③**  
原版前期的一些增益类[药水](https://terraria.wiki.gg/zh/wiki/%E5%A2%9E%E7%9B%8A%E8%8D%AF%E6%B0%B4?variant=zh-hans)（例如再生、光芒、夜猫子、危险感、怒气、暴怒、召唤、钓鱼、幸运药水等等），  
这些药水都可在游戏前期，通过各种生物群落的草药采集、渔获、敌怪掉落物来合成获得，  
理论上，在玩家击败任意Boss和事件前，花费大量时间精力就能收集到这些材料来制作药水，  
因此，在游戏初期“酿灵师”到来后，默认会直接售卖这些药水。

</details>
<br>
<details>
<summary><b>📋【Mod设计原则：一些补充】</b></summary>

- 如果一个物品能够被玩家制作合成出来，那此物品一般情况下，不会在商店中进行售卖。  
  例如“收藏家”会售卖合成创造之手的四个配饰，但永远不会售卖[创造之手](https://terraria.wiki.gg/zh/wiki/%E5%88%9B%E9%80%A0%E4%B9%8B%E6%89%8B#%E9%85%8D%E6%96%B9)本身。[十字章护盾](https://terraria.wiki.gg/zh/wiki/%E5%8D%81%E5%AD%97%E7%AB%A0%E6%8A%A4%E7%9B%BE#%E9%85%8D%E6%96%B9)同理。 

- 事件中击败某些敌怪才能获得的物品，只需要经历一下事件即可解锁，不需要完整等待事件结束，也不需要必须击杀事件中某些敌怪。  
  例如夜晚使用南瓜月勋章开启南瓜月事件后，无论你是正常打到白天，还是强制调整时间为白天，阴森木都会在商店中解锁。  

- 对于原版NPC和其他Mod的NPC售卖的商品，一般情况下，本模组内的NPC不会再重复售卖。  
  例如[非法枪械部件](https://terraria.wiki.gg/zh/wiki/%E9%9D%9E%E6%B3%95%E6%9E%AA%E6%A2%B0%E9%83%A8%E4%BB%B6)、[金尘](https://terraria.wiki.gg/zh/wiki/%E9%87%91%E5%B0%98)、[小瓶毒液](https://terraria.wiki.gg/zh/wiki/%E5%B0%8F%E7%93%B6%E6%AF%92%E6%B6%B2)、[向日葵](https://terraria.wiki.gg/zh/wiki/%E5%90%91%E6%97%A5%E8%91%B5)。

- 对于能从Boss宝藏袋里开出来的材料，一般情况下，“星海商人”不会再重复售卖。  
  例如“星海商人”不会售卖原版机械Boss的[力量之魂、视域之魂和恐惧之魂](https://terraria.wiki.gg/zh/wiki/%E5%AE%9D%E8%97%8F%E8%A2%8B?variant=zh-hans#The_Twins)，因为Boss宝藏袋在本模组中已经有NPC售卖了。  

</details>
<br>

> 注：以上所有设计原则并非一成不变固定到死。
</details>
<br>

有什么问题或Bug记得去👉[告诉我](https://space.bilibili.com/8452156)。
