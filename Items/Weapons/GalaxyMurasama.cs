using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GalaxyMurasamaMod.Items.Weapons
{
    public class GalaxyMurasama : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 2500;
            Item.DamageType = DamageClass.Melee;
            Item.width = 90;
            Item.height = 90;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.buyPrice(platinum: 1);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.shoot = ProjectileID.Terragrim;
            Item.shootSpeed = 18f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                // Ultimate: Screen-wide Dimensional Slash + Black Hole + Screen Rift
                Item.useTime = 45;
                Item.useAnimation = 45;
                Item.UseSound = SoundID.Item122;
                Item.shoot = ModContent.ProjectileType<GalaxyBlackHole>();
                Item.shootSpeed = 0f;
            }
            else
            {
                // Klik Kiri: Kombo cepat + gelombang galaksi
                Item.useTime = 9;
                Item.useAnimation = 9;
                Item.UseSound = SoundID.Item71;
                Item.shoot = ProjectileID.Terragrim;
                Item.shootSpeed = 18f;
            }
            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Vector2 targetPos = Main.MouseWorld;

                // 1. Munculkan Black Hole Vortex raksasa
                Projectile.NewProjectile(source, targetPos, Vector2.Zero, ModContent.ProjectileType<GalaxyBlackHole>(), damage * 3, knockback, player.whoAmI);

                // 2. Munculkan garis robekan dimensi vertikal (belah layar)
                Projectile.NewProjectile(source, targetPos, Vector2.Zero, ModContent.ProjectileType<DimensionalRiftSlash>(), damage * 5, knockback, player.whoAmI);

                // 3. Rentetan 24 garis tebasan menyilang memenuhi layar
                for (int i = 0; i < 24; i++)
                {
                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    float dist = Main.rand.NextFloat(180f, 520f);
                    Vector2 spawnPos = targetPos + angle.ToRotationVector2() * dist;
                    Vector2 dir = (targetPos - spawnPos).SafeNormalize(Vector2.UnitX) * 32f;
                    Projectile.NewProjectile(source, spawnPos, dir, ModContent.ProjectileType<GalaxyDimensionSlash>(), damage * 2, knockback, player.whoAmI, Main.rand.NextFloat(MathHelper.TwoPi));
                }

                return false;
            }
            else
            {
                // Tebasan Terragrim
                Projectile.NewProjectile(source, position, velocity, ProjectileID.Terragrim, damage, knockback, player.whoAmI);

                // Gelombang energi galaksi
                Vector2 waveVel = velocity.SafeNormalize(Vector2.UnitX) * 26f;
                Projectile.NewProjectile(source, position, waveVel, ModContent.ProjectileType<GalaxyDimensionSlash>(), damage, knockback, player.whoAmI, waveVel.ToRotation());

                return false;
            }
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 300);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 10);
            recipe.Register();
        }
    }

    // Proyektil Garis Tebasan Dimensi Tajam (Custom PreDraw)
    public class GalaxyDimensionSlash : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.TerraBeam;

        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 22;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.9f, 0.2f, 1.0f);

            for (int i = 0; i < 3; i++)
            {
                int dustType = Main.rand.NextBool() ? DustID.PurpleTorch : DustID.BlueTorch;
                Dust d = Dust.NewDustDirect(Projectile.Center, 8, 8, dustType, 0f, 0f, 100, default, 1.6f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.MagicPixel.Value;
            float progress = Projectile.timeLeft / 22f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = new Vector2(0.5f, 0.5f);

            // Lapisan luar ungu
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.Purple * (progress * 0.8f),
                Projectile.rotation, origin, new Vector2(360f, 22f * progress), SpriteEffects.None, 0f);

            // Lapisan dalam putih menyala
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.White * progress,
                Projectile.rotation, origin, new Vector2(320f, 8f * progress), SpriteEffects.None, 0f);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);
        }
    }

    // Proyektil Belah Layar Vertikal (Dimensional Rift)
    public class DimensionalRiftSlash : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaArcanum;

        public override void SetDefaults()
        {
            Projectile.width = 120;
            Projectile.height = 900;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            // Efek layar bergetar
            if (Projectile.timeLeft > 20)
            {
                Main.screenPosition += Main.rand.NextVector2Circular(12f, 12f);
            }

            Lighting.AddLight(Projectile.Center, 1.0f, 0.5f, 1.0f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.MagicPixel.Value;
            float progress = Projectile.timeLeft / 40f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = new Vector2(0.5f, 0.5f);

            // Garis belah layar luar (ungu-biru)
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.MediumPurple * (progress * 0.85f),
                0f, origin, new Vector2(110f * progress, 1400f), SpriteEffects.None, 0f);

            // Inti garis putih terang
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.White * progress,
                0f, origin, new Vector2(36f * progress, 1400f), SpriteEffects.None, 0f);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 360);
        }
    }

    // Proyektil Pusaran Black Hole (Vortex)
    public class GalaxyBlackHole : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaArcanum;

        public override void SetDefaults()
        {
            Projectile.width = 180;
            Projectile.height = 180;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 100;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            Lighting.AddLight(Projectile.Center, 1.0f, 0.1f, 1.0f);

            for (int i = 0; i < 16; i++)
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                float radius = Main.rand.NextFloat(15f, 180f);
                Vector2 spawnPos = Projectile.Center + angle.ToRotationVector2() * radius;
                Vector2 inwardVel = (Projectile.Center - spawnPos).SafeNormalize(Vector2.Zero) * 10f;

                int dustType = Main.rand.Next(3) switch
                {
                    0 => DustID.Shadowflame,
                    1 => DustID.PurpleTorch,
                    _ => DustID.PinkTorch
                };

                Dust d = Dust.NewDustPerfect(spawnPos, dustType, inwardVel, 100, default, 2.5f);
                d.noGravity = true;
            }

            // Sedot semua musuh biasa ke tengah Black Hole
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && !npc.friendly && !npc.boss && npc.Distance(Projectile.Center) < 480f)
                {
                    Vector2 pull = (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 1.6f;
                    npc.velocity += pull;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 360);
        }
    }
}
