namespace UrbanApi.Utils
{
    public static class ControleStatus
    {
        /// <summary>
        /// Define as regras para transição de status do chamado.
        /// </summary>
        public static bool PodeAlterarStatus(StatusEnum statusAtual, StatusEnum novoStatus)
        {
            return statusAtual switch
            {
                StatusEnum.Rascunho => novoStatus == StatusEnum.Pendente,
                StatusEnum.Pendente => novoStatus == StatusEnum.EmAndamento || novoStatus == StatusEnum.Cancelado,
                StatusEnum.EmAndamento => novoStatus == StatusEnum.Resolvido || novoStatus == StatusEnum.Cancelado,
                _ => false // Se o status for Resolvido ou Cancelado, não pode ser alterado
            };
        }
    }
}
