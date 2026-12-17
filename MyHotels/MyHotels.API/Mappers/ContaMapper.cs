using MyHotels.API.Data;
using MyHotels.API.DTOs;
using MyHotels.API.Entities;

namespace MyHotels.API.Mappers;

public static class ContaMapper
{
    // O nome para mostrar ("Ana Silva"), ou o email se não houver nome.
    public static string NomeParaMostrar(this ApplicationUser u) =>
        string.IsNullOrWhiteSpace(u.Nome) ? u.Email ?? "" : u.Nome;

    public static ContaDto ToDto(this ApplicationUser u, IList<string> roles) =>
        new(u.Id, u.Email ?? "", u.Nome, u.PhoneNumber, u.NIF, u.morada?.ToDto(), roles);

    public static MoradaDto ToDto(this Morada m) => new()
    {
        Rua = m.Rua ?? "",
        Localidade = m.Localidade,
        Cidade = m.Cidade ?? "",
        CodigoPostal = m.CodigoPostal ?? "",
        Pais = m.Pais ?? ""
    };

    public static Morada ToEntity(this MoradaDto d) => d.AplicarEm(new Morada());

    public static Morada AplicarEm(this MoradaDto d, Morada m)
    {
        m.Rua = d.Rua.Trim();
        m.Localidade = d.Localidade?.Trim();
        m.Cidade = d.Cidade.Trim();
        m.CodigoPostal = d.CodigoPostal;
        m.Pais = string.IsNullOrWhiteSpace(d.Pais) ? "Portugal" : d.Pais.Trim();
        return m;
    }
}