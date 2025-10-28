
using MyRecipeBook.Domain.Repositories;
using MyRecipeBook.Domain.Repositories.User;
using MyRecipeBook.Domain.Security.Tokens;

namespace MyRecipeBook.Application.UseCases.Login.External
{
    public class ExternalLoginUseCase : IExternalLoginUseCase
    {
        private readonly IUserReadOnlyRepository _readRepository;
        private readonly IUserWriteOnlyRepository _writeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccessTokenGenerator _accessTokenGenerator;

        public ExternalLoginUseCase(
            IUserReadOnlyRepository readRepository,
            IUserWriteOnlyRepository writeRepository,
            IUnitOfWork unitOfWork,
            IAccessTokenGenerator accessTokenGenerator)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
            _unitOfWork = unitOfWork;
            _accessTokenGenerator = accessTokenGenerator;
        }

        public async Task<string> Execute(string name, string email)
        {
            var user = await _readRepository.GetByEmail(email);

            if (user is null)
            {
                user = new Domain.Entities.User
                {
                    Name = name,
                    Email = email,
                    Password = "-"
                };

                await _writeRepository.Add(user);
                await _unitOfWork.Commit();
            }

            return _accessTokenGenerator.Generate(user.UserIdentifier);
        }
    }
}
