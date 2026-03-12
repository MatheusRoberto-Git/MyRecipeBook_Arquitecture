using CommonTestUtilities.BlobStorage;
using CommonTestUtilities.Entities;
using CommonTestUtilities.LoggedUser;
using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories;
using MyRecipeBook.Application.UseCases.Dashboard;
using Shouldly;

namespace UseCases.Test.Dashboard
{
    public class GetDashboardUseCaseTest
    {
        [Fact]
        public async Task Success()
        {
            (var user, _) = UserBuilder.Build();

            var recipes = RecipeBuilder.Collection(user);
            var useCase = CreateUseCase(user, recipes);
            var result = await useCase.Execute();

            result.ShouldNotBeNull();
            result.Recipes.ShouldNotBeEmpty();
            result.Recipes.Select(r => r.Id).ShouldBeUnique();
            result.Recipes.ShouldAllBe(r => !string.IsNullOrWhiteSpace(r.Id));
            result.Recipes.ShouldAllBe(r => !string.IsNullOrWhiteSpace(r.Title));
            result.Recipes.ShouldAllBe(r => r.AmountIngredients > 0);
            result.Recipes.ShouldAllBe(r => !string.IsNullOrWhiteSpace(r.ImageUrl));      
        }

        private static GetDashboardUseCase CreateUseCase(MyRecipeBook.Domain.Entities.User user, IList<MyRecipeBook.Domain.Entities.Recipe> recipes)
        {
            var mapper = MapperBuilder.Build();
            var loggedUser = LoggedUserBuilder.Build(user);
            var repository = new RecipeReadOnlyRepositoryBuilder().GetForDashboard(user, recipes).Build();
            var blobStorageService = new BlobStorageServiceBuilder().GetFileUrl(user, recipes).Build();

            return new GetDashboardUseCase(repository, mapper, loggedUser, blobStorageService);
        }
    }
}