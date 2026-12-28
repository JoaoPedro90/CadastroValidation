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
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem(StatusCodes.Status409Conflict);

        grupo.MapGet("/", ListarAsync)
            .WithName("ListarClientes")
            .WithSummary("Lista os clientes cadastrados.");

        grupo.MapGet("/{id:guid}", ObterPorIdAsync)
            .WithName("ObterCliente")
            .WithSummary("Obtém um cliente pelo id.")
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPut("/{id:guid}", AtualizarAsync)
            .WithName("AtualizarCliente")
            .WithSummary("Atualiza os dados de um cliente (o CPF não pode ser alterado).")
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem(StatusCodes.Status409Conflict);

        grupo.MapDelete("/{id:guid}", RemoverAsync)
            .WithName("RemoverCliente")
            .WithSummary("Remove um cliente.")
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
