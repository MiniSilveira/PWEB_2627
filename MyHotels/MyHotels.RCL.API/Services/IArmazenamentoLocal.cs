using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Services;

// Guardar pequenos dados no dispositivo (localStorage). Também existe dentro do MAUI.
// Só o que não é segredo: ids, datas, quantidades. O token NUNCA vai para aqui (aula B).
public interface IArmazenamentoLocal
{
    Task<T?> LerAsync<T>(string chave);
    Task GuardarAsync<T>(string chave, T valor);
    Task ApagarAsync(string chave);
}