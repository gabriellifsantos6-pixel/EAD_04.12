using EAD_04._12;

Produto p = new Produto();
bool temProduto = false;
int opção = 0;

while (opção != 4)
{
    Console.WriteLine("\n1 - Cadastrar produto");
    Console.WriteLine("2 - Exibir produto");
    Console.WriteLine("3 - Exibir valor total");
    Console.WriteLine("4 - Sair");
    Console.WriteLine("Opção: ");
    opção = int.Parse(Console.ReadLine());

    switch (opção)
            {
                case 1:
                    Console.Write("Nome: ");
                    p.Nome = Console.ReadLine();
                    Console.Write("Preço: ");
                    p.Preço = double.Parse(Console.ReadLine());
                    Console.Write("Quantidade: ");
                    p.Quantidade = int.Parse(Console.ReadLine());
                    temProduto = true; // agora o produto está preenchido
                    break;
                case 2:
                    if (!temProduto)
                        Console.WriteLine("Nenhum produto cadastrado!");
                    else
                        Console.WriteLine($"Nome: {p.Nome} | Preço: {p.Preço} | Quantidade: {p.Quantidade}");
                    break;
                case 3:
                    if (!temProduto)
                        Console.WriteLine("Nenhum produto cadastrado!");
                    else
                        Console.WriteLine("Valor total: " + p.ValorTotal());
                    break;
                case 4:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
}   

