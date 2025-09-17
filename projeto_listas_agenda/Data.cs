using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto_listas_agenda
{
    internal class Data
    {
        private int _dia;
        private int _mes;
        private int _ano;

        public int Dia { get => _dia; set => _dia = value; }
        public int Mes { get => _mes; set => _mes = value; }
        public int Ano { get => _ano; set => _ano = value; }
    
        public Data (int dia, int mes, int ano)
        {
            this._dia = dia;
            this._mes = mes;
            this._ano = ano;
        }
        public Data() { }
        public void setData(int dia, int mes, int ano)
        {
            this._dia = dia;
            this._mes = mes;
            this._ano = ano;    
        }

        public override string ToString()
        {
            return $"{_dia}/{_mes}/{_ano}";
        }
    }
}
