using CommonTestUtilities.Dtos;
using CommonTestUtilities.OpenAI;
using CommonTestUtilities.Requests;
using MyRecipeBook.Application.UseCases.Recipe.Generate;
using MyRecipeBook.Communication.Enums;
using MyRecipeBook.Domain.Dtos;
using MyRecipeBook.Exceptions;
using MyRecipeBook.Exceptions.ExceptionsBase;
using Shouldly;

namespace UseCases.Test.Recipe.Generate
{
    public class GenerateRecipeUseCaseTest
    {
        [Fact]
        public async Task Success()
        {
            var dto = GeneratedRecipeDtoBuilder.Build();
            var request = RequestGenerateRecipeJsonBuilder.Build();
            var useCase = CreateUseCase(dto);
            var result = await useCase.Execute(request);

            result.ShouldNotBeNull();
            result.Title.ShouldBe(dto.Title);
            result.CookingTime.ShouldBe((CookingTime)dto.CookingTime);
            result.Difficulty.ShouldBe(Difficulty.Low);
        }

        [Fact]
        public async Task Error_Duplicated_Ingredients()
        {
            var dto = GeneratedRecipeDtoBuilder.Build();

            var request = RequestGenerateRecipeJsonBuilder.Build(count: 4);
            request.Ingredients.Add(request.Ingredients[0]);

            var useCase = CreateUseCase(dto);
            var act = async () => await useCase.Execute(request);

            var exception = await act.ShouldThrowAsync<ErrorOnValidationException>();

            exception.GetErrorMessages().Count().ShouldBe(1);
            exception.GetErrorMessages().Contains(ResourceMessagesException.DUPLICATED_INGREDIENTS_IN_LIST);
        }

        private static GenerateRecipeUseCase CreateUseCase(GeneratedRecipeDto dto)
        {
            var generatedRecipeAI = GenerateRecipeAIBuilder.Build(dto);

            return new GenerateRecipeUseCase(generatedRecipeAI);
        }
    }
}