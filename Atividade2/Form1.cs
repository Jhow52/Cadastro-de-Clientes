using MySql.Data.MySqlClient;
using System.Configuration;
using System.Security.Policy;

namespace Atividade2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public String nome;

        private void buttonInserirCliente_Click(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ToString();
            MySqlConnection conexao = new MySqlConnection(conn);
            try
            {
                conexao.Open();
                MessageBox.Show("conexao foi criada com sucesso");
                MySqlCommand comando = new MySqlCommand();
                comando = conexao.CreateCommand();
                comando.CommandText = "insert into clientes (nome, endereco, telefone) " +
        "values (@vNome, @vEndereco, @vTelefone)";
                comando.Parameters.AddWithValue("vNome", textBoxName.Text.Trim());
                comando.Parameters.AddWithValue("vEndereco", textBoxEndereco.Text.Trim());
                comando.Parameters.AddWithValue("vTelefone", textBoxTelefone.Text.Trim());
                int valorRetorno = comando.ExecuteNonQuery();
                if (valorRetorno < 1)
                {
                    MessageBox.Show("Erro ao inserir");
                }
                else
                {
                    MessageBox.Show("Inserido com sucesso");
                }
            }
            catch (MySqlException mysqle)
            {
                MessageBox.Show("Erro de acesso ao mysql...." + mysqle.Message, "ERRO");
            }
            finally
            {
                conexao.Close();
            }
        }

        private void buttonConsultaCliente_Click(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ToString();
            MySqlConnection con = new MySqlConnection(conn);
            con.Open();
            string comando = "Select * from clientes where nome = @nome";
            MySqlCommand com = new MySqlCommand(comando, con);
            com.Parameters.Add("@nome", MySqlDbType.VarChar).Value = textBoxNome2.Text;

            try
            {
                if (textBoxNome2.Text == "")
                {
                    throw new Exception("Você esqueceu de digitar um nome...");
                }
                MySqlDataReader cs = com.ExecuteReader();
                if (cs.HasRows == false)
                {
                    throw new Exception("Nome não encontrado");
                }
                else
                {
                    cs.Read();
                    textBoxId.Text = Convert.ToString(cs["id"]);
                    textBoxName.Text = Convert.ToString(cs["nome"]);
                    textBoxEndereco.Text = Convert.ToString(cs["endereco"]);
                    textBoxTelefone.Text = Convert.ToString(cs["telefone"]);
                }
            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
            }
        }

        private void buttonAlterar_Click(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ToString();
            MySqlConnection conexao = new MySqlConnection(conn);
            try
            {
                conexao.Open();
                MessageBox.Show("Conexao criada com sucesso");
                MySqlCommand comando = new MySqlCommand();
                comando = conexao.CreateCommand();
                comando.CommandText = "update clientes set Nome=@vNome, Endereco=@vEndereco," +
"Telefone = @vTelefone where id = @vId; ";
                comando.Parameters.AddWithValue("vId", textBoxId2.Text);
                comando.Parameters.AddWithValue("vNome", textBoxName.Text.Trim());
                comando.Parameters.AddWithValue("vEndereco", textBoxEndereco.Text.Trim());
                comando.Parameters.AddWithValue("vTelefone", textBoxTelefone.Text.Trim());
                int valorRetorno = comando.ExecuteNonQuery();
                if (valorRetorno < 1)
                    MessageBox.Show("Erro ao atualizar");
                else
                    MessageBox.Show("Atualizado com sucesso");
            }
            catch (MySqlException msqle)
            {
                MessageBox.Show("Erro de acesso ao mysql...." + msqle.Message, "ERRO");
            }
            finally
            {
                conexao.Close();
            }
        }

        private void buttonExcluir_Click(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ToString();
            MySqlConnection conexao = new MySqlConnection(conn);

            try
            {
                conexao.Open();

                MySqlCommand comando = conexao.CreateCommand();

                comando.CommandText = "delete from Clientes where id = @vId";

                comando.Parameters.AddWithValue("vId", textBoxId2.Text.Trim());

                int valorRetorno = comando.ExecuteNonQuery();

                if (valorRetorno > 0)
                    MessageBox.Show("Excluído com sucesso");
                else
                    MessageBox.Show("ID não encontrado");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexao.Close();
            }
        }
    }
}
