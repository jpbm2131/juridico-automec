using System;
using System.Collections.Generic;
using System.Linq;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code
{
    public static class StatusDeTelefoneHelper
    {

        public static KeyValuePair<int, string> TraduzirStatus(TiposDeResultadoDeContatoViaFone Tipos)
        {
            string Msg = Tipos switch
            {
                TiposDeResultadoDeContatoViaFone.INDICACAO_PROSSIVEL_PROPRIETARIO => "O contato indicou um possível proprietário",
                TiposDeResultadoDeContatoViaFone.AGENDAMENTO => "Agendar uma data para o recall",
                TiposDeResultadoDeContatoViaFone.RETORNAR_LIGACAO => "Efetuar novo contato posteriormente",
                TiposDeResultadoDeContatoViaFone.RECALL_EFETUADO_INTERNO => "O recall já foi efetuado (internamente)",
                TiposDeResultadoDeContatoViaFone.RECALL_EFETUADO_EXTERNO => "O recall já foi efetuado (externamente)",
                TiposDeResultadoDeContatoViaFone.SEM_INTERESSE_PROPRIETARIO => "O proprietário não tem interesse no recall",
                TiposDeResultadoDeContatoViaFone.VEICULO_FORA_CIRCULACAO => "O veículo não está mais em circulação",
                TiposDeResultadoDeContatoViaFone.TELEFONE_INVALIDO => "O telefone não é válido",
                TiposDeResultadoDeContatoViaFone.SEM_CONTATO => "Não foi possível fazer contato",
                TiposDeResultadoDeContatoViaFone.NAO_PROPRIETARIO => "O telefone não é do possível proprietário",
                _ => Tipos.ToNome()
            };

            return new KeyValuePair<int, string>((int)Tipos, Msg);
        }

        public static TiposDeResultadoDeContatoViaFone[] ObterStatusDeConfirmacao()
        {
            return Enum.GetValues<TiposDeResultadoDeContatoViaFone>().Where(x => (int)x > 0 && (int)x <= 50).ToArray();

        }
        public static TiposDeResultadoDeContatoViaFone[] ObterStatusDeInvalidacao()
        {
            return Enum.GetValues<TiposDeResultadoDeContatoViaFone>().Where(x => (int)x >= 51).ToArray();
        }

    }
}
