using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Projeto_PI
{
    public partial class FormProduto : Form
    {
        public FormProduto()
        {
            InitializeComponent();
        }

        private void FormProduto_Load(object sender, EventArgs e)
        {

        }
        //Essa tela possui o botão para registrar, editar e excluir um produto, além de uma listagem dos produtos já registrados
        //Nessa tela possui também, possibilidade de cadastrar um produto, editá-lo ou excluí-lo, além de uma listagem dos produtos já registrados.
        //Possui também campos para ir para telas como: Cliente, Estoque e Fornecedor
    }
}
