using Aliance.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Aliance.API.Configurations;

/// <summary>
/// Erros do model binding no envelope <see cref="Result{T}"/>, em português e sem nomes de tipos internos.
/// O target é o caminho do campo como no JSON (ex.: "endereco.cep", "itens[0].membroId").
/// </summary>
public static class ErrosDeValidacao
{
    private const string CorpoInvalido = "Os dados enviados estão em um formato inválido.";

    public static IMvcBuilder AddErrosDeValidacao(this IMvcBuilder mvc) => mvc
        .AddMvcOptions(options =>
        {
            var m = options.ModelBindingMessageProvider;
            m.SetAttemptedValueIsInvalidAccessor((_, campo) => ValorInvalido(Campo(campo)));
            m.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "Valor inválido.");
            m.SetUnknownValueIsInvalidAccessor(campo => ValorInvalido(Campo(campo)));
            m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Valor inválido.");
            m.SetValueIsInvalidAccessor(_ => "Valor inválido.");
            m.SetValueMustBeANumberAccessor(campo => $"O campo {Campo(campo)} deve ser um número.");
            m.SetNonPropertyValueMustBeANumberAccessor(() => "O valor deve ser um número.");
            m.SetValueMustNotBeNullAccessor(_ => "Valor obrigatório.");
            m.SetMissingBindRequiredValueAccessor(campo => $"O campo {Campo(campo)} é obrigatório.");
            m.SetMissingKeyOrValueAccessor(() => "Valor obrigatório.");
            m.SetMissingRequestBodyRequiredValueAccessor(() => "Envie os dados da requisição.");

            options.ModelMetadataDetailsProviders.Add(new ObrigatorioEmPortugues());
        })
        .ConfigureApiBehaviorOptions(options =>
            options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(Result<object>.Failure(Traduzir(context))));

    private static List<ErrorDto> Traduzir(ActionContext context)
    {
        // Quando o corpo não é lido, o MVC também acusa o parâmetro raiz ("request") como ausente: é ruído.
        var raiz = context.ActionDescriptor.Parameters
            .Where(p => p.BindingInfo?.BindingSource == BindingSource.Body).Select(p => p.Name).ToHashSet();

        var erros = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0 && !raiz.Contains(e.Key))
            .SelectMany(e => e.Value!.Errors.Select(x => Montar(e.Key, x.ErrorMessage)))
            .Distinct()
            .ToList();

        return erros.Count > 0 ? erros : [new ErrorDto(CodigosErro.Validacao, CorpoInvalido)];
    }

    private static ErrorDto Montar(string chave, string mensagem)
    {
        var campo = Campo(chave);

        // Chaves com "$" vêm do leitor de JSON, cuja mensagem é técnica e em inglês.
        if (chave.StartsWith('$'))
            mensagem = campo.Length == 0 ? CorpoInvalido : ValorInvalido(campo);
        else if (string.IsNullOrWhiteSpace(mensagem))
            mensagem = "Valor inválido.";

        return new ErrorDto(CodigosErro.Validacao, mensagem, campo.Length == 0 ? null : campo);
    }

    private static string ValorInvalido(string campo) => $"Valor inválido para o campo {campo}.";

    /// <summary>"$.endereco.cep" ou "Endereco.Cep" → "endereco.cep".</summary>
    private static string Campo(string chave) =>
        string.Join('.', chave.TrimStart('$').Split('.', StringSplitOptions.RemoveEmptyEntries).Select(JsonNamingPolicy.CamelCase.ConvertName));

    /// <summary>Textos não anuláveis são obrigatórios implicitamente; troca a mensagem padrão em inglês.</summary>
    private sealed class ObrigatorioEmPortugues : IValidationMetadataProvider
    {
        public void CreateValidationMetadata(ValidationMetadataProviderContext context)
        {
            foreach (var regra in context.ValidationMetadata.ValidatorMetadata.OfType<RequiredAttribute>())
                if (regra.ErrorMessage is null && regra.ErrorMessageResourceName is null)
                    regra.ErrorMessage = "Campo obrigatório.";
        }
    }
}
