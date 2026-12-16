using NUnit.Framework;

namespace WorkSync.Test.Utils
{
    public static class OvertimeTestData
    {
        private static string FutureDate => DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");

        public static IEnumerable<TestCaseData> OvertimeCases
        {
            get
            {
                yield return new TestCaseData(
                    "TC08_ValidOvertimeRequest",
                    FutureDate,
                    "18:00",
                    "20:00",
                    "Need extra time to finish sprint deliverables.",
                    false,
                    null
                ).SetName("TC08_ValidOvertimeRequest");

                yield return new TestCaseData(
                    "TC09_MissingOvertimeDate",
                    string.Empty,
                    "18:00",
                    "20:00",
                    "Need extra time to finish sprint deliverables.",
                    true,
                    "overtimeDate"
                ).SetName("TC09_MissingOvertimeDate");

                yield return new TestCaseData(
                    "TC10_MissingStartTime",
                    FutureDate,
                    string.Empty,
                    "20:00",
                    "Need extra time to finish sprint deliverables.",
                    true,
                    "startTime"
                ).SetName("TC10_MissingStartTime");

                yield return new TestCaseData(
                    "TC11_MissingEndTime",
                    FutureDate,
                    "18:00",
                    string.Empty,
                    "Need extra time to finish sprint deliverables.",
                    true,
                    "endTime"
                ).SetName("TC11_MissingEndTime");

                yield return new TestCaseData(
                    "TC12_EndTimeBeforeOrEqualStartTime",
                    FutureDate,
                    "20:00",
                    "18:00",
                    "Need extra time to finish sprint deliverables.",
                    true,
                    "endTime"
                ).SetName("TC12_EndTimeBeforeOrEqualStartTime");

                yield return new TestCaseData(
                    "TC13_EmptyOvertimeReason",
                    FutureDate,
                    "18:00",
                    "20:00",
                    string.Empty,
                    true,
                    "reason"
                ).SetName("TC13_EmptyOvertimeReason");

                yield return new TestCaseData(
                    "TC14_OvertimeReasonTooShort",
                    FutureDate,
                    "18:00",
                    "20:00",
                    "Short",
                    true,
                    "reason"
                ).SetName("TC14_OvertimeReasonTooShort");
            }
        }
    }
}