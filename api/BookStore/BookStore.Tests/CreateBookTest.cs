using BookStore.Domain.Data;
using BookStore.Domain.Books.Entities;
using Moq;
using BookStore.Application.Features.Books.CreateBook;
using Microsoft.Extensions.Logging.Abstractions;
using FluentValidation;
using System.Net;

namespace BookStore.Tests
{
    [TestClass]
    public sealed class CreateBookTest
    {
        [TestMethod(DisplayName = "Response is unsuccessful when validation fails.")]
        public async Task ResponseIsUnsuccessfulWhenValidationFails()
        {
            var createBookHandler = GetHandlerThatAlwaysFailsValidation();

            var response = await createBookHandler.Handle(new() { Book = new() }, new CancellationToken());

            Assert.IsFalse(response.Successful);
        }

        [TestMethod(DisplayName = "Http status is 400 or Bad Request when validation fails.")]
        public async Task HttpStatusIs400OrBadRequestWhenValidationFails()
        {
            var createBookHandler = GetHandlerThatAlwaysFailsValidation();

            var response = await createBookHandler.Handle(new() { Book = new() }, new CancellationToken());

            Assert.AreEqual((int)HttpStatusCode.BadRequest, response.HttpCode);
        }

        [TestMethod(DisplayName = "Validation errors are added to response when validaiton fails.")]
        public async Task ValidationErrorsAreAddedToResponseWhenValidationFails()
        {
            var createBookHandler = GetHandlerThatAlwaysFailsValidation();

            var response = await createBookHandler.Handle(new() { Book = new() }, new CancellationToken());

            Assert.IsNotEmpty(response.Data);
        }

        [TestMethod(DisplayName = "Response is unsuccessful when exception is thrown.")]
        public async Task ResponseIsUnsuccessfulWhenExceptionIsThrown()
        {
            var exceptionMsg = "Exception message for testing purposes.";
            var createBookHandler = GetHandlerThatAlwaysThrowsNonApplicationException(exceptionMsg);

            var response = await createBookHandler.Handle(new() { Book = new Book() }, new CancellationToken());

            Assert.IsFalse(response.Successful);
        }

        [TestMethod(DisplayName = "Response message matches message of application exception.")]
        public async Task ResponseMessageMatchesMessageOfApplictionException()
        {
            var exceptionMsg = "Exception message for testing purposes.";
            var createBookHandler = GetHandlerThatAlwaysThrowsApplicationException(exceptionMsg);

            var response = await createBookHandler.Handle(new() { Book = new() }, new CancellationToken());

            Assert.AreEqual(exceptionMsg, response.Message); ;
        }

        [TestMethod(DisplayName = "Response message is the default error message for non application exception.")]
        public async Task ResponseMessageIsTheDefaultErrorMessageForNonApplictionException()
        {
            var exceptionMsg = "Exception message for testing purposes.";
            var createBookHandler = GetHandlerThatAlwaysThrowsNonApplicationException(exceptionMsg);

            var request = new CreateBook.Command() { Book = new Book() };
            var response = await createBookHandler.Handle(request, new CancellationToken());

            Assert.AreNotEqual(exceptionMsg, response.Message);
            Assert.AreEqual(request.DefaultErrorMessage, response.Message);
        }

        [TestMethod(DisplayName = "Http status is 500 or Internal Server Error when non Applicaiton exception is thrown.")]
        public async Task HttpStatusIs500OrInternalServerErrorWhenNonApplicaitonExceptionIsThrown()
        {
            var exceptionMsg = "Exception message for testing purposes.";
            var createBookHandler = GetHandlerThatAlwaysThrowsNonApplicationException(exceptionMsg);

            var response = await createBookHandler.Handle(new() { Book = new Book() }, new CancellationToken());

            Assert.AreEqual((int)HttpStatusCode.InternalServerError, response.HttpCode);
        }

        [TestMethod(DisplayName = "Response is successful with no validation errors or exceptions thrown")]
        public async Task ResponseIsSuccessfulWithNoValidationErrorsOrExceptionsThrown()
        {
            var createBookHandler = GetHandlerWithNoValidationErrorsOrExceptions();

            var response = await createBookHandler.Handle(new() { Book = new Book() }, new CancellationToken());

            Assert.IsTrue(response.Successful);
        }

        [TestMethod(DisplayName = "Http status is 201 or created with no validation errors or exceptions thrown")]
        public async Task HttpStatusIs201OrCreatedWithNoValidationErrorsOrExceptionsThrown()
        {
            var createBookHandler = GetHandlerWithNoValidationErrorsOrExceptions();

            var response = await createBookHandler.Handle(new() { Book = new Book() }, new CancellationToken());

            Assert.AreEqual((int)HttpStatusCode.Created, response.HttpCode);
        }

        [TestMethod(DisplayName = "Response message is the default success message with no validation errors or exceptions thrown")]
        public async Task ResponseMessageisTheDefaultSuccessMessageNoValidationErrorsOrExceptionsThrown()
        {
            var createBookHandler = GetHandlerWithNoValidationErrorsOrExceptions();

            var request = new CreateBook.Command() { Book = new Book() };
            var response = await createBookHandler.Handle(request, new CancellationToken());

            Assert.AreEqual(request.DefaultSuccessMessage, response.Message);
        }

        private CreateBook.Handler GetHandlerThatAlwaysFailsValidation()
        {
            var unitOfWork = new Mock<IUnitOfWork>();

            var logger = NullLogger<CreateBook.Handler>.Instance;

            var validator = new InlineValidator<CreateBook.Command>();
            validator.RuleFor(b => b).Custom((_, context) => { context.AddFailure("Failure for test purposes"); });

            return new CreateBook.Handler(logger, unitOfWork.Object, validator);
        }

        private CreateBook.Handler GetHandlerThatAlwaysThrowsApplicationException(string exceptionMessage)
        {
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.Books.CreateAsync(It.IsAny<Book>())).ThrowsAsync(new ApplicationException(exceptionMessage));

            var logger = NullLogger<CreateBook.Handler>.Instance;

            var validator = new InlineValidator<CreateBook.Command>();

            return new CreateBook.Handler(logger, unitOfWork.Object, validator);
        }

        private CreateBook.Handler GetHandlerThatAlwaysThrowsNonApplicationException(string exceptionMessage)
        {
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.Books.CreateAsync(It.IsAny<Book>())).ThrowsAsync(new Exception(exceptionMessage));

            var logger = NullLogger<CreateBook.Handler>.Instance;

            var validator = new InlineValidator<CreateBook.Command>();

            return new CreateBook.Handler(logger, unitOfWork.Object, validator);
        }

        private CreateBook.Handler GetHandlerWithNoValidationErrorsOrExceptions()
        {
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.Books.CreateAsync(It.IsAny<Book>())).Returns(() => Task.CompletedTask);
            unitOfWork.Setup(uow => uow.CommitAsync()).Returns(Task.Run(() => 0));

            var logger = NullLogger<CreateBook.Handler>.Instance;

            var validator = new InlineValidator<CreateBook.Command>();

            return new CreateBook.Handler(logger, unitOfWork.Object, validator);
        }
    }
}
