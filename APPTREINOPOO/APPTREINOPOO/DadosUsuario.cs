using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPTREINOPOO
{
    public class DadosUsuario
    {
        public string nomeUsuario { get; set; }
        public string matriculaUsuario { get; set; }
        public string senhaUsuario { get; set; }

        public DadosUsuario(string NomeUsuario, string MatriculaUsuario, string SenhaUsuario)
        {
            nomeUsuario = NomeUsuario;
            matriculaUsuario = MatriculaUsuario;
            senhaUsuario = SenhaUsuario;
        }
        public bool VerificaDados()
        {
            return nomeUsuario == "Bernardo" && matriculaUsuario == "000073" && senhaUsuario == "123";
        }
    }
}
