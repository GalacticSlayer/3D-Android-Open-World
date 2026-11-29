using UnityEngine;

public struct FishSpeciesDefinition
{
    public string Name;
    public Color BodyColor;
    public Color AccentColor;
    public float MinWeightKg;
    public float MaxWeightKg;
    public float Difficulty;
    public float RelativeChance;
    public int BaseSellCoins;

    public FishSpeciesDefinition(string name,Color bodyColor,Color accentColor,float minWeightKg,float maxWeightKg,float difficulty,float relativeChance,int baseSellCoins)
    {
        Name=name;BodyColor=bodyColor;AccentColor=accentColor;MinWeightKg=minWeightKg;MaxWeightKg=maxWeightKg;
        Difficulty=difficulty;RelativeChance=relativeChance;BaseSellCoins=baseSellCoins;
    }
}

public static class FishCatalog
{
    public const int RedSnapperId=1;
    public const int YellowfinTunaId=5;
    public const int YellowGoatfishId=6;
    public const int BlackSpotGoatfishId=7;
    public const int BigeyeTunaId=8;
    public const int BonitoId=9;
    public const int BlackSeaBassId=10;
    public const int StripedBassId=11;
    public const int SpottedSandBassId=12;
    public const int AlbacoreId=13;
    public const int GreaterAmberjackId=14;
    public const int BlacktipSharkId=15;
    public const int YellowtailSnapperId=16;
    public const int MuttonSnapperId=17;
    public const int BlacktipReefSharkId=18;
    public const int MakoSharkId=19;
    public const int BattleScarredMakoSharkId=20;
    // The CSV determines total Mako odds; this independent roll only splits the two variants.
    public const float BattleScarredMakoVariantChance=0.20f;
    public static int RollMakoVariant(int speciesId,float random01)
    {
        return speciesId==MakoSharkId && random01<BattleScarredMakoVariantChance
            ?BattleScarredMakoSharkId:speciesId;
    }
    public const int MangroveSnapperId=21;
    public const int BlackfinBarracudaId=22;
    public const int GreatBarracudaId=23;
    public const int BluefinTrevallyId=24;
    public const int GoldenTrevallyId=25;
    public const int GiantTrevallyId=26;
    public const int WinterFlounderId=27;
    public const int RoughtailStingrayId=28;
    public const int LeopardStingrayId=29;
    public const int MahoganySnapperId=30;
    public const int PicassoTriggerfishId=31;
    public const int TitanTriggerfishId=32;
    public const int EmperorAngelfishId=33;
    public const int JuvenileEmperorAngelfishId=34;
    public const int PantherGrouperId=35;
    public const int CoralGrouperId=36;
    public const int BlueLinedGrouperId=37;
    public const int NassauGrouperId=38;
    public const int NapoleonWrasseId=39;
    public const int WhiteSkateId=40;
    public const int BlueTangId=41;
    public const int DussumieriTangId=42;
    public const int AbyssalLeviathanId=43;
    public const int AbyssalLeviathanSellCoins=200000;
    public const int BlackMarlinId=44; // Stable IDs; never reassign saved catch IDs.
    public const int MahiMahiId=45;
    public const int BlueMahiMahiId=46;
    public const int RoosterfishId=47; // Stable species ID; never reuse an existing catch ID.
    public const int RainbowRunnerId=48; // Stable species ID; append without renumbering saves.
    public const int QueenfishId=49; // Talang queenfish; append-only catch ID.
    public const int SpanishMackerelId=50; // Atlantic Spanish mackerel; distinct from Blue Mackerel (ID 0).
    public const int GoldenPompanoId=51; // Append-only save ID.
    public const int StripedMarlinId=52; // Distinct from Black Marlin and Striped Bass.
    public const int QueenslandGrouperId=53; // Append-only save ID.
    public const int PotatoGrouperId=54; // Append-only save ID.
    public const int UltravioletPantherGrouperId=55; // Oceanix exclusive; append-only save ID.
    public const int ChloroCellTitanTriggerfishId=56;
    public const int EmberCoreBarracudaId=57;
    public const int MagmaVoltCoralGrouperId=58;
    public const int CyberneticCoralGrouperId=59;
    public const int AureliaMangroveSnapperId=60;
    public const int ChronoReefSharkId=61;
    public const int CrimsonCybrosMakoSharkId=62;
    public const int SyntheticMangroveSnapperId=63;
    public const int SyntheticTitanTriggerfishId=64;
    public const int SyntheticCoralGrouperId=65;
    public const int SyntheticPantherGrouperId=66;
    public const int SyntheticGreatBarracudaId=67;
    public const int SyntheticStripedBassId=68;
    public const int NeonCircuitStripedBassId=69;
    public const int PrismaticRoughtailStingrayId=70;
    public const float OceanixSyntheticVariantChance=.10f;

    // Stable saved IDs: existing cybernetic fish become variants of the
    // newly-added Synthetic families; this never changes original fish IDs.
    public static int OceanixSyntheticFamilyOf(int variant)
    {
        switch(variant)
        {
            case 60:return SyntheticMangroveSnapperId;
            case 56:return SyntheticTitanTriggerfishId;
            case 58:return SyntheticCoralGrouperId;
            case 55:return SyntheticPantherGrouperId;
            case 57:return SyntheticGreatBarracudaId;
            case NeonCircuitStripedBassId:return SyntheticStripedBassId;
            default:return -1;
        }
    }
    public static bool IsOceanixSyntheticNormal(int id)
        => id>=SyntheticMangroveSnapperId && id<=SyntheticStripedBassId;

    public static int RollOceanixSyntheticVariant(int speciesId,int biome,float random01)
    {
        if(biome!=OceanixDatacenterZone.BiomeId ||
            random01>=OceanixSyntheticVariantChance)return speciesId;
        switch(speciesId)
        {
            case SyntheticMangroveSnapperId:return 60;
            case SyntheticTitanTriggerfishId:return 56;
            case SyntheticCoralGrouperId:return 58;
            case SyntheticPantherGrouperId:return 55;
            case SyntheticGreatBarracudaId:return 57;
            case SyntheticStripedBassId:return NeonCircuitStripedBassId;
            default:return speciesId;
        }
    }

    // Magma Volt is caught with shrimp; its Cybernetic variant is worm-exclusive.
    public static int RollMagmaVoltVariant(int speciesId,int bait,int biome)
    {
        return speciesId==MagmaVoltCoralGrouperId &&
            biome==OceanixDatacenterZone.BiomeId && (bait==0 || bait==1)
            ? CyberneticCoralGrouperId:speciesId;
    }
    // A single Mahi Mahi bite is split 90/10 without changing overall bait odds.
    public const float BlueMahiMahiVariantChance=.10f;
    public static int RollMahiMahiVariant(int speciesId,float random01)
    {
        return speciesId==MahiMahiId && random01<BlueMahiMahiVariantChance
            ?BlueMahiMahiId:speciesId;
    }
    // Positive Unity yaw is clockwise viewed from above. Keep pitch/roll and mouth pinning unchanged.
    // Prismatic uses the exact same Roughtail prefab rig, so it must share its
    // 16-degree hold yaw in both the local and remote-player presentations.
    public static float HeldYaw(int id)=>id==RoughtailStingrayId || id==PrismaticRoughtailStingrayId || id==LeopardStingrayId || id==WhiteSkateId ? 16f : IsFlatfish(id) ? -4f : 86f;
    public static bool IsFlatfish(int id)=>id==WinterFlounderId || id==RoughtailStingrayId || id==PrismaticRoughtailStingrayId || id==LeopardStingrayId || id==WhiteSkateId;

    // These embedded definitions are deliberately retained as a safe legacy fallback.
    // Editable min/max weight, health, value and catch odds live in Resources/FishingTuning.
    private static readonly FishSpeciesDefinition[] Species=
    {
        new FishSpeciesDefinition("Blue Mackerel",new Color(.20f,.42f,.58f),new Color(.72f,.86f,.90f),0.25f,5f,1.2f,42f,117),
        new FishSpeciesDefinition("Red Snapper",new Color(.72f,.20f,.16f),new Color(.96f,.54f,.34f),0.7f,7.2f,1.2f,26f,120),
        new FishSpeciesDefinition("Sea Bass",new Color(.25f,.38f,.31f),new Color(.65f,.72f,.58f),0.9f,10.8f,1.3f,18f,440),
        new FishSpeciesDefinition("Yellowtail",new Color(.18f,.38f,.56f),new Color(.94f,.76f,.18f),1.4f,14.625f,1.2f,10f,390),
        default, // Retired species ID 4; never reuse saved IDs.
        new FishSpeciesDefinition("Yellowfin Tuna",new Color(.07f,.18f,.30f),new Color(.96f,.72f,.08f),1f,63f,1.5f,2f,520),
        new FishSpeciesDefinition("Yellow Goatfish",new Color(.78f,.76f,.62f),new Color(.96f,.78f,.08f),0.35f,2f,0.46f,13f,34),
        new FishSpeciesDefinition("Black Spot Goatfish",new Color(.72f,.73f,.70f),new Color(.22f,.18f,.15f),0.3f,2f,0.43f,14f,31),
        new FishSpeciesDefinition("Bigeye Tuna",new Color(.10f,.22f,.32f),new Color(.75f,.80f,.80f),1f,90f,1.5f,4f,442),
        new FishSpeciesDefinition("Bonito",new Color(.08f,.23f,.38f),new Color(.72f,.82f,.86f),0.5f,11.25f,1.2f,6f,234),
        new FishSpeciesDefinition("Black Sea Bass",new Color(.10f,.14f,.18f),new Color(.50f,.57f,.62f),0.35f,4.5f,1.3f,6f,440),
        new FishSpeciesDefinition("Striped Bass",new Color(.34f,.40f,.39f),new Color(.76f,.78f,.69f),0.9f,56.25f,1.3f,13f,440),
        new FishSpeciesDefinition("Spotted Sand Bass",new Color(.42f,.37f,.28f),new Color(.76f,.66f,.43f),0.25f,4.5f,1.3f,6f,440),
        new FishSpeciesDefinition("Albacore",new Color(.12f,.24f,.36f),new Color(.8f,.85f,.9f),2f,45f,1.2f,4f,260),
        new FishSpeciesDefinition("Greater Amberjack",new Color(.3f,.4f,.42f),new Color(.84f,.72f,.3f),1f,70f,1.8f,4f,520),
        new FishSpeciesDefinition("Blacktip Shark",new Color(.38f,.42f,.43f),new Color(.12f,.14f,.15f),5f,30f,1.9f,0f,1560),
        new FishSpeciesDefinition("Yellowtail Snapper",new Color(.64f,.70f,.72f),new Color(.98f,.82f,.16f),0.25f,4.1f,1.2f,13f,120),
        new FishSpeciesDefinition("Mutton Snapper",new Color(.58f,.32f,.24f),new Color(.88f,.62f,.38f),0.5f,13f,1.2f,5f,135),
        new FishSpeciesDefinition("Blacktip Reef Shark",new Color(.4f,.45f,.46f),new Color(.1f,.12f,.13f),3f,18f,2f,0f,1800),
        new FishSpeciesDefinition("Mako Shark",new Color(.12f,.27f,.36f),new Color(.7f,.75f,.78f),20f,150f,1.9f,0f,2340),
        new FishSpeciesDefinition("Battle Scarred Mako Shark",new Color(.12f,.27f,.36f),new Color(.6f,.65f,.68f),30f,225f,2f,0f,3510),
        new FishSpeciesDefinition("Mangrove Snapper",new Color(.42f,.34f,.25f),new Color(.88f,.58f,.24f),0.5f,10.5f,1.2f,3f,135),
        new FishSpeciesDefinition("Blackfin Barracuda",new Color(.25f,.35f,.39f),new Color(.66f,.70f,.68f),2f,30f,1.6f,0f,675),
        new FishSpeciesDefinition("Great Barracuda",new Color(.64f,.70f,.72f),new Color(.20f,.26f,.28f),3.2f,48f,1.8f,0f,1080),
        new FishSpeciesDefinition("Bluefin Trevally",new Color(.18f,.43f,.64f),new Color(.33f,.75f,.80f),1f,70f,1.5f,0f,372),
        new FishSpeciesDefinition("Golden Trevally",new Color(.91f,.68f,.22f),new Color(.97f,.86f,.42f),1f,70f,1.5f,0f,338),
        new FishSpeciesDefinition("Giant Trevally",new Color(.27f,.32f,.36f),new Color(.67f,.73f,.76f),1.8f,126f,1.5f,0f,744),
        new FishSpeciesDefinition("Winter Flounder",new Color(.35f,.27f,.16f),new Color(.85f,.83f,.75f),0.25f,5f,1.1f,26f,320),
        new FishSpeciesDefinition("Roughtail Stingray",new Color(.16f,.15f,.14f),new Color(.83f,.81f,.76f),3f,360f,3f,26f,3500),
        new FishSpeciesDefinition("Leopard Stingray",new Color(.16f,.15f,.14f),new Color(.83f,.81f,.76f),3f,85f,2.5f,26f,3500),
        new FishSpeciesDefinition("Mahogany Snapper",new Color(.66f,.34f,.35f),new Color(.52f,.81f,.86f),0.25f,4.1f,1.2f,13f,135),
        new FishSpeciesDefinition("Picasso Triggerfish",new Color(.76f,.67f,.45f),new Color(.13f,.32f,.58f),0.06f,4f,0.42f,3f,90),
        new FishSpeciesDefinition("Titan Triggerfish",new Color(.55f,.45f,.24f),new Color(.85f,.70f,.35f),0.1f,12f,0.84f,3f,170),
        new FishSpeciesDefinition("Emperor Angelfish",new Color(.1f,.3f,.7f),new Color(1f,.8f,.1f),0.03f,1.8f,0.42f,30f,80),
        new FishSpeciesDefinition("Juvenile Emperor Angelfish",new Color(.05f,.08f,.15f),new Color(.2f,.6f,1f),0.03f,1.8f,0.42f,0f,80),
        new FishSpeciesDefinition("Panther Grouper",new Color(.78f,.74f,.63f),new Color(.16f,.10f,.08f),0.3f,10f,1.05f,30f,300),
        new FishSpeciesDefinition("Coral Grouper",new Color(.9f,.2f,.08f),new Color(.1f,.6f,.9f),0.4f,10f,1.26f,30f,330),
        new FishSpeciesDefinition("Blue Lined Grouper",new Color(.4f,.22f,.10f),new Color(.05f,.5f,1f),0.3f,5f,1.26f,0f,320),
        new FishSpeciesDefinition("Nassau Grouper",new Color(.45f,.30f,.18f),new Color(.8f,.7f,.5f),2f,25f,1.2f,0f,300),
        new FishSpeciesDefinition("Napoleon Wrasse",new Color(.1f,.5f,.45f),new Color(.1f,.6f,.8f),2f,160f,2.3f,0f,1000),
        new FishSpeciesDefinition("White Skate",new Color(.8f,.78f,.72f),new Color(.94f,.92f,.86f),3f,85f,2.2f,26f,3000),
        new FishSpeciesDefinition("Blue Tang",new Color(.03f,.2f,.9f),new Color(1f,.85f,.05f),0.02f,1f,0.42f,0f,40),
        new FishSpeciesDefinition("Dussumieri Tang",new Color(.3f,.45f,.55f),new Color(.95f,.8f,.1f),0.1f,5.5f,1.05f,0f,170),
        new FishSpeciesDefinition("Abyssal Leviathan",new Color(.04f,.1f,.16f),Color.cyan,400f,440f,2.1f,0f,AbyssalLeviathanSellCoins),
        new FishSpeciesDefinition("Black Marlin",new Color(.04f,.09f,.18f),new Color(.28f,.57f,.72f),20f,750f,3.3f,0f,150000),
        new FishSpeciesDefinition("Mahi Mahi",new Color(.11f,.72f,.48f),new Color(.98f,.82f,.10f),2f,40f,2.6f,0f,18000),
        new FishSpeciesDefinition("Blue Mahi Mahi",new Color(.04f,.40f,.94f),new Color(.65f,.87f,1f),2f,40f,2.7f,0f,30000),
        new FishSpeciesDefinition("Roosterfish",new Color(.14f,.35f,.53f),new Color(.86f,.89f,.87f),2.5f,50f,2.5f,0f,18000),
        new FishSpeciesDefinition("Rainbow Runner",new Color(.20f,.39f,.46f),new Color(.22f,.80f,1f),0.5f,17.05f,2.4f,0f,18000),
        new FishSpeciesDefinition("Queenfish",new Color(.40f,.57f,.68f),new Color(.84f,.89f,.91f),1f,16f,2.4f,0f,16000),
        new FishSpeciesDefinition("Spanish Mackerel",new Color(.19f,.42f,.56f),new Color(.86f,.69f,.30f),0.5f,5.89f,2.3f,0f,8000),
        new FishSpeciesDefinition("Golden Pompano",new Color(.39f,.46f,.38f),new Color(.95f,.72f,.15f),0.25f,2.9f,2.2f,0f,5000),
        new FishSpeciesDefinition("Striped Marlin",new Color(.06f,.13f,.30f),new Color(.30f,.62f,.86f),30f,120f,3f,0f,100000),
        new FishSpeciesDefinition("Queensland Grouper",new Color(.45f,.31f,.15f),new Color(.91f,.68f,.31f),30f,180f,3.5f,0f,70000),
        new FishSpeciesDefinition("Potato Grouper",new Color(.30f,.37f,.39f),new Color(.73f,.80f,.79f),15f,110f,3.5f,0f,60000),
        new FishSpeciesDefinition("Ultraviolet Panther Grouper",new Color(.48f,.18f,.82f),new Color(.2f,.75f,1f),.3f,10f,1.05f,0f,300),
        new FishSpeciesDefinition("Chloro-Cell Titan Triggerfish",new Color(.08f,.58f,.32f),new Color(.95f,.72f,.18f),.1f,12f,.84f,0f,170),
        new FishSpeciesDefinition("Ember Core Barracuda",new Color(.25f,.17f,.28f),new Color(1f,.18f,.30f),3.2f,48f,1.8f,0f,1080),
        new FishSpeciesDefinition("Magma Volt Coral Grouper",new Color(.35f,.28f,.62f),new Color(.98f,.15f,.24f),.4f,10f,1.26f,0f,330),
        new FishSpeciesDefinition("Cybernetic Coral Grouper",new Color(.70f,.75f,.95f),new Color(.22f,.88f,1f),.4f,10f,1.26f,0f,330),
        new FishSpeciesDefinition("Aurelia Mangrove Snapper",new Color(.54f,.77f,1f),new Color(.95f,.72f,.35f),.5f,10.5f,1.2f,0f,135),
        new FishSpeciesDefinition("Chrono Reef Shark",new Color(.25f,.55f,.78f),new Color(.67f,.86f,1f),5f,30f,1.9f,0f,1560),
        new FishSpeciesDefinition("Crimson Cybros Mako Shark",new Color(.67f,.18f,.31f),new Color(1f,.58f,.64f),20f,150f,1.9f,0f,2340),
        new FishSpeciesDefinition("Synthetic Mangrove Snapper",new Color(.54f,.77f,1f),new Color(.95f,.72f,.35f),.5f,10.5f,1.2f,0f,135),
        new FishSpeciesDefinition("Synthetic Titan Triggerfish",new Color(.08f,.58f,.32f),new Color(.95f,.72f,.18f),.1f,12f,.84f,0f,170),
        new FishSpeciesDefinition("Synthetic Coral Grouper",new Color(.35f,.28f,.62f),new Color(.98f,.15f,.24f),.4f,10f,1.26f,0f,330),
        new FishSpeciesDefinition("Synthetic Panther Grouper",new Color(.48f,.18f,.82f),new Color(.2f,.75f,1f),.3f,10f,1.05f,0f,300),
        new FishSpeciesDefinition("Synthetic Great Barracuda",new Color(.25f,.17f,.28f),new Color(1f,.18f,.30f),3.2f,48f,1.8f,0f,1080),
        new FishSpeciesDefinition("Synthetic Striped Bass",new Color(.34f,.40f,.39f),new Color(.76f,.78f,.69f),0.9f,56.25f,1.3f,13f,440),
        new FishSpeciesDefinition("Neon Circuit Striped Bass",new Color(.34f,.40f,.39f),new Color(.76f,.78f,.69f),0.9f,56.25f,1.3f,13f,440),
        new FishSpeciesDefinition("Prismatic Roughtail Stingray",new Color(.16f,.15f,.14f),new Color(.83f,.81f,.76f),3f,360f,3f,26f,3500)
    };

    public static int Count=>Species.Length;
    public static readonly int[] ActiveIds={0,1,2,3,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,SpanishMackerelId,GoldenPompanoId,StripedMarlinId,QueenslandGrouperId,PotatoGrouperId,UltravioletPantherGrouperId,ChloroCellTitanTriggerfishId,EmberCoreBarracudaId,MagmaVoltCoralGrouperId,CyberneticCoralGrouperId,AureliaMangroveSnapperId,ChronoReefSharkId,CrimsonCybrosMakoSharkId,SyntheticMangroveSnapperId,SyntheticTitanTriggerfishId,SyntheticCoralGrouperId,SyntheticPantherGrouperId,SyntheticGreatBarracudaId,SyntheticStripedBassId,NeonCircuitStripedBassId,PrismaticRoughtailStingrayId};
    public static int CanonicalId(int id)=>id==4?YellowfinTunaId:id;

    // Tournament identity is deliberately separate from save/render identity.
    public static int TournamentSpeciesId(int id)
    {
        switch(CanonicalId(id))
        {
            case BattleScarredMakoSharkId:return MakoSharkId;
            case BlueMahiMahiId:return MahiMahiId;
            case CyberneticCoralGrouperId:return SyntheticCoralGrouperId;
            case NeonCircuitStripedBassId:return SyntheticStripedBassId;
            case 60:return SyntheticMangroveSnapperId;
            case 56:return SyntheticTitanTriggerfishId;
            case 58:return SyntheticCoralGrouperId;
            case 55:return SyntheticPantherGrouperId;
            case 57:return SyntheticGreatBarracudaId;
            case GreatBarracudaId:return BlackfinBarracudaId;
            case GiantTrevallyId:return BluefinTrevallyId;
            case LeopardStingrayId:return RoughtailStingrayId;
            case JuvenileEmperorAngelfishId:return EmperorAngelfishId;
            default:return CanonicalId(id);
        }
    }

    public static int ResolveSizeVariant(int id,float weightKg)
    {
        if(id!=EmperorAngelfishId && id!=JuvenileEmperorAngelfishId)return id;
        // Bottom 30% of the 10–50 cm length range, evaluated AFTER size bonuses.
        return weightKg<=FishSizeTable.WeightForLength(EmperorAngelfishId,.22f)
            ?JuvenileEmperorAngelfishId:EmperorAngelfishId;
    }

    public static FishSpeciesDefinition Get(int id)
    {
        int index=Mathf.Clamp(CanonicalId(id),0,Species.Length-1);
        var definition=Species[index];
        if(index==AbyssalLeviathanId)return definition;

        FishingTuning.SpeciesStats stats;
        if(FishingTuning.TryGetSpeciesStats(index,out stats))
        {
            definition.MinWeightKg=stats.MinWeightKg;
            definition.MaxWeightKg=stats.MaxWeightKg;
            definition.BaseSellCoins=stats.MinCostCoins;
        }

        float configuredChance;
        definition.RelativeChance=FishingTuning.TryGetChance(index,0,0,out configuredChance)
            ? configuredChance
            : ReefCatalog.Weight(index);
        return definition;
    }

    public static string FormatWeight(float kg)=>kg<.1f?(kg*1000f).ToString("0.0")+" g":kg.ToString("0.00")+" kg";
    public static int RollSpecies()=>ReefCatalog.Roll(Random.value);

    public static float RollWeight(int speciesId)
    {
        float configured;
        if(FishingTuning.TryRollWeight(speciesId,FishingTuning.LastBiome,Random.value,out configured))return configured;
        FishSpeciesDefinition definition=Get(speciesId);float t=Random.value;t*=t;
        return Mathf.Lerp(definition.MinWeightKg,definition.MaxWeightKg,t);
    }

    // biomeId is frozen when a fish is caught so selling it from another
    // location never changes its catch reward. Older saves default to global.
    public static int GetSellValue(int speciesId,float weightKg,string biomeId=null,bool offshoreNapoleon=false)
    {
        if(offshoreNapoleon && CanonicalId(speciesId)==NapoleonWrasseId)
            return Mathf.RoundToInt(FishingTuning.QuadraticByWeight(weightKg,35f,160f,15000f,25000f));
        // Boss reward is a fixed amount, not scaled by ordinary CSV, weight or biome.
        if(CanonicalId(speciesId)==AbyssalLeviathanId)return AbyssalLeviathanSellCoins;
        int configured;
        if(FishingTuning.TryGetBiomeCost(speciesId,weightKg,biomeId,out configured))
            return configured;
        if(FishingTuning.TryGetCost(speciesId,weightKg,out configured))return configured;

        FishSpeciesDefinition species=Get(speciesId);
        float length=FishSizeTable.LengthMetres(speciesId,weightKg);
        if(length<=.15f)
        {
            float tiny=Mathf.InverseLerp(.05f,.15f,length);
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(2f,12f,tiny)),1,12);
        }
        float weightPercent=Mathf.InverseLerp(species.MinWeightKg,species.MaxWeightKg,weightKg);
        float weightMultiplier=Mathf.Lerp(.70f,1.90f,weightPercent);
        return Mathf.Max(1,Mathf.RoundToInt(species.BaseSellCoins*weightMultiplier));
    }

    public static float GetVisualScale(int speciesId,float weightKg)=>FishSizeTable.LengthMetres(speciesId,weightKg);
}



