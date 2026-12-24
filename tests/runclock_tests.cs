using System;
using System.Collections.Generic;

public static class runclock_tests
{
    private static Dictionary<string, float> saved;
    private static runclock clock;

    private static void Play(string level, float seconds, string next)
    {
        clock.EnterScene(level, true);
        clock.Tick(seconds);
        clock.EnterScene(next, next.StartsWith("level"));
    }

    private static void Same(object want, object got)
    {
        if (!want.Equals(got)) throw new Exception("wanted " + want + ", got " + got);
    }

    private static void FinishingSavesTheBestTime()
    {
        Play("level1", 30f, "level 22");
        Same(30f, saved["best level1"]);
        Play("level1", 40f, "level 22");
        Same(30f, saved["best level1"]);
        Play("level1", 20f, "level 2 extremes");
        Same(20f, saved["best level1"]);
        clock.EnterScene("level1", true);
        Same(20f, clock.Best);
        Same(0f, clock.Seconds);
    }

    private static void DyingOrGivingUpSavesNothing()
    {
        Play("level1", 3f, "death");
        clock.EnterScene("level1", true);
        clock.Tick(3f);
        clock.GiveUp();
        clock.EnterScene("level1", true);
        Same(0, saved.Count);
    }

    private static void MenusAreNotTimed()
    {
        clock.EnterScene("mainmenu", false);
        clock.Tick(5f);
        clock.EnterScene("level1", true);
        Same(0f, clock.Seconds);
        Same(0, saved.Count);
    }

    private static void TimesReadWell()
    {
        Same("0:00.0", runclock.Format(0f));
        Same("0:09.9", runclock.Format(9.96f));
        Same("1:15.3", runclock.Format(75.3f));
    }

    public static int Main()
    {
        int failed = 0;
        foreach (Action test in new Action[] { FinishingSavesTheBestTime, DyingOrGivingUpSavesNothing, MenusAreNotTimed, TimesReadWell })
        {
            saved = new Dictionary<string, float>();
            clock = new runclock((key, none) => saved.TryGetValue(key, out float s) ? s : none, (key, s) => saved[key] = s);
            try { test(); Console.WriteLine("ok   " + test.Method.Name); }
            catch (Exception e) { failed++; Console.WriteLine("FAIL " + test.Method.Name + ": " + e.Message); }
        }
        return failed;
    }
}
