namespace Adventure.CombatLab
{
    // SRD 5.1, adapted for the flat training board. Wall radii are half the length.
    // Long casts assume preparation. A 24-hour cap represents indefinite effects.
    // Sleep and Color Spray have HP pools but inflict no damage.
    public static partial class SpellBook
    {
        static void AddControl()
        {
            Add("minor-illusion",0,"Minor Illusion","illusion","zone",30,0,"auto","0","illusion",10,"Static visual decoy in one square.");
            Add("animal-friendship",1,"Animal Friendship","control","enemy",30,0,"wis","0","charmed",14400,"Assumes a qualifying low-intelligence beast.");
            Add("bane",1,"Bane","debuff","enemies",30,0,"cha","0","bane",10,"Targets nearby foes, up to three.");
            Add("charm-person",1,"Charm Person","control","enemy",30,0,"wis","0","charmed",600,"Humanoid test target. Combat advantage omitted.");
            Add("color-spray",1,"Color Spray","illusion","cone",15,0,"auto","0","blinded",1,"6d10 HP pool, lowest current HP first.");
            Add("command",1,"Command","control","enemy",60,0,"wis","0","incapacitated",1,"Uses the Halt command on a creature that understands it.");
            Add("entangle",1,"Entangle","nature","burst",90,10,"str","0","restrained",10,"Circular approximation of the 20 ft square.");
            Add("faerie-fire",1,"Faerie Fire","debuff","burst",60,10,"dex","0","outlined",10,"Circular approximation of the 20 ft cube.");
            Add("find-familiar",1,"Find Familiar","summon","summon",10,0,"auto","0","summon",14400,"One prepared nonattacking familiar. No scouting.");
            Add("fog-cloud",1,"Fog Cloud","wind","zone",120,20,"auto","0","obscured",600,"Static fog. Wind dispersal omitted.");
            Add("grease",1,"Grease","control","burst",60,5,"dex","0","prone",10,"Circular approximation of the 10 ft slick.");
            Add("hideous-laughter",1,"Hideous Laughter","control","enemy",30,0,"wis","0","incapacitated",10,"Laughter incapacitates. Assumes Intelligence above 4.");
            Add("silent-image",1,"Silent Image","illusion","zone",60,7,"auto","0","illusion",100,"Fixed visual decoy in a 15 ft footprint.");
            Add("sleep",1,"Sleep","control","burst",90,20,"auto","0","sleep",10,"5d8 HP pool, lowest current HP first.");
            Add("blindness-deafness",2,"Blindness/Deafness","debuff","enemy",30,0,"con","0","blinded",10,"Blindness option only.");
            Add("calm-emotions",2,"Calm Emotions","control","burst",60,20,"cha","0","charmed",10,"Models indifference through charm. No fear suppression.");
            Add("darkness",2,"Darkness","control","zone",60,15,"auto","0","obscured",100,"Stationary darkness. No light-level simulation.");
            Add("enthrall",2,"Enthrall","illusion","enemies",60,0,"wis","0","illusion",10,"Distraction only. No separate perception checks.");
            Add("find-steed",2,"Find Steed","summon","summon",30,0,"auto","0","summon",14400,"One prepared steed. No mounted combat.");
            Add("gust-of-wind",2,"Gust of Wind","wind","line",60,5,"str","0","push",10,"Direction fixed at cast. No object movement.");
            Add("hold-person",2,"Hold Person","control","enemy",60,0,"wis","0","paralyzed",10,"Assumes a humanoid target.");
            Add("levitate",2,"Levitate","control","enemy",60,0,"con","0","restrained",100,"Models lost ground movement. Vertical travel omitted.");
            Add("ray-of-enfeeblement",2,"Ray of Enfeeblement","necrotic","enemy",60,0,"attack","0","weak",10,"Strength weapon damage weakened on hit.");
            Add("silence",2,"Silence","control","zone",120,20,"auto","0","silence",100,"Stationary area. Sound propagation omitted.");
            Add("suggestion",2,"Suggestion","control","enemy",30,0,"wis","0","charmed",4800,"Uses a nonhostile course of action.");
            Add("web",2,"Web","nature","burst",60,10,"dex","0","restrained",600,"Floor-anchored web. Ignition omitted.");
            Add("animate-dead",3,"Animate Dead","summon","summon",10,0,"auto","0","summon",14400,"Prepared undead servant. Assumes a suitable corpse.");
            Add("bestow-curse",3,"Bestow Curse","debuff","enemy",5,0,"wis","0","cursed",10,"Single curse option at touch range.");
            Add("conjure-animals",3,"Conjure Animals","summon","summon",60,0,"auto","0","summon",600,"One representative beast spirit.");
            Add("fear",3,"Fear","psychic","cone",30,0,"wis","0","frightened",10,"Models fear. Gear drops and compulsory Dash omitted.");
            Add("hypnotic-pattern",3,"Hypnotic Pattern","illusion","burst",120,15,"wis","0","incapacitated",10,"Circular approximation of the 30 ft cube.");
            Add("magic-circle",3,"Magic Circle","ward","zone",10,10,"auto","0","wall",600,"Prepared barrier. No reverse circle or planar travel.");
            Add("major-image",3,"Major Image","illusion","zone",120,10,"auto","0","illusion",100,"Stationary image. Sensory scripting omitted.");
            Add("phantom-steed",3,"Phantom Steed","summon","summon",30,0,"auto","0","summon",600,"One prepared mount. No mounted combat.");
            Add("plant-growth",3,"Plant Growth","nature","zone",150,100,"auto","0","terrain",14400,"Overgrowth mode. Assumes existing vegetation.");
            Add("sleet-storm",3,"Sleet Storm","cold","burst",150,40,"dex","0","prone",10,"Models the slip. No separate concentration check.");
            Add("slow",3,"Slow","debuff","burst",120,20,"wis","0","slowed",10,"Circular approximation of the 40 ft cube.");
            Add("stinking-cloud",3,"Stinking Cloud","poison","burst",90,20,"con","0","incapacitated",10,"Nausea modeled as incapacitation. Assumes breathing targets.");
            Add("wind-wall",3,"Wind Wall","wall","wall",120,25,"str","3d8","wall",10,"Straight 50 ft wall. Wind damage on creation.");
            Add("banishment",4,"Banishment","control","enemy",60,0,"cha","0","banished",10,"Target returns after temporary banishment.");
            Add("compulsion",4,"Compulsion","control","enemies",30,0,"wis","0","push",10,"One forced movement direction. No steering afterward.");
            Add("confusion",4,"Confusion","psychic","burst",90,10,"wis","0","confused",10,"Simplified random behavior.");
            Add("conjure-minor-elementals",4,"Conjure Minor Elementals","summon","summon",90,0,"auto","0","summon",600,"One representative prepared elemental.");
            Add("conjure-woodland-beings",4,"Conjure Woodland Beings","summon","summon",60,0,"auto","0","summon",600,"One representative woodland fey.");
            Add("control-water",4,"Control Water","wind","burst",300,12,"str","2d8","restrained",100,"Whirlpool only. Assumes deep water. No flood modes.");
            Add("dominate-beast",4,"Dominate Beast","control","enemy",60,0,"wis","0","dominate",10,"Assumes a beast. No telepathic orders.");
            Add("faithful-hound",4,"Faithful Hound","summon","summon",30,5,"auto","0","summon",4800,"Stationary guardian. No password or scouting.");
            Add("giant-insect",4,"Giant Insect","summon","summon",30,0,"auto","0","summon",100,"One representative giant insect. Assumes a valid insect.");
            Add("guardian-of-faith",4,"Guardian of Faith","summon","summon",30,10,"auto","0","summon",4800,"Spectral guardian at the chosen point.");
            Add("hallucinatory-terrain",4,"Hallucinatory Terrain","illusion","zone",300,75,"auto","0","illusion",14400,"Prepared terrain illusion. No change to collision.");
            Add("resilient-sphere",4,"Resilient Sphere","ward","enemy",30,0,"dex","0","banished",10,"Isolation modeled as removal. Rolling omitted.");
            Add("stone-shape",4,"Stone Shape","wall","zone",5,0,"auto","0","wall",14400,"Raises one stone obstacle from existing stone.");
            Add("wall-of-fire",4,"Wall of Fire","wall","wall",120,30,"dex","5d8","wall",10,"Straight wall. No ring or choice of hot side.");
            Add("animate-objects",5,"Animate Objects","summon","summon",120,0,"auto","0","summon",10,"One representative object. Assumes loose material.");
            Add("antilife-shell",5,"Antilife Shell","ward","aura",10,10,"auto","0","wall",600,"Living creature barrier. No creature-type exceptions.");
            Add("conjure-elemental",5,"Conjure Elemental","summon","summon",90,0,"auto","0","summon",600,"One prepared elemental. Loss of control omitted.");
            Add("contagion",5,"Contagion","debuff","enemy",5,0,"melee","0","blinded",100800,"Blinding Sickness option. No long-term disease track.");
            Add("dominate-person",5,"Dominate Person","control","enemy",60,0,"wis","0","dominate",10,"Assumes a humanoid. No telepathic orders.");
            Add("geas",5,"Geas","control","enemy",60,0,"wis","0","charmed",432000,"Prepared command. No daily damage for disobedience.");
            Add("hold-monster",5,"Hold Monster","control","enemy",90,0,"wis","0","paralyzed",10,"Assumes a non-undead creature.");
            Add("modify-memory",5,"Modify Memory","control","enemy",30,0,"wis","0","incapacitated",10,"Only the initial incapacitation. No memory edits.");
            Add("planar-binding",5,"Planar Binding","control","enemy",60,0,"cha","0","dominate",14400,"Prepared binding. Assumes a valid extraplanar target.");
            Add("telekinesis",5,"Telekinesis","control","enemy",60,0,"str","0","restrained",100,"Strength save replaces contested check. Creature mode only.");
            Add("wall-of-force",5,"Wall of Force","wall","wall",120,50,"auto","0","wall",100,"Straight barrier. No dome or sphere mode.");
            Add("wall-of-stone",5,"Wall of Stone","wall","wall",120,50,"auto","0","wall",100,"Straight barrier. Panel durability and permanence omitted.");
            Add("blade-barrier",6,"Blade Barrier","wall","wall",90,50,"dex","6d10","wall",100,"Straight barrier. No ring or cover bonus.");
            Add("conjure-fey",6,"Conjure Fey","summon","summon",90,0,"auto","0","summon",600,"One prepared fey. Loss of control omitted.");
            Add("create-undead",6,"Create Undead","summon","summon",10,0,"auto","0","summon",14400,"One prepared undead. Assumes nighttime and a suitable corpse.");
            Add("eyebite",6,"Eyebite","necrotic","enemy",60,0,"wis","0","sleep",10,"Asleep option. One initial target.");
            Add("flesh-to-stone",6,"Flesh to Stone","control","enemy",60,0,"con","0","restrained",10,"Initial restraint. No permanent petrification track.");
            Add("irresistible-dance",6,"Irresistible Dance","control","enemy",30,0,"auto","0","restrained",10,"Dance modeled as restraint.");
            Add("magic-jar",6,"Magic Jar","control","enemy",100,0,"cha","0","dominate",14400,"Possession only. No soul storage or body transfer.");
            Add("mass-suggestion",6,"Mass Suggestion","control","enemies",60,0,"wis","0","charmed",14400,"Nonhostile suggestion to hostile creatures in range.");
            Add("planar-ally",6,"Planar Ally","summon","summon",60,0,"auto","0","summon",600,"One prepared ally. Assumes an accepted bargain.");
            Add("programmed-illusion",6,"Programmed Illusion","illusion","zone",120,15,"auto","0","illusion",50,"Immediate 5-minute performance. No repeating trigger.");
            Add("wall-of-ice",6,"Wall of Ice","wall","wall",120,50,"dex","10d6","wall",100,"Straight barrier. No breach or frigid air track.");
            Add("wall-of-thorns",6,"Wall of Thorns","wall","wall",120,30,"dex","7d8","wall",100,"Straight barrier. No ring option.");
            Add("conjure-celestial",7,"Conjure Celestial","summon","summon",90,0,"auto","0","summon",600,"One prepared celestial.");
            Add("forcecage",7,"Forcecage","control","burst",100,10,"auto","0","restrained",600,"Cage mode modeled as restraint. No teleport escape.");
            Add("mirage-arcane",7,"Mirage Arcane","illusion","zone",100,50,"auto","0","terrain",144000,"Prepared difficult terrain limited to the board.");
            Add("project-image",7,"Project Image","illusion","zone",100,0,"auto","0","illusion",14400,"Local static double. No remote perception.");
            Add("reverse-gravity",7,"Reverse Gravity","control","burst",100,50,"dex","0","restrained",10,"Suspension only. No vertical collision or falling damage.");
            Add("simulacrum",7,"Simulacrum","summon","summon",5,0,"auto","0","summon",14400,"Prepared duplicate. No copied spell list.");
            Add("antimagic-field",8,"Antimagic Field","dispel","aura",10,10,"auto","0","antimagic",600,"Suppression test. Artifacts and magic items omitted.");
            Add("antipathy-sympathy",8,"Antipathy/Sympathy","control","burst",60,60,"wis","0","frightened",144000,"Antipathy only. Assumes qualifying creatures in sight.");
            Add("dominate-monster",8,"Dominate Monster","control","enemy",60,0,"wis","0","dominate",600,"No telepathic orders.");
            Add("earthquake",8,"Earthquake","nature","burst",500,100,"dex","0","prone",10,"Ground tremor only. No fissures or collapsing buildings.");
            Add("maze",8,"Maze","control","enemy",60,0,"auto","0","banished",100,"Labyrinth isolation. No separate demiplane map.");
            Add("power-word-stun",8,"Power Word Stun","control","enemy",60,0,"auto","0","stunned",14400,"Applies at 150 HP or less. No initial save.");
            Add("gate",9,"Gate","summon","summon",60,0,"auto","0","summon",10,"Named creature mode. No plane travel or bargaining.");
            Add("imprisonment",9,"Imprisonment","control","enemy",30,0,"wis","0","banished",14400,"Prepared confinement. No special release condition.");
            Add("prismatic-wall",9,"Prismatic Wall","wall","wall",60,45,"auto","0","wall",100,"Single barrier. Seven layer-specific traversal effects omitted.");
        }
    }
}
