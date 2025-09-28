using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public sealed class ModConfig
{
    public KeybindList HorseFluteKeybind { get; set; }

    public ModConfig()
    {
        this.HorseFluteKeybind = KeybindList.Parse("LeftControl + G");
    }
}
