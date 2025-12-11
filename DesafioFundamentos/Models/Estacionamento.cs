using MySqlConnector;

namespace DesafioFundamentos.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        public string placa { get; set; }
        // public string modelo { get; set; }
        private List<string> veiculos = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora, string placa)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
            this.placa = placa;
        }

        public void AdicionarVeiculo()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=estacionamento;Uid=root;Pwd=@@Banco321!;";


            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            DateTime date = DateTime.Now;
            string valorTotal = "";


            // TODO: Pedir para o usuário digitar uma placa (ReadLine) e adicionar na lista "veiculos"
            // *IMPLEMENTE AQUI*

            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string placa = Console.ReadLine();
            veiculos.Add(placa);

            string sql = "INSERT INTO veiculos (dataCadastro, placa, valorTotal) VALUES (@data, @placa, @valor)";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@data", date);
            cmd.Parameters.AddWithValue("@placa", placa);
            cmd.Parameters.AddWithValue("@valor", valorTotal);

            cmd.ExecuteNonQuery();


            Console.WriteLine("Veículo adicionado com sucesso!");

        }

        public void RemoverVeiculo()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=estacionamento;Uid=root;Pwd=@@Banco321!;";

            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            Console.WriteLine("Digite a placa do veículo para remover:");

            // Pedir para o usuário digitar a placa e armazenar na variável placa
            // *IMPLEMENTE AQUI*
            string placa = Console.ReadLine().ToUpper();

            string sql = "SELECT placa FROM veiculos WHERE placa = @placa";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@placa", placa);

            var resultado = cmd.ExecuteScalar();


            // Verifica se o veículo existe
            if (resultado == null)
            {
                Console.WriteLine("Carro não encontrado para ser removido");
                return;
            }

                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");
                int horas = Convert.ToInt32(Console.ReadLine());


                // TODO: Pedir para o usuário digitar a quantidade de horas que o veículo permaneceu estacionado,
                // TODO: Realizar o seguinte cálculo: "precoInicial + precoPorHora * horas" para a variável valorTotal                
                // *IMPLEMENTE AQUI*
                decimal valorTotal = (this.precoInicial + this.precoPorHora) * horas;


                // TODO: Remover a placa digitada da lista de veículos
                // *IMPLEMENTE AQUI*
                veiculos.Remove(placa);

                string remocaoPlaca = "DELETE FROM veiculos WHERE placa = @placa";
                using var deleteCmd = new MySqlCommand(remocaoPlaca, connection);
                deleteCmd.Parameters.AddWithValue("@placa", placa);
                deleteCmd.ExecuteNonQuery();

                Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
            
    
        }

        public void ListarVeiculos()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=estacionamento;Uid=root;Pwd=@@Banco321!;";

            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT placa FROM veiculos";
            using var cmd = new MySqlCommand(sql, connection);

            using var reader = cmd.ExecuteReader();

            // Verifica se há veículos no estacionamento
            if (reader.Read() != null)
            {
                // TODO: Realizar um laço de repetição, exibindo os veículos estacionados
                // *IMPLEMENTE AQUI*

                while (reader.Read())
                {
                    Console.WriteLine($"Placa no banco: {reader.GetString("placa")}");
                }

            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
        }
    }
}
