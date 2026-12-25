using UnityEngine;

namespace jshepler.ngu.mods.BarTooltips
{
    internal static class Tooltips
    {
        internal static string BuildCurrentCapText(double currentCap, double overCappedDuration, float ppt)
        {
            var capPct = ((decimal)ppt * 100).Truncate(5);
            var text = $"<b>Current Speed Cap:</b> {Plugin.Character.display(currentCap)}"
                + $"\n<b>% Allocated:</b> {capPct}%";

            if (overCappedDuration > 0)
                text += $" ({NumberOutput.timeOutput(overCappedDuration)})";

            var tpb = ppt == 0 ? 0 : Mathf.CeilToInt(1 / ppt);
            text += $"\n   (ppt: {ppt:0.0000000} = {tpb}t/bar)";

            return text;
        }

        internal static string BuildTimeToTargetText(double secondsToTarget, double method3Seconds = 0.0)
        {
            var text = $"<b>Time to Target:</b> {NumberOutput.timeOutput(secondsToTarget)}";

            //if (method3Seconds != 0.0)
            //    text += $"\n         (method3): {NumberOutput.timeOutput(method3Seconds)}";

            return text;
        }
    }
}
