namespace Probably_Starch
{
    public class StarchMod : IMod
    {
        private ModLog log;
        
        public void Init(ModManifest manifest)
        {
            log = new(manifest);
            log.Log("StarchMod initializing...");

            // Register all the modded items.
            ModHook.OnModItemDirectoryInit += static modItemDirectory =>
            {
                modItemDirectory.Add("junk_chem_sign", Items.CreateJunkChemSign);
            };

            // Add the Junk Chem Sign to Dr. Jackson's stock.
            ModHook.OnPlaceInventorInventoryItemLate += static items =>
            {
                // 50% chance Dr. Jackson has the Junk Chem Sign in stock, unless the player already owns one.
                if (RNG.Roll(50) & !PlayerStore.Instance.IsPlayerOwnThisItem("junk_chem_sign")) 
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("junk_chem_sign"));
                }
            };
        }

        public void OnEnable()
        {
            ModHook.OnGenerateCustomerNormal += OnCustomer;
            ModHook.OnGameLoadedLate += OnLoad;
        }

        public void OnDisable()
        {
            ModHook.OnGenerateCustomerNormal -= OnCustomer;
            ModHook.OnGameLoadedLate -= OnLoad;
        }

        private void OnLoad()
        {
            // Testing, either remove at release or make into a config
            log.Log("Spawning a sign in for the player...");
            Items.SpawnSign();
        }

        private void OnCustomer(StoreClientManager manager)
        {
            // Search the items in the showcase for the junk chems sign
            foreach (GameItem item in EmporiumEntry.Instance.showcaseElement.childItems)
            {
                if (item.GetDisplayName().Equals("Junk Chems Sign"))
                {
                    log.Log("Player owns the junk chems sign!");
                    manager.AddClient(RNG.GetRandomElement(Clients.JunkClients)()); // needs testing
                    /*
                    manager.AddClient(Clients.CreateLowerLevelJunkChemist());
                    manager.AddClient(Clients.CreateUpperLevelJunkPharmacist());
                    manager.AddClient(Clients.CreateBlackMarketCook());
                    manager.AddClient(Clients.CreateRevPoisoner());
                    */
                    break;
                }
            }
        }
        /*
        // This code provides a more idiomatic way of spawning in drugs for development, but is
        // ultimately less useful than the subsequent implementation of `MakeDrug`.
        readonly Dictionary<string, int> Purities = new()
            {
                {"lab", 99 + (100 << 8)},
                {"pharma", 90 + (99 << 8)},
                {"near", 80 + (90 << 8)},
                {"street", 60 + (80 << 8)},
                {"cut", 45 + (60 << 8)},
                {"junk", 30 + (45 << 8)},
                {"starch", 0 + (30 << 8)}
                // spiteful bit-packing
            };
        
        public void MakeDrug(string id, string purity)
        {
            if (!Purities.ContainsKey(purity))
            {
                log.Log("Invalid purity: " + purity);
                return;
            }
            GameItem item = DirectoryMaster.Item(id);
            ChemicalHelper.RemoveAllLiquid(item);
            int interval = Purities[purity];
            ChemFinisherRecipe.SetCompositionByPurity(item, interval & 0xFF, interval >> 8, id);
            ChemicalProductHelper.GradeProduct(item);
            PlayerStore.Instance.AddDirectSellingItemToTable(item);
        }
        */

        // an effective alias for `SetCompositionByPurity`
        public static void MakeDrug(string id, int minPurity, int maxPurity)
        {
            GameItem item = DirectoryMaster.Item(id);
            ChemicalHelper.RemoveAllLiquid(item);
            ChemFinisherRecipe.SetCompositionByPurity(item, minPurity, maxPurity, id);
            ChemicalProductHelper.GradeProduct(item);
            PlayerStore.Instance.AddDirectSellingItemToTable(item);
        }
        
    }
}