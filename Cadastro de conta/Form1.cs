using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Cadastro_de_conta
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Contato> contatos = new BindingList<Contato>();

        public Form1()
        {
            InitializeComponent();

            dgvContatos.DataSource = contatos;

            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            txtTelefone.KeyPress -= txtTelefone_KeyPress;
            txtTelefone.KeyPress += txtTelefone_KeyPress;

            btnIncluir.Click -= btnIncluir_Click;
            btnIncluir.Click += btnIncluir_Click;

            btnEditar.Click -= btnEditar_Click;
            btnEditar.Click += btnEditar_Click;

            btnConsultar.Click -= btnConsultar_Click;
            btnConsultar.Click += btnConsultar_Click;

            btnExcluir.Click -= btnExcluir_Click;
            btnExcluir.Click += btnExcluir_Click;

            btnSair.Click -= btnSair_Click;
            btnSair.Click += btnSair_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void txtTelefone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite teclas de controle (Backspace, etc.) e dígitos numéricos
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private Contato BuscarContatoPorCodigo(string codigo)
        {
            foreach (Contato contato in contatos)
            {
                if (!string.IsNullOrWhiteSpace(contato.Codigo) &&
                    contato.Codigo.Trim().Equals(codigo, StringComparison.OrdinalIgnoreCase))
                {
                    return contato;
                }
            }

            return null;
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtNome.Clear();
            txtTelefone.Clear();

            rbInterno.Checked = false;
            rbExterno.Checked = false;

            chk1Ano.Checked = false;
            chk6Meses.Checked = false;
            chk3Meses.Checked = false;

            dtpCadastro.Value = DateTime.Today;
            cmbProspect.SelectedIndex = -1;
            cmbProspect.Text = string.Empty;
        }

        private string ObterLocalSelecionado()
        {
            if (rbInterno.Checked)
                return "Interno";

            if (rbExterno.Checked)
                return "Externo";

            return string.Empty;
        }

        private string ObterVipSelecionado()
        {
            if (chk1Ano.Checked)
                return "1 Ano";

            if (chk6Meses.Checked)
                return "6 Meses";

            if (chk3Meses.Checked)
                return "3 Meses";

            return string.Empty;
        }

        private bool ValidarCampos(Contato contatoAtual = null)
        {
            string codigo = txtCodigo.Text.Trim();
            string nome = txtNome.Text.Trim();
            string telefone = txtTelefone.Text.Trim();

            // 1. Campos obrigatórios e código não vazio
            if (string.IsNullOrWhiteSpace(codigo) ||
                string.IsNullOrWhiteSpace(nome) ||
                string.IsNullOrWhiteSpace(telefone))
            {
                MessageBox.Show(
                    "Preencha todos os campos obrigatórios (Código, Nome e Telefone)!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            // 2. Código duplicado (ignora o próprio contato durante edição)
            foreach (Contato contato in contatos)
            {
                if (contato != contatoAtual &&
                    !string.IsNullOrWhiteSpace(contato.Codigo) &&
                    contato.Codigo.Trim().Equals(codigo, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Já existe um contato cadastrado com esse código!",
                        "Código duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return false;
                }
            }

            // 3. Nome sem números ou caracteres inválidos
            foreach (char caractere in nome)
            {
                if (!char.IsLetter(caractere) &&
                    !char.IsWhiteSpace(caractere) &&
                    caractere != '-' &&
                    caractere != '\'')
                {
                    MessageBox.Show(
                        "O nome não pode conter números ou caracteres inválidos!",
                        "Nome inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return false;
                }
            }

            // 4. Telefone: somente números e 10 ou 11 dígitos (com DDD)
            int quantidadeNumeros = 0;

            foreach (char caractere in telefone)
            {
                if (char.IsDigit(caractere))
                {
                    quantidadeNumeros++;
                }
                else
                {
                    MessageBox.Show(
                        "O telefone deve conter apenas números (sem letras ou símbolos inválidos)!",
                        "Telefone inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return false;
                }
            }

            if (quantidadeNumeros != 10 && quantidadeNumeros != 11)
            {
                MessageBox.Show(
                    "O telefone deve ter 10 ou 11 dígitos, incluindo o DDD!",
                    "Telefone inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            // 5. Local obrigatório (Interno ou Externo)
            if (!rbInterno.Checked && !rbExterno.Checked)
            {
                MessageBox.Show(
                    "Selecione o local (Interno ou Externo)!",
                    "Local obrigatório",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            // 6. VIP: permitir somente uma opção marcada
            int quantidadeVip = 0;
            if (chk1Ano.Checked) quantidadeVip++;
            if (chk6Meses.Checked) quantidadeVip++;
            if (chk3Meses.Checked) quantidadeVip++;

            if (quantidadeVip > 1)
            {
                MessageBox.Show(
                    "Selecione apenas uma opção VIP!",
                    "VIP inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            // 7. Data não pode ser futura
            if (dtpCadastro.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "A data de cadastro não pode ser futura!",
                    "Data inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            Contato novoContato = new Contato
            {
                Codigo = txtCodigo.Text.Trim(),
                Nome = txtNome.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                Local = ObterLocalSelecionado(),
                Vip = ObterVipSelecionado(),
                DataCadastro = dtpCadastro.Value,
                Prospect = cmbProspect.Text.Trim()
            };

            contatos.Add(novoContato);

            MessageBox.Show(
                "Contato cadastrado com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            LimparCampos();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show(
                    "Informe o código do contato para consultar!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contato contatoEncontrado = BuscarContatoPorCodigo(codigo);

            if (contatoEncontrado == null)
            {
                MessageBox.Show(
                    "Contato não encontrado!",
                    "Consulta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            txtCodigo.Text = contatoEncontrado.Codigo;
            txtNome.Text = contatoEncontrado.Nome;
            txtTelefone.Text = contatoEncontrado.Telefone;

            rbInterno.Checked = contatoEncontrado.Local == "Interno";
            rbExterno.Checked = contatoEncontrado.Local == "Externo";

            chk1Ano.Checked = contatoEncontrado.Vip == "1 Ano";
            chk6Meses.Checked = contatoEncontrado.Vip == "6 Meses";
            chk3Meses.Checked = contatoEncontrado.Vip == "3 Meses";

            dtpCadastro.Value = contatoEncontrado.DataCadastro;
            cmbProspect.Text = contatoEncontrado.Prospect;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show(
                    "Informe ou consulte o código do contato antes de editar!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contato contatoEncontrado = BuscarContatoPorCodigo(codigo);

            if (contatoEncontrado == null)
            {
                MessageBox.Show(
                    "Contato não encontrado!",
                    "Edição",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (!ValidarCampos(contatoEncontrado))
                return;

            contatoEncontrado.Nome = txtNome.Text.Trim();
            contatoEncontrado.Telefone = txtTelefone.Text.Trim();
            contatoEncontrado.Local = ObterLocalSelecionado();
            contatoEncontrado.Vip = ObterVipSelecionado();
            contatoEncontrado.DataCadastro = dtpCadastro.Value;
            contatoEncontrado.Prospect = cmbProspect.Text.Trim();

            dgvContatos.Refresh();

            MessageBox.Show(
                "Contato atualizado com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show(
                    "Informe ou consulte o código do contato para excluir!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contato contatoEncontrado = BuscarContatoPorCodigo(codigo);

            if (contatoEncontrado == null)
            {
                MessageBox.Show(
                    "Contato não encontrado!",
                    "Exclusão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este contato?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                contatos.Remove(contatoEncontrado);

                MessageBox.Show(
                    "Contato excluído com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimparCampos();
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show(
                "Deseja realmente sair do programa?",
                "Confirmar saída",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}