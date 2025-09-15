# 📄 LeitorNFS

O **LeitorNFS** é um projeto em **C# (.NET 8, Windows Forms)** desenvolvido para leitura, validação e armazenamento de **Notas Fiscais de Serviço (NFS)**.  

A solução foi organizada em **camadas** para separar responsabilidades e facilitar manutenção.

---

## 📂 Estrutura do Projeto

- **LeitorNFS**  
  Projeto principal (Windows Forms). Interface gráfica usada pelo usuário para interagir com o sistema.

- **LeitorNFS.Core**  
  Contém as **entidades** e **interfaces** que representam o domínio do sistema (ex.: `NotaFiscal`, `INFSRepositorio`).

- **LeitorNFS.Repositorio**  
  Responsável pelo acesso ao **banco de dados**.  
  Implementa as interfaces definidas no `Core` e utiliza `DataBaseHelper` para obter a connection string.

- **LeitorNFS.Servico**  
  Camada que implementa as **regras de negócio**.  
  Faz a validação e orquestra a comunicação entre a interface (Forms) e o repositório.

- **LeitorNFS.Teste**  
  Projeto de testes unitários para validar regras de negócio e repositório.

---

## 🔄 Fluxo de Funcionamento

1. O usuário interage com o sistema pelo **Windows Forms (LeitorNFS)**.  
2. A camada de **Serviço** valida as informações.  
3. A camada de **Repositório** salva ou consulta os dados no banco.  
4. Todas as entidades e contratos são definidos no **Core**.  
5. O projeto de **Testes** garante a qualidade do código.

---

## 🛠 Tecnologias Utilizadas
- C# / .NET 8  
- Windows Forms  
- SQL Server  
- xUnit (para testes)  

---

## 🎯 Objetivo
O projeto tem como objetivo aplicar boas práticas de arquitetura em camadas, facilitando a **manutenção**, **testes** e **evolução** da aplicação.
