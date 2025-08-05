using System.Text;
using System.Security.Cryptography;

namespace Exemplo_Código_Bitcoin
{
    internal class Program
    {
        class SimplifiedBitcoinBlock
    {
        // Gera um hash SHA-256
        public static string SHA256Hash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        // Faz hash duplo (igual o Bitcoin)
        public static string DoubleSHA256(string input)
        {
            return SHA256Hash(SHA256Hash(input));
        }

        // Simula cálculo da Merkle Root (bem simples)
        public static string CalculateMerkleRoot(List<string> transactions)
        {
            List<string> hashes = new List<string>();
            foreach (string tx in transactions)
                hashes.Add(SHA256Hash(tx));

            while (hashes.Count > 1)
            {
                List<string> newLevel = new List<string>();

                for (int i = 0; i < hashes.Count; i += 2)
                {
                    string left = hashes[i];
                    string right = (i + 1 < hashes.Count) ? hashes[i + 1] : left; // Duplicar último se ímpar
                    string combined = left + right;
                    newLevel.Add(SHA256Hash(combined));
                }

                hashes = newLevel;
            }

            return hashes[0];
        }

        // Simula mineração (acha um hash que começa com 0000)
        public static void MineBlock(string previousHash, List<string> transactions, int difficulty)
        {
            string merkleRoot = CalculateMerkleRoot(transactions);
            int nonce = 0;
            string hash = "";
            string targetPrefix = new string('0', difficulty);

            Console.WriteLine("Minerando bloco...");
            while (true)
            {
                string header = previousHash + merkleRoot + nonce;
                hash = DoubleSHA256(header);

                if (hash.StartsWith(targetPrefix))
                {
                    Console.WriteLine("✅ Bloco minerado!");
                    Console.WriteLine("Nonce: " + nonce);
                    Console.WriteLine("Hash: " + hash);
                    break;
                }

                nonce++;
            }
        }

        public static void Main(string[] args)
        {
            List<string> transactions = new List<string>
        {
            "Alice envia 1 BTC para Bob",
            "Carol envia 2 BTC para Dave",
            "Eve envia 0.5 BTC para Frank"
        };

            string previousBlockHash = "00000000000000000000000000000000";
            int difficulty = 4; // Nível de dificuldade (número de zeros)

            MineBlock(previousBlockHash, transactions, difficulty);
        }
    }

}
}
