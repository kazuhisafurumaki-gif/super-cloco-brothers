using UnityEngine;
using UnityEditor;
using System.IO;

public static class SoundGenerator
{
    static readonly string soundFolder = "Assets/Resources";
    static readonly int sampleRate = 44100;

    public static AudioClip CreateJumpSound()
    {
        // ピッチが上がる短い音
        int samples = sampleRate / 5;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float freq = 400 + t * 2000;
            float vol = 1f - (float)i / samples;
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol * 0.5f;
        }
        return SaveClip("Jump", data);
    }

    public static AudioClip CreateCoinSound()
    {
        // 高いキラキラ音（2段階）
        int samples = sampleRate / 4;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float vol = 1f - (float)i / samples;
            float freq = i < samples / 2 ? 988f : 1319f; // B5 → E6
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol * 0.4f;
        }
        return SaveClip("Coin", data);
    }

    public static AudioClip CreateStompSound()
    {
        // 短い踏みつけ音
        int samples = sampleRate / 8;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float vol = 1f - (float)i / samples;
            float freq = 300 - t * 800;
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol * 0.6f;
        }
        return SaveClip("Stomp", data);
    }

    public static AudioClip CreateDeathSound()
    {
        // 下がっていく悲しい音
        int samples = sampleRate / 2;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float vol = 1f - (float)i / samples;
            float freq = 600 - t * 500;
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol * 0.5f;
        }
        return SaveClip("Death", data);
    }

    public static AudioClip CreateBlockSound()
    {
        // コンッという打撃音
        int samples = sampleRate / 10;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float vol = 1f - (float)i / samples;
            vol *= vol;
            data[i] = Mathf.Sin(2 * Mathf.PI * 250 * t) * vol * 0.6f
                     + Mathf.Sin(2 * Mathf.PI * 500 * t) * vol * 0.3f;
        }
        return SaveClip("Block", data);
    }

    public static AudioClip CreateClearSound()
    {
        // ファンファーレ風（上昇する和音）
        int samples = sampleRate;
        float[] data = new float[samples];
        float[] notes = { 523, 659, 784, 1047 }; // C5, E5, G5, C6
        int noteLen = samples / 4;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            int noteIdx = Mathf.Min(i / noteLen, 3);
            float freq = notes[noteIdx];
            float vol = 1f - (float)(i % noteLen) / noteLen * 0.3f;
            if (noteIdx == 3) vol = 1f - (float)(i - noteLen * 3) / noteLen;
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol * 0.4f
                     + Mathf.Sin(2 * Mathf.PI * freq * 1.5f * t) * vol * 0.2f;
        }
        return SaveClip("Clear", data);
    }

    public static AudioClip CreateDamageSound()
    {
        // ダメージ音（ピヨヨーンと下がる、少し長め）
        int samples = sampleRate * 2 / 3;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / samples;
            float vol = 1f - progress * 0.7f;
            float freq = 800 - progress * 600;
            // 揺れるような音
            float vibrato = Mathf.Sin(progress * 30f) * 80f;
            data[i] = Mathf.Sin(2 * Mathf.PI * (freq + vibrato) * t) * vol * 0.4f;
        }
        return SaveClip("Damage", data);
    }

    public static AudioClip CreatePowerUpSound()
    {
        // パワーアップ音（シュイーン↑）
        int samples = sampleRate / 3;
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / samples;
            float freq = 300 + progress * 1200;
            float vol = 1f - progress * 0.5f;
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol * 0.4f
                     + Mathf.Sin(2 * Mathf.PI * freq * 1.5f * t) * vol * 0.15f;
        }
        return SaveClip("PowerUp", data);
    }

    public static AudioClip CreateBGM()
    {
        // マリオ風の明るいループBGM（約4秒ループ）
        int totalSamples = sampleRate * 4;
        float[] data = new float[totalSamples];
        float bpm = 180f;
        float beatLen = 60f / bpm;
        int samplesPerBeat = (int)(sampleRate * beatLen);

        // メロディ（音符: 周波数, 長さ(拍)）
        float[][] melody = {
            new[]{ 523f, 0.5f }, // C5
            new[]{ 523f, 0.5f },
            new[]{ 0f,   0.5f }, // 休符
            new[]{ 523f, 0.5f },
            new[]{ 0f,   0.5f },
            new[]{ 415f, 0.5f }, // Ab4
            new[]{ 523f, 0.5f },
            new[]{ 0f,   0.5f },
            new[]{ 659f, 1.0f }, // E5
            new[]{ 0f,   0.5f },
            new[]{ 392f, 1.0f }, // G4
            new[]{ 0f,   0.5f },
            // 後半
            new[]{ 392f, 0.5f }, // G4
            new[]{ 0f,   0.5f },
            new[]{ 330f, 0.75f }, // E4
            new[]{ 440f, 0.75f }, // A4
            new[]{ 494f, 0.5f }, // B4
            new[]{ 466f, 0.25f }, // Bb4
            new[]{ 440f, 0.5f }, // A4
            new[]{ 392f, 0.5f }, // G4
            new[]{ 523f, 0.5f }, // C5
            new[]{ 659f, 0.5f }, // E5
            new[]{ 523f, 0.5f }, // C5
        };

        // ベースライン（シンプルな繰り返し）
        float[] bassNotes = { 131f, 165f, 175f, 131f, 165f, 196f, 175f, 131f }; // C3,E3,F3...
        int bassNoteLen = totalSamples / bassNotes.Length;

        // メロディ書き込み
        int pos = 0;
        foreach (var note in melody)
        {
            float freq = note[0];
            int len = (int)(note[1] * samplesPerBeat);
            if (pos + len > totalSamples) len = totalSamples - pos;

            for (int i = 0; i < len && pos + i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = 1f - (float)i / len * 0.4f; // 軽いフェードアウト
                if (freq > 0)
                {
                    data[pos + i] += Mathf.Sin(2 * Mathf.PI * freq * t) * 0.25f * env;
                    data[pos + i] += Mathf.Sin(2 * Mathf.PI * freq * 2 * t) * 0.08f * env; // 倍音
                }
            }
            pos += len;
        }

        // ベース書き込み
        for (int i = 0; i < totalSamples; i++)
        {
            int noteIdx = i / bassNoteLen;
            if (noteIdx >= bassNotes.Length) noteIdx = bassNotes.Length - 1;
            float freq = bassNotes[noteIdx];
            float t = (float)i / sampleRate;
            // 矩形波っぽいベース
            float wave = Mathf.Sin(2 * Mathf.PI * freq * t) > 0 ? 1f : -1f;
            data[i] += wave * 0.08f;
        }

        // クリッピング防止
        for (int i = 0; i < totalSamples; i++)
            data[i] = Mathf.Clamp(data[i], -1f, 1f);

        return SaveClip("BGM", data);
    }

    public static AudioClip CreateTitleBGM()
    {
        // 草原をイメージした壮大な協奏曲風BGM（8秒ループ）
        int totalSamples = sampleRate * 8;
        float[] data = new float[totalSamples];
        float bpm = 100f;
        float beatLen = 60f / bpm;
        int samplesPerBeat = (int)(sampleRate * beatLen);

        // メロディ（壮大で牧歌的）
        // C major → F major → G major → C major の王道進行
        float[][] melody = {
            // フレーズ1: 朝の草原（ゆったり上昇）
            new[]{ 523f, 1.5f }, // C5
            new[]{ 587f, 0.5f }, // D5
            new[]{ 659f, 1.5f }, // E5
            new[]{ 698f, 0.5f }, // F5
            new[]{ 784f, 2.0f }, // G5（伸ばす）
            new[]{ 0f,   0.5f }, // 休符
            // フレーズ2: 希望の予感
            new[]{ 784f, 1.0f }, // G5
            new[]{ 880f, 0.5f }, // A5
            new[]{ 784f, 0.5f }, // G5
            new[]{ 659f, 1.0f }, // E5
            new[]{ 523f, 1.0f }, // C5
            new[]{ 587f, 0.5f }, // D5
            new[]{ 523f, 1.5f }, // C5
            new[]{ 0f,   0.5f },
            // フレーズ3: 冒険への旅立ち
            new[]{ 392f, 0.5f }, // G4
            new[]{ 523f, 0.5f }, // C5
            new[]{ 659f, 0.5f }, // E5
            new[]{ 784f, 1.5f }, // G5
            new[]{ 880f, 1.0f }, // A5
            new[]{ 784f, 1.0f }, // G5
            new[]{ 659f, 1.5f }, // E5
            new[]{ 587f, 0.5f }, // D5
            new[]{ 523f, 2.0f }, // C5（締め）
        };

        // コード進行（ストリングス風パッド）
        float[][] chords = {
            // C major (0-4拍)
            new[]{ 131f, 165f, 196f, 4.0f },
            // F major (4-8拍)
            new[]{ 175f, 220f, 262f, 4.0f },
            // G major (8-12拍)
            new[]{ 196f, 247f, 294f, 4.0f },
            // C major (12-13.3拍)
            new[]{ 131f, 165f, 196f, 4.0f },
        };

        // ベースライン（オクターブ低い根音）
        float[][] bassLine = {
            new[]{ 65.4f, 4.0f },  // C2
            new[]{ 87.3f, 4.0f },  // F2
            new[]{ 98f,   4.0f },  // G2
            new[]{ 65.4f, 4.0f },  // C2
        };

        // メロディ書き込み（フルート風の柔らかい音色）
        int pos = 0;
        foreach (var note in melody)
        {
            float freq = note[0];
            int len = (int)(note[1] * samplesPerBeat);
            if (pos + len > totalSamples) len = totalSamples - pos;

            for (int i = 0; i < len && pos + i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                // アタックとリリース
                float env = 1f;
                int attack = sampleRate / 20;
                int release = sampleRate / 8;
                if (i < attack) env = (float)i / attack;
                if (i > len - release) env = (float)(len - i) / release;
                env = Mathf.Clamp01(env);

                if (freq > 0)
                {
                    // フルート風（基音 + 弱い倍音）
                    data[pos + i] += Mathf.Sin(2 * Mathf.PI * freq * t) * 0.2f * env;
                    data[pos + i] += Mathf.Sin(2 * Mathf.PI * freq * 2f * t) * 0.06f * env;
                    data[pos + i] += Mathf.Sin(2 * Mathf.PI * freq * 3f * t) * 0.02f * env;
                }
            }
            pos += len;
        }

        // コード書き込み（ストリングス風パッド）
        pos = 0;
        foreach (var chord in chords)
        {
            float root = chord[0], third = chord[1], fifth = chord[2];
            int len = (int)(chord[3] * samplesPerBeat);
            if (pos + len > totalSamples) len = totalSamples - pos;

            for (int i = 0; i < len && pos + i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = 1f;
                int attack = sampleRate / 4;
                int release = sampleRate / 4;
                if (i < attack) env = (float)i / attack;
                if (i > len - release) env = (float)(len - i) / release;
                env = Mathf.Clamp01(env);

                // ストリングス風（三和音、柔らかい波形）
                float wave = Mathf.Sin(2 * Mathf.PI * root * t) * 0.08f
                           + Mathf.Sin(2 * Mathf.PI * third * t) * 0.06f
                           + Mathf.Sin(2 * Mathf.PI * fifth * t) * 0.06f;
                data[pos + i] += wave * env;
            }
            pos += len;
        }

        // ベース書き込み
        pos = 0;
        foreach (var bass in bassLine)
        {
            float freq = bass[0];
            int len = (int)(bass[1] * samplesPerBeat);
            if (pos + len > totalSamples) len = totalSamples - pos;

            for (int i = 0; i < len && pos + i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = 1f;
                if (i < sampleRate / 10) env = (float)i / (sampleRate / 10);
                // 深みのあるベース
                data[pos + i] += Mathf.Sin(2 * Mathf.PI * freq * t) * 0.12f * env;
            }
            pos += len;
        }

        // アルペジオ装飾（ハープ風）
        float[][] arps = {
            new[]{ 262f, 330f, 392f, 523f }, // C
            new[]{ 349f, 440f, 523f, 698f }, // F
            new[]{ 392f, 494f, 587f, 784f }, // G
            new[]{ 262f, 330f, 392f, 523f }, // C
        };
        int arpBeatLen = samplesPerBeat / 2;
        for (int section = 0; section < 4; section++)
        {
            int sectionStart = section * 4 * samplesPerBeat;
            for (int beat = 0; beat < 8; beat++)
            {
                int noteIdx = beat % 4;
                float freq = arps[section][noteIdx];
                int start = sectionStart + beat * arpBeatLen;
                int len = arpBeatLen;

                for (int i = 0; i < len && start + i < totalSamples; i++)
                {
                    float t = (float)i / sampleRate;
                    float env = 1f - (float)i / len;
                    env *= env; // 指数減衰
                    data[start + i] += Mathf.Sin(2 * Mathf.PI * freq * t) * 0.05f * env;
                }
            }
        }

        // クリッピング防止
        for (int i = 0; i < totalSamples; i++)
            data[i] = Mathf.Clamp(data[i], -1f, 1f);

        return SaveClip("TitleBGM", data);
    }

    public static AudioClip CreateFireworkSound()
    {
        // ヒュー…ドン！
        int samples = sampleRate;
        float[] data = new float[samples];
        int riseEnd = samples / 2;
        // ヒュー（上昇音）
        for (int i = 0; i < riseEnd; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / riseEnd;
            float freq = 200 + progress * 2000;
            float vol = progress * 0.3f;
            data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * vol;
        }
        // ドン！（爆発）
        int burstLen = sampleRate / 4;
        for (int i = 0; i < burstLen && riseEnd + i < samples; i++)
        {
            float progress = (float)i / burstLen;
            float vol = (1f - progress) * 0.7f;
            // ノイズ + 低音
            data[riseEnd + i] = (Random.Range(-1f, 1f) * vol * 0.5f)
                + Mathf.Sin(2 * Mathf.PI * 80 * (float)i / sampleRate) * vol;
        }
        return SaveClip("Firework", data);
    }

    public static void GenerateAllSounds()
    {
        CreateJumpSound(); CreateCoinSound(); CreateStompSound();
        CreateDeathSound(); CreateBlockSound(); CreateClearSound();
        CreateDamageSound(); CreatePowerUpSound();
        CreateBGM(); CreateTitleBGM(); CreateFireworkSound();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    static AudioClip SaveClip(string name, float[] data)
    {
        if (!Directory.Exists(soundFolder))
            Directory.CreateDirectory(soundFolder);

        string path = $"{soundFolder}/{name}.wav";

        // WAVファイルとして保存
        using (var stream = new FileStream(path, FileMode.Create))
        using (var writer = new BinaryWriter(stream))
        {
            int byteRate = sampleRate * 2; // 16bit mono
            int dataSize = data.Length * 2;

            // WAV header
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);           // chunk size
            writer.Write((short)1);     // PCM
            writer.Write((short)1);     // mono
            writer.Write(sampleRate);
            writer.Write(byteRate);
            writer.Write((short)2);     // block align
            writer.Write((short)16);    // bits per sample
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);

            foreach (float sample in data)
            {
                short s = (short)(Mathf.Clamp(sample, -1f, 1f) * 32767);
                writer.Write(s);
            }
        }

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }
}
