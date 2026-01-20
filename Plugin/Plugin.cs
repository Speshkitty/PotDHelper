using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Plugin;
using PotDHelper.EventHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace PotDHelper
{
    public sealed class Plugin : IDalamudPlugin
    {
        public string Name => "Deep Dungeon Helper";
        private static ushort[] Areas = new ushort[]
        {
            1099, 1100, 1101, 1102, 1103, 1104, 1105, 1106, 1107, 1108, // Orthos
            770, 771, 772, 773, 774, 775, 782, 783, 784, 785, //HoH
            561,562,563,564,565,593,594,595,596,597,598,599,600,601,602,603,604,605,606,607 //PotD
        };

        private Commands CommandHandler;

        private Thread? workerThread;
        private bool workerThreadRunning = true;

        public Plugin(DalamudPluginInterface pluginInterface)
        {
            pluginInterface.Create<Service>();

            Service.Configuration = Service.PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
            Service.Configuration.Initialize(Service.PluginInterface, this);

            CommandHandler = new Commands(this);

            Service.PluginInterface.UiBuilder.Draw += GUI.DrawWindow;

            Service.Chat.ChatMessage += ChatHandler.ChatMessage;

            Service.ClientState.TerritoryChanged += ClientStateHandler.TerritoryChanged;

            StartWorkerThread();
        }

        public void Dispose()
        {
            workerThreadRunning = false;
            CommandHandler.Dispose();

            Service.PluginInterface.UiBuilder.Draw -= GUI.DrawWindow;
            Service.Chat.ChatMessage -= ChatHandler.ChatMessage;
            Service.ClientState.TerritoryChanged -= ClientStateHandler.TerritoryChanged;

            //Service.Framework.Update -= FrameworkHandler.Update;
        }

        internal static bool IsValidArea(ushort areaId) => Areas.Contains(areaId);

        private void StartWorkerThread()
        {
            workerThread = new Thread(new ThreadStart(ObjectTableChecker));
            workerThread.Start();
        }

        internal static List<Vector3> SilverChests = new();
        internal static List<Vector3> ProcessedHidden = new();



        private void ObjectTableChecker()
        {
            Thread.Sleep(1000);
            while (workerThreadRunning)
            {
                Thread.Sleep(1000);
                for (int j = 0; j < Service.ObjectTable.Length; j++)
                {
                    if (!workerThreadRunning) break;
                    GameObject? o = Service.ObjectTable[j];
                    if (o == null) continue;
                    if(ProcessedHidden.Contains(o!.Position)) continue;
                    if (o is BattleNpc bnpc)
                    {
                        if (bnpc.NameId == 5042 || bnpc.NameId == 7395)
                        {
                            if (bnpc.Position.Equals(Vector3.Zero) || SilverChests.Any(chest => Vector3.Distance(bnpc.Position, chest) < 1))
                            {
                                //Skip these - still hidden, or are where a silver chest was
                            }
                            else
                            {
                                //Add a marker here
                                ProcessedHidden.Add(bnpc.Position);
                                Task.Run(new Action(() => {
                                    Database.AddLocationToZone(Service.ClientState.TerritoryType, new LootLocation(bnpc.Position, 1, 0));
                                }));
                                
                            }
                        }
                        //5042 - PotD Trap ID
                        //7395 - HoH Trap
                    }

                    if (o is EventObj eo)
                    {
                        
                        if (eo.DataId == Findables.SILVER_CHEST) //Silver chests - needed for special trap handling
                        {
                            SilverChests.Add(eo.Position);
                        }
                        
                        if (Findables.IsFindable(eo.DataId))
                        {
                            ProcessedHidden.Add(eo.Position);
                            if (Findables.IsHoardTreasure(eo.DataId))
                            {
                                Task.Run(new Action(() => { Database.AddLocationToZone(Service.ClientState.TerritoryType, new LootLocation(eo.Position, 0, 1));
                                    }));
                                Thread.Sleep(500);
                            }
                            else
                            {
                                Task.Run(new Action(() => { Database.AddLocationToZone(Service.ClientState.TerritoryType, new LootLocation(eo.Position, 1, 0)); }));
                                Thread.Sleep(500);
                            }
                        }
                    }
                }
            }
        }
    }
}
