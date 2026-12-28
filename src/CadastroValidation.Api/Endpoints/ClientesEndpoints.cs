using CadastroValidation.Application.Clientes;
using CadastroValidation.Application.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CadastroValidation.Api.Endpoints;

public static class ClientesEndpoints
{
    public static IEndpointRouteBuilder MapClientesEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/clientes").WithTags("Clientes");

        grupo.MapPost("/", CriarAsync)
            .WithName("CriarCliente")
            .WithSummary("Cadastra um cliente.")
            .WithDescription(
                "Valida nome, e-mail, CPF (dígitos verificadores), telefone, CEP e data de nascimento "
                + "(não pode estar no futuro; idade mínima de 18 anos). CPF, telefone e CEP aceitam "
                + "valores com ou sem máscara e são armazenados apenas com dígitos; o e-mail é normalizado "
                + "para minúsculas. Retorna 409 se já existir cliente com o mesmo CPF ou e-mail.")
            .Accepts<CriarClienteRequest>("application/json")
            .Produces<ClienteResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem(StatusCodes.Status409Conflict);

        grupo.MapGet("/", ListarAsync)
            .WithName("ListarClientes")
            .WithSummary("Lista os clientes cadastrados.")
            .WithDescription("Retorna todos os clientes cadastrados.")
            .Produces<IReadOnlyList<ClienteResponse>>(StatusCodes.Status200OK);

        grupo.MapGet("/{id:guid}", ObterPorIdAsync)
            .WithName("ObterCliente")
            .WithSummary("Obtém um cliente pelo id.")
            .WithDescription("Retorna 404 (ProblemDetails) se o cliente não existir.")
            .Produces<ClienteResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPut("/{id:guid}", AtualizarAsync)
            .WithName("AtualizarCliente")
            .WithSummary("Atualiza os dados de um cliente (o CPF não pode ser alterado).")
            .WithDescription(
                "Aplica as mesmas regras de validação do cadastro. O CPF é imutável e não faz parte do corpo. "
                + "Retorna 404 se o cliente não existir e 409 se o e-mail já pertencer a outro cliente.")
            .Accepts<AtualizarClienteRequest>("application/json")
            .Produces<ClienteResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem(StatusCodes.Status409Conflict);

        grupo.MapDelete("/{id:guid}", RemoverAsync)
            .WithName("RemoverCliente")
            .WithSummary("Remove um cliente.")
            .WithDescription("Retorna 204 em caso de sucesso ou 404 (ProblemDetails) se o cliente não existir.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> CriarAsync(
        CriarClienteRequest request,
        IClienteService service,
        CancellationToken cancellationToken)
    {
        var resultado = await service.CriarAsync(request, cancellationToken);
        return resultado.Sucesso
            ? TypedResults.CreatedAtRoute(resultado.Valor, "ObterCliente", new { id = resultado.Valor!.Id })
            : ParaProblema(resultado.Erro!);
    }

    private static async Task<Ok<IReadOnlyList<ClienteResponse>>> ListarAsync(
        IClienteService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.ListarAsync(cancellationToken));

    private static async Task<IResult> ObterPorIdAsync(
        Guid id,
        IClienteService service,
        CancellationToken cancellationToken)
    {
        var resultado = await service.ObterPorIdAsync(id, cancellationToken);
        return resultado.Sucesso ? TypedResults.Ok(resultado.Valor) : ParaProblema(resultado.Erro!);
    }

    private static async Task<IResult> AtualizarAsync(
        Guid id,
        AtualizarClienteRequest request,
        IClienteService service,
        CancellationToken cancellationToken)
    {
        var resultado = await service.AtualizarAsync(id, request, cancellationToken);
        return resultado.Sucesso ? TypedResults.Ok(resultado.Valor) : ParaProblema(resultado.Erro!);
    }

    private static async Task<IResult> RemoverAsync(
        Guid id,
        IClienteService service,
        CancellationToken cancellationToken)
    {
        var resultado = await service.RemoverAsync(id, cancellationToken);
        return resultado.Sucesso ? TypedResults.NoContent() : ParaProblema(resultado.Erro!);
    }

    private static IResult ParaProblema(Erro erro) => erro.Tipo switch
    {
        TipoErro.Validacao => TypedResults.ValidationProblem(
            erro.Erros,
            detail: erro.Mensagem,
            title: "Erro de validação"),
        TipoErro.Conflito => Results.ValidationProblem(
            erro.Erros,
            detail: erro.Mensagem,
            title: "Conflito",
            statusCode: StatusCodes.Status409Conflict),
        TipoErro.NaoEncontrado => TypedResults.Problem(
            detail: erro.Mensagem,
            title: "Recurso não encontrado",
            statusCode: StatusCodes.Status404NotFound),
        _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError),
    };
}
