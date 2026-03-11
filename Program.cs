using System;
using System.Runtime.CompilerServices;
using Aula04Colecoes.Models;
using Microsoft.Win32.SafeHandles;

namespace Aula04Colecoes
{
    internal class Program
    {
        static List<Funcionario> lista = new List<Funcionario>();
        static void Main(string[] args)
        {
            CriarLista();
            Console.WriteLine("DIgite um id");
            int idDigitado = int.Parse(Console.ReadLine());
            ObterPorId(idDigitado);

            ContarFuncionario();
            SomarSalarios();
            AdicionarFuncionario();
            ExibirLista();
        }

        public static void ObterPorId(int id)
        {
            Funcionario fBusca = lista.Find(x => x.id == id);
            Console.WriteLine($"Encontrado: {fBusca.Nome}");
        }

        public static void CriarLista()
        {
            Funcionario f1 = new Funcionario();
            f1.id = 1;
            f1.Nome = "Neymar";
            f1.Cpf = "12345678910";
            f1.DataAdmissão = DateTime.Parse("01/01/2000");
            f1.Salario = 100.000M;
            f1.TipoFuncionarioEnum = Models.Enuns.TipoFuncionarioEnum.CLT;
            lista.Add(f1);

            Funcionario f2 = new Funcionario();
            f2.id = 2;
            f2.Nome = "Cristiano Ronaldo";
            f2.Cpf = "23456789011";
            f2.DataAdmissão = DateTime.Parse("05/02/2005");
            f2.Salario = 95000.00M;
            f2.TipoFuncionarioEnum = Models.Enuns.TipoFuncionarioEnum.CLT;
            lista.Add(f2);

            Funcionario f3 = new Funcionario();
            f3.id = 3;
            f3.Nome = "Lionel Messi";
            f3.Cpf = "34567890122";
            f3.DataAdmissão = DateTime.Parse("10/03/2006");
            f3.Salario = 98000.00M;
            f3.TipoFuncionarioEnum = Models.Enuns.TipoFuncionarioEnum.CLT;
            lista.Add(f3);

            Funcionario f4 = new Funcionario();
            f4.id = 4;
            f4.Nome = "Kylian Mbappé";
            f4.Cpf = "45678901233";
            f4.DataAdmissão = DateTime.Parse("15/04/2018");
            f4.Salario = 87000.00M;
            f4.TipoFuncionarioEnum = Models.Enuns.TipoFuncionarioEnum.CLT;
            lista.Add(f4);

            Funcionario f5 = new Funcionario();
            f5.id = 5;
            f5.Nome = "Erling Haaland";
            f5.Cpf = "56789012344";
            f5.DataAdmissão = DateTime.Parse("20/05/2019");
            f5.Salario = 83000.00M;
            f5.TipoFuncionarioEnum = Models.Enuns.TipoFuncionarioEnum.CLT;
            lista.Add(f5);

            Funcionario f6 = new Funcionario();
            f6.id = 6;
            f6.Nome = "Vinicius Junior";
            f6.Cpf = "67890123455";
            f6.DataAdmissão = DateTime.Parse("01/06/2020");
            f6.Salario = 75000.00M;
            f6.TipoFuncionarioEnum = Models.Enuns.TipoFuncionarioEnum.CLT;
            lista.Add(f6);
        }

        public static void ContarFuncionario()
        {
            int qtd = lista.Count();
            Console.WriteLine($"Existem {qtd} funcionario:");
        }
        public static void SomarSalarios()
        {
            decimal somatorio = lista.Sum(x => x.Salario);
            Console.WriteLine(string.Format("A soma dos salarios é {0:c2}.", somatorio));
        }
        public static void AdicionarFuncionario()
        {
            Funcionario f = new Funcionario();

            Console.WriteLine("Digite o nome: ");
            f.Nome = Console.ReadLine();

            Console.WriteLine("Digite o salário: ");
            f.Salario = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite a data de admissão: ");
            f.DataAdmissão = DateTime.Parse(Console.ReadLine());

            if (string.IsNullOrEmpty(f.Nome))
            {
                Console.WriteLine("O nome deve ser preenchido");
                return;
            }
            else if (f.Salario == 0)
            {
                Console.WriteLine("Valor do salário não pode ser 0");
                return;
            }
            else
            {
                lista.Add(f);
                ExibirLista();
            }

        }
        public static void ExibirLista()
        {
            string dados = "";
            for (int i = 0; i < lista.Count; i++)
            {
                dados += "--------------------------------------\n";
                dados += string.Format("Id: {0} \n", lista[i].id);
                dados += string.Format("Nome: {0} \n", lista[i].Nome);
                dados += string.Format("CPF: {0} \n", lista[i].Cpf);
                dados += string.Format("Admissão: {0:dd/MM/yyyy} \n", lista[i].DataAdmissão);
                dados += string.Format("Salário: {0:c2} \n", lista[i].Salario);
                dados += string.Format("Tipo: {0} \n", lista[i].TipoFuncionarioEnum);
                dados += "--------------------------------------\n";
            }

            Console.WriteLine(dados);
        }
    }
}