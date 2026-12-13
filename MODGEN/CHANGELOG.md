### CHANGELOG

## 1.2.2

* Reworked option to hide hint mark in other build menus than the vanilla hammer:
  * Added config option to use new inclusion list or existing exclusion list where the hint mark will be shown (default = InclusionList)
  * Added config option to exclude individual piece names from having the hint mark (from both vanilla and other mods)
  * New options are preloaded with default values to match the vanilla behaviour. No need to change anything unless you wanna add more menus from other mods
* Fixed bug with mod enabled option disabled and build ui hints not disappearing

## 1.2.1

* Added option to hide hint mark in other build menus than the vanilla hammer if wanted. 
  * By default, it hides the hint mark in Hoe, Cultivator and Feaster build menus (they don't count for The Carpenter achievement)
  * If using other mod hammers you will see the hint mark, but you can add their related build menu names here if you want to hide it 

## 1.2.0

Hammer update!

* The hammer menu will show you the hint mark on pieces you haven't placed yet 
  * Any piece placed for first time, the hint mark will disappear for that piece
  * Compatible with other mods that add more pieces, categories and tabs to the hammer menu
  * A new hint button is added to show/hide the hint mark in the hammer menu, configurable in the .cfg file
  * Pieces already marked in the achievement "The Carpenter" are automatically considered as ever placed

Others:
* Added options to show/hide and move the "hidden elements" in the .cfg file

## 1.1.0

Vendors update!

Added:
* A new hint button is available at vendors to see which items have not been acquired by the player yet
* A new field is available at vendors window showing how many items they have hidden to the player at that moment

Changed:
* Reworked config names and sections (delete .cfg and recreate if any trouble)

Fixed:
* Hint buttons position and size can be changed in-game from config file now
* Some descriptions in the config file

## 1.0.6

* Reworked "Show Exclamation" option into "Hint Mode" to be able to choose a new "Always" mode where the hint is always shown and the hint button is hidden (default = On)
* Workstation hint button and hint character of uncrafted recipes are now always both hidden at only-upgrade workstations, like the new Forge of Potential

## 1.0.5

* Recompiled for compatibility with 1.0

## 1.0.4

* Little adjustment of the gamepad hint position of the button to avoid hiding other hints

## 1.0.3

* Added support for controllers
* Couple of configuration entry names

## 1.0.2

* Added option to repair all items at once in one click at workstations.
* Exclamation button active by default now.

## 1.0.1

* Added tiny button with exclamation in the top left side of the crafting tab to enable/disable the !-mark at your choice. Position/size can be adjusted in .cfg file.
* Added option to change "!" for any other character in the .cfg file ("!" by default).

## 1.0.0

Initial version