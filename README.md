# Credenciais no Registro do Windows (C# / .NET 8)

Dois pequenos utilitários de console em C# que trabalham juntos para guardar e remover credenciais no Registro do Windows, em `HKEY_CURRENT_USER\Software\MeuAplicativo\Credenciais`.

- **SalvarCredenciais**: grava o usuário em texto e a senha criptografada com a **DPAPI** (`ProtectedData.Protect`), usando o escopo do usuário atual (`CurrentUser`). Cada credencial vira dois valores: `<Alvo>_Usuario` e `<Alvo>_Senha`.
- **ApagarCredenciais**: remove a chave inteira (e tudo o que está dentro dela) com `DeleteSubKeyTree`, depois de verificar se ela existe.

Ou seja, um salva as credenciais de forma protegida e o outro faz a limpeza quando elas não são mais necessárias.

## Pré-requisitos

- Windows (o projeto usa o Registro do Windows e a DPAPI)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Opcional: Visual Studio 2022 (ou mais recente) com a carga de trabalho ".NET desktop development"

## Estrutura do repositório

```
credenciais-registro-windows/
├── CredenciaisRegistroWindows.sln
├── SalvarCredenciais/
│   ├── SalvarCredenciais.csproj
│   └── Program.cs
├── ApagarCredenciais/
│   ├── ApagarCredenciais.csproj
│   └── Program.cs
├── .gitignore
├── LICENSE
└── README.md
```

São dois projetos separados porque cada arquivo tem seu próprio `Main()`.

## Como usar

### Pela linha de comando

```bash
# Salvar credenciais
dotnet run --project SalvarCredenciais

# Apagar credenciais
dotnet run --project ApagarCredenciais
```

### Pelo Visual Studio

1. Abra `CredenciaisRegistroWindows.sln`.
2. No Gerenciador de Soluções, clique com o botão direito no projeto desejado e escolha **Definir como Projeto de Inicialização**.
3. Pressione **F5** para executar.

### SalvarCredenciais

1. Abra `SalvarCredenciais/Program.cs`.
2. No bloco `EDITE AQUI SUAS CREDENCIAIS`, preencha `Alvo`, `Usuario` e `Senha`. Para salvar mais de uma credencial, repita a linha.
3. Execute o projeto.

Itens com `Alvo`, `Usuario` ou `Senha` em branco são ignorados com um aviso. Se nenhum item válido for informado, o programa avisa para preencher os campos antes de rodar.

Depois de salvar, você pode conferir o resultado no Editor do Registro (`regedit`), em `HKEY_CURRENT_USER\Software\MeuAplicativo\Credenciais`.

### ApagarCredenciais

Execute o projeto. Se a chave existir, ela é apagada e o programa confirma o sucesso. Se não existir, ele informa que nenhuma credencial foi encontrada em `HKCU\Software\MeuAplicativo\Credenciais`.

## Lendo e descriptografando uma credencial

O utilitário de salvar não tem um par de leitura, então aqui vai um exemplo de como recuperar uma credencial salva. A senha precisa ser descriptografada com o **mesmo escopo** usado na hora de salvar:

```csharp
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

string caminho = @"Software\MeuAplicativo\Credenciais";
string alvo = "MeuSistema";

using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(caminho))
{
    if (key == null)
    {
        Console.WriteLine("Nenhuma credencial encontrada.");
        return;
    }

    string? usuario = key.GetValue(alvo + "_Usuario") as string;
    byte[]? senhaProtegida = key.GetValue(alvo + "_Senha") as byte[];

    if (usuario == null || senhaProtegida == null)
    {
        Console.WriteLine("Credencial '" + alvo + "' não encontrada.");
        return;
    }

    byte[] senhaBytes = ProtectedData.Unprotect(senhaProtegida, null, DataProtectionScope.CurrentUser);
    string senha = Encoding.UTF8.GetString(senhaBytes);

    Console.WriteLine("Usuário: " + usuario);
    Console.WriteLine("Senha descriptografada com sucesso (" + senha.Length + " caracteres).");
}
```

Esse exemplo também precisa do pacote NuGet `System.Security.Cryptography.ProtectedData`.

## Aviso de segurança

- **Nunca faça commit de senhas reais** no `Program.cs`. Preencha os campos só na sua máquina, rode o programa e apague os valores antes de enviar qualquer alteração ao GitHub. O repositório deve ficar com os campos vazios, como está agora.
- O usuário é salvo em texto puro; só a senha é criptografada.
- **`CurrentUser` x `LocalMachine` na DPAPI:**
  - `DataProtectionScope.CurrentUser` (usado neste projeto): só o mesmo usuário do Windows, na mesma máquina, consegue descriptografar a senha. É a opção mais restrita.
  - `DataProtectionScope.LocalMachine`: qualquer usuário ou processo naquela máquina consegue descriptografar a senha. Use apenas se isso for realmente necessário.
- A DPAPI protege contra quem copia o Registro para outro computador ou outra conta, mas não contra um programa malicioso rodando com o seu próprio usuário.
- Alterar o Registro exige cuidado. O caminho usado aqui fica dentro de `HKEY_CURRENT_USER`, então não precisa de permissão de administrador.

## Licença

Este projeto é distribuído sob a licença MIT. O texto completo está no arquivo [LICENSE](LICENSE).
