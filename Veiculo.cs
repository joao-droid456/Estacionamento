using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estacionamento
{
  public class Veiculo
{
    public string Placa { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public int HoraEntrada { get; set; }
}
}