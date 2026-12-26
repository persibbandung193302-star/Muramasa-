using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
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
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.buyPrice(platinum: 1);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.shoot = ProjectileID.Terragrim;
            Item.shootSpeed = 16f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                // Skill Klik Kanan: Dimensional Slash Barrage + Black Hole
                Item.useTime = 35;
                Item.useAnimation = 35;
                Item.UseSound = SoundID.Item117;
                Item.shoot = ModContent.ProjectileType<GalaxyBlackHole>();
                Item.shootSpeed = 0f;
            }
            else
            {
                // Klik Kiri: Tebasan Terragrim + Galaxy Slash Wave
                Item.useTime = 10;
                Item.useAnimation = 10;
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

                // Munculkan Black Hole raksasa di area target
                Projectile.NewProjectile(source, targetPos, Vector2.Zero, ModContent.ProjectileType<GalaxyBlackHole>(), damage * 3, knockback, player.whoAmI);

                // Rentetan garis tebasan galaksi menyilang (Dimensional Slash Barrage)
                for (int i = 0; i < 14; i++)
                {
                    Vector2 randomOffset = Main.rand.NextVector2Circular(260f, 260f);
                    Vector2 spawnPos = targetPos + randomOffset;
                    Vector2 slashDir = (targetPos - spawnPos).SafeNormalize(Vector2.UnitX) * 28f;
                    Projectile.NewProjectile(source, spawnPos, slashDir, ModContent.ProjectileType<GalaxySlashWave>(), damage * 2, knockback, player.whoAmI);
                }

                return false;
            }
            else
            {
                // Tebasan jarak dekat (Terragrim)
                Projectile.NewProjectile(source, position, velocity, ProjectileID.Terragrim, damage, knockback, player.whoAmI);

                // Gelombang energi Galaxy Slash Wave yang menembus tembok & musuh
                Vector2 waveVel = velocity.SafeNormalize(Vector2.UnitX) * 24f;
                Projectile.NewProjectile(source, position, waveVel, ModContent.ProjectileType<GalaxySlashWave>(), damage, knockback, player.whoAmI);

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

    // Proyektil 1: Gelombang tebasan galaksi ungu-biru
    public class GalaxySlashWave : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.TerraBeam;

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 45;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.2f, 1.0f);

            for (int i = 0; i < 4; i++)
            {
                int dustType = Main.rand.NextBool() ? DustID.PurpleTorch : DustID.BlueTorch;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType,
                    -Projectile.velocity.X * 0.2f, -Projectile.velocity.Y * 0.2f, 100, default, 2.0f);
                d.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);
        }
    }

    // Proyektil 2: Pusaran Black Hole (Dimensional Vortex)
    public class GalaxyBlackHole : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaArcanum;

        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 110;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            Projectile.rotation += 0.25f;
            Lighting.AddLight(Projectile.Center, 1.0f, 0.1f, 1.0f);

            // Efek partikel pusaran lubang hitam ungu/pink/hitam
            for (int i = 0; i < 12; i++)
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                float radius = Main.rand.NextFloat(20f, 150f);
                Vector2 spawnPos = Projectile.Center + angle.ToRotationVector2() * radius;
                Vector2 inwardVel = (Projectile.Center - spawnPos).SafeNormalize(Vector2.Zero) * 8f;

                int dustType = Main.rand.Next(3) switch
                {
                    0 => DustID.Shadowflame,
                    1 => DustID.PurpleTorch,
                    _ => DustID.PinkTorch
                };

                Dust d = Dust.NewDustPerfect(spawnPos, dustType, inwardVel, 100, default, 2.3f);
                d.noGravity = true;
            }

            // Tarik musuh di sekitar ke tengah Black Hole
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && !npc.friendly && !npc.boss && npc.Distance(Projectile.Center) < 420f)
                {
                    Vector2 pull = (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 1.2f;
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
