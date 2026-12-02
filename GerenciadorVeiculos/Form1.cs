using System;
using System.Windows.Forms;
using GerenciadorVeiculos.Dados;
using GerenciadorVeiculos.Modelos;

namespace GerenciadorVeiculos
{
    public partial class Form1 : Form
    {
        private int idSelecionado = 0;

        public Form1()
        {
            InitializeComponent();

            if (cmbTipo.Items.Count > 0)
            {
                cmbTipo.SelectedIndex = 0;
            }

            CarregarGrade();
            LimparCampos();
        }

        private void CarregarGrade()
        {
            try
            {
                VeiculoDAO dao = new VeiculoDAO();
                dgvVeiculos.DataSource = dao.ListarTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a lista de veículos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem != null && cmbTipo.SelectedItem.ToString() == "Carro")
            {
                lblEspecifico.Text = "Portas:";
            }
            else
            {
                lblEspecifico.Text = "Cilindradas:";
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtModelo.Text == "" || txtDiaria.Text == "" || txtEspecifico.Text == "")
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string modelo = txtModelo.Text;
                decimal diaria = Convert.ToDecimal(txtDiaria.Text);
                int especifico = Convert.ToInt32(txtEspecifico.Text);
                string tipo = cmbTipo.SelectedItem.ToString();

                Veiculo veiculo = null;

                if (tipo == "Carro")
                {
                    veiculo = new Carro(modelo, diaria, especifico);
                }
                else
                {
                    veiculo = new Moto(modelo, diaria, especifico);
                }

                VeiculoDAO dao = new VeiculoDAO();
                dao.Cadastrar(veiculo);

                decimal seguro = veiculo.CalcularSeguro();
                string mensagem = $"Veículo cadastrado com sucesso no banco de dados!\n\n" +
                                  $"Modelo: {veiculo.Modelo}\n" +
                                  $"Diária: R$ {veiculo.ValorDiaria:F2}\n" +
                                  $"Seguro calculado: R$ {seguro:F2}";

                MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                CarregarGrade();
            }
            catch (FormatException)
            {
                MessageBox.Show("Os campos de Diária e Portas/Cilindradas aceitam somente números.", "Formato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvVeiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvVeiculos.Rows[e.RowIndex];

                idSelecionado = Convert.ToInt32(linha.Cells["ID"].Value);
                txtModelo.Text = linha.Cells["Modelo"].Value.ToString();
                cmbTipo.SelectedItem = linha.Cells["Tipo"].Value.ToString();
                txtDiaria.Text = linha.Cells["Diária (R$)"].Value.ToString();
                txtEspecifico.Text = linha.Cells["Portas / Cilindradas"].Value.ToString();

                txtModelo.ReadOnly = false;
                txtModelo.Enabled = true;

                btnSalvar.Enabled = false;
                btnEditar.Enabled = true;
                btnExcluir.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSelecionado == 0)
                {
                    MessageBox.Show("Clique em um veículo na tabela antes de salvar alterações.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtModelo.Text == "" || txtDiaria.Text == "" || txtEspecifico.Text == "")
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string modelo = txtModelo.Text;
                decimal diaria = Convert.ToDecimal(txtDiaria.Text);
                int especifico = Convert.ToInt32(txtEspecifico.Text);
                string tipo = cmbTipo.SelectedItem.ToString();

                Veiculo veiculo = null;

                if (tipo == "Carro")
                {
                    veiculo = new Carro(modelo, diaria, especifico);
                }
                else
                {
                    veiculo = new Moto(modelo, diaria, especifico);
                }

                veiculo.Id = idSelecionado;

                VeiculoDAO dao = new VeiculoDAO();
                dao.Atualizar(veiculo);

                MessageBox.Show("Dados do veículo atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                CarregarGrade();
            }
            catch (FormatException)
            {
                MessageBox.Show("Os campos de Diária e Portas/Cilindradas aceitam somente números.", "Formato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao atualizar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSelecionado == 0)
                {
                    MessageBox.Show("Clique em um veículo na tabela antes de excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    $"Tem certeza que deseja excluir o veículo '{txtModelo.Text}' (ID {idSelecionado})?",
                    "Confirmar Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resposta == DialogResult.Yes)
                {
                    VeiculoDAO dao = new VeiculoDAO();
                    dao.Excluir(idSelecionado);

                    MessageBox.Show("Veículo removido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimparCampos();
                    CarregarGrade();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtModelo.Clear();
            txtDiaria.Clear();
            txtEspecifico.Clear();

            if (cmbTipo.Items.Count > 0)
            {
                cmbTipo.SelectedIndex = 0;
            }

            txtModelo.ReadOnly = false;
            txtModelo.Enabled = true;

            btnSalvar.Enabled = true;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;

            txtModelo.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
    }
}