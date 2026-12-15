using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 音效：运行时合成音调，不依赖导出工程里可能失效的 AudioClip 引用。
///
/// 用 AudioClip.Create 现场生成短波形，覆盖扫码、收款、错误、抓小偷等提示音。
/// </summary>
public class SMAudio : MonoBehaviour
{
    public static SMAudio Instance { get; private set; }

    [Range(0f, 1f)] public float volume = 0.5f;

    private AudioSource _src;
    private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

    private const int SampleRate = 44100;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        _src = gameObject.AddComponent<AudioSource>();
        _src.playOnAwake = false;
        _src.spatialBlend = 0f;
        _src.volume = volume;

        BuildClips();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMAudio>() != null) return;
        var go = new GameObject("SM Audio");
        go.AddComponent<SMAudio>();
    }

    // ---------------- 生成音色 ----------------

    private void BuildClips()
    {
        // 扫码：高频短哔
        _clips["scan"] = MakeTone("scan", 0.09f, 1760f, 0.35f, ToneShape.Square);
        // 收款：双音上行
        _clips["pay"] = MakeChord("pay", 0.28f, new[] { 880f, 1320f }, 0.4f);
        // 错误/嫌贵：低频短音
        _clips["deny"] = MakeTone("deny", 0.16f, 220f, 0.35f, ToneShape.Saw);
        // 抓到小偷：低沉双音
        _clips["catch"] = MakeChord("catch", 0.35f, new[] { 330f, 247f }, 0.45f);
        // 上架/补货：轻快
        _clips["stock"] = MakeTone("stock", 0.12f, 990f, 0.25f, ToneShape.Sine);
        // 日结算：长和弦
        _clips["dayend"] = MakeChord("dayend", 0.9f, new[] { 523f, 659f, 784f }, 0.35f);
    }

    private enum ToneShape { Sine, Square, Saw }

    private AudioClip MakeTone(string name, float dur, float freq, float amp, ToneShape shape)
    {
        int n = Mathf.Max(1, (int)(SampleRate * dur));
        var data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            float phase = t * freq;
            float v;

            switch (shape)
            {
                case ToneShape.Square:
                    v = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * phase));
                    break;
                case ToneShape.Saw:
                    v = 2f * (phase - Mathf.Floor(phase + 0.5f));
                    break;
                default:
                    v = Mathf.Sin(2f * Mathf.PI * phase);
                    break;
            }

            // 包络：快起慢落，避免爆音
            float env = Mathf.Min(1f, i / (SampleRate * 0.005f)) *
                        Mathf.Pow(1f - (float)i / n, 1.8f);
            data[i] = v * env * amp;
        }

        var clip = AudioClip.Create(name, n, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip MakeChord(string name, float dur, float[] freqs, float amp)
    {
        int n = Mathf.Max(1, (int)(SampleRate * dur));
        var data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            float v = 0f;
            for (int k = 0; k < freqs.Length; k++)
            {
                // 每个音依次进入，做出"叮—咚"的感觉
                float delay = k * 0.08f;
                if (t < delay) continue;
                float local = t - delay;
                v += Mathf.Sin(2f * Mathf.PI * freqs[k] * local);
            }
            v /= freqs.Length;

            float env = Mathf.Min(1f, i / (SampleRate * 0.006f)) *
                        Mathf.Pow(1f - (float)i / n, 1.6f);
            data[i] = v * env * amp;
        }

        var clip = AudioClip.Create(name, n, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // ---------------- 播放 ----------------

    public void Play(string key, float pitch = 1f)
    {
        if (_src == null) return;
        if (!_clips.TryGetValue(key, out var clip) || clip == null) return;

        _src.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
        _src.PlayOneShot(clip, volume);
    }

    public void Scan() => Play("scan", Random.Range(0.96f, 1.05f));
    public void Pay() => Play("pay");
    public void Deny() => Play("deny");
    public void Catch() => Play("catch");
    public void Stock() => Play("stock");
    public void DayEnd() => Play("dayend");
}