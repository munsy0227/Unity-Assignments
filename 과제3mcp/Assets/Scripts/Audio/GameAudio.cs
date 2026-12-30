using UnityEngine;

namespace RebornBoss
{
    internal sealed class GameAudio
    {
        private readonly AudioClip[] clips;
        private readonly AudioSource music;
        private readonly AudioSource[] effects;

        public GameAudio(GameObject owner, AudioClip[] clips)
        {
            this.clips = clips;
            music = owner.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            effects = new AudioSource[clips.Length];
        }

        public void PlayMusic(Sound track)
        {
            var clip = clips[(int)track];
            if (music.clip == clip && music.isPlaying)
            {
                return;
            }
            music.clip = clip;
            music.Play();
        }

        public void PlayStage(int stage, bool boss)
        {
            PlayMusic(stage switch
            {
                1 => boss ? Sound.Boss : Sound.Forest,
                2 => boss ? Sound.VivianBoss : Sound.Lake,
                _ => boss ? Sound.EleanorBoss : Sound.Shrine
            });
        }

        public void Play(Sound id)
        {
            int index = (int)id;
            if (effects[index] == null)
            {
                effects[index] = music.gameObject.AddComponent<AudioSource>();
                effects[index].playOnAwake = false;
                effects[index].clip = clips[index];
            }
            if (id == Sound.Clear)
            {
                music.Stop();
            }
            // Overlapping instances of the same effect would drown out the other cues.
            if (!effects[index].isPlaying)
            {
                effects[index].Play();
            }
        }

        public void PlayEvents(BattleEvent events)
        {
            if ((events & BattleEvent.Shot) != 0)
            {
                Play(Sound.Shot);
            }
            if ((events & BattleEvent.Hit) != 0)
            {
                Play(Sound.Hit);
            }
            if ((events & BattleEvent.EnemyDown) != 0)
            {
                Play(Sound.EnemyDown);
            }
            if ((events & BattleEvent.Bomb) != 0)
            {
                Play(Sound.Bomb);
            }
            if ((events & BattleEvent.ItemCollected) != 0)
            {
                Play(Sound.MenuMove);
            }
        }
    }
}
