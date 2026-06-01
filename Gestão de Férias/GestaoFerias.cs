using MySql.Data.MySqlClient;
using System;
using System.IO;
using System.Windows.Forms;

namespace GestaoDeFerias
{
    public partial class GestaoFerias : Form
    {
        string conexao;

        int idFuncionario = 0;

        public GestaoFerias()
        {
            InitializeComponent();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            carregarCargos();

            carregarEstados();

            configurarGrid();

            txtServidor.Text = "127.0.0.1";

            txtPorta.Text = "3306";

            txtUser.Text = "root";
        }

        private void carregarEstados()
        {
            cmbEstado.Items.Clear();

            cmbEstado.Items.Add("Pendente");

            cmbEstado.Items.Add("Aprovada");

            cmbEstado.Items.Add("Cancelada");
        }

        private void carregarCargos()
        {
            cmbCargo.Items.Clear();

            cmbCargo.Items.Add("Gerente");

            cmbCargo.Items.Add("Supervisor");

            cmbCargo.Items.Add("Analista");

            cmbCargo.Items.Add("Programador");

            cmbCargo.Items.Add("Assistente");
        }

        private void configurarGrid()
        {
            gridTabela.ReadOnly = true;

            gridTabela.AllowUserToAddRows = false;

            gridTabela.AllowUserToDeleteRows = false;

            gridTabela.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            gridTabela.MultiSelect = false;

            gridTabela.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                conexao =
                "server=" + txtServidor.Text +
                ";port=" + txtPorta.Text +
                ";user=" + txtUser.Text +
                ";password=" + txtSenha.Text +
                ";database=empresa";

                MySqlConnection ligar =
                new MySqlConnection(conexao);

                ligar.Open();

                MessageBox.Show("Conectado com sucesso!");

                ligar.Close();

                carregarTabela();

                carregarDepartamentos();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void carregarTabela()
        {
            try
            {
                MySqlConnection ligar =
                new MySqlConnection(conexao);

                ligar.Open();

                string sql =
                "SELECT fun.id, fun.nome, fun.email, dep.nome AS departamento, fun.cargo " +
                "FROM funcionarios fun " +
                "INNER JOIN departamentos dep " +
                "ON fun.departamento_id = dep.id";

                MySqlDataAdapter da =
                new MySqlDataAdapter(sql, ligar);

                System.Data.DataTable dt =
                new System.Data.DataTable();

                da.Fill(dt);

                gridTabela.DataSource = dt;

                gridTabela.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

                ligar.Close();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void carregarDepartamentos()
        {
            try
            {
                MySqlConnection ligar =
                new MySqlConnection(conexao);

                ligar.Open();

                string sql =
                "SELECT nome FROM departamentos";

                MySqlCommand cmd =
                new MySqlCommand(sql, ligar);

                MySqlDataReader dados =
                cmd.ExecuteReader();

                cmbDep.Items.Clear();

                while (dados.Read())
                {
                    cmbDep.Items.Add(
                    dados["nome"].ToString());
                }

                ligar.Close();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog foto =
                new OpenFileDialog();

                foto.Filter =
                "Imagem|*.jpg;*.jpeg;*.png";

                if (foto.ShowDialog() ==
                DialogResult.OK)
                {
                    picFoto.ImageLocation =
                    foto.FileName;
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idFuncionario == 0)
                {
                    MessageBox.Show(
                    "Selecione um funcionário");

                    return;
                }
                if (picFoto.Image == null)
                {
                    MessageBox.Show("Carregue uma foto do funcionário");

                    return;
                }

                if (dataFim.Value <
                    dataInicio.Value)
                {
                    MessageBox.Show(
                    "Data final inválida");

                    return;
                }

                MySqlConnection ligar =
                new MySqlConnection(conexao);

                ligar.Open();

                string sqlVerificar =
                "SELECT COUNT(*) " +
                "FROM ferias f " +
                "INNER JOIN funcionarios fun " +
                "ON f.funcionario_id = fun.id " +
                "WHERE fun.departamento = @departamento " +
                "AND @inicio <= f.data_fim " +
                "AND @fim >= f.data_inicio";

                MySqlCommand cmdVerificar =
                new MySqlCommand(sqlVerificar, ligar);

                cmdVerificar.Parameters.AddWithValue(
                "@departamento",
                cmbDep.Text);

                cmdVerificar.Parameters.AddWithValue(
                "@inicio",
                dataInicio.Value.Date);

                cmdVerificar.Parameters.AddWithValue(
                "@fim",
                dataFim.Value.Date);

                int quantidade =
                Convert.ToInt32(
                cmdVerificar.ExecuteScalar());

                if (quantidade >= 2)
                {
                    MessageBox.Show(
                    "Já existem 2 funcionários deste setor de férias nessas datas.");

                    ligar.Close();

                    return;
                }

                int dias =
                (dataFim.Value.Date -
                dataInicio.Value.Date).Days;

                txtDias.Text =
                dias.ToString();

                string sql =
                "INSERT INTO ferias " +
                "(funcionario_id, data_inicio, data_fim, dias, estado, observacao) " +
                "VALUES " +
                "(@funcionario, @inicio, @fim, @dias, @estado, @obs)";

                MySqlCommand cmd =
                new MySqlCommand(sql, ligar);

                cmd.Parameters.AddWithValue(
                "@funcionario",
                idFuncionario);

                cmd.Parameters.AddWithValue(
                "@inicio",
                dataInicio.Value.Date);

                cmd.Parameters.AddWithValue(
                "@fim",
                dataFim.Value.Date);

                cmd.Parameters.AddWithValue(
                "@dias",
                dias);

                cmd.Parameters.AddWithValue(
                "@estado",
                cmbEstado.Text);

                cmd.Parameters.AddWithValue(
                "@obs",
                richObs.Text);

                cmd.ExecuteNonQuery();

                ligar.Close();

                MessageBox.Show(
                "Férias agendadas com sucesso!");

                limparCampos();
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                "Erro: " + erro.Message);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "Atualização ainda não implementada.");
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "Remoção ainda não implementada.");
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            limparCampos();
        }

        private void limparCampos()
        {
            txtNome.Clear();

            txtEmail.Clear();

            cmbDep.Text = "";

            cmbCargo.Text = "";

            txtDias.Clear();

            cmbEstado.Text = "";

            richObs.Clear();

            picFoto.Image = null;

            idFuncionario = 0;
        }

        private void gridTabela_CellClick(object sender,
        DataGridViewCellEventArgs e)
        {
            try
            {
                if (gridTabela.CurrentRow != null)
                {
                    idFuncionario =
                    Convert.ToInt32(
                    gridTabela.CurrentRow.Cells[0].Value);

                    txtNome.Text =
                    gridTabela.CurrentRow.Cells[1].Value.ToString();

                    txtEmail.Text =
                    gridTabela.CurrentRow.Cells[2].Value.ToString();

                    cmbDep.Text =
                    gridTabela.CurrentRow.Cells[3].Value.ToString();

                    cmbCargo.Text =
                    gridTabela.CurrentRow.Cells[4].Value.ToString();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }
    }
}