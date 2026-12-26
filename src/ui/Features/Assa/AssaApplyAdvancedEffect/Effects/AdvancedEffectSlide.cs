using Nikse.SubtitleEdit.Features.Main;
using Nikse.SubtitleEdit.Logic.Config;
using Nikse.SubtitleEdit.Logic.Media;
using System;
using System.Collections.Generic;

namespace Nikse.SubtitleEdit.Features.Assa.AssaApplyAdvancedEffect.Effects;

public class AdvancedEffectSlideInLeft : AdvancedEffectSlide
{
    public override string Name => Se.Language.Assa.AdvancedEffectSlideInLeft;
    public override string Description => Se.Language.Assa.AdvancedEffectSlideInLeftDescription;
}

public class AdvancedEffectSlideInRight : AdvancedEffectSlide
{
    public override string Name => Se.Language.Assa.AdvancedEffectSlideInRight;
    public override string Description => Se.Language.Assa.AdvancedEffectSlideInRightDescription;
}

public class AdvancedEffectSlideUp : AdvancedEffectSlide
{
    public override string Name => Se.Language.Assa.AdvancedEffectSlideUp;
    public override string Description => Se.Language.Assa.AdvancedEffectSlideUpDescription;
}

public class AdvancedEffectSlideDown : AdvancedEffectSlide
{
    public override string Name => Se.Language.Assa.AdvancedEffectSlideDown;
    public override string Description => Se.Language.Assa.AdvancedEffectSlideDownDescription;
}

public abstract class AdvancedEffectSlide : IAdvancedEffectDisplay
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public bool UsesAudio => false;
    public override string ToString() => Name;

    public List<SubtitleLineViewModel> ApplyEffect(string header, List<SubtitleLineViewModel> subtitles, int width, int height, WavePeakData2? wavePeaks)
    {
        var result = new List<SubtitleLineViewModel>();
        var (w, h) = AdvancedEffectUtil.GetScriptResolution(header, width, height);
        var x = w / 2;
        var y = h - Math.Min(60, h / 5);
        var (startX, startY) = this switch
        {
            AdvancedEffectSlideInLeft => (-w, y),
            AdvancedEffectSlideInRight => (2 * w, y),
            AdvancedEffectSlideUp => (x, h + h / 4),
            AdvancedEffectSlideDown => (x, 0),
            _ => throw new InvalidOperationException(),
        };

        foreach (var sub in subtitles)
        {
            var ms = (int)Math.Min(400, sub.Duration.TotalMilliseconds / 3);
            if (ms < 10) // ASS timestamps have centisecond precision
            {
                result.Add(AdvancedEffectUtil.PassThrough(sub));
                continue;
            }

            var slide = TimeSpan.FromMilliseconds(ms);
            var text = AdvancedEffectUtil.RemovePositionTags(sub.Text);
            // ASS allows only one move per event. Use contiguous entrance, hold and exit events.
            result.Add(new SubtitleLineViewModel(sub, generateNewId: true)
            {
                EndTime = sub.StartTime + slide,
                Text = $"{{\\an2\\move({startX},{startY},{x},{y},0,{ms})}}" + text,
            });
            result.Add(new SubtitleLineViewModel(sub, generateNewId: true)
            {
                StartTime = sub.StartTime + slide,
                EndTime = sub.EndTime - slide,
                Text = $"{{\\an2\\pos({x},{y})}}" + text,
            });
            result.Add(new SubtitleLineViewModel(sub, generateNewId: true)
            {
                StartTime = sub.EndTime - slide,
                Text = $"{{\\an2\\move({x},{y},{startX},{startY},0,{ms})}}" + text,
            });
        }

        return result;
    }
}
