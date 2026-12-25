using System;

namespace jshepler.ngu.mods.CapCalculators
{
    internal abstract class BaseCalculator
    {
        private bool _dirty = true;

        internal BaseCalculator()
        {
            Plugin.OnSaveLoaded += (o, e) => _dirty = true;
            Plugin.OnLateUpdate += (o, e) => _dirty = true;
        }

        protected abstract void UpdateModifier();
        protected abstract double GetResource(long L);
        protected abstract long GetLevel(long r);
        protected abstract double GetProgressPerTick(double r, double L);

        internal virtual double ResourceFromLevel(long level)
        {
            if (_dirty)
            {
                UpdateModifier();
                _dirty = false;
            }

            return GetResource(level);
        }

        internal long LevelFromResource(long resource)
        {
            if (_dirty)
            {
                UpdateModifier();
                _dirty = false;
            }

            return GetLevel(resource);
        }

        internal long TicksToLevel(long resource, long level)
        {
            if (_dirty)
            {
                UpdateModifier();
                _dirty = false;
            }

            return (long)Math.Ceiling(1.0 / GetProgressPerTick(resource, level));
        }

        internal double TimeToTarget(long currentLevel, long targetLevel, long resource, double progressToNextLevel = 0.0)
        {
            if (_dirty)
            {
                UpdateModifier();
                _dirty = false;
            }

            if (targetLevel <= currentLevel)
                return 0.0;

            // account for partial progress from current level to next level
            var totalTicks = Math.Ceiling((1.0 - progressToNextLevel) / GetProgressPerTick(resource, currentLevel + 1));
            //Plugin.LogInfo($"totalTicks: {totalTicks:r}, progressToNextLevel: {progressToNextLevel:r}, ppt: {GetProgressPerTick(resource, currentLevel + 1)}");
            currentLevel++;

            var threshold = ResourceFromLevel(101);
            //Plugin.LogInfo($"currentLevel: {currentLevel}, targetLevel: {targetLevel}, resource: {resource}, threshold: {threshold}");

            if (resource <= threshold)
                totalTicks += ticksMethod1(currentLevel, targetLevel, resource);
            else
                totalTicks += ticksMethod2(currentLevel, targetLevel, resource);

            //Plugin.LogInfo($"totalTicks: {totalTicks}");
            return totalTicks / 50.0;
        }

        // brute-force looping over each level and calculating t/bar
        private double ticksMethod1(long currentLevel, long targetLevel, long resource)
        {
            var ticks = 0.0;

            for (var x = currentLevel + 1; x <= targetLevel; x++)
                ticks += Math.Ceiling(1.0 / GetProgressPerTick(resource, x));

            return ticks;
        }

        // breakpoints are the multiples of BB level, starting at BB level + 1
        // (e.g. if BB level is 100, 100-101 is 1t but 101-102 is 2t, so 101 is where 2t starts)
        //
        // if startLevel < first breakpoint, then first breakpoint - startLevel are at 1t/bar (ticksPerBar or tpb)
        // if startLevel >= first breakpoint, then keep increasing breakpoint by bbLevel and tpb by 1 until startLevel < breakpoint
        private double ticksMethod2(long currentLevel, long targetLevel, long resource)
        {
            var levelsLeft = targetLevel - currentLevel;
            var bbLevel = LevelFromResource(resource);
            var ticksPerBar = 1;
            var breakpoint = bbLevel + 1;
            var lastBreakpoint = 0L;

            while (currentLevel >= breakpoint)
            {
                lastBreakpoint = breakpoint;
                breakpoint += bbLevel;
                ticksPerBar++;
            }

            // lastBreakpoint was used to find the lowest breakpoint < current level,
            // but it starts at currentLevel so that the first block is currentLevel - breakpoint
            lastBreakpoint = currentLevel;

            var ticks = 0.0;
            //Plugin.LogInfo($"bbLevel: {bbLevel}, levelsLeft: {levelsLeft}");
            while (levelsLeft > 0)
            {
                var levels = breakpoint - lastBreakpoint;
                if (levels > levelsLeft)
                    levels = levelsLeft;


                ticks += (levels * ticksPerBar);
                levelsLeft -= levels;
                //Plugin.LogInfo($"levels: {levels}, ticks: {ticks}, levelsLeft: {levelsLeft}");

                lastBreakpoint = breakpoint;
                breakpoint += bbLevel;
                ticksPerBar++;
            }

            //Plugin.LogInfo($"ticks: {ticks:r} => {NumberOutput.timeOutput(ticks / 50.0)}\n\n");
            return ticks;
        }

        //internal double method3(long currentLevel, long targetLevel, long resource, double progressToNextLevel)
        //{
        //    if (_dirty)
        //    {
        //        UpdateModifier();
        //        _dirty = false;
        //    }

        //    if (targetLevel <= currentLevel)
        //        return 0.0;

        //    // account for partial progress from current level to next level
        //    var totalTicks = Math.Ceiling((1.0 - progressToNextLevel) / GetProgressPerTick(resource, currentLevel + 1));
        //    currentLevel++;

        //    var modifier = GetResource(1L);
        //    var speedCapLevel = resource / modifier;

        //    var getLastLevelOfBucket = (long tpb) => (long)Math.Floor(tpb * speedCapLevel); // last level at tpb

        //    // bucket(L) is the same as tpb(L) so use tpb_X so we know how many ticks per level that is
        //    var tpb_firstBucket = (long)Math.Ceiling(currentLevel / speedCapLevel);
        //    var tpb_lastBucket = (long)Math.Ceiling(targetLevel / speedCapLevel);

        //    // if currentLevel and targetLevel are in same bucket, simple calc
        //    if (tpb_firstBucket == tpb_lastBucket)
        //    {
        //        totalTicks += (targetLevel - currentLevel) * tpb_firstBucket; // no +1, exlusive of currentLevel
        //        return totalTicks / 50.0;
        //    }

        //    // otherwise, add partials of first and last buckets
        //    var firstBucketEnd = getLastLevelOfBucket(tpb_firstBucket);
        //    totalTicks += (firstBucketEnd - currentLevel) * tpb_firstBucket; // no +1, exclusive of currentLevel

        //    var lastBucketStart = getLastLevelOfBucket(tpb_lastBucket - 1) + 1;
        //    totalTicks += (targetLevel - lastBucketStart + 1) * tpb_lastBucket; // +1, inclusive of lastBucketStart

        //    // if end bucket is the one after start bucket, we're done
        //    if (tpb_firstBucket + 1 == tpb_lastBucket)
        //        return totalTicks / 50.0;

        //    // if speedCapLevel is at least 1, each consecutive bucket (tpb)
        //    // has at least 1 level, so can do an arithmatic series sum
        //    if (speedCapLevel >= 1)
        //    {
        //        var firstMiddle = tpb_firstBucket + 1;
        //        var lastMiddle = tpb_lastBucket - 1;
        //        var middleCount = lastMiddle - firstMiddle + 1;
        //        var bucketSum = (firstMiddle + lastMiddle) * middleCount / 2;
        //        var middleBucketsTicks = bucketSum * speedCapLevel;
        //        totalTicks += middleBucketsTicks;

        //        return totalTicks / 50.0;
        //    }

        //    // otherwise, some buckets will have 0 levels, i.e. +1 level results in more than +1 tbp
        //    // if <= 10k levels, just do the brute-force loop
        //    if (lastBucketStart - firstBucketEnd <= 10000)
        //    {
        //        for (var L = firstBucketEnd + 1; L < lastBucketStart; L++)
        //            totalTicks += Math.Ceiling(L / speedCapLevel);

        //        return totalTicks / 50.0;
        //    }

        //    // otherwise, we calc the delta between buckets and do the series sum on those
        //    var delta = 1 / speedCapLevel;
        //    var sumStart = firstBucketEnd + 1;
        //    var sumEnd = lastBucketStart - 1;
        //    var sumCount = sumEnd - sumStart + 1;
        //    var sumTicks = (sumStart + sumEnd) * sumCount / 2;
        //    totalTicks += sumTicks * delta;

        //    return totalTicks / 50.0;
        //}
    }
}
