namespace Probably_Starch
{
    public class Items
    {
        public static GameItem CreateJunkChemSign()
        {
            GameItem item = ItemDirectory.CreateEmptyItem()
                .SetName("Junk Chems Sign")
                .SetSpriteAndShapeFromMod("Probably-Starch", "letter_j");
            item.unitValue = 100;
            item.shortDescription = "Attracts less skilled chemists.";
            //item.SetGameItemType(TypeHelper.NOT_FOR_RESALE);
            return item;
        }
        public static void SpawnSign()
        {
            GameItem sign = ModHelper.SpawnItem("junk_chem_sign");
            ModHelper.MoveItemToBackCounter(sign);
            ModHelper.SetSource(sign, "Probably-Starch", "Probably Starch");
            ModHelper.SetItemOwnerShip(sign, true);
        }
    }
}