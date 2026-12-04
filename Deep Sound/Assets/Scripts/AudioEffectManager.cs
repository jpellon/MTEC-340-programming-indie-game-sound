
using UnityEngine;

public static class AudioEffectManager
{
    public static void ApplyEffect(GameObject target, string effectType)
    {
        switch (effectType)
        {
            case "LowPass":

                AudioLowPassFilter lowPass =
                    target.GetComponent<AudioLowPassFilter>();

                if (lowPass == null)
                {
                    lowPass = target.AddComponent<AudioLowPassFilter>();
                }

                lowPass.cutoffFrequency = 800f;

                break;

            case "Reverb":

                AudioReverbFilter reverb =
                    target.GetComponent<AudioReverbFilter>();

                if (reverb == null)
                {
                    reverb = target.AddComponent<AudioReverbFilter>();
                }

                reverb.reverbPreset = AudioReverbPreset.Cave;

                break;

                case "Echo":

    AudioEchoFilter echo =
        target.GetComponent<AudioEchoFilter>();

    if (echo == null)
    {
        echo = target.AddComponent<AudioEchoFilter>();
    }

    echo.delay = 300f;
    echo.decayRatio = 0.5f;
    echo.wetMix = 0.5f;
    echo.dryMix = 1f;

    break;

    case "Distortion":

    AudioDistortionFilter distortion =
        target.GetComponent<AudioDistortionFilter>();

    if (distortion == null)
    {
        distortion = target.AddComponent<AudioDistortionFilter>();
    }

    distortion.distortionLevel = 0.5f;

    break;

    case "Chorus":

    AudioChorusFilter chorus =
        target.GetComponent<AudioChorusFilter>();

    if (chorus == null)
    {
        chorus = target.AddComponent<AudioChorusFilter>();
    }

    chorus.dryMix = 1.2f;
    chorus.wetMix1 = 0.8f;
    chorus.wetMix2 = 0.3f;
    chorus.wetMix3 = 0.2f;
    chorus.delay = 20f;
    chorus.rate = 0.8f;
    chorus.depth = 1f;

    break;
    case "HighPass":

    AudioHighPassFilter highPass =
        target.GetComponent<AudioHighPassFilter>();

    if (highPass == null)
    {
        highPass = target.AddComponent<AudioHighPassFilter>();
    }

    highPass.cutoffFrequency = 1500f;
    highPass.highpassResonanceQ = 1f;

    break;
    
    case "Pitch":

    AudioSource audioSource = target.GetComponent<AudioSource>();

    if (audioSource != null)
    {
        audioSource.pitch = 0.7f;
    }

    break;
        }
    }
}
