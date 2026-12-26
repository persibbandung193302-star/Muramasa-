using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GalaxyMurasamaMod.Items.Weapons
{
    public class GalaxyMurasama : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 2500;           // Damage dasar OP
            Item.DamageType = DamageClass.Melee;
            Item.width = 96;
            Item.height = 96;
            Item.useTime = 8;             // Sangat cepat
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.buyPrice(platinum: 1);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.crit = 25;
            Item.shoot = ProjectileID.Terragrim; // Efek tebasan energi
            Item.shootSpeed = 16f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(1))
            {
                Dust dustPurple = Dust.NewDustDirect(
                    new Vector2(hitbox.X, hitbox.Y),
                    hitbox.Width,
                    hitbox.Height,
                    DustID.PurpleTorch,
                    Scale: 1.8f
                );
                dustPurple.noGravity = true;

                Dust dustPink = Dust.NewDustDirect(
                    new Vector2(hitbox.X, hitbox.Y),
                    hitbox.Width,
                    hitbox.Height,
                    DustID.PinkTorch,
                    Scale: 1.5f
                );
                dustPink.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DirtBlock, 10)
                .Register();
        }
    }
}
