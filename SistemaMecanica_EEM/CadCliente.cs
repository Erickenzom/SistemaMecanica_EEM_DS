using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_EEM
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            //Validação de Text
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo nome é obrigatorio!","Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("O campo codigo é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(dtpNasc.Text))
            {
                MessageBox.Show("O campo data é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNasc.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("O campo email é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("O campo telefone é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefone.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCEP.Text))
            {
                MessageBox.Show("O campo CEP é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCEP.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtN.Text))
            {
                MessageBox.Show("O campo nome é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtN.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo rua é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRua.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBairro.Text))
            {
                MessageBox.Show("O campo bairro é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBairro.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("O campo cidade é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Focus();
                return;
            }
            //Validação de ComboBox
            if (cbEstado.SelectedIndex== -1 || string.IsNullOrWhiteSpace(cbEstado.Text))
            {
                MessageBox.Show("a seleção de um estado é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
              
            }
            if (string.IsNullOrWhiteSpace(txtPais.Text))
            {
                MessageBox.Show("O campo pais é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPais.Focus();
                return;
            }
            //validação de RadioButton
            if (!rbMasc.Checked && !rbFemin.Checked && !rbOutro.Checked )
            {
                MessageBox.Show("O campo de genero é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
