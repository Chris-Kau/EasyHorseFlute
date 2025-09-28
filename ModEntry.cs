using GenericModConfigMenu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using System;
using System.Xml.Linq;
using SObject = StardewValley.Object;

namespace EasyHorseFlute
{
    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {
        private ModConfig Config;
        private const string horseFluteId = $"{ItemRegistry.type_object}911";
        private readonly Lazy<SObject> HorseFlute = new(() => ItemRegistry.Create<SObject>(horseFluteId));
        /*********
        ** Public methods
        *********/
        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            this.Config = this.Helper.ReadConfig<ModConfig>();
            helper.Events.Input.ButtonsChanged += this.OnButtonsChanged;
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        }


        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            // get Generic Mod Config Menu's API (if it's installed)
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
                return;

            // register mod
            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );
            configMenu.AddKeybindList(
                mod: this.ModManifest,
                getValue: () => this.Config.HorseFluteKeybind,
                setValue: value => this.Config.HorseFluteKeybind = value,
                name: () => "Keybind (click to change):\n"
            );
        }
        private void OnButtonsChanged(object? sender, ButtonsChangedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;
            Farmer player = Game1.player;
            if(this.Config.HorseFluteKeybind.JustPressed())
            {
                if (this.hasHorseFlute(player) && Context.IsPlayerFree){
                    HorseFlute.Value.performUseAction(player.currentLocation);
                }
            }
        }

        private bool hasHorseFlute(Farmer player)
        {
            foreach (Item i in player.Items)
            {
                if (i?.QualifiedItemId == horseFluteId)
                   return true;
            }
            return false;
        }
    }
}