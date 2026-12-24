#if TRAINER_INTEGRATED && TRAINER_115
using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Saves;
using TrainerMod.Content;

namespace TrainerMod.Patches;

[HarmonyPatch(typeof(NAudioManager), nameof(NAudioManager.PlayOneShot),
    new[] { typeof(string), typeof(Dictionary<string, float>), typeof(float) })]
[HarmonyPriority(Priority.First)]
internal static class TrainerSelectAudio
{
    private static bool Prefix(NAudioManager __instance, string path, float volume)
    {
        if (path != Trainer.SelectEvent && path != Trainer.TransitionEvent) return true;

        // Reuse one player so confirming immediately cuts off the whistle's echo.
        const string name = "TrainerCharacterSfx";
        bool selecting = path == Trainer.SelectEvent;
        string file = selecting ? "trainer_select.wav" : "trainer_transition.wav";
        var stream = ResourceLoader.Load<AudioStream>(Trainer.ResourceRoot + "/sounds/" + file);
        if (stream == null) return false;
        var player = __instance.GetNodeOrNull<AudioStreamPlayer>(name);
        if (player == null)
        {
            player = new AudioStreamPlayer { Name = name, MaxPolyphony = 1 };
            __instance.AddChild(player);
        }

        // The game applies its squared volume sliders in FMOD, outside Godot's mixer.
        var settings = SaveManager.Instance.SettingsSave;
        float gain = settings.VolumeMaster * settings.VolumeSfx;
        player.Stop();
        if (gain > 0 && volume > 0)
        {
            player.Stream = stream;
            float db = Mathf.LinearToDb(volume * gain * gain);
            // Leave peak headroom for both the whistle and the wolf growl.
            player.VolumeDb = selecting ? Mathf.Min(db + 9f, 6.5f) : Mathf.Min(db + 6f, 0f);
            player.Play();
        }
        return false;
    }
}
#endif
