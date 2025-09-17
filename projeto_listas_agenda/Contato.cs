using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto_listas_agenda
{
    internal class Contato
    {
        private string _email;
        private string _nome;
        private Data _dtNasc;
        private List<Telefone> _telefones;

        public string Email { get => _email; set => _email = value; }
        public string Nome { get => _nome; set => _nome = value; }
        internal Data DtNasc { get => _dtNasc; set => _dtNasc = value; }
        internal List<Telefone> Telefones { get => _telefones;}

        public Contato(string email, string nome, Data dtNasc)
        {
            this._email = email;
            this._nome = nome;
            this._dtNasc = dtNasc;
            this._telefones = new List<Telefone>();
        }
        public Contato(): this("", "", new Data()) { }
      
        public int getIdade()
        {
            return DtNasc.Ano - DateTime.Now.Year;
        }
        public void adicionarTelefone(Telefone t)
        {
            Telefones.Add(t);
        }
        public string getTelefonePrincipal()
        {
            foreach(Telefone t in Telefones)
            {
                if(t.Principal == true)
                    return $"{t.Numero}";
            }
            return "Telefone não encontrado.";
        }

        public override string ToString()
        {
            return $"Email: {Email}\n" +
                $"Nome: {Nome}\n" +
                $"Data de nascimento: {DtNasc}\n" +
                $"Telefone: {getTelefonePrincipal()}";
        }

        public override bool Equals(object obj)
        {
            return (Email == ((Contato)obj).Email)? true: false;
        }
    }
}
