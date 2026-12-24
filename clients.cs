namespace Probably_Starch
{
    public class Clients
    {
        public static StoreClient CreateLowerLevelJunkChemist(bool carryContraband = true)
        {
            // Base NPC is the LL chemist.
            StoreClient storeClient = new()
            {
                identifier = "lowerLevelJunkChemist",
                displayName = ModHelper.GetLocalized("Probably-Starch", "name_lower_level_junk_chemist"),
                spriteName = SpriteDict.GetRandomScientistSpriteName(),
                clientFaction = "FACTION_LOWER_LEVEL",
                clientIntent = StoreClient.ClientIntent.SELLNBUY
            };
            storeClient.SetBudget(75, 125);
            storeClient.SetWholesale(-RNG.GetRandomInt(15, 25)); // This might need nerfing, considering the discount from low-quality chems is already high.
            storeClient.mainDialogue.SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialog_ll_junk_chemist_1")).NextDialogue().SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialog_ll_junk_chemist_2"))
                .NextDialogue()
                .SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialog_ll_junk_chemist_3"))
                .SetEndAction(() =>
                {
                    // "Lower levels chemist: sells caffeine pills, birth control pills, dream dust. mostly cut product, some junk grade"
                    // I'll interpret "mostly..., some ..." to mean a 3:1 ratio. Since vanilla purity sampling is uniform over the specified
                    // interval, every 1% less than 45% purity needs 3% above 45% to maintain the ratio. It would be strange to set the
                    // interval at [44, 48] (that's a tighter purity distribution than pharma's 90-99%), so I think the interval should
                    // be as wide as possible without touching street-grade. That gives an interval of [40.25, 59.25]. With rounding,
                    // it's [40, 59]: 14% is cut and 5% is junk, so 2.8:1.

                    int minPurity = 40;
                    int maxPurity = 59;
                    void Drug(string drugName) => StarchMod.MakeDrug(drugName, minPurity, maxPurity);
                    int q = 2 + (StoreStation.GetDayCounter() / 20); // vanilla: quantity sold scales with # of days
                    // Doubling the amount sold, since the absolute quantity of chems is almost halved
                    q *= 2;
                    bool tock = false;
                    do
                    {
                        string currentDrug = tock ? "caffeine_pill" : (carryContraband && RNG.Roll(50) ? "dream_dust" : "birth_control_pill");
                        for (int _ = 0; _ < q & _ < 4 * 2; _++) Drug(currentDrug); // spawns q of the current drug, up to 8
                        tock = !tock;
                    } while (tock); // inner loop runs twice. dw about it kitten
                });
            storeClient.AddBasicDialog();
            storeClient.clientBuyingTagList.Add("CHEMICAL_SUPPLIES");
            storeClient.CompleteClientCreation();
            return storeClient;
        }

        // "Upper levels pharmacist: sells caffeine pills and birth control pills. mostly street standard, some near pharma"
        // Essentially, it's a LL pharmacist selling rejected "low quality" (still street standard) drugs that UL clients
        // wouldn't risk taking, and they don't bother with DD because it's a LL drug.
        // But just caffeine and BC would be boring. I think dubious Immunivax is a good fit here.
        public static StoreClient CreateUpperLevelJunkPharmacist()
        {
            // Base NPC is the Shady (UL) Pharmacist.
            StoreClient storeClient = new()
            {
                identifier = "upperLevelJunkPharmacist",
                displayName = ModHelper.GetLocalized("Probably-Starch", "name_upper_level_junk_pharma"),
                spriteName = SpriteDict.GetRandomScientistSpriteName(),
                clientFaction = "FACTION_UPPER_LEVEL",
                clientIntent = StoreClient.ClientIntent.SELL
            };
            storeClient.SetWholesale(15);
            storeClient.mainDialogue.SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialog_ul_junk_pharma_1"))
                .SetEndAction(() =>
                {
                    if (PlayerStore.Instance.isInjectorIntroduced && !OutOfStockSignHelper.IsInspectableKindTurnedAway("inspectable_injector") && RNG.Roll(50))
                    {
                        PlayerStore.Instance.AddDirectSellingItemToTable(PreBuiltItemHelper.CreateRandomInjector());
                        if (StoreStation.GetDayCounter() >= 20)
                        {
                            PlayerStore.Instance.AddDirectSellingItemToTable(PreBuiltItemHelper.CreateRandomInjector());
                        }
                    }
                    else
                    {
                        // Sell 2 Oxymore instead if Immunivax wasn't rolled.
                        for (int _ = 0; _ < 2; _++) PlayerStore.Instance.AddDirectSellingItemToTable("pink_injector");
                    }
                    // "mostly street standard, some near pharma": so starting at 80%, -18% and +6%, so [62, 86].
                    int minPurity = 62;
                    int maxPurity = 86;
                    void Drug(string drugName) => StarchMod.MakeDrug(drugName, minPurity, maxPurity);
                    // Normal quantity, because the average purity is about the same as street-grade.
                    int q = 2 + 1 * (StoreStation.GetDayCounter() / 20);
                    // 50% for either caffeine or BC.
                    string currentDrug = RNG.Roll(50) ? "caffeine_pill" : "birth_control_pill";
                    for (int _ = 0; _ < q & _ < 4; _++) Drug(currentDrug);
                });
            storeClient.AddBasicDialog();
            storeClient.CompleteClientCreation();
            return storeClient;
        }

        // Black market cook: sells dream dust, phanta, and nightmare dust. mostly cut product, some street standard. also sells counterfeit immunivax.
        // Like a LL chemist, but focused on contraband and counterfeit reproductions of UL drugs,
        // so DD, NC, Fanta, unlicensed Phagimycin, and counterfeit Immunivax.
        // I think the regular offering should be DD and/or Fanta, then a chance for NC, and
        // either Phagimycin or counterfeit Immunivax.
        public static StoreClient CreateBlackMarketCook()
        {
            StoreClient storeClient = new()
            {
                identifier = "blackMarketCook",
                displayName = ModHelper.GetLocalized("Probably-Starch", "name_black_market_cook"),
                spriteName = SpriteDict.GetRandomShadySpriteName(),
                clientFaction = "FACTION_BLACK_MARKET", // BM is literally in the name.
                clientIntent = StoreClient.ClientIntent.SELLNBUY
            };
            storeClient.SetBudget(75, 125);
            storeClient.SetWholesale(15);
            storeClient.mainDialogue.SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialogue_black_market_cook_1"))
                .NextDialogue()
                .SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialogue_black_market_cook_2"))
                .NextDialogue()
                .SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialogue_black_market_cook_3"))
                .SetEndAction(() =>
                {
                    if (PlayerStore.Instance.isInjectorIntroduced && !OutOfStockSignHelper.IsInspectableKindTurnedAway("inspectable_injector") && RNG.Roll(50))
                    {
                        PlayerStore.Instance.AddDirectSellingItemToTable(PreBuiltItemHelper.CreateRandomInjector());
                        if (StoreStation.GetDayCounter() >= 20)
                        {
                            PlayerStore.Instance.AddDirectSellingItemToTable(PreBuiltItemHelper.CreateRandomInjector());
                        }
                    }
                    else
                    {
                        //PlayerStore.Instance.AddDirectSellingItemToTable("") // WIP: check name of cf. phagimycin
                    }
                    // "mostly cut product, some street standard": [48, 64]
                    int minPurity = 48;
                    int maxPurity = 64;
                    void Drug(string drugName) => StarchMod.MakeDrug(drugName, minPurity, maxPurity);
                    int q = 2 + (StoreStation.GetDayCounter() / 20);
                    bool tock = false;
                    do
                    {
                        // much more likely to sell fanta than nightmare dust
                        string currentDrug = tock ? "dream_dust" : ( RNG.Roll(75) ? "fanta_pill" : "nightmare_dust");
                        for (int _ = 0; _ < q & _ < 4; _++) Drug(currentDrug);
                        tock = !tock;
                    } while (tock);
                });

            storeClient.AddBasicDialog();
            storeClient.clientBuyingTagList.Add("CHEMICAL_SUPPLIES");
            storeClient.CompleteClientCreation();
            return storeClient;
        }

        // "Revolution quartermaster: sells nightmare dust and zyanide, mostly cut product, some junk or starch grade"
        // Let's be honest, selling poison in bulk is pretty niche. A quartermaster or soldier would probably be
        // afraid to even handle that stuff. Additionally, there's already a revolution quartermaster NPC, and
        // it would be confusing to have a vanilla and a modded version with totally different stocks.
        public static StoreClient CreateRevPoisoner()
        {
            StoreClient storeClient = new()
            {
                identifier = "revolutionPoisoner",
                displayName = ModHelper.GetLocalized("Probably-Starch", "name_rev_poisoner"),
                spriteName = SpriteDict.GetRandomRevSpriteName(),
                clientFaction = "FACTION_REVOLUTION",
                clientIntent = StoreClient.ClientIntent.SELL
            };
            storeClient.SetWholesale(20 + (StoreReputation.GetRevReputation() - 40) / 4); // vanilla revolution discount
            storeClient.mainDialogue.SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialogue_rev_poisoner_1"))
                .NextDialogue()
                .SetText(storeClient.displayName, ModHelper.GetLocalized("Probably-Starch", "dialogue_rev_poisoner_2"))
                .SetEndAction(() =>
                {
                    // "mostly cut product, some junk or starch grade": Big range. I'll just set the interval to [30,60] and call it a day.
                    int minPurity = 30;
                    int maxPurity = 60;
                    void Drug(string drugName) => StarchMod.MakeDrug(drugName, minPurity, maxPurity);
                    int q = 2 + (StoreStation.GetDayCounter() / 20);
                    // Purity is awful, but I tried doubling, and then it feels like too much (118cr wholesale base).
                    // I'll leave it alone for now.
                    bool tock = false;
                    do
                    {
                        string currentDrug = tock ? "zyanide_pill" : "nightmare_dust";
                        for (int _ = 0; _ < q & _ < 4; _++) Drug(currentDrug);
                        tock = !tock;
                    } while (tock);
                });

            storeClient.AddBasicDialog();
            storeClient.CompleteClientCreation();
            return storeClient;
        }
    }
}