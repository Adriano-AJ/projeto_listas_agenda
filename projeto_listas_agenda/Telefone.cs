using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto_listas_agenda
{
    internal class Telefone
    {
        private string _tipo;
        private string _numero;
        private bool _principal;

        public string Tipo { get => _tipo; set => _tipo = value; }
        public string Numero { get => _numero; set => _numero = value; }
        public bool Principal { get => _principal; set => _principal = value; }
    
        public Telefone(string tipo, string numero, bool principal) 
        { 
            this._tipo = tipo;
            this._numero = numero;
            this._principal = principal;
        }
    }
}
