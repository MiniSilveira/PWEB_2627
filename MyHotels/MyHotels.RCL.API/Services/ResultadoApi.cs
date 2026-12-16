using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Services;

// O que um serviço devolve à página: sucesso (com dados) ou falha (código + mensagem em PT).
// A página nunca recebe uma exceção nem um status code.
public class ResultadoApi
{
    public bool Sucesso { get; init; }
    public string? Codigo { get; init; }
    public string? Mensagem { get; init; }

    public static ResultadoApi Ok() => new() { Sucesso = true };
    public static ResultadoApi Falha(string codigo, string mensagem) => new() { Codigo = codigo, Mensagem = mensagem };
}

public class ResultadoApi<T> : ResultadoApi
{
    public T? Dados { get; init; }

    public static ResultadoApi<T> Ok(T dados) => new() { Sucesso = true, Dados = dados };
    public static new ResultadoApi<T> Falha(string codigo, string mensagem) => new() { Codigo = codigo, Mensagem = mensagem };
}