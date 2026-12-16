using System.IO;
using UnityEditor;
using UnityEngine;

public static class AudioGeneratorTool
{
    private const int SampleRate = 44100;
    private const string OutputFolder = "Assets/!Game/Art/Audio";
    private const float TwoPi = Mathf.PI * 2f;

    [MenuItem("Tools/CatRunner2D/Generate Cozy Audio")]
    public static void GenerateAllAudio()
    {
        Directory.CreateDirectory(OutputFolder);

        SaveWav("sfx_ui_click.wav", GenerateUiClick());
        SaveWav("sfx_menu_cat_poke.wav", GenerateSoftMeow(0.32f, 390f, 610f, 340f));
        SaveWav("sfx_table_whoosh.wav", GenerateSoftWhoosh());

        SaveWav("sfx_tool_grab.wav", GenerateSoftPop(0.085f, 260f, 640f, 0.48f));
        SaveWav("sfx_tool_release.wav", GenerateElasticReturn());

        SaveWav("sfx_rub_hungry.wav", GenerateSoftNibble());
        SaveWav("sfx_rub_messy.wav", GenerateSoftBrush());
        SaveWav("sfx_rub_dirty.wav", GenerateSoapBubble());

        SaveWav("sfx_wrong_tool.wav", GenerateSoftWrong());
        SaveWav("sfx_problem_resolved.wav", GenerateWarmChime(new[] { 523.25f, 659.25f, 783.99f, 1046.50f }, 0.075f, 0.45f));
        SaveWav("sfx_cat_solved.wav", GenerateCatSolved());
        SaveWav("sfx_coins.wav", GenerateWarmChime(new[] { 987.77f, 1318.51f }, 0.085f, 0.42f));
        SaveWav("sfx_cat_failed.wav", GenerateSoftMeow(0.45f, 440f, 470f, 210f));
        SaveWav("sfx_game_over.wav", GenerateWarmChime(new[] { 493.88f, 440.00f, 392.00f, 329.63f }, 0.16f, 0.4f));
        SaveWav("sfx_purchase.wav", GenerateWarmChime(new[] { 523.25f, 659.25f, 783.99f, 987.77f, 1318.51f }, 0.07f, 0.45f));

        SaveWav("bgm_cozy_loop.wav", GenerateCozyMarimbaLoop());

        AssetDatabase.Refresh();
        Debug.Log("[CatRunner2D] Все 16 чистых cozy-аудиофайлов (без 8-bit) сгенерированы в Assets/!Game/Art/Audio!");
    }

    private static float[] GenerateUiClick()
    {
        return GenerateSoftPop(0.065f, 480f, 880f, 0.42f);
    }

    private static float[] GenerateSoftPop(float duration, float startFreq, float endFreq, float volume)
    {
        float[] samples = new float[(int)(SampleRate * duration)];
        float phase = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float smooth = 1f - Mathf.Pow(1f - progress, 2.5f);
            float frequency = Mathf.Lerp(startFreq, endFreq, smooth);
            float envelope = SmoothAttackDecay(progress, 0.1f, 7.5f);

            phase += frequency / SampleRate;
            float tone = Mathf.Sin(phase * TwoPi) * 0.85f + Mathf.Sin(phase * TwoPi * 2f) * 0.15f;
            samples[index] = tone * envelope * volume;
        }

        return samples;
    }

    private static float[] GenerateSoftWhoosh()
    {
        float duration = 0.42f;
        float[] samples = new float[(int)(SampleRate * duration)];
        float lowPass1 = 0f;
        float lowPass2 = 0f;
        float tonePhase = 0f;
        System.Random random = new System.Random(17);

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float envelope = Mathf.Sin(progress * Mathf.PI);
            float whiteNoise = (float)(random.NextDouble() * 2.0 - 1.0);

            float cutoff = Mathf.Lerp(0.08f, 0.015f, progress);
            lowPass1 = LowPass(lowPass1, whiteNoise, cutoff);
            lowPass2 = LowPass(lowPass2, lowPass1, cutoff);

            tonePhase += Mathf.Lerp(220f, 95f, progress) / SampleRate;
            float warmAir = Mathf.Sin(tonePhase * TwoPi) * 0.18f;

            samples[index] = (lowPass2 * 1.8f + warmAir) * envelope * 0.45f;
        }

        return samples;
    }

    private static float[] GenerateElasticReturn()
    {
        float duration = 0.16f;
        float[] samples = new float[(int)(SampleRate * duration)];
        float phase = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float bounce = Mathf.Sin(progress * Mathf.PI * 3.5f) * 55f * (1f - progress);
            float frequency = Mathf.Lerp(430f, 270f, progress) + bounce;
            float envelope = SmoothAttackDecay(progress, 0.08f, 5.5f);

            phase += frequency / SampleRate;
            float tone = Mathf.Sin(phase * TwoPi) * 0.82f + Mathf.Sin(phase * TwoPi * 2f) * 0.18f;
            samples[index] = tone * envelope * 0.4f;
        }

        return samples;
    }

    private static float[] GenerateSoftNibble()
    {
        float duration = 0.08f;
        float[] samples = new float[(int)(SampleRate * duration)];
        float phase = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float frequency = Mathf.Lerp(320f, 540f, Mathf.Sin(progress * Mathf.PI));
            float envelope = SmoothAttackDecay(progress, 0.15f, 7f);

            phase += frequency / SampleRate;
            float tone = Mathf.Sin(phase * TwoPi) * 0.78f + Mathf.Sin(phase * TwoPi * 2f) * 0.22f;
            samples[index] = tone * envelope * 0.35f;
        }

        return samples;
    }

    private static float[] GenerateSoftBrush()
    {
        float duration = 0.11f;
        float[] samples = new float[(int)(SampleRate * duration)];
        float lowPass1 = 0f;
        float lowPass2 = 0f;
        System.Random random = new System.Random(42);

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float envelope = Mathf.Sin(progress * Mathf.PI);
            float noise = (float)(random.NextDouble() * 2.0 - 1.0);

            lowPass1 = LowPass(lowPass1, noise, 0.12f);
            lowPass2 = LowPass(lowPass2, lowPass1, 0.12f);
            samples[index] = lowPass2 * envelope * 0.65f;
        }

        return samples;
    }

    private static float[] GenerateSoapBubble()
    {
        float duration = 0.095f;
        float[] samples = new float[(int)(SampleRate * duration)];
        float phase = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float frequency = Mathf.Lerp(380f, 1080f, progress * progress);
            float envelope = SmoothAttackDecay(progress, 0.12f, 6.5f);

            phase += frequency / SampleRate;
            samples[index] = Mathf.Sin(phase * TwoPi) * envelope * 0.38f;
        }

        return samples;
    }

    private static float[] GenerateSoftWrong()
    {
        return GenerateWarmChime(new[] { 246.94f, 196.00f }, 0.09f, 0.36f);
    }

    private static float[] GenerateCatSolved()
    {
        float[] meow = GenerateSoftMeow(0.24f, 460f, 690f, 520f);
        float[] chime = GenerateWarmChime(new[] { 659.25f, 783.99f, 1046.50f, 1318.51f }, 0.075f, 0.42f);

        int overlapSamples = (int)(SampleRate * 0.09f);
        int totalLength = meow.Length + chime.Length - overlapSamples;
        float[] result = new float[totalLength];

        for (int index = 0; index < meow.Length; index++)
        {
            result[index] += meow[index];
        }

        int chimeStart = meow.Length - overlapSamples;
        for (int index = 0; index < chime.Length; index++)
        {
            result[chimeStart + index] = Mathf.Clamp(result[chimeStart + index] + chime[index], -0.95f, 0.95f);
        }

        return result;
    }

    private static float[] GenerateSoftMeow(float duration, float startFreq, float peakFreq, float endFreq)
    {
        float[] samples = new float[(int)(SampleRate * duration)];
        float phase = 0f;

        for (int index = 0; index < samples.Length; index++)
        {
            float progress = index / (float)samples.Length;
            float frequency = progress < 0.45f
                ? Mathf.Lerp(startFreq, peakFreq, Mathf.Sin((progress / 0.45f) * Mathf.PI * 0.5f))
                : Mathf.Lerp(peakFreq, endFreq, (progress - 0.45f) / 0.55f);

            float vibrato = Mathf.Sin(progress * Mathf.PI * 7f) * 8f;
            float envelope = SmoothAttackDecay(progress, 0.14f, 3.4f);

            phase += (frequency + vibrato) / SampleRate;
            float voice = Mathf.Sin(phase * TwoPi) * 0.72f
                        + Mathf.Sin(phase * TwoPi * 2f) * 0.22f
                        + Mathf.Sin(phase * TwoPi * 3f) * 0.06f;

            samples[index] = voice * envelope * 0.45f;
        }

        return samples;
    }

    private static float[] GenerateWarmChime(float[] frequencies, float noteSpacing, float volume)
    {
        int stepSamples = (int)(SampleRate * noteSpacing);
        int noteTailSamples = (int)(SampleRate * 0.28f);
        float[] samples = new float[(frequencies.Length - 1) * stepSamples + noteTailSamples];

        for (int noteIndex = 0; noteIndex < frequencies.Length; noteIndex++)
        {
            float frequency = frequencies[noteIndex];
            int startSample = noteIndex * stepSamples;
            float phaseA = 0f;
            float phaseB = 0f;

            for (int localIndex = 0; localIndex < noteTailSamples; localIndex++)
            {
                float progress = localIndex / (float)noteTailSamples;
                float envelope = SmoothAttackDecay(progress, 0.04f, 5.2f);

                phaseA += frequency / SampleRate;
                phaseB += (frequency * 1.003f) / SampleRate;

                float tone = (Mathf.Sin(phaseA * TwoPi) + Mathf.Sin(phaseB * TwoPi)) * 0.42f
                           + Mathf.Sin(phaseA * TwoPi * 2f) * 0.14f
                           + Mathf.Sin(phaseA * TwoPi * 3f) * 0.04f;

                int targetIndex = startSample + localIndex;
                samples[targetIndex] = Mathf.Clamp(samples[targetIndex] + tone * envelope * volume, -0.95f, 0.95f);
            }
        }

        return samples;
    }

    private static float[] GenerateCozyMarimbaLoop()
    {
        float stepDuration = 0.25f;
        int totalSteps = 32;
        int samplesPerStep = (int)(stepDuration * SampleRate);
        int totalSamples = totalSteps * samplesPerStep;
        float[] samples = new float[totalSamples];

        float[] melodyNotes =
        {
            523.25f, 0f, 659.25f, 783.99f, 659.25f, 0f, 587.33f, 523.25f,
            440.00f, 0f, 523.25f, 659.25f, 587.33f, 0f, 493.88f, 392.00f,
            523.25f, 0f, 659.25f, 880.00f, 783.99f, 0f, 659.25f, 587.33f,
            523.25f, 587.33f, 659.25f, 0f, 587.33f, 0f, 523.25f, 0f
        };

        float[] bassNotes =
        {
            130.81f, 0f, 196.00f, 0f, 130.81f, 0f, 196.00f, 0f,
            174.61f, 0f, 220.00f, 0f, 196.00f, 0f, 146.83f, 0f,
            130.81f, 0f, 196.00f, 0f, 174.61f, 0f, 220.00f, 0f,
            196.00f, 0f, 146.83f, 0f, 130.81f, 0f, 196.00f, 0f
        };

        int noteTail = (int)(SampleRate * 0.42f);

        for (int stepIndex = 0; stepIndex < totalSteps; stepIndex++)
        {
            int stepStart = stepIndex * samplesPerStep;

            if (melodyNotes[stepIndex] > 0f)
            {
                AddMarimbaNote(samples, stepStart, noteTail, melodyNotes[stepIndex], 0.18f, totalSamples);
            }

            if (bassNotes[stepIndex] > 0f)
            {
                AddWarmBassNote(samples, stepStart, (int)(SampleRate * 0.48f), bassNotes[stepIndex], 0.22f, totalSamples);
            }
        }

        return samples;
    }

    private static void AddMarimbaNote(float[] buffer, int startSample, int length, float frequency, float volume, int loopLength)
    {
        float phaseA = 0f;
        float phaseB = 0f;

        for (int index = 0; index < length; index++)
        {
            float progress = index / (float)length;
            float envelope = SmoothAttackDecay(progress, 0.03f, 5.5f);

            phaseA += frequency / SampleRate;
            phaseB += (frequency * 1.002f) / SampleRate;

            float tone = (Mathf.Sin(phaseA * TwoPi) + Mathf.Sin(phaseB * TwoPi)) * 0.44f
                       + Mathf.Sin(phaseA * TwoPi * 2f) * 0.12f;

            int target = (startSample + index) % loopLength;
            buffer[target] = Mathf.Clamp(buffer[target] + tone * envelope * volume, -0.9f, 0.9f);
        }
    }

    private static void AddWarmBassNote(float[] buffer, int startSample, int length, float frequency, float volume, int loopLength)
    {
        float phase = 0f;

        for (int index = 0; index < length; index++)
        {
            float progress = index / (float)length;
            float envelope = SmoothAttackDecay(progress, 0.05f, 3.8f);

            phase += frequency / SampleRate;
            float tone = Mathf.Sin(phase * TwoPi) * 0.85f + Mathf.Sin(phase * TwoPi * 2f) * 0.15f;

            int target = (startSample + index) % loopLength;
            buffer[target] = Mathf.Clamp(buffer[target] + tone * envelope * volume, -0.9f, 0.9f);
        }
    }

    private static float LowPass(float previous, float current, float alpha)
    {
        return previous + alpha * (current - previous);
    }

    private static float SmoothAttackDecay(float progress, float attackPortion, float decayRate)
    {
        if (progress < attackPortion)
        {
            float normalizedAttack = progress / attackPortion;
            return normalizedAttack * normalizedAttack * (3f - 2f * normalizedAttack);
        }

        float decayProgress = (progress - attackPortion) / (1f - attackPortion);
        return Mathf.Exp(-decayProgress * decayRate);
    }

    private static void SaveWav(string fileName, float[] samples)
    {
        string fullPath = Path.Combine(OutputFolder, fileName);
        using FileStream stream = new FileStream(fullPath, FileMode.Create);
        using BinaryWriter writer = new BinaryWriter(stream);

        int byteRate = SampleRate * 2;
        int dataSize = samples.Length * 2;

        writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataSize);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));

        writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(SampleRate);
        writer.Write(byteRate);
        writer.Write((short)2);
        writer.Write((short)16);

        writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        writer.Write(dataSize);

        for (int index = 0; index < samples.Length; index++)
        {
            short pcmSample = (short)Mathf.Clamp(samples[index] * short.MaxValue, short.MinValue, short.MaxValue);
            writer.Write(pcmSample);
        }
    }
}
