using System;
using UnityEngine;

namespace RebornBoss
{
    // Indices match the original GameResources catalog and the Game prefab.
    internal enum Art
    {
        Title, Forest, LeonPortrait, LillianPortrait,
        Leon, PatrolFairy, PlayerShot, Lock, Hitbox, Lillian, EnemyPetal, EnemyOrb,
        Life, Bomb, Explosion, PlayerHit, BombEffect, White, LeonArt, LillianArt,
        VivianArt, EleanorArt, TitleAtmosphere, MistFamiliar, BarrierGuardian,
        Lake, Shrine, Ending, Vivian, Eleanor, VivianPortrait, EleanorPortrait,
        EnemyNeedle, BloomWisp, ThornFairy, LotusImp, ReedArcher, PaperFamiliar,
        MoonSentinel
    }

    internal enum Sound
    {
        Menu, Forest, Shot, MenuMove, MenuConfirm, Boss, Hit, EnemyDown, Bomb,
        Clear, Fail, Lake, Shrine, Ending, VivianBoss, EleanorBoss
    }

    [Serializable]
    internal sealed class GameMedia
    {
        public Texture2D[] images = Array.Empty<Texture2D>();
        public AudioClip[] sounds = Array.Empty<AudioClip>();
        public Font heading = null;
        public Font body = null;

        public Texture2D this[Art id] => images[(int)id];
    }
}
