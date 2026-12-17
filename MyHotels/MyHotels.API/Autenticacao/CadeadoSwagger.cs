using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MyHotels.API.Autenticacao;

// Põe o cadeado no Swagger só nos endpoints que pedem token, e documenta os 401/403.
public class CadeadoSwagger : IOperationFilter
{
    public void Apply(OpenApiOperation operacao, OperationFilterContext contexto)
    {
        var atributos = contexto.ApiDescription.ActionDescriptor.EndpointMetadata;

        if (!atributos.OfType<IAuthorizeData>().Any() || atributos.OfType<IAllowAnonymous>().Any())
            return;

        var esquema = new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        };
        operacao.Security.Add(new OpenApiSecurityRequirement { [esquema] = [] });

        operacao.Responses.TryAdd("401", new OpenApiResponse { Description = "NAO_AUTENTICADO, TOKEN_EXPIRADO ou TOKEN_INVALIDO." });
        if (atributos.OfType<IAuthorizeData>().Any(a => !string.IsNullOrEmpty(a.Roles)))
            operacao.Responses.TryAdd("403", new OpenApiResponse { Description = "SEM_PERMISSAO: o utilizador não tem o role pedido." });
    }
}