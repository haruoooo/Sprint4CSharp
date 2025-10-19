using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RiscoApostaV2.Data.Context;
using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.Business.Services
{
    public class RelatoriosService : IRelatoriosService
    {
        private readonly AppDbContext _db;
        public RelatoriosService(AppDbContext db) => _db = db;

        public async Task<IReadOnlyList<UserSemAtendimentoDto>> UsuariosSemAtendimentoAsync(
            int dias, CancellationToken ct = default)
        {
            if (dias <= 0) dias = 30;
            var limite = DateTime.UtcNow.Date.AddDays(-dias);

            var baseData = await (
                from u in _db.Users.AsNoTracking()
                select new
                {
                    u.Id,
                    u.Nome,
                    u.Email,
                    Ultimo = _db.AtendimentosConsulta
                                .Where(a => a.AppUserId == u.Id)
                                .Select(a => (DateTime?)a.DataHora)
                                .Max()
                }
            ).ToListAsync(ct);

            var nowDate = DateTime.UtcNow.Date;

            var result = baseData
                .Select(d => new
                {
                    d.Id,
                    d.Nome,
                    d.Email,
                    d.Ultimo,
                    DiasSem = d.Ultimo.HasValue
                        ? (int)(nowDate - d.Ultimo.Value.Date).TotalDays
                        : int.MaxValue
                })
                .Where(x => !x.Ultimo.HasValue || x.Ultimo.Value.Date <= limite)
                .OrderByDescending(x => x.DiasSem)
                .ThenBy(x => x.Nome)
                .Select(x => new UserSemAtendimentoDto
                {
                    Id = x.Id,
                    Nome = x.Nome,
                    Email = x.Email,
                    UltimoAtendimento = x.Ultimo,
                    DiasSemAtender = x.DiasSem == int.MaxValue ? dias + 1 : x.DiasSem
                })
                .ToList();

            return result;
        }

        public async Task<IReadOnlyList<UserAltoRiscoDto>> UsuariosAltoRiscoAsync(
    int dias,
    int minEventos = 2,
    int maxAtendimentos = 0,
    int take = 20,
    CancellationToken ct = default)
        {
            if (dias <= 0) dias = 30;
            if (minEventos < 0) minEventos = 0;
            if (maxAtendimentos < 0) maxAtendimentos = 0;
            if (take <= 0) take = 20;

            var inicio = DateTime.UtcNow.Date.AddDays(-dias);
            var fim = DateTime.UtcNow;

            var baseData = await (
                from u in _db.Users.AsNoTracking()
                select new
                {
                    u.Id,
                    u.Nome,
                    Eventos = _db.EventosRisco
                                 .Where(e => e.AppUserId == u.Id && e.DataHora >= inicio && e.DataHora <= fim)
                                 .Count(),
                    Atend = _db.AtendimentosConsulta
                                 .Where(a => a.AppUserId == u.Id && a.DataHora >= inicio && a.DataHora <= fim)
                                 .Count()
                }
            ).ToListAsync(ct);

            var result = baseData
                .Select(x => new
                {
                    x.Id,
                    x.Nome,
                    x.Eventos,
                    x.Atend,
                    Severidade = (x.Eventos * 2) - x.Atend 
                })
                .Where(x => x.Eventos >= minEventos && x.Atend <= maxAtendimentos)
                .OrderByDescending(x => x.Severidade)
                .ThenByDescending(x => x.Eventos)
                .ThenBy(x => x.Atend)
                .ThenBy(x => x.Nome)
                .Take(take)
                .Select(x => new UserAltoRiscoDto
                {
                    AppUserId = x.Id,
                    Nome = x.Nome,
                    QtdEventosRisco = x.Eventos,
                    QtdAtendimentos = x.Atend,
                    Severidade = x.Severidade,
                    PeriodoInicio = inicio,
                    PeriodoFim = fim
                })
                .ToList();

            return result;
        }

    }
}
