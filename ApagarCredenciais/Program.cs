using System;
using Microsoft.Win32;

class Program
{
    static void Main()
    {
        Console.Title = "Apagar Credenciais do Registro";

        // Mesmo caminho usado para salvar
        string caminho = @"Software\MeuAplicativo\Credenciais";

        try
        {
            // Verifica antes se a chave existe.
            // DeleteSubKeyTree(caminho, false) não lança erro quando a chave não existe,
            // então sem essa checagem a mensagem de sucesso apareceria mesmo sem nada para apagar.
            using (var existente = Registry.CurrentUser.OpenSubKey(caminho))
            {
                if (existente == null)
                {
                    Console.WriteLine("Nenhuma credencial foi encontrada em HKCU\\" + caminho);
                }
                else
                {
                    // Apaga a chave inteira e tudo que está dentro dela
                    Registry.CurrentUser.DeleteSubKeyTree(caminho, false);

                    Console.WriteLine("Credenciais apagadas com sucesso!");
                    Console.WriteLine("Caminho removido: HKCU\\" + caminho);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao apagar: " + ex.Message);
            Console.WriteLine("(Pode ser falta de permissão ou a chave estar em uso)");
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}
