
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Student
    {
        public static Error InvalidId => Error.Validation(
            "Student.InvalidId",
            "The student ID is invalid.");

        public static Error PhoneNumberCannotBeEmpty => Error.Validation(
            "Student.PhoneNumberCannotBeEmpty",
            "The student phone number cannot be empty.");

        public static Error PhoneNumberTooLong => Error.Validation(
            "Student.PhoneNumberTooLong",
            "The student phone number cannot exceed 20 characters.");

        public static Error AlreadyExists => Error.Conflict(
            "Student.AlreadyExists",
            "A student with the same phone number already exists.");

        public static Error NotFound => Error.NotFound(
            "Student.NotFound",
            "The student with the specified identifier was not found.");

        public static Error DocumentCannotBeEmpty => Error.Validation(
            "Student.DocumentCannotBeEmpty",
            "The student document cannot be empty.");

        public static Error DocumentTooLong => Error.Validation(
            "Student.DocumentTooLong",
            "The student document cannot exceed 20 characters.");

        public static Error DocumentMustContainOnlyNumbers => Error.Validation(
            "Student.DocumentMustContainOnlyNumbers",
            "The document must contain only numbers.");

        public static Error DocumentTooShort => Error.Validation(
            "Student.DocumentTooShort",
            "The document must contain at least 6 characters.");

        public static Error PhoneNumberMustContainOnlyNumbers => Error.Validation(
            "Student.PhoneNumberMustContainOnlyNumbers",
            "The phone number must contain only numbers.");

        public static Error PhoneNumberInvalidLength => Error.Validation(
            "Student.PhoneNumberInvalidLength",
            "The phone number must contain exactly 10 characters.");

        public static Error PhoneNumberInvalidFormat => Error.Validation(
            "Student.PhoneNumberInvalidFormat",
            "The phone number must start with '3', contain exactly 10 numeric digits, and have no spaces.");
    }
}
