using BepInEx.Configuration;
using BepInEx;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CraftMeOnce
{
    internal class ConfigurationFile
    {
        public enum Toggle {
            Off,
            On
        }

        public enum HintMode
        {
            Off,
            On,
            Always
        }

        public enum HammerMenuMode
        {
            InclusionList, ExclusionList
        }
        
        public static ConfigEntry<Toggle> modEnabled;
        public static ConfigEntry<Toggle> debug;
        public static ConfigEntry<HintMode> hintMode;
        public static ConfigEntry<HintMode> vendorHintMode;
        public static ConfigEntry<HintMode> hammerHintMode;

        public static ConfigEntry<KeyCode> btnGamepadKey;
        public static ConfigEntry<Vector2> btnPosition;
        public static ConfigEntry<Vector2> btnSize;
        public static ConfigEntry<string> characterForNotCraftedItems;
        public static ConfigEntry<Toggle> repairAll;
        public static ConfigEntry<string> repairAllItemsText;
        
        public static ConfigEntry<KeyCode> vendorBtnGamepadKey;
        public static ConfigEntry<Vector2> vendorBtnPosition;
        public static ConfigEntry<Vector2> vendorBtnSize;
        public static ConfigEntry<string> vendorCharacterForNotObtainedItems;
        public static ConfigEntry<Toggle> vendorHiddenElements;
        public static ConfigEntry<string> vendorHiddenElementsText;
        public static ConfigEntry<Vector2> vendorHiddenElementsPosition;
        
        public static ConfigEntry<KeyCode> hammerBtnGamepadKey;
        public static ConfigEntry<Vector2> hammerBtnPosition;
        public static ConfigEntry<Vector2> hammerBtnSize;
        public static ConfigEntry<string> hammerCharacterForNotObtainedItems;
        public static ConfigEntry<string> hammerExclusions;
        public static ConfigEntry<string> hammerInclusions;
        public static ConfigEntry<HammerMenuMode> hammerMenuMode;
        public static ConfigEntry<string> hammerPieceNamesExcluded;
        
        public static ConfigFile configFile;
        private static readonly string ConfigFileName = CraftMeOnce.GUID + ".cfg";
        private static readonly string ConfigFileFullPath = Paths.ConfigPath + Path.DirectorySeparatorChar + ConfigFileName;

        internal static void LoadConfig(BaseUnityPlugin plugin)
        {
            {
                configFile = plugin.Config;

                modEnabled = configFile.Bind("1 - General", "Mod Enabled", Toggle.On, "Enabling/Disabling this mod (default = On)");
                debug = configFile.Bind("1 - General", "Debug Mode", Toggle.Off, "Enabling/Disabling the debugging in the console (default = Off)");
                hintMode = configFile.Bind("1 - General", "Hint Mode - Workstations", HintMode.On, "Turn on/off the hint mark in the recipe names or show it always without the toggle button (default = On)");
                vendorHintMode = configFile.Bind("1 - General", "Hint Mode - Vendors", HintMode.On, "Turn on/off the hint mark in the trader item names or show it always without the toggle button (default = On)");
                hammerHintMode = configFile.Bind("1 - General", "Hint Mode - Hammer Menu", HintMode.On, "Turn on/off the hint mark in the hammer menu or show it always without the toggle button (default = On)");

                btnGamepadKey = configFile.Bind("2 - Config Workstations", "Button Gamepad Key", KeyCode.JoystickButton0, "Gamepad key to link the button (default: JoystickButton0 - A");
                btnPosition = configFile.Bind("2 - Config Workstations", "Button Position", new Vector2(-268, 566), "Left corner position for the hint button (default: x=-268, y=566)");
                btnSize = configFile.Bind("2 - Config Workstations", "Button Size", new Vector2(29, 29), "Width/Height of the hint button (default: x=29, y=29)");
                characterForNotCraftedItems = configFile.Bind("2 - Config Workstations", "Character for Not Crafted Items", "!", "Character to show the item has never been crafted (default = '!')");
                repairAll = configFile.Bind("2 - Config Workstations", "Repair All", Toggle.On, "Enable/disable repairing all items in one click (default = true)");
                repairAllItemsText = configFile.Bind("2 - Config Workstations", "Repair All Text", "Repair all items", "Repair all text for repair button tooltip");
                
                vendorBtnGamepadKey = configFile.Bind("3 - Config Vendors", "Button Gamepad Key", KeyCode.JoystickButton0, "Gamepad key to link the button (default: JoystickButton0 - A");
                vendorBtnPosition = configFile.Bind("3 - Config Vendors", "Button Position", new Vector2(-90, 573), "Left corner position for the hint button (default: x=-90, y=573)");
                vendorBtnSize = configFile.Bind("3 - Config Vendors", "Button Size", new Vector2(29, 29), "Width/Height of the hint button (default: x=29, y=29)");
                vendorCharacterForNotObtainedItems = configFile.Bind("3 - Config Vendors", "Character for Not Obtained Items", "!", "Character to show the item has never been obtained (default = '!')");
                vendorHiddenElements = configFile.Bind("3 - Config Vendors", "Hidden elements text", Toggle.On, "Enabling/Disabling the debugging in the console (default = Off)");
                vendorHiddenElementsText = configFile.Bind("3 - Config Vendors", "Hidden elements translate text", "Hidden\nelements", "Translation for hidden elements count text in the vendor window");
                vendorHiddenElementsPosition = configFile.Bind("3 - Config Vendors", "Hidden elements Position", new Vector2(80, -265), "Left corner position for the hint button (default: x=-90, y=573)");

                hammerBtnGamepadKey = configFile.Bind("4 - Config Hammer Menu", "Button Gamepad Key", KeyCode.JoystickButton0, "Gamepad key to link the button (default: JoystickButton0 - A");
                hammerBtnPosition = configFile.Bind("4 - Config Hammer Menu", "Button Position", new Vector2(-519, 730), "Left corner position for the hint button (default: x=-90, y=573)");
                hammerBtnSize = configFile.Bind("4 - Config Hammer Menu", "Button Size", new Vector2(32, 32), "Width/Height of the hint button (default: x=29, y=29)");
                hammerCharacterForNotObtainedItems = configFile.Bind("4 - Config Hammer Menu", "Character for Not Obtained Items", "!", "Character to show the item has never been placed (default = '!')");
                hammerExclusions = configFile.Bind("4 - Config Hammer Menu", "Excluded menus", "_HoePieceTable,_CultivatorPieceTable,_FeasterPieceTable", "Comma-separated list of exclusions to not show hint mark in build menus");
                hammerInclusions = configFile.Bind("4 - Config Hammer Menu", "Included menus", "_HammerPieceTable", "Comma-separated list of inclusions to show hint mark in build menus");
                hammerMenuMode = configFile.Bind("4 - Config Hammer Menu", "Menu Mode", HammerMenuMode.InclusionList, "Choose which list to use to include/exclude the hint mark in the build menus (default = InclusionList)");
                hammerPieceNamesExcluded = configFile.Bind("4 - Config Hammer Menu", "Pieces names excluded from hint", "_IH_Tool_Pipette,_IH_Tool_Building pipette,_IH_Tool_Area pipette", "Comma-separated list of piece names which will not have the hint mark regardless the menu mode");

                SetupWatcher();
            }
        }

        private static void SetupWatcher()
        {
            FileSystemWatcher watcher = new FileSystemWatcher(Paths.ConfigPath, ConfigFileName);
            watcher.Changed += ReadConfigValues;
            watcher.Created += ReadConfigValues;
            watcher.Renamed += ReadConfigValues;
            watcher.IncludeSubdirectories = true;
            watcher.SynchronizingObject = ThreadingHelper.SynchronizingObject;
            watcher.EnableRaisingEvents = true;
        }

        private static void ReadConfigValues(object sender, FileSystemEventArgs e)
        {
            if (!File.Exists(ConfigFileFullPath)) return;
            try
            {
                Logger.Log("Attempting to reload configuration...");
                configFile.Reload();
                SettingsChanged(null, null);
            }
            catch
            {
                Logger.LogError($"There was an issue loading {ConfigFileName}");
            }
        }

        private static void SettingsChanged(object sender, EventArgs e)
        {
            //Reload mod stuff while game is active
            if (HintButtonPatch.hintButton != null)
            {
                HintButtonPatch.updateHintButton(InventoryGui.instance);
            }
            if (InventoryGui.IsVisible())
            {
                //Reload
                GameManager.CallPrivateMethod(InventoryGui.instance, "SetupCrafting");
            }

            if (StoreGuiShowPatch.vendorHintButton != null)
            {
                StoreGuiShowPatch.updateVendorHintButton();
            }

            if (StoreGuiShowPatch.hiddenItemsGO != null)
            {
                StoreGuiShowPatch.hiddenItemsGO.GetComponent<RectTransform>().anchoredPosition = vendorHiddenElementsPosition.Value;
                StoreGuiShowPatch.hiddenItemsGO.SetActive(vendorHiddenElements.Value == Toggle.On);
            }
            if (StoreGui.IsVisible())
            {
                //Reload
                GameManager.CallPrivateMethod(StoreGui.instance, "FillList");
            }

            if (BuildUiPieceButtonPatch.hammerHintButton != null)
            {
                BuildUiPieceButtonPatch.updateHammerHintButton();
            }
            
            if (Hud.InBuildUi())
            {
                //Reload
                List<BuildUiPieceButton> currents = (List<BuildUiPieceButton>) GameManager.GetPrivateValue(Hud.instance.m_buildUi, "m_pieceButtons");
                foreach (BuildUiPieceButton pieceButton in currents)
                {
                    BuildUiPieceButtonPatch.Postfix(pieceButton, pieceButton.Piece, Hud.instance.m_buildUi);
                }
            }
        }
    }
}
