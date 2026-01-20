using Dalamud.Game.ClientState.Objects.Types;
using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace PotDHelper
{
    class GUI
    {
        static int dotDistance = 1500;
        static float dotSize = 5F;
        static float borderSize = 6F;
        static int dotSegments = 9;
        static float HalfCircleStart = MathF.PI / 2 - MathF.PI;
        static float HalfCircleMid = MathF.PI / 2;
        static float HalfCircleEnd = MathF.PI + MathF.PI / 2;
        static Vector2 dotCenter;
        internal static void DrawWindow()
        {

            if (Service.ClientState.LocalPlayer is null) return;

            if (!Database.RetrievedData.ContainsKey(Service.ClientState.TerritoryType))
                return;

            ImGui.Begin("Ring",
            ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoTitleBar |
            ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoBackground);
            ImGui.SetWindowSize(ImGui.GetIO().DisplaySize);

            var pointList = Database.GetDataForZone(Service.ClientState.TerritoryType).Result;
            foreach (LootLocation i in pointList)
            {
                if (Vector3.DistanceSquared(Service.ClientState.LocalPlayer.Position, i.GetVector3()) > dotDistance)
                {
                    continue;
                }

                if (!Service.GameGui.WorldToScreen(i.GetVector3(), out var pos)) continue;

                ImGui.SetWindowSize(ImGui.GetIO().DisplaySize);
                dotCenter = new Vector2(pos.X, pos.Y);
                if (i.TrapFoundHere && i.TreasureFoundHere)
                {
                    ImGui.GetWindowDrawList().PathArcTo(dotCenter, dotSize, HalfCircleStart, HalfCircleMid, dotSegments);
                    ImGui.GetWindowDrawList().PathFillConvex(Color.GREEN);
                    ImGui.GetWindowDrawList().PathArcTo(dotCenter, dotSize, HalfCircleMid, HalfCircleEnd, dotSegments);
                    ImGui.GetWindowDrawList().PathFillConvex(Color.RED);
                }
                else if (!i.TrapFoundHere && i.TreasureFoundHere)
                {
                    ImGui.GetWindowDrawList().AddCircleFilled(dotCenter, dotSize, Color.GREEN, dotSegments);
                }
                else if (i.TrapFoundHere && !i.TreasureFoundHere)
                {
                    ImGui.GetWindowDrawList().AddCircleFilled(dotCenter, dotSize, Color.RED, dotSegments);
                }
                ImGui.GetWindowDrawList().AddCircle(dotCenter, borderSize, Color.BLACK, dotSegments);
            }
            
            ImGui.End();
        }
    }
}
