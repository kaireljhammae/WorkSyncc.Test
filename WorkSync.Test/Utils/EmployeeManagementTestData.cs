using NUnit.Framework;

namespace WorkSync.Tests.Utils;

public sealed record EmployeeManagementCaseModel(
    string FullName,
    string Email,
    string Role,
    string Department,
    string Status,
    string SearchFilter,
    bool ExpectValidationOrError,
    string ExpectedInvalidFieldOrError,
    string ExpectedSuccessTextOrRedirect,
    bool UsesConfirmationModal = false
);

public static class EmployeeManagementTestData
{
    public static IEnumerable<TestCaseData> EmployeeManagementCases()
    {
        yield return new TestCaseData(
            new EmployeeManagementCaseModel(
                FullName: "Elena Rostova",
                Email: "elena.rostova@worksync.local",
                Role: "Employee",
                Department: "Engineering",
                Status: "Active",
                SearchFilter: string.Empty,
                ExpectValidationOrError: false,
                ExpectedInvalidFieldOrError: string.Empty,
                ExpectedSuccessTextOrRedirect: "/Admin/Employees",
                UsesConfirmationModal: true
            )
        ).SetName("TC01_AddEmployee_ValidInputs_Succeeds");

        yield return new TestCaseData(
            new EmployeeManagementCaseModel(
                FullName: "Marcus Vance",
                Email: "marcus.vance@worksync.local",
                Role: "Manager",
                Department: "Operations",
                Status: "Active",
                SearchFilter: string.Empty,
                ExpectValidationOrError: false,
                ExpectedInvalidFieldOrError: string.Empty,
                ExpectedSuccessTextOrRedirect: "Employee saved",
                UsesConfirmationModal: false
            )
        ).SetName("TC02_AddManager_ValidInputs_ShowsConfirmation");

        yield return new TestCaseData(
            new EmployeeManagementCaseModel(
                FullName: string.Empty,
                Email: "missing.name@worksync.local",
                Role: "Employee",
                Department: "Engineering",
                Status: "Active",
                SearchFilter: string.Empty,
                ExpectValidationOrError: true,
                ExpectedInvalidFieldOrError: "Full name is required",
                ExpectedSuccessTextOrRedirect: string.Empty,
                UsesConfirmationModal: false
            )
        ).SetName("TC03_AddEmployee_MissingFullName_ShowsValidationError");

        yield return new TestCaseData(
            new EmployeeManagementCaseModel(
                FullName: "Invalid Email User",
                Email: "not-an-email",
                Role: "Employee",
                Department: "HR",
                Status: "Active",
                SearchFilter: string.Empty,
                ExpectValidationOrError: true,
                ExpectedInvalidFieldOrError: "valid email",
                ExpectedSuccessTextOrRedirect: string.Empty,
                UsesConfirmationModal: false
            )
        ).SetName("TC04_AddEmployee_InvalidEmailFormat_ShowsValidationError");

        yield return new TestCaseData(
            new EmployeeManagementCaseModel(
                FullName: "Duplicate User",
                Email: "existing.admin@worksync.local",
                Role: "Employee",
                Department: "Finance",
                Status: "Active",
                SearchFilter: string.Empty,
                ExpectValidationOrError: true,
                ExpectedInvalidFieldOrError: "already exists",
                ExpectedSuccessTextOrRedirect: string.Empty,
                UsesConfirmationModal: false
            )
        ).SetName("TC05_AddEmployee_DuplicateEmail_ShowsError");

        yield return new TestCaseData(
            new EmployeeManagementCaseModel(
                FullName: string.Empty,
                Email: string.Empty,
                Role: string.Empty,
                Department: string.Empty,
                Status: string.Empty,
                SearchFilter: string.Empty,
                ExpectValidationOrError: true,
                ExpectedInvalidFieldOrError: "required",
                ExpectedSuccessTextOrRedirect: string.Empty,
                UsesConfirmationModal: false
            )
        ).SetName("TC06_AddEmployee_AllRequiredFieldsEmpty_ShowsValidationErrors");
    }
}