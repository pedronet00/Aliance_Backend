using Aliance.Domain.Common;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Enums;
using Aliance.Domain.ValueObjects;

namespace Aliance.Domain.Entities.Membresia;

/// <summary>
/// Pessoa ligada à igreja: membro, congregado ou visitante. Não é excluída quando tem histórico:
/// muda de status (inativo, transferido, falecido...). Toda mudança relevante gera um evento no histórico.
/// </summary>
public class Membro : TenantEntity
{
    public Guid CongregacaoId { get; private set; }
    public Congregacao Congregacao { get; private set; } = null!;

    // Dados pessoais
    public string Nome { get; private set; } = null!;
    public Sexo Sexo { get; private set; }
    public DateOnly? DataNascimento { get; private set; }
    public EstadoCivil? EstadoCivil { get; private set; }
    public Cpf? Cpf { get; private set; }
    public string? Rg { get; private set; }
    public Email? Email { get; private set; }
    public Telefone? Telefone { get; private set; }
    public Endereco? Endereco { get; private set; }
    public string? Profissao { get; private set; }
    public string? Naturalidade { get; private set; }
    public string? Observacoes { get; private set; }

    // Vida eclesiástica
    public SituacaoMembro Situacao { get; private set; }
    public StatusMembro Status { get; private set; }
    public DateOnly? DataConversao { get; private set; }
    public DateOnly? DataBatismo { get; private set; }
    public DateOnly? DataAdmissao { get; private set; }
    public FormaAdmissao? FormaAdmissao { get; private set; }
    public string? IgrejaOrigem { get; private set; }
    public Guid? CargoEclesiasticoId { get; private set; }
    public CargoEclesiastico? CargoEclesiastico { get; private set; }

    // Financeiro
    /// <summary>Marca o membro como dizimista: entra no acompanhamento de regularidade do dízimo.</summary>
    public bool Dizimista { get; private set; }

    /// <summary>Valor de referência mensal informado pelo membro (opcional, só para acompanhamento).</summary>
    public decimal? ValorReferenciaDizimo { get; private set; }

    private readonly List<MembroHistorico> _historico = [];
    public IReadOnlyCollection<MembroHistorico> Historico => _historico;

    private Membro() { }

    public Membro(Guid igrejaId, Guid congregacaoId, string nome, Sexo sexo, DateOnly? dataNascimento, EstadoCivil? estadoCivil,
        string? cpf, string? rg, string? email, string? telefone, Endereco? endereco, string? profissao, string? naturalidade,
        string? observacoes, SituacaoMembro situacao)
        : base(igrejaId)
    {
        CongregacaoId = Guard.Id(congregacaoId, "Congregação");
        Situacao = Guard.EnumValido(situacao, "Situação");
        Status = StatusMembro.Ativo;
        AtualizarDadosPessoais(nome, sexo, dataNascimento, estadoCivil, cpf, rg, email, telefone, endereco, profissao, naturalidade, observacoes);
        Registrar(TipoEventoMembro.Cadastro, $"Cadastrado como {Situacao}.");
    }

    public int? Idade(DateOnly hoje)
    {
        if (DataNascimento is not { } nasc)
            return null;

        var idade = hoje.Year - nasc.Year;
        return nasc > hoje.AddYears(-idade) ? idade - 1 : idade;
    }

    /// <summary>Só membros ativos podem ser escalados, matriculados ou receber comunicados.</summary>
    public bool Ativo => Status == StatusMembro.Ativo;

    public void AtualizarDadosPessoais(string nome, Sexo sexo, DateOnly? dataNascimento, EstadoCivil? estadoCivil, string? cpf, string? rg,
        string? email, string? telefone, Endereco? endereco, string? profissao, string? naturalidade, string? observacoes)
    {
        Nome = Guard.Obrigatorio(nome, "Nome", 200);
        Sexo = Guard.EnumValido(sexo, "Sexo");
        EstadoCivil = Guard.EnumValido(estadoCivil, "Estado civil");

        if (dataNascimento is { } nasc && nasc > FusoBrasilia.Hoje)
            throw new DomainException("Data de nascimento não pode ser futura.");

        DataNascimento = dataNascimento;
        Cpf = Cpf.CriarOpcional(cpf);
        Rg = Guard.Opcional(rg, "RG", 20);
        Email = Email.CriarOpcional(email);
        Telefone = Telefone.CriarOpcional(telefone);
        Endereco = endereco;
        Profissao = Guard.Opcional(profissao, "Profissão", 100);
        Naturalidade = Guard.Opcional(naturalidade, "Naturalidade", 100);
        Observacoes = Guard.Opcional(observacoes, "Observações", 2000);
    }

    public void AtualizarDadosEclesiasticos(DateOnly? dataConversao, DateOnly? dataBatismo, DateOnly? dataAdmissao,
        FormaAdmissao? formaAdmissao, string? igrejaOrigem)
    {
        var hoje = FusoBrasilia.Hoje;
        if (dataConversao > hoje || dataBatismo > hoje || dataAdmissao > hoje)
            throw new DomainException("Datas eclesiásticas não podem ser futuras.");

        FormaAdmissao = Guard.EnumValido(formaAdmissao, "Forma de admissão");

        if (FormaAdmissao == Enums.FormaAdmissao.Transferencia && string.IsNullOrWhiteSpace(igrejaOrigem))
            throw new DomainException("Informe a igreja de origem para admissão por transferência.");

        if (dataBatismo is not null && DataBatismo != dataBatismo)
            Registrar(TipoEventoMembro.Batismo, "Batismo registrado.", dataBatismo.Value);

        if (dataAdmissao is not null && DataAdmissao != dataAdmissao)
            Registrar(TipoEventoMembro.Admissao, $"Admitido como membro{(FormaAdmissao is null ? "" : $" por {FormaAdmissao}")}.", dataAdmissao.Value);

        DataConversao = dataConversao;
        DataBatismo = dataBatismo;
        DataAdmissao = dataAdmissao;
        IgrejaOrigem = Guard.Opcional(igrejaOrigem, "Igreja de origem", 200);
    }

    public void AlterarSituacao(SituacaoMembro situacao)
    {
        Guard.EnumValido(situacao, "Situação");
        if (situacao == Situacao)
            return;

        Registrar(TipoEventoMembro.MudancaSituacao, $"Situação alterada de {Situacao} para {situacao}.");
        Situacao = situacao;
    }

    public void AlterarStatus(StatusMembro status, string? motivo, DateOnly data)
    {
        Guard.EnumValido(status, "Status");
        if (status == Status)
            throw new DomainException($"O membro já está com status {status}.");

        if (status is (StatusMembro.EmDisciplina or StatusMembro.Desligado or StatusMembro.Transferido) && string.IsNullOrWhiteSpace(motivo))
            throw new DomainException("Informe o motivo da alteração de status.");

        var descricao = $"Status alterado de {Status} para {status}.";
        if (!string.IsNullOrWhiteSpace(motivo))
            descricao += $" Motivo: {Guard.Opcional(motivo, "Motivo", 500)}";

        Registrar(TipoEventoMembro.MudancaStatus, descricao, data);
        Status = status;
    }

    public void TransferirCongregacao(Congregacao destino, string nomeOrigem)
    {
        if (destino.Id == CongregacaoId)
            throw new DomainException("O membro já pertence a esta congregação.");

        if (!destino.Ativa)
            throw new DomainException("A congregação de destino está inativa.");

        Registrar(TipoEventoMembro.TransferenciaCongregacao, $"Transferido de {nomeOrigem} para {destino.Nome}.");
        CongregacaoId = destino.Id;
    }

    public void DefinirCargo(CargoEclesiastico? cargo)
    {
        if (cargo?.Id == CargoEclesiasticoId)
            return;

        Registrar(TipoEventoMembro.Cargo, cargo is null ? "Cargo eclesiástico removido." : $"Cargo eclesiástico: {cargo.Nome}.");
        CargoEclesiasticoId = cargo?.Id;
    }

    public void DefinirDizimista(bool dizimista, decimal? valorReferencia)
    {
        if (valorReferencia is <= 0)
            throw new DomainException("O valor de referência do dízimo deve ser maior que zero.");

        Dizimista = dizimista;
        ValorReferenciaDizimo = dizimista ? valorReferencia : null;
    }

    public MembroHistorico Registrar(TipoEventoMembro tipo, string descricao, DateOnly? data = null)
    {
        var evento = new MembroHistorico(IgrejaId, Id, tipo, descricao, data ?? FusoBrasilia.Hoje);
        _historico.Add(evento);
        return evento;
    }
}
