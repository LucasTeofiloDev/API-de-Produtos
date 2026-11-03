namespace ApiDeProdutos.Data.Convert.Contract
{
    public interface IParse<TOrigem, TDestino>
    {
        TDestino Parse(TOrigem origem);
        List<TDestino> ParseList(List<TOrigem> origem);
    }
}
