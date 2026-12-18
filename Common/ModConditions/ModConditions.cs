using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using LaziestNPC.Common;
using LaziestNPC.Common.ModConditions;

namespace LaziestNPC.Common.ModBossess
{
    public class ModConditions : ModSystem
    {
        public override void Load()
        {
            AllModBossLists.RegisterAll();
        }

        public override void OnWorldLoad()
        {
            ModBosses.ResetAll();
        }

        public override void OnWorldUnload()
        {
            ModBosses.ResetAll();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            ModBosses.SaveData(tag);
        }

        public override void LoadWorldData(TagCompound tag)
        {
            ModBosses.LoadData(tag);
        }

        //同步自定义Boss击败状态：服务器发送，客户端接收。
        public override void NetSend(BinaryWriter writer)
        {
            ModBosses.NetSend(writer);
        }

        public override void NetReceive(BinaryReader reader)
        {
            ModBosses.NetReceive(reader);
        }
    }

    public class ModBossesNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            //GlobalNPC.OnKill只在单人模式或服务器执行。
            //只有首次更新Boss状态时才需要向客户端广播世界数据。
            if (ModBosses.IsKilled(npc) && Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }
    }
}
