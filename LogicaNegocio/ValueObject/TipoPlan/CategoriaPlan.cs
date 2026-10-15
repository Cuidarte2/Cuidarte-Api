using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LogicaNegocio.ValueObject.TipoPlan
{
    [Flags]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CategoriaPlan
    {
        Generico = 1,
        Personalizado = 2,
        Convenio = 3
    }
}
