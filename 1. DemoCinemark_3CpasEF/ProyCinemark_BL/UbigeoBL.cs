using System;
using System.Collections.Generic;
using System.Text;
using ProyCinemark_ADO;
using ProyCinemark_BE;

namespace ProyCinemark_BL
{
    public class UbigeoBL
    {
        private readonly UbigeoADO _ubigeoADO = new UbigeoADO();

        public List<UbigeoBE> ListarUbigeos()
        {
            return _ubigeoADO.ListarUbigeos();
        }
    }
}
