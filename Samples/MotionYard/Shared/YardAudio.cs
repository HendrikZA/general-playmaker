using UnityEngine;

namespace Kitawolf.Yard
{
    // Presentation only. The FSM and physics still decide what happened.
    public sealed class YardAudio : MonoBehaviour
    {
        [Range(0,1)] public float music = .24f;
        [Range(0,1)] public float ambience = .15f;
        [Range(0,1)] public float effects = .78f;
        public enum Cue { Garden, Water, Roll, Brush, Grip, Release, Reset, Retry, Success,
                          Racket, Bounce, Sweep, Pins, Wood, Drop, Cast, Jingle, Splash }
        [HideInInspector] public AudioClip[] clips;
        const int PoolSize = 6;
        readonly AudioSource[] voices = new AudioSource[PoolSize];
        readonly float[] gains = new float[PoolSize];
        float[] next;
        AudioSource song, water, movement;
        float moving, groundedUntil;
        bool struck;
        int cursor;

        AudioSource Source(string label, float spatial)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = spatial;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1;
            source.maxDistance = 30;
            source.dopplerLevel = 0;
            return source;
        }

        void Awake()
        {
            next = new float[clips.Length];
            song = Source("Guitar", 0);
            water = Source("Fountain", 0);
            movement = Source("Moving tool or ball", .65f);
            for (int i = 0; i < voices.Length; i++) voices[i] = Source("Effect " + i, .55f);
        }

        void OnEnable()
        {
            Loop(song, Cue.Garden, music);
            Loop(water, Cue.Water, ambience);
        }

        void OnDisable()
        {
            song.Stop();
            water.Stop();
            Clear();
        }

        void Loop(AudioSource source, Cue cue, float gain)
        {
            source.loop = true;
            source.volume = gain;
            source.clip = clips[(int)cue];
            source.Play();
        }

        void Update()
        {
            if (effects <= 0) movement.volume = 0;
            song.volume = music;
            water.volume = ambience;
            for (int i = 0; i < voices.Length; i++) voices[i].volume = gains[i] * effects;
        }

        public void Clear()
        {
            if (!movement) return;
            movement.Stop();
            movement.volume = 0;
            foreach (var voice in voices) voice.Stop();
            groundedUntil = moving = 0;
            struck = false;
        }

        public void Play(Cue cue, Vector3 position, float gain = .36f, float gap = .105f, float pitch = 1)
        {
            int index = (int)cue;
            if (!isActiveAndEnabled || effects <= 0 || Time.unscaledTime < next[index]) return;
            next[index] = Time.unscaledTime + gap;
            int i = cursor;
            cursor = (cursor + 1) % PoolSize;
            var source = voices[i];
            source.Stop();
            source.transform.position = position;
            source.clip = clips[index];
            source.pitch = pitch;
            gains[i] = gain;
            source.volume = gain * effects;
            source.Play();
        }

        public void Enter(int station, string state, Vector3 hand, YardBridge site)
        {
            if (state == "Miss" || state == "Interrupted" || state == "Paused")
                Play(Cue.Retry, hand);
            if (state == "Repeat" || state == "Replay") Play(Cue.Release, hand, .27f);
            if (state == "Cast") Play(Cue.Cast, site.ball.position, .44f);
            if (state != "Success") return;
            switch (station)
            {
                case 1: Play(Cue.Sweep, hand, .5f); break;
                case 2: Play(Cue.Racket, site.ball.position, .72f); break;
                case 5: Play(Cue.Jingle, hand, .58f); break;
                case 7: Play(Cue.Splash, site.transform.position + Vector3.up * .45f, .66f); break;
                default: Play(Cue.Success, hand, station == 3 ? .19f : .36f); break;
            }
        }

        // A moving point drives one continuous sound. Stop it as soon as the tool lifts.
        public void Motion(Cue cue, Vector3 point, float speed)
        {
            if (!isActiveAndEnabled) return;
            bool roll = cue == Cue.Roll;
            if (roll && Time.time > groundedUntil) speed = 0;
            float amount = Mathf.Clamp01(speed / (roll ? 6 : .85f));
            moving = Mathf.MoveTowards(moving, amount, Time.deltaTime * 12);
            if (moving < .005f || effects <= 0)
            {
                if (movement.isPlaying) movement.Stop();
                movement.volume = 0;
                return;
            }
            movement.transform.position = point;
            movement.pitch = Mathf.Lerp(.72f, 1.15f, moving);
            movement.volume = effects * moving * (roll ? .48f : .23f);
            if (!movement.isPlaying) Loop(movement, cue, movement.volume);
        }

        public void Lane(Vector3 point, float impact)
        {
            groundedUntil = Time.time + .085f;
            if (!struck && impact > .65f) Play(Cue.Drop, point, .48f, .28f);
        }

        public void Pin(Vector3 point, float speed, bool ball)
        {
            if (speed < .85f) return;
            if (ball && !struck)
            {
                struck = true;
                Play(Cue.Pins, point, .88f, .4f);
            }
            else if (struck && speed > 1.25f)
                Play(Cue.Wood, point, Mathf.Min(.29f, .055f * speed), .125f, .9f + Mathf.Min(speed, 6) * .04f);
        }
    }
}
