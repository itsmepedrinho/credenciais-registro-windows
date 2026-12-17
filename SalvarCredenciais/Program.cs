using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

class Program
{
    static void Main()
    {
        // ==============================================
        // EDITE AQUI SUAS CREDENCIAIS
        // ==============================================
        var credenciais = new[]
        {
            // Edite aqui o nome da credencial, login e senha
            // Caso queira colocar mais de uma, apenas repita a linha e preencha os requisitos
            // IMPORTANTE: não faça commit de senhas reais no repositório
            new { Alvo = "", Usuario = "", Senha = "" },
        };
        // ==============================================

        Console.Title = "Salvar Credenciais (Registro)";
        Console.WriteLine("Salvando credenciais criptografadas no Registro...\n");

        // Caminho no Registro (pode mudar se quiser)
        string caminho = @"Software\MeuAplicativo\Credenciais";
        // A parte \MeuAplicativo\Credenciais pode ser editada, de acordo com a preferência de quem gerar o diretório para as credenciais

        int salvas = 0;

        using (RegistryKey key = Registry.CurrentUser.CreateSubKey(caminho))
        {
            if (key == null)
            {
                Console.WriteLine("Erro ao criar chave no Registro.");
                return;
            }

            foreach (var c in credenciais)
            {
                // Pula o item se Alvo, Usuario ou Senha estiver vazio, para não gravar entradas em branco
                if (string.IsNullOrWhiteSpace(c.Alvo) || string.IsNullOrWhiteSpace(c.Usuario) || string.IsNullOrWhiteSpace(c.Senha))
                {
                    Console.WriteLine(" -> Aviso: credencial ignorada (Alvo: \"" + c.Alvo + "\"). Preencha Alvo, Usuario e Senha.");
                    continue;
                }

                // Criptografa a senha com DPAPI (a descriptografia vai depender do tipo que foi utilizado, se é por usuário ou por máquina)
                byte[] senhaBytes = Encoding.UTF8.GetBytes(c.Senha);
                byte[] senhaProtegida = ProtectedData.Protect(senhaBytes, null, DataProtectionScope.CurrentUser); // Criptografia que serve para o usuário local
                // byte[] senhaProtegida = ProtectedData.Protect(senhaBytes, null, DataProtectionScope.LocalMachine); // Criptografia que serve para a máquina, independente de quem faça o login

                // Salva usuário (texto) e senha (binário criptografado)
                key.SetValue(c.Alvo + "_Usuario", c.Usuario, RegistryValueKind.String);
                key.SetValue(c.Alvo + "_Senha", senhaProtegida, RegistryValueKind.Binary);

                salvas++;
                Console.WriteLine(" -> " + c.Alvo + " salva.");
            }
        }

        if (salvas == 0)
        {
            // Nenhum item válido foi informado
            Console.WriteLine("\nNenhuma credencial foi salva. Preencha os campos Alvo, Usuario e Senha no Program.cs antes de rodar.");
        }
        else
        {
            Console.WriteLine("\nConcluido! " + salvas + " credencial(is) salva(s) em:");
            Console.WriteLine("HKCU\\" + caminho);
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}
