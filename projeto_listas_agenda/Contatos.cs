using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto_listas_agenda
{
    internal class Contatos
    {
        private List<Contato> _agenda;

        public List<Contato> Agenda { get => _agenda;}

        public Contatos()
        {
            _agenda = new List<Contato>();
        }
        public bool Adicionar(Contato c)
        {
           _agenda.Add(c);
           return true;
        }
        public Contato Pesquisar(Contato c)
        {
            Contato contatoP = new Contato();
            foreach (Contato contato in _agenda)
            {
                if (contato.Equals(c))
                {
                    contatoP = c;
                    return contatoP;
                }
            }

            return contatoP;
        }

        public bool Alterar(Contato c)
        {
            int index = _agenda.IndexOf(c);
            if(index == -1)
                return false;
            else
                _agenda.Remove(c);
                _agenda.Insert(index, c);
            return true;
        }

        public bool Remover(Contato c)
        {
            return _agenda.Remove(c) ? true : false;
        }
    }
}
