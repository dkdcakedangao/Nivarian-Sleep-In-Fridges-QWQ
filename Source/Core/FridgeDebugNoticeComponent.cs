using RimWorld;
using Verse;

namespace NivarianSleepInFridges
{
    // RimWorld saves this component's full type name.
    public sealed class FridgeDebugNoticeComponent : GameComponent
    {
        // Increment when publishing new update notes in Languages/*/Keyed/UpdateNotice.xml.
        private const int CurrentNoticeVersion = 2;
        private int lastShownNoticeVersion;

        public FridgeDebugNoticeComponent(Game game)
        {
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastShownNoticeVersion, "lastShownUpdateNoticeVersion", 0);
        }

        public override void StartedNewGame()
        {
            ShowNoticeOnce();
        }

        public override void LoadedGame()
        {
            ShowNoticeOnce();
        }

        private void ShowNoticeOnce()
        {
            SleepInFridgesSettings settings = SleepInFridgesMod.Settings;
            if (settings == null || !settings.UpdateNoticeEnabled
                || lastShownNoticeVersion >= CurrentNoticeVersion || Find.LetterStack == null)
            {
                return;
            }

            Find.LetterStack.ReceiveLetter(
                "NSIF_UpdateNoticeLetterLabel".Translate(),
                "NSIF_UpdateNoticeLetterText".Translate(),
                LetterDefOf.NeutralEvent);
            lastShownNoticeVersion = CurrentNoticeVersion;
        }
    }
}
