#if UNITY_EDITOR || BELL_REHEARSAL
using System;
using UnityEngine;

namespace FallenBell
{
    // Sends only normal controls. No teleports, invulnerability or resource awards.
    public sealed class Rehearsal
    {
        private Ledge destination;
        private float takeoff;
        private int airborne;
        private int healLock;

        public PlayerInput Read(Journey game)
        {
            var hero = game.Hero;
            var map = game.Map;
            float x = hero.Position.x;
            var keys = new PlayerInput { Move = 1, Interact = game.AtExit };

            if (healLock > 0)
            {
                healLock--;
            }
            if (hero.Ground != null && hero.Ground.Safe && hero.Life.Health <= 70
                && hero.Life.Souls >= Life.MendCost && healLock == 0 && hero.Swing == 0)
            {
                keys.Heal = true;
                healLock = 60;
            }

            Enemy foe = null;
            float nearest = 6;
            foreach (var enemy in map.Enemies)
            {
                if (enemy.Dead || (enemy.Boss && !game.InArena) || enemy.Home.Right < game.MinX)
                {
                    continue;
                }
                float dx = Mathf.Abs(enemy.Position.x - x);
                if (dx < nearest && x >= enemy.Home.Left - 0.05f && x <= enemy.Home.Right)
                {
                    nearest = dx;
                    foe = enemy;
                }
            }

            if (hero.Ground?.Kind == Surface.Perch && hero.Ground.Right - x < 0.6f)
            {
                return new PlayerInput { Down = true, Jump = true };
            }
            if (foe != null)
            {
                if (hero.Ground?.Kind == Surface.Perch && foe.Position.y < hero.Position.y)
                {
                    return new PlayerInput { Down = true, Jump = true };
                }
                float towards = foe.Position.x - x;
                keys.Move = nearest > 1.21f || hero.Facing * towards < 0 ? Math.Sign(towards) : 0;
                keys.Attack = nearest < 1.72f + foe.Radius && !keys.Heal;
                if (foe.Action == Intent.Prepare && foe.Duration - foe.Age == 11
                    && nearest < (foe.Boss || foe.Archer ? 5 : 2.1f) && hero.Ground != null)
                {
                    keys.Jump = true;
                }
                if (foe.Sweep && foe.Action == Intent.Prepare && foe.Duration - foe.Age == 3)
                {
                    keys.Dash = true;
                }
                foreach (var shot in game.Projectiles)
                {
                    if (shot.Warning == 0 && Mathf.Abs(shot.Position.x - x) < 1.65f
                        && hero.Ground != null && shot.Kind != Attack.Stone)
                    {
                        keys.Jump = true;
                    }
                }
                return keys;
            }
            if (game.InArena)
            {
                keys.Move = Math.Sign(map.Boss.Position.x - x);
                return keys;
            }
            var ground = hero.Ground;
            if (ground != null)
            {
                airborne = 0;
                destination = null;
                foreach (var thorn in map.Thorns)
                {
                    float ahead = thorn.x - x;
                    if (ahead > 1.89f && ahead <= 2.02f)
                    {
                        keys.Jump = true;
                    }
                }
                if (ground.Kind != Surface.Perch && ground.Right - x <= 0.48f && (x < map.Arena || map.Boss.Dead))
                {
                    foreach (var next in map.Ground)
                    {
                        if (next.Left > ground.Right && next.Kind != Surface.Perch)
                        {
                            destination = next;
                            break;
                        }
                    }
                    if (destination != null)
                    {
                        if (destination.Gone || (destination.Left - x > 3.65f && hero.Life.Souls < 10))
                        {
                            keys.Move = 0;
                        }
                        else
                        {
                            keys.Jump = true;
                            takeoff = x;
                        }
                    }
                }
            }
            else
            {
                airborne++;
                if (destination != null)
                {
                    if (destination.Left - takeoff > 3.85f && airborne == 24)
                    {
                        keys.Jump = true;
                    }
                    if (hero.Velocity.y < 0 && hero.Position.y < destination.Y + 0.68f
                        && x < destination.Left - 0.2f && hero.AirJump)
                    {
                        keys.Jump = true;
                    }
                    if (x > destination.Center - 0.2f)
                    {
                        keys.Move = 0;
                    }
                }
            }
            if (game.AtExit)
            {
                keys.Move = 0;
            }
            return keys;
        }
    }
}
#endif
