using System.Collections.Generic;
namespace Adventure.CombatLab
{
    public static partial class SpellBook
    {
        static readonly HashSet<string> Concentration=new HashSet<string>{
            "dancing-lights",
            "guidance",
            "resistance",
            "true-strike",
            "bane",
            "bless",
            "detect-evil-and-good",
            "detect-magic",
            "detect-poison-and-disease",
            "divine-favor",
            "entangle",
            "expeditious-retreat",
            "faerie-fire",
            "fog-cloud",
            "heroism",
            "hideous-laughter",
            "hunters-mark",
            "protection-from-evil-and-good",
            "shield-of-faith",
            "silent-image",
            "alter-self",
            "barkskin",
            "blur",
            "branding-smite",
            "calm-emotions",
            "darkness",
            "detect-thoughts",
            "enhance-ability",
            "enlarge-reduce",
            "flame-blade",
            "flaming-sphere",
            "gust-of-wind",
            "heat-metal",
            "hold-person",
            "invisibility",
            "levitate",
            "locate-object",
            "magic-weapon",
            "moonbeam",
            "pass-without-trace",
            "ray-of-enfeeblement",
            "silence",
            "spider-climb",
            "spike-growth",
            "suggestion",
            "web",
            "beacon-of-hope",
            "bestow-curse",
            "call-lightning",
            "clairvoyance",
            "conjure-animals",
            "fear",
            "fly",
            "gaseous-form",
            "haste",
            "hypnotic-pattern",
            "major-image",
            "protection-from-energy",
            "sleet-storm",
            "slow",
            "spirit-guardians",
            "stinking-cloud",
            "vampiric-touch",
            "wind-wall",
            "arcane-eye",
            "banishment",
            "black-tentacles",
            "compulsion",
            "confusion",
            "conjure-minor-elementals",
            "conjure-woodland-beings",
            "control-water",
            "dominate-beast",
            "giant-insect",
            "greater-invisibility",
            "locate-creature",
            "phantasmal-killer",
            "polymorph",
            "resilient-sphere",
            "stoneskin",
            "wall-of-fire",
            "animate-objects",
            "antilife-shell",
            "arcane-hand",
            "cloudkill",
            "conjure-elemental",
            "dispel-evil-and-good",
            "dominate-person",
            "hold-monster",
            "insect-plague",
            "mislead",
            "modify-memory",
            "scrying",
            "telekinesis",
            "tree-stride",
            "wall-of-force",
            "wall-of-stone",
            "blade-barrier",
            "conjure-fey",
            "eyebite",
            "find-the-path",
            "flesh-to-stone",
            "globe-of-invulnerability",
            "irresistible-dance",
            "move-earth",
            "sunbeam",
            "wall-of-ice",
            "wall-of-thorns",
            "arcane-sword",
            "conjure-celestial",
            "delayed-blast-fireball",
            "project-image",
            "reverse-gravity",
            "animal-shapes",
            "antimagic-field",
            "control-weather",
            "dominate-monster",
            "earthquake",
            "holy-aura",
            "incendiary-cloud",
            "maze",
            "gate",
            "shapechange",
            "storm-of-vengeance",
            "true-polymorph",
            "weird"
        };
        static void AddSupport()
        {
            Add("resistance",0,"Resistance","ward","ally",5,0,"auto","0","save-d4",10,"");
            Add("shillelagh",0,"Shillelagh","buff","self",0,0,"auto","0","club",10,"");
            Add("spare-the-dying",0,"Spare the Dying","heal","fallen",5,0,"auto","0","stable",0,"Marks a downed ally stable, without restoring HP.");
            Add("true-strike",0,"True Strike","buff","enemy",30,0,"auto","0","aim",1,"Grants advantage against the chosen foe on the next attack.");
            Add("bless",1,"Bless","buff","allies",30,0,"auto","0","bless",10,"");
            Add("divine-favor",1,"Divine Favor","buff","self",0,0,"auto","0","divine",10,"");
            Add("expeditious-retreat",1,"Expeditious Retreat","buff","self",0,0,"auto","0","dash",10,"Automatic bonus dash.");
            Add("false-life",1,"False Life","ward","self",0,0,"auto","1d4+4","temporary",600,"");
            Add("feather-fall",1,"Feather Fall","ward","allies",60,0,"auto","0","feather",10,"Precast protection against forced movement in the flat arena.");
            Add("goodberry",1,"Goodberry","heal","ally",5,0,"auto","1","heal",0,"Feed one berry. Inventory is not tracked.");
            Add("healing-word",1,"Healing Word","heal","ally",60,0,"auto","1d4+3","heal",0,"");
            Add("heroism",1,"Heroism","ward","ally",5,0,"auto","0","hero",10,"");
            Add("hunters-mark",1,"Hunter's Mark","debuff","enemy",90,0,"auto","0","mark",600,"");
            Add("jump",1,"Jump","buff","ally",5,0,"auto","0","jump",10,"Allows traversal of difficult terrain. No elevation on the board.");
            Add("longstrider",1,"Longstrider","buff","ally",5,0,"auto","0","speed",600,"");
            Add("mage-armor",1,"Mage Armor","ward","ally",5,0,"auto","0","armor",600,"");
            Add("protection-from-evil-and-good",1,"Protection from Evil and Good","ward","ally",5,0,"auto","0","protection",10,"Treats all test enemies as eligible.");
            Add("sanctuary",1,"Sanctuary","ward","ally",30,0,"auto","0","sanctuary",10,"");
            Add("shield",1,"Shield","ward","self",0,0,"auto","0","shield",1,"Precast for one turn instead of a reaction.");
            Add("shield-of-faith",1,"Shield of Faith","ward","ally",60,0,"auto","0","faith",10,"");
            Add("aid",2,"Aid","buff","allies",30,0,"auto","0","aid",600,"");
            Add("alter-self",2,"Alter Self","buff","self",0,0,"auto","0","claws",600,"Natural weapon form.");
            Add("barkskin",2,"Barkskin","ward","ally",5,0,"auto","0","bark",600,"");
            Add("blur",2,"Blur","illusion","self",0,0,"auto","0","blur",10,"");
            Add("branding-smite",2,"Branding Smite","buff","self",0,0,"auto","0","smite",10,"");
            Add("darkvision",2,"Darkvision","buff","ally",5,0,"auto","0","sight",600,"Darkness is represented by obscured zones.");
            Add("enhance-ability",2,"Enhance Ability","buff","ally",5,0,"auto","0","endurance",600,"Bear’s Endurance only.");
            Add("enlarge-reduce",2,"Enlarge/Reduce","buff","ally",30,0,"auto","0","enlarge",10,"Enlarge only. Unit retains a one-square base.");
            Add("invisibility",2,"Invisibility","illusion","ally",5,0,"auto","0","invisible",600,"");
            Add("lesser-restoration",2,"Lesser Restoration","dispel","ally",5,0,"auto","0","restore",0,"");
            Add("magic-weapon",2,"Magic Weapon","buff","ally",5,0,"auto","0","weapon",600,"");
            Add("mirror-image",2,"Mirror Image","illusion","self",0,0,"auto","0","mirror",10,"Three defensive images.");
            Add("misty-step",2,"Misty Step","teleport","point",60,0,"auto","0","blink",0,"");
            Add("prayer-of-healing",2,"Prayer of Healing","heal","allies",30,0,"auto","2d8+3","heal",0,"Preparation cast with no time cost.");
            Add("protection-from-poison",2,"Protection from Poison","ward","ally",5,0,"auto","0","poison-ward",600,"");
            Add("see-invisibility",2,"See Invisibility","buff","self",0,0,"auto","0","sight",600,"");
            Add("spider-climb",2,"Spider Climb","buff","ally",5,0,"auto","0","climb",600,"Traverse movement obstacles in place of vertical surfaces.");
            Add("warding-bond",2,"Warding Bond","ward","ally",5,0,"auto","0","bond",600,"");
            Add("beacon-of-hope",3,"Beacon of Hope","buff","allies",30,0,"auto","0","hope",10,"");
            Add("blink",3,"Blink","teleport","self",0,0,"auto","0","phase",10,"Defensive phase grants attack avoidance.");
            Add("counterspell",3,"Counterspell","dispel","enemy",60,0,"auto","0","counter",0,"Ready against the next hostile spell instead of using a reaction window.");
            Add("daylight",3,"Daylight","dispel","burst",60,60,"auto","0","daylight",600,"Clears magical darkness at the chosen point.");
            Add("dispel-magic",3,"Dispel Magic","dispel","any",120,0,"auto","0","dispel",0,"Ends one target’s active magic.");
            Add("fly",3,"Fly","buff","ally",5,0,"auto","0","flight",10,"Flat board movement ignores difficult terrain.");
            Add("gaseous-form",3,"Gaseous Form","buff","ally",5,0,"auto","0","gas",600,"Physical resistance and reduced movement. No openings or squeezing.");
            Add("haste",3,"Haste","buff","ally",30,0,"auto","0","haste",10,"Adds a second sandbox action.");
            Add("mass-healing-word",3,"Mass Healing Word","heal","allies",60,0,"auto","1d4+3","heal",0,"");
            Add("protection-from-energy",3,"Protection From Energy","ward","ally",5,0,"auto","0","energy",600,"Fire resistance preset.");
            Add("remove-curse",3,"Remove Curse","dispel","ally",5,0,"auto","0","uncurse",0,"");
            Add("revivify",3,"Revivify","heal","fallen",5,0,"auto","1","revive",0,"Requires a downed target. No time or diamond checks.");
            Add("tiny-hut",3,"Tiny Hut","ward","aura",60,10,"auto","0","shelter",600,"Temporary defensive aura, no rest simulation.");
            Add("death-ward",4,"Death Ward","ward","ally",5,0,"auto","0","death",600,"");
            Add("dimension-door",4,"Dimension Door","teleport","point",500,0,"auto","0","blink",0,"Caster only, within the arena.");
            Add("freedom-of-movement",4,"Freedom of Movement","ward","ally",5,0,"auto","0","freedom",600,"");
            Add("greater-invisibility",4,"Greater Invisibility","illusion","ally",5,0,"auto","0","greater-invisible",10,"");
            Add("polymorph",4,"Polymorph","buff","ally",60,0,"auto","0","beast",600,"One preset beast form with temporary hit points.");
            Add("stoneskin",4,"Stoneskin","ward","ally",5,0,"auto","0","stone",600,"");
            Add("dispel-evil-and-good",5,"Dispel Evil and Good","ward","self",0,0,"auto","0","protection",10,"Protective mode only.");
            Add("greater-restoration",5,"Greater Restoration","dispel","ally",5,0,"auto","0","cleanse",0,"");
            Add("mass-cure-wounds",5,"Mass Cure Wounds","heal","allyburst",60,30,"auto","3d8+3","heal",0,"");
            Add("mislead",5,"Mislead","illusion","self",0,0,"auto","0","invisible",600,"Invisible caster. Duplicate represented by a decoy ward.");
            Add("contingency",6,"Contingency","ward","self",0,0,"auto","0","death",600,"Preset survival trigger at 0 HP.");
            Add("globe-of-invulnerability",6,"Globe of Invulnerability","ward","aura",60,10,"auto","0","globe",10,"Protects allies against incoming level 5 and lower spells.");
            Add("heal",6,"Heal","heal","ally",60,0,"auto","70","heal",0,"");
            Add("true-seeing",6,"True Seeing","buff","ally",5,0,"auto","0","sight",600,"");
            Add("word-of-recall",6,"Word of Recall","teleport","point",5,0,"auto","0","blink",0,"Select the destination on this board. Caster only.");
            Add("etherealness",7,"Etherealness","ward","self",0,0,"auto","0","phase",600,"Defensive phase, no planar traversal.");
            Add("plane-shift",7,"Plane Shift","teleport","point",5,0,"auto","0","blink",0,"In-arena arrival point. No other plane or hostile mode.");
            Add("regenerate",7,"Regenerate","heal","ally",5,0,"auto","4d8+15","regen",600,"");
            Add("animal-shapes",8,"Animal Shapes","buff","allies",30,0,"auto","0","beast",600,"One preset form per ally.");
            Add("holy-aura",8,"Holy Aura","ward","allies",60,0,"auto","0","holy",10,"");
            Add("mind-blank",8,"Mind Blank","ward","ally",5,0,"auto","0","mind",600,"");
            Add("foresight",9,"Foresight","buff","ally",5,0,"auto","0","foresight",600,"");
            Add("mass-heal",9,"Mass Heal","heal","allies",60,0,"auto","700","heal",0,"Automatic allocation to missing HP.");
            Add("shapechange",9,"Shapechange","buff","self",0,0,"auto","0","beast",600,"One preset beast form.");
            Add("time-stop",9,"Time Stop","buff","self",0,0,"auto","0","stop",0,"Extra sandbox actions for the caster.");
            Add("true-polymorph",9,"True Polymorph","buff","ally",30,0,"auto","0","beast",600,"One preset creature form.");
            Add("wish",9,"Wish","heal","allies",60,0,"auto","700","heal",0,"Preset party restoration option. No freeform wishes or stress simulation.");
        }
    }
}
