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
            Item.useTime = 9;
            Item.useAnimation = 9;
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
                // Skill Klik Kanan: Summon Cosmic Garou Susanoo + Black Hole + Dimension Slash
                Item.useTime = 55;
                Item.useAnimation = 55;
                Item.UseSound = SoundID.Item122;
                Item.shoot = ModContent.ProjectileType<SusanooAvatar>();
                Item.shootSpeed = 0f;
            }
            else
            {
                // Klik Kiri: Kombo tebasan Terragrim + gelombang galaksi
                Item.useTime = 8;
                Item.useAnimation = 8;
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

                // 1. Summon Cosmic Garou Avatar di posisi pemain
                Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<SusanooAvatar>(), damage * 3, knockback, player.whoAmI);

                // 2. Black Hole raksasa di area target
                Projectile.NewProjectile(source, targetPos, Vector2.Zero, ModContent.ProjectileType<GalaxyBlackHole>(), damage * 4, knockback, player.whoAmI);

                // 3. Robekan dimensi vertikal (Belah Layar)
                Projectile.NewProjectile(source, targetPos, Vector2.Zero, ModContent.ProjectileType<DimensionalRiftSlash>(), damage * 6, knockback, player.whoAmI);

                // 4. Tebasan menyilang bertubi-tubi (Dimensional Barrage)
                for (int i = 0; i < 28; i++)
                {
                    Vector2 randomPos = targetPos + Main.rand.NextVector2Circular(420f, 320f);
                    float randomAngle = Main.rand.NextFloat(MathHelper.TwoPi);
                    Projectile.NewProjectile(source, randomPos, Vector2.Zero, ModContent.ProjectileType<GalaxyDimensionSlash>(), damage * 2, knockback, player.whoAmI, randomAngle);
                }

                return false;
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileID.Terragrim, damage, knockback, player.whoAmI);

                float slashAngle = velocity.ToRotation() + Main.rand.NextFloat(-0.3f, 0.3f);
                Vector2 waveVel = velocity.SafeNormalize(Vector2.UnitX) * 28f;
                Projectile.NewProjectile(source, position, waveVel, ModContent.ProjectileType<GalaxyDimensionSlash>(), damage, knockback, player.whoAmI, slashAngle);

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

    // Proyektil Susanoo Avatar Cosmic Garou (Raksasa di Belakang Karakter)
    public class SusanooAvatar : ModProjectile
    {
        public override string Texture => "GalaxyMurasamaMod/Items/Weapons/SusanooAvatar";

        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 55;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 50;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // Tetap berada sedikit di belakang / di atas pemain
            Projectile.Center = player.Center + new Vector2(0, -60f);
            Projectile.spriteDirection = player.direction;

            // Efek aura partikel di sekitar Susanoo
            if (Main.rand.NextBool(2))
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0f, -4f, 120, default, 2.2f);
                Main.dust[d].noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 1.2f, 0.3f, 1.5f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            float progress = Projectile.timeLeft / 55f;
            float scale = 3.5f + (float)Math.Sin(progress * MathHelper.Pi) * 0.4f; // Ukuran raksasa (skala 3.5x - 3.9x)

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            // Aura neon ungu di belakang
            Main.spriteBatch.Draw(tex, drawPos, null, Color.Purple * (progress * 0.5f), Projectile.rotation, origin, scale * 1.15f, effects, 0f);
            Main.spriteBatch.Draw(tex, drawPos, null, Color.Magenta * (progress * 0.4f), Projectile.rotation, origin, scale * 1.08f, effects, 0f);

            // Gambar utama semi-transparan kosmik
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Main.spriteBatch.Draw(tex, drawPos, null, Color.White * progress, Projectile.rotation, origin, scale, effects, 0f);

            return false;
        }
    }

    // Proyektil 2: Garis Tebasan Dimensi
    public class GalaxyDimensionSlash : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.TerraBeam;

        public override void SetDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 72;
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
            Projectile.rotation = Projectile.ai[0];
            Lighting.AddLight(Projectile.Center, 0.9f, 0.3f, 1.0f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.MagicPixel.Value;
            float progress = Projectile.timeLeft / 22f;
            float eased = (float)Math.Sin(progress * MathHelper.Pi);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = new Vector2(0.5f, 0.5f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.BlueViolet * (eased * 0.7f), Projectile.rotation, origin, new Vector2(650f, 32f * progress), SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.Magenta * (eased * 0.9f), Projectile.rotation, origin, new Vector2(580f, 15f * progress), SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.White * eased, Projectile.rotation, origin, new Vector2(520f, 5f * progress), SpriteEffects.None, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);
        }
    }

    // Proyektil 3: Belah Layar Vertikal
    public class DimensionalRiftSlash : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaArcanum;

        public override void SetDefaults()
        {
            Projectile.width = 140;
            Projectile.height = 1000;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 45;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            if (Projectile.timeLeft > 20)
            {
                Main.screenPosition += Main.rand.NextVector2Circular(14f, 14f);
            }
            Lighting.AddLight(Projectile.Center, 1.0f, 0.5f, 1.0f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.MagicPixel.Value;
            float progress = Projectile.timeLeft / 45f;
            float pulse = (float)Math.Sin(progress * MathHelper.Pi);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = new Vector2(0.5f, 0.5f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.Purple * (pulse * 0.8f), 0f, origin, new Vector2(170f * progress, 1600f), SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.Cyan * (pulse * 0.6f), 0f, origin, new Vector2(85f * progress, 1600f), SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, 0, 1, 1), Color.White * pulse, 0f, origin, new Vector2(32f * progress, 1600f), SpriteEffects.None, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 360);
        }
    }

    // Proyektil 4: Black Hole Vortex
    public class GalaxyBlackHole : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaArcanum;

        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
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
            Projectile.rotation += 0.35f;
            Lighting.AddLight(Projectile.Center, 1.0f, 0.2f, 1.0f);

            for (int i = 0; i < 18; i++)
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                float radius = Main.rand.NextFloat(30f, 200f);
                Vector2 spawnPos = Projectile.Center + angle.ToRotationVector2() * radius;
                Vector2 inwardVel = (Projectile.Center - spawnPos).SafeNormalize(Vector2.Zero) * 12f;

                int dustType = Main.rand.Next(3) switch
                {
                    0 => DustID.Shadowflame,
                    1 => DustID.PurpleTorch,
                    _ => DustID.BlueTorch
                };

                Dust d = Dust.NewDustPerfect(spawnPos, dustType, inwardVel, 100, default, 2.4f);
                d.noGravity = true;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && !npc.friendly && !npc.boss && npc.Distance(Projectile.Center) < 520f)
                {
                    Vector2 pull = (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 1.8f;
                    npc.velocity += pull;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D ring = TextureAssets.Projectile[ProjectileID.NebulaArcanum].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = ring.Size() / 2f;
            float fade = Math.Min(1f, Projectile.timeLeft / 25f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Main.spriteBatch.Draw(ring, drawPos, null, Color.Purple * (fade * 0.9f), Projectile.rotation, origin, 4.2f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(ring, drawPos, null, Color.Cyan * (fade * 0.6f), -Projectile.rotation * 1.4f, origin, 3.2f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(ring, drawPos, null, Color.Magenta * (fade * 0.8f), Projectile.rotation * 1.8f, origin, 2.4f, SpriteEffects.None, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Main.spriteBatch.Draw(ring, drawPos, null, Color.Black * fade, 0f, origin, 1.5f, SpriteEffects.None, 0f);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 360);
        }
    }
}
