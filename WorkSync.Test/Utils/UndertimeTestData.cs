using NUnit.Framework;

namespace WorkSync.Test.Utils
{
    public static class UndertimeTestData
    {
        private static string FutureDate => DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");

        public static IEnumerable<TestCaseData> UndertimeCases
        {
            get
            {
                yield return new TestCaseData(
                    "TC16_ValidLateArrivalUndertimeRequest",
                    "Late Arrival",
                    FutureDate,
                    "09:30",
                    "08:00",
                    "Morning medical appointment before work.",
                    false,
                    null,
                    "Undertime"
                ).SetName("TC16_ValidLateArrivalUndertimeRequest");

                yield return new TestCaseData(
                    "TC17_ValidEarlyDepartureUndertimeRequest",
                    "Early Departure",
                    FutureDate,
                    "15:00",
                    "17:00",
                    "Family matter that needs afternoon attention.",
                    false,
                    null,
                    "Undertime"
                ).SetName("TC17_ValidEarlyDepartureUndertimeRequest");

                yield return new TestCaseData(
                    "TC18_MissingUndertimeType",
                    string.Empty,
                    FutureDate,
                    "09:30",
                    "08:00",
                    "Morning medical appointment before work.",
                    true,
                    "undertimeType",
                    null
                ).SetName("TC18_MissingUndertimeType");

                yield return new TestCaseData(
                    "TC19_MissingUndertimeDate",
                    "Late Arrival",
                    string.Empty,
                    "09:30",
                    "08:00",
                    "Morning medical appointment before work.",
                    true,
                    "undertimeDate",
                    null
                ).SetName("TC19_MissingUndertimeDate");

                yield return new TestCaseData(
                    "TC20_MissingStartTime",
                    "Late Arrival",
                    FutureDate,
                    string.Empty,
                    "08:00",
                    "Morning medical appointment before work.",
                    true,
                    "startTime",
                    null
                ).SetName("TC20_MissingStartTime");

                yield return new TestCaseData(
                    "TC21_MissingEndTime",
                    "Late Arrival",
                    FutureDate,
                    "09:30",
                    string.Empty,
                    "Morning medical appointment before work.",
                    true,
                    "endTime",
                    null
                ).SetName("TC21_MissingEndTime");

                yield return new TestCaseData(
                    "TC22_InvalidLateArrivalTimeOrder",
                    "Late Arrival",
                    FutureDate,
                    "07:30",
                    "08:00",
                    "Morning medical appointment before work.",
                    true,
                    "startTime",
                    null
                ).SetName("TC22_InvalidLateArrivalTimeOrder");

                yield return new TestCaseData(
                    "TC23_UndertimeReasonTooShort",
                    "Early Departure",
                    FutureDate,
                    "15:00",
                    "17:00",
                    "Short",
                    true,
                    "reason",
                    null
                ).SetName("TC23_UndertimeReasonTooShort");
            }
        }
    }
}