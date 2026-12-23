namespace Aliance.Domain.Enums;

public enum Sexo { Masculino = 1, Feminino = 2 }

public enum EstadoCivil { Solteiro = 1, Casado = 2, Divorciado = 3, Viuvo = 4, UniaoEstavel = 5 }

/// <summary>Relação da pessoa com a igreja.</summary>
public enum SituacaoMembro { Membro = 1, Congregado = 2, Visitante = 3 }

public enum StatusMembro { Ativo = 1, Inativo = 2, EmDisciplina = 3, Transferido = 4, Falecido = 5, Desligado = 6 }

public enum FormaAdmissao { Batismo = 1, Transferencia = 2, Aclamacao = 3, ProfissaoDeFe = 4, Reconciliacao = 5 }

public enum Parentesco { Conjuge = 1, Filho = 2, Responsavel = 3, Irmao = 4, Outro = 5 }

public enum TipoEventoMembro
{
    Cadastro = 1,
    Admissao = 2,
    Batismo = 3,
    MudancaStatus = 4,
    MudancaSituacao = 5,
    TransferenciaCongregacao = 6,
    Cargo = 7,
    EntradaMinisterio = 8,
    SaidaMinisterio = 9,
    Observacao = 10
}
