static int EncontrarIndiceMenorPreco(double[] precos)
{
    int indice = 0;

    for (int i = 0; i < precos.Length; i++)
    {

        if (precos[i] < precos[indice])
        {
            indice = i;
        }
    }
    return indice;


}

static int ContarPrecosAbaixoDe(double[] precos, double limite)
{
    int total = 0;

    for (int i = 0; i < precos.Length; i++)
    {


        if (precos[i] < limite)
        {
            total++;
        }
    }
    return total;
}

static double SomarPrecosAbaixoDe(double[] precos, double limite)
{
    double total = 0;
    for (int i = 0; i < precos.Length; i++)
    {
        if (precos[i] < limite)
        {
            total += precos[i];
        }
    }
    return total;
}

static double CalcularMediaPrecosAbaixoDe(double[] precos, double limite)
{
    double soma = 0;
    int quantidade = 0;
    soma = SomarPrecosAbaixoDe(precos, limite);
    quantidade = ContarPrecosAbaixoDe(precos, limite);
    if (quantidade <= 0)
    {
        return 0;
    }
    else
    {
        return soma / quantidade;
    }
}

static void ListarPrecosAbaixoDe(double[] precos, double limite)
{

    int cont = 0;
    for (int i = 0; i < precos.Length; i++)
    {
        if (precos[i] < limite)
        {
            Console.WriteLine($"Produto {i + 1}: {precos[i]:F2}");
            cont++;

        }



    }
    if (cont == 0)
    {
        Console.WriteLine($"Nenhum produto encontrado");

    }
}

static bool ExistePrecoAbaixoDe(double[] precos, double limite)
{
    for (int i = 0; i < precos.Length; i++)
    {
        if (precos[i] < limite)
        {
            return true;
        }
    }
    return false;
}

static int EncontrarPrimeiroIndiceAbaixoDe(double[] precos, double limite)
{

    for (int i = 0; i < precos.Length; i++)
    {

        if (precos[i] < limite)
        {

            return i;
        }

    }
    return -1;

}

static int EncontrarUltimoIndiceAbaixoDe(double[] precos, double limite)
{
    int indice = -1;
    for (int i = 0; i < precos.Length; i++)
    {


        if (precos[i] < limite)
        {
            indice = i;
        }
    }
    return indice;

}



static void ExibirResumoPrecos(double[] precos, double limite)
{

    int contarQuantidadePrecoAbaixoLimite = 0;
    double somarPrecoAbaixoLimite = 0;
    double mediaPrecoAbaixoLimite = 0;
    contarQuantidadePrecoAbaixoLimite = ContarPrecosAbaixoDe(precos, limite);
    somarPrecoAbaixoLimite = SomarPrecosAbaixoDe
  (precos, limite);
    mediaPrecoAbaixoLimite = CalcularMediaPrecosAbaixoDe(precos, limite);
    Console.WriteLine($"Média dos preços abaixo do limite {mediaPrecoAbaixoLimite:F2} ");
    Console.WriteLine($"Quantidade de preços abaixo do limite {contarQuantidadePrecoAbaixoLimite} ");
    Console.WriteLine($"Soma de preços abaixo do limite {somarPrecoAbaixoLimite:F2} ");
}

static void AtualizarPrecoProduto(double[] precos)
{
    int produto = 0;
    double preco = 0;
    double atualizar = 0;
    bool confirmar = false;

    ListarTodosProdutos(precos);
    produto = LerInteiroPositivo("qual produto deseja atualizar");
    while (produto > precos.Length)
    {

        produto = LerInteiroPositivo($"Poduto {produto} não encontrado. Tente de novo!!");

    }
    preco = precos[produto - 1];


    atualizar = LerDoublePositivo("Dígite o novo o preço");

    Console.WriteLine($"O produto que vai ser atualizado é: {produto}");
    Console.WriteLine($"O preço que vai ser atualizado é: {preco} novo preço: {atualizar}");


    confirmar = LerConfirmacao("Confirmar alteração? (s/n)");
    if (confirmar)
    {



        precos[produto - 1] = atualizar;
        Console.WriteLine($"O novo preço é: {precos[produto - 1]}");
        Console.WriteLine("Preço atualizado.");
    }
    else
    {
        Console.WriteLine("Alteração cancelada.");
    }



}
static void ListarTodosProdutos(double[] precos)
{

    for (int i = 0; i < precos.Length; i++)
    {
        Console.WriteLine($"Produto {i + 1}: {precos[i]:F2}");
    }

}

static double[] CadastrarPrecos()
{
    int quatidadeProduto = 0;



    quatidadeProduto = LerInteiroPositivo("Quantos produtos serão cadastrados");
    double[] precos = new double[quatidadeProduto];
    for (int i = 0; i < precos.Length; i++)
    {
        precos[i] = LerDoublePositivo($"Digite o preço {i + 1}");

    }

    return precos;


}

static void AplicarDesconto(double[] precos, double percentual)
{
    double desconto = 0;
    double novoPreco = 0;
    for (int i = 0; i < precos.Length; i++)
    {

        desconto = precos[i] * percentual / 100;
        novoPreco = precos[i] - desconto;
        precos[i] = novoPreco;

        Console.WriteLine($"Valor com desconto {precos[i]:F2}");
    }

}


static bool LerConfirmacao(string mensagem)
{

    while (true)
    {
        Console.WriteLine(mensagem);
        string? entrada = Console.ReadLine();
        if (entrada == "s" || entrada == "S")
        {
            return true;
        }
        if (entrada == "n" || entrada == "N")
        {
            return false;
        }
        Console.WriteLine("Resposta inválida. Digite s ou n.");
    }
}
static void SolicitarDesconto(double[] precos)
{
    double percentual = 0;
    bool confirmacao = false;
    percentual = LerPercentualDesconto();
  
    confirmacao = LerConfirmacao("Confirmar alteração? (s/n)");
    if (confirmacao)
    {
        AplicarDesconto(precos, percentual);
    }
    else
    {
        Console.WriteLine("Deconto cancelado! ");
    }

}

static double[] GerarPrecosComDesconto(double[] precos, double percentual)
{
    double[] novoPreco = new double[precos.Length];
    for (int i = 0; i < novoPreco.Length; i++)
    {
        double desconto = precos[i] * percentual / 100;
        novoPreco[i] = precos[i] - desconto;
    }
    return novoPreco;
}
static void SimularDesconto(double[] precos)
{
    double percentual = LerPercentualDesconto();

    Console.WriteLine("Preços originais:");
    ListarTodosProdutos(precos);

    double[] simulados = GerarPrecosComDesconto(precos, percentual);

    Console.WriteLine("Preços com desconto simulado:");
    ListarTodosProdutos(simulados);
}
static void SimularDescontoAbaixoDe(double[] precos)
{
    double limite = LerDoublePositivo("Digite o limite");
    double[] filtrado = FiltrarPrecosAbaixoDe(precos, limite);

    if (filtrado.Length == 0)
    {
        Console.WriteLine("Nenhum preço abaixo do limite.");
        return;
    }

    int[] indices = FiltrarIndicesAbaixoDe(precos, limite);

    Console.WriteLine("Preços atuais:");
    ListarProdutosPorIndices(precos, indices);

    double percentual = LerPercentualDesconto();
    double[] simulados = GerarPrecosComDesconto(filtrado, percentual);

    Console.WriteLine("Preços com desconto simulado:");
    ListarSimulacaoPorIndices(indices, simulados);
}

static double[] FiltrarPrecosAbaixoDe(double[] precos, double limite)
{
    int destino = 0;
    int quantidade = 0;
    quantidade = ContarPrecosAbaixoDe(precos, limite);
    double[] filtrar = new double[quantidade];
    for (int i = 0; i < precos.Length; i++)
    {
        if (precos[i] < limite)
        {
            filtrar[destino] = precos[i];
            destino++;
        }
    }
    return filtrar;
}


static double LerPercentualDesconto()
{
    double percentual = 0;
    percentual = LerDoublePositivo("Digite o percentual de desconto:");
    while (percentual > 100)
    {
        percentual = LerDoublePositivo("Digite um percentual de até 100%:");
    }

    return percentual;
}
static int[] FiltrarIndicesAbaixoDe(double[] precos, double limite)
{
    int destino = 0;
    int contarAbaixoLimite = ContarPrecosAbaixoDe(precos, limite);
    int[] indice = new int [contarAbaixoLimite];
    for(int i=0; i<precos.Length; i++)
    {
        if (precos[i] < limite)
        {
            indice[destino] = i;
            destino++;
        }
    }
    return indice;
}

static void ListarProdutosPorIndices(double[] precos, int[] indices)
{
    int indiceOriginal = 0;
    if (indices.Length == 0)
    {
        Console.WriteLine("Nenhum produto encontrado.");
        return;
    }
    for (int i=0; i<indices.Length; i++)
    {
        indiceOriginal = indices[i];
        Console.WriteLine($"Produto: {indiceOriginal + 1} Preço: {precos[indiceOriginal]:F2}");
    }
   
}

static void ListarSimulacaoPorIndices(int[] indices, double[] simulados)
{
    for (int i = 0; i < simulados.Length; i++)
    {
        int indiceOriginal = indices[i];

        Console.WriteLine($"Produto {indiceOriginal + 1}: {simulados[i]:F2}");
    }
}
static void AplicarDescontoPorIndices(
    double[] precos, int[] indices, double percentual)
{
    int indiceOriginal = 0;
    for (int i=0; i<indices.Length; i++)
    {
        indiceOriginal = indices[i];
        double desconto = precos[indiceOriginal] * percentual / 100;
        precos[indiceOriginal] = precos[indiceOriginal] - desconto;
    }
}

static void SolicitarDescontoAbaixoDe(double[] precos)
{
    double limite = LerDoublePositivo("Digite o limite");
    int[] indices = FiltrarIndicesAbaixoDe(precos, limite);

    if (indices.Length == 0)
    {
        Console.WriteLine("Nenhum produto encontrado.");
        return;
    }

    ListarProdutosPorIndices(precos, indices);

    double percentual = LerPercentualDesconto();
    bool confirmar = LerConfirmacao("Confirmar desconto nesses produtos? (s/n)");

    if (confirmar)
    {
        AplicarDescontoPorIndices(precos, indices, percentual);

        Console.WriteLine("Preços atualizados:");
        ListarProdutosPorIndices(precos, indices);
    }
    else
    {
        Console.WriteLine("Desconto cancelado.");
    }
}

static int LerInteiroPositivo(string mensagem)
{
    bool converter = false;
    int numero = 0;
    Console.WriteLine(mensagem);
    string? entrada = Console.ReadLine();
    converter = int.TryParse(entrada, out numero);
    while (!converter || numero <= 0)
    {
        Console.WriteLine($"Tente de novo! {mensagem} ");
        entrada = Console.ReadLine();
        converter = int.TryParse(entrada, out numero);
    }
    return numero;

}
static double[] CopiarPrecos(double[] precos)
{
    double[] copia = new double[precos.Length];
    for(int i=0; i<precos.Length; i++)
    {

    copia[i] = precos[i];

    }
    return copia;
}

static void RestaurarPrecos(double[] precos, double[] backup)
{
    for(int i=0; i<precos.Length; i++)
    {
        precos[i] = backup[i];
        Console.WriteLine($"Preço restaurado: {precos[i]:F2}");
    }
}
static double LerDoublePositivo(string mensagem)
{
    double numero = 0;
    bool converter = false;
    Console.WriteLine(mensagem);
    string? entrada = Console.ReadLine();
    converter = double.TryParse(entrada, out numero);
    while (!converter || numero <= 0)
    {
        Console.WriteLine($" Tente novamente! {mensagem}");
        entrada = Console.ReadLine();
        converter = double.TryParse(entrada, out numero);
    }
    return numero;
}

static void ExibirMenu(double[] precos)
{
    double limite = 0;
    int opcao = 0;
    double[] backup = CopiarPrecos(precos);
    do
    {



        Console.WriteLine("1 — Listar preços abaixo do limite\r\n2 — Exibir resumo dos preços abaixo do limite\r\n3 — Atualizar preços\r\n4 — Lista de preços\r\n5 - Aplicar desconto\r\n6 - Simular desconto\r\n7 - Simular preços abaixo do limite\r\n8 - Aplicar desconto abaixo do limite\r\n9 - Restaurar preços iniciais\r\n10 - Sair");
        opcao = LerInteiroPositivo("Escolha a opção deseja");
        switch (opcao)
        {
            case 1:
                Console.WriteLine("Listagem de preços");
                limite = LerDoublePositivo("Digíte o limite");
                ListarPrecosAbaixoDe(precos, limite);
                break;
            case 2:
                Console.WriteLine("Exibir resumo de preços");
                limite = LerDoublePositivo("Digíte o limite");
                ExibirResumoPrecos(precos, limite);
                break;
            case 3:
                Console.WriteLine("Atualizar os preços");
                AtualizarPrecoProduto(precos);
                break;
            case 4:
                Console.WriteLine("Listagem de preços:");
                ListarTodosProdutos(precos);
                break;
            case 5:
                Console.WriteLine("Aplicar desconto");
                SolicitarDesconto(precos);

                break;
            case 6:
                Console.WriteLine("Simular desconto");
                SimularDesconto(precos);
                break;
            case 7:
                Console.WriteLine("Simular preços abaixo do limite");
                SimularDescontoAbaixoDe(precos);
                break;
            case 8:
                Console.WriteLine("Aplicar desconto abaixo do limite");
                SolicitarDescontoAbaixoDe(precos);
                break;
            case 9:
                Console.WriteLine("Restaurar os preços ");
                RestaurarPrecos(precos, backup);
                break;
            case 10:
                Console.WriteLine("Você saiu!!");
                break;
            default:
                Console.WriteLine("Opção invália!");
                break;
        }
    } while (opcao != 10);
}

double[] vetPreco = { 40, 8, 50, 12 };

double[] precosComDesconto = GerarPrecosComDesconto(vetPreco, 20);

Console.WriteLine("Preços originais:");
ListarTodosProdutos(vetPreco);

Console.WriteLine("Preços com desconto de 20%:");
ListarTodosProdutos(precosComDesconto);

ExibirMenu(vetPreco);
