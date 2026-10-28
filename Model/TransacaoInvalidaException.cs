namespace ProcessadorDeLogs.Console.Model;

public class TransacaoInvalidaException : Exception
{
    // Lance essa exceção se

    // O valor da transação for negativo ou zero

    // A data/hora estiver em formato inválido.

    // O tipo de transação não for um dos conhecidos(DEPOSITO, SAQUE, TRANSFERENCIA).
}
