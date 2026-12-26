namespace Adventure.CombatLab
{
    // Base-slot combat profiles from Compendium/spells/level-0..9.json.
    // Distances are feet. A duration of zero means this entry resolves one attack or pulse.
    // Each last field describes the specific scenario the arena can demonstrate.
    public static partial class SpellBook
    {
        static void AddDamage()
        {
            Add("chill-touch",0,"Chill Touch","necrotic","enemy",120,0,"attack","1d8","no-heal",1,"Blocks healing for a round. No undead variant.");
            Add("eldritch-blast",0,"Eldritch Blast","force","enemy",120,0,"attack","1d10","",0,"One beam at caster level 1.");
            Add("poison-spray",0,"Poison Spray","poison","enemy",10,0,"con","1d12","negate",0,"");
            Add("produce-flame",0,"Produce Flame","fire","enemy",30,0,"attack","1d8","",0,"Hurls the flame immediately.");
            Add("shocking-grasp",0,"Shocking Grasp","lightning","enemy",5,0,"melee","1d8","no-reaction",1,"No metal armor bonus.");
            Add("vicious-mockery",0,"Vicious Mockery","psychic","enemy",60,0,"wis","1d4","mock",1,"Assumes the target can hear the caster.");

            Add("guiding-bolt",1,"Guiding Bolt","radiant","enemy",120,0,"attack","4d6","guide",1,"");
            Add("hellish-rebuke",1,"Hellish Rebuke","fire","enemy",60,0,"dex","2d10","rebuke",0,"Choose the attacker to test this reaction.");
            Add("inflict-wounds",1,"Inflict Wounds","necrotic","enemy",5,0,"melee","3d10","",0,"");

            Add("acid-arrow",2,"Acid Arrow","acid","enemy",90,0,"attack","4d4","acid-arrow",1,"Half initial damage on a miss. Only a hit leaves acid.");
            Add("flame-blade",2,"Flame Blade","fire","enemy",5,0,"melee","3d6","",0,"Tests one swing of the conjured blade.");
            Add("flaming-sphere",2,"Flaming Sphere","fire","burst",60,5,"dex","2d6","zone",10,"Fixed sphere. No bonus-action movement.");
            Add("heat-metal",2,"Heat Metal","fire","enemy",60,0,"auto","2d8","",0,"One pulse against worn metal. No disarm check.");
            Add("moonbeam",2,"Moonbeam","radiant","burst",120,5,"con","2d10","zone",10,"Fixed beam. No shapechanger reversal.");
            Add("scorching-ray",2,"Scorching Ray","fire","multi",120,0,"attack","2d6","rays3",0,"All three rays target the same creature.");
            Add("shatter",2,"Shatter","thunder","burst",60,10,"con","3d8","",0,"Creature damage only. No object destruction.");
            Add("spike-growth",2,"Spike Growth","nature","burst",150,20,"auto","2d4","spikes",100,"Piercing damage per 5 ft traveled. Visible hazard.");
            Add("spiritual-weapon",2,"Spiritual Weapon","force","enemy",60,0,"melee","1d8+3","",0,"One strike with the weapon placed beside the target.");

            Add("call-lightning",3,"Call Lightning","lightning","burst",120,5,"dex","3d10","",0,"One strike under open sky in clear weather.");
            Add("glyph-of-warding",3,"Glyph of Warding","fire","burst",5,20,"dex","5d8","",0,"Triggers a prepared fire glyph at the chosen square.");
            Add("spirit-guardians",3,"Spirit Guardians","radiant","aura",0,15,"wis","3d8","guardians",100,"Radiant version. Allies are exempt.");
            Add("vampiric-touch",3,"Vampiric Touch","necrotic","enemy",5,0,"melee","3d6","drain",0,"One life-draining strike.");

            Add("black-tentacles",4,"Black Tentacles","physical","burst",90,10,"dex","3d6","restrain",10,"Approximates a 20 ft square with a circular patch.");
            Add("blight",4,"Blight","necrotic","enemy",30,0,"con","8d8","",0,"Assumes a living nonplant creature.");
            Add("fire-shield",4,"Fire Shield","fire","enemy",5,0,"auto","2d8","fire-shield",0,"Tests the warm shield's retaliation against a melee attacker.");
            Add("ice-storm",4,"Ice Storm","cold","burst",300,20,"dex","2d8+4d6","ice",1,"Combines bludgeoning and cold damage.");
            Add("phantasmal-killer",4,"Phantasmal Killer","psychic","enemy",120,0,"wis","4d10","fear",10,"Nightmare damage uses the frightened target's Wisdom save.");

            Add("arcane-hand",5,"Arcane Hand","force","enemy",120,0,"melee","4d8","",0,"Clenched fist only. Tests one attack.");
            Add("cloudkill",5,"Cloudkill","poison","burst",120,20,"con","5d8","zone",100,"Stationary cloud on level ground.");
            Add("cone-of-cold",5,"Cone of Cold","cold","cone",60,60,"con","8d8","",0,"No frozen corpse terrain.");
            Add("flame-strike",5,"Flame Strike","radiant","burst",60,10,"dex","4d6+4d6","",0,"Combines fire and radiant damage.");
            Add("insect-plague",5,"Insect Plague","nature","burst",300,20,"con","4d10","zone",100,"Piercing swarm. No visibility penalty.");

            Add("chain-lightning",6,"Chain Lightning","lightning","chain",150,30,"dex","10d8","",0,"Secondary targets are chosen automatically.");
            Add("circle-of-death",6,"Circle of Death","necrotic","burst",150,60,"con","8d6","",0,"");
            Add("disintegrate",6,"Disintegrate","force","enemy",60,0,"dex","10d6+40","disintegrate",0,"Creature damage only. No equipment destruction.");
            Add("freezing-sphere",6,"Freezing Sphere","cold","burst",300,60,"con","10d6","",0,"Detonates immediately. No water or storage effects.");
            Add("harm",6,"Harm","necrotic","enemy",60,0,"con","14d6","harm",0,"Damage cannot reduce HP below 1. No lasting disease.");
            Add("sunbeam",6,"Sunbeam","radiant","line",60,5,"con","6d8","blind",1,"Tests one beam. No undead or ooze modifiers.");

            Add("arcane-sword",7,"Arcane Sword","force","enemy",60,0,"melee","3d10","",0,"One strike with the sword beside the target.");
            Add("delayed-blast-fireball",7,"Delayed Blast Fireball","fire","burst",150,20,"dex","12d6","",0,"Detonates before the first extra charge accumulates.");
            Add("divine-word",7,"Divine Word","radiant","enemies",30,0,"cha","0","word",0,"Assumes hearing enemies on their home plane.");
            Add("finger-of-death",7,"Finger of Death","necrotic","enemy",60,0,"con","7d8+30","",0,"No post-combat zombie creation.");
            Add("fire-storm",7,"Fire Storm","fire","burst",150,15,"dex","7d10","",0,"One compact blast instead of individually placed 10 ft cubes.");
            Add("prismatic-spray",7,"Prismatic Spray","fire","cone",60,60,"dex","10d6","prism",0,"Tests the red damage ray across the cone.");
            Add("symbol",7,"Symbol","necrotic","burst",5,60,"con","10d10","",0,"Triggers the death glyph once.");

            Add("feeblemind",8,"Feeblemind","psychic","enemy",150,0,"int","4d6","feeble",432000,"Intelligence save applies to the impairment only.");
            Add("incendiary-cloud",8,"Incendiary Cloud","fire","burst",150,20,"dex","10d8","zone",10,"Stationary cloud. No wind dispersal.");
            Add("sunburst",8,"Sunburst","radiant","burst",150,60,"con","12d6","blind",10,"No undead or ooze modifiers.");

            Add("meteor-swarm",9,"Meteor Swarm","fire","burst",5280,40,"dex","20d6+20d6","meteor",0,"One impact point with combined fire and bludgeoning damage.");
            Add("power-word-kill",9,"Power Word Kill","necrotic","enemy",60,0,"auto","0","kill",0,"Kills a creature with 100 HP or fewer.");
            Add("storm-of-vengeance",9,"Storm of Vengeance","thunder","burst",500,360,"con","2d6","storm",50,"Opening thunderclap only. Range covers the visible board.");
            Add("weird",9,"Weird","psychic","burst",120,30,"wis","4d10","fear",10,"Nightmare damage uses each frightened creature's Wisdom save.");
        }
    }
}
