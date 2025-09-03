using System;
using System.Collections.Generic;

namespace VendasEmpresa
{
    // Classe Venda
    public class Venda
    {
        private int qtde;
        private double valor;

        public Venda(int qtde, double valor)
        {
            this.qtde = qtde;
            this.valor = valor;
        }

        public double ValorMedio()
        {
            return qtde > 0 ? valor / qtde : 0.0;
        }

        public int Qtde => qtde;
        public double Valor => valor;
    }

    // Classe Vendedor
    public class Vendedor
    {
        private int id;
        private string nome;
        private double percComissao;
        private Venda[] asVendas;

        public Vendedor(int id, string nome, double percComissao)
        {
            this.id = id;
            this.nome = nome;
            this.percComissao = percComissao;
            this.asVendas = new Venda[31];
            for (int i = 0; i < 31; i++)
                asVendas[i] = new Venda(0, 0.0);
        }

        public void RegistrarVenda(int dia, Venda venda)
        {
            if (dia >= 1 && dia <= 31)
            {
                asVendas[dia - 1] = venda;
            }
        }

        public double ValorVendas()
        {
            double total = 0.0;
            foreach (var venda in asVendas)
            {
                total += venda.Valor;
            }
            return total;
        }

        public double ValorComissao()
        {
            return ValorVendas() * (percComissao / 100.0);
        }

        public double ValorMedioDiario()
        {
            double total = 0.0;
            int diasComVenda = 0;
            foreach (var venda in asVendas)
            {
                if (venda.Qtde > 0)
                {
                    total += venda.ValorMedio();
                    diasComVenda++;
                }
            }
            return diasComVenda > 0 ? total / diasComVenda : 0.0;
        }

        public bool TemVendas()
        {
            foreach (var venda in asVendas)
            {
                if (venda.Qtde > 0)
                    return true;
            }
            return false;
        }

        public int Id => id;
public string Nome => nome;
    }

    // Classe Vendedores
    public class Vendedores
    {
        private List<Vendedor> osVendedores;
        private readonly int max;

        public Vendedores(int maximo)
        {
            max = maximo;
            osVendedores = new List<Vendedor>();
        }

        public bool AddVendedor(Vendedor v)
        {
            if (osVendedores.Count >= max)
                return false;
            osVendedores.Add(v);
            return true;
        }

        public bool DelVendedor(int id)
        {
            var vendedor = osVendedores.Find(v => v.Id == id);
            if (vendedor == null || vendedor.TemVendas())
                return false;
            osVendedores.Remove(vendedor);
            return true;
        }

        public Vendedor SearchVendedor(int id)
        {
            return osVendedores.Find(v => v.Id == id);
        }

        public double ValorVendas()
        {
            double total = 0.0;
            foreach (var vendedor in osVendedores)
            {
                total += vendedor.ValorVendas();
            }
            return total;
        }

        public double ValorComissao()
        {
            double total = 0.0;
            foreach (var vendedor in osVendedores)
            {
                total += vendedor.ValorComissao();
            }
            return total;
        }

        public void ListarVendedores()
        {
            Console.WriteLine("\nListagem de Vendedores:");
            Console.WriteLine("ID | Nome | Total Vendas | Comissão");
            Console.WriteLine("-------------------------------------");
            foreach (var vendedor in osVendedores)
            {
                Console.WriteLine($"{vendedor.Id} | {vendedor.Nome} | {vendedor.ValorVendas():F2} | {vendedor.ValorComissao():F2}");
            }
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Total Vendas: {ValorVendas():F2}");
            Console.WriteLine($"Total Comissão: {ValorComissao():F2}");
        }

        public int Qtde => osVendedores.Count;
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            Vendedores empresa = new Vendedores(10);
            int opcao;

            do
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("0. Sair");
                Console.WriteLine("1. Cadastrar vendedor");
                Console.WriteLine("2. Consultar vendedor");
                Console.WriteLine("3. Excluir vendedor");
                Console.WriteLine("4. Registrar venda");
                Console.WriteLine("5. Listar vendedores");
                Console.Write("Escolha uma opção: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        if (empresa.Qtde >= 10)
                        {
                            Console.WriteLine("Limite de vendedores atingido!");
                            break;
                        }
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();
                        Console.Write("Percentual de comissão (%): ");
                        double perc = double.Parse(Console.ReadLine());
                        Vendedor v = new Vendedor(id, nome, perc);
                        if (empresa.AddVendedor(v))
                        {
                            Console.WriteLine("Vendedor cadastrado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Erro ao cadastrar vendedor!");
                        }
                        break;

                    case 2:
                        Console.Write("ID do vendedor: ");
                        int idConsulta = int.Parse(Console.ReadLine());
                        Vendedor vendedor = empresa.SearchVendedor(idConsulta);
                        if (vendedor != null)
                        {
                            Console.WriteLine($"ID: {vendedor.Id}");
                            Console.WriteLine($"Nome: {vendedor.Nome}");
                            Console.WriteLine($"Total Vendas: {vendedor.ValorVendas():F2}");
                            Console.WriteLine($"Comissão Devida: {vendedor.ValorComissao():F2}");
                            Console.WriteLine($"Valor Médio Diário: {vendedor.ValorMedioDiario():F2}");
                        }
else
                        {
                            Console.WriteLine("Vendedor não encontrado!");
                        }
                        break;

                    case 3:
                        Console.Write("ID do vendedor: ");
                        int idExcluir = int.Parse(Console.ReadLine());
                        if (empresa.DelVendedor(idExcluir))
                        {
                            Console.WriteLine("Vendedor excluído com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Erro: vendedor não encontrado ou possui vendas registradas!");
                        }
                        break;

                    case 4:
                        Console.Write("ID do vendedor: ");
                        int idVenda = int.Parse(Console.ReadLine());
                        Vendedor vendedorVenda = empresa.SearchVendedor(idVenda);
                        if (vendedorVenda != null)
                        {
                            Console.Write("Dia (1-31): ");
                            int dia = int.Parse(Console.ReadLine());
                            Console.Write("Quantidade de vendas: ");
                            int qtde = int.Parse(Console.ReadLine());
                            Console.Write("Valor total das vendas: ");
                            double valor = double.Parse(Console.ReadLine());
                            Venda venda = new Venda(qtde, valor);
                            vendedorVenda.RegistrarVenda(dia, venda);
                            Console.WriteLine("Venda registrada com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Vendedor não encontrado!");
                        }
                        break;

                    case 5:
                        empresa.ListarVendedores();
                        break;

                    case 0:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            } while (opcao != 0);
        }
    }
}