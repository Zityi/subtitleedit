using Nikse.SubtitleEdit.Features.Main;
using Nikse.SubtitleEdit.Logic.Config;
using Nikse.SubtitleEdit.Logic.Media;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nikse.SubtitleEdit.Features.Assa.AssaApplyAdvancedEffect.Effects;

public abstract class AdvancedEffectTextAnimation : IAdvancedEffectDisplay
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public bool UsesAudio => false;
    public override string ToString() => Name;

    protected abstract string MakeTags(string header, SubtitleLineViewModel line, int durationMs);

    public List<SubtitleLineViewModel> ApplyEffect(string header, List<SubtitleLineViewModel> subtitles, int width, int height, WavePeakData2? wavePeaks)
    {
        var result = new List<SubtitleLineViewModel>(subtitles.Count);
        foreach (var sub in subtitles)
        {
            var line = AdvancedEffectUtil.PassThrough(sub);
            var ms = (int)sub.Duration.TotalMilliseconds;
            if (ms >= 10)
            {
                line.Text = "{" + MakeTags(header, sub, ms) + "}" + sub.Text;
            }
            result.Add(line);
        }
        return result;
    }
}

public class AdvancedEffectPopInOut : AdvancedEffectTextAnimation
{
    public override string Name => Se.Language.Assa.AdvancedEffectPopInOut;
    public override string Description => Se.Language.Assa.AdvancedEffectPopInOutDescription;

    protected override string MakeTags(string header, SubtitleLineViewModel line, int durationMs)
    {
        var style = CaptionWords.GetStyle(header, line);
        var enter = Math.Min(240, durationMs / 3);
        var peak = enter * 2 / 3;
        var exit = Math.Min(160, durationMs / 3);
        return CaptionWords.Scale(style, 80) + $"\\fad({peak},{exit})" +
               $"\\t(0,{peak},{CaptionWords.Scale(style, 110)})" +
               $"\\t({peak},{enter},{CaptionWords.Scale(style, 100)})" +
               $"\\t({durationMs - exit},{durationMs},{CaptionWords.Scale(style, 80)})";
    }
}

public class AdvancedEffectBlurInOut : AdvancedEffectTextAnimation
{
    public override string Name => Se.Language.Assa.AdvancedEffectBlurInOut;
    public override string Description => Se.Language.Assa.AdvancedEffectBlurInOutDescription;

    protected override string MakeTags(string header, SubtitleLineViewModel line, int durationMs)
    {
        var edge = Math.Min(350, durationMs / 3);
        // With a border, libass blurs only the outline. Restore it for the sharp hold.
        var style = CaptionWords.GetStyle(header, line);
        var border = string.Empty;
        if (style.BorderStyle == "1" && style.OutlineWidth > 0)
        {
            var ramp = Math.Max(1, edge / 5);
            border = $"\\bord0\\t({edge - ramp},{edge},\\bord{AdvancedEffectUtil.Tag(style.OutlineWidth)})" +
                     $"\\t({durationMs - edge},{durationMs - edge + ramp},\\bord0)";
        }

        return border + $"\\blur8\\fad({edge},{edge})\\t(0,{edge},\\blur0)\\t({durationMs - edge},{durationMs},\\blur8)";
    }
}

public class AdvancedEffectShake : AdvancedEffectTextAnimation
{
    public override string Name => Se.Language.Assa.AdvancedEffectShake;
    public override string Description => Se.Language.Assa.AdvancedEffectShakeDescription;

    protected override string MakeTags(string header, SubtitleLineViewModel line, int durationMs)
    {
        var angle = CaptionWords.GetStyle(header, line).Angle;
        var step = Math.Min(55, durationMs / 6);
        var tags = new StringBuilder();
        for (var i = 0; i < 6; i++)
        {
            var offset = (5 - i) * (i % 2 == 0 ? 1 : -1);
            tags.Append($"\\t({i * step},{(i + 1) * step},\\frz{AdvancedEffectUtil.Tag(angle + offset)})");
        }
        return tags.ToString();
    }
}

public class AdvancedEffectPulse : AdvancedEffectTextAnimation
{
    public override string Name => Se.Language.Assa.AdvancedEffectPulse;
    public override string Description => Se.Language.Assa.AdvancedEffectPulseDescription;

    protected override string MakeTags(string header, SubtitleLineViewModel line, int durationMs)
    {
        var style = CaptionWords.GetStyle(header, line);
        var peak = CaptionWords.Scale(style, 108);
        var normal = CaptionWords.Scale(style, 100);
        // Fit whole beats, limiting tag growth for unusually long cues.
        var beats = Math.Clamp((int)Math.Round(durationMs / 900.0), 1, 60);
        var tags = new StringBuilder();
        for (var i = 0; i < beats; i++)
        {
            var start = (int)((long)i * durationMs / beats);
            var end = (int)((long)(i + 1) * durationMs / beats);
            var middle = start + (end - start) / 2;
            tags.Append($"\\t({start},{middle},{peak})\\t({middle},{end},{normal})");
        }
        return tags.ToString();
    }
}
