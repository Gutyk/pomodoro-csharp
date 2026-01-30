# 🍅 Pomodoro Timer – C#

Projeto de estudo em **C# (.NET 8)** para praticar **Programação Orientada a Objetos**, aplicando princípios como **encapsulamento, polimorfismo, separação de responsabilidades** e organização em camadas, além de **execução via Docker** para evitar dependência do ambiente local.

---

## Objetivo

Implementar um **Pomodoro Timer em console**, focado mais em **arquitetura e design de código** do que em interface gráfica.

O projeto simula o ciclo clássico do Pomodoro:

- Foco  
- Pausa curta  
- Pausa longa (a cada 4 ciclos de foco)

---

## Conceitos aplicados

- Programação Orientada a Objetos (POO)
- State Pattern (Estados do Pomodoro)
- Separação de responsabilidades (Core / Infra)
- Async / Await
- Docker (containerização do projeto)
- Console Application

---

## Estrutura do projeto


- **Core**: regras de negócio e lógica do Pomodoro  
- **Infra**: detalhes técnicos (tempo / relógio)  
- **Program.cs**: ponto de entrada da aplicação  

---

## Executando com Docker (recomendado)

### Build da imagem
```bash
docker build -t pomodoro .
docker run --rm -it pomodoro\
```
⚠️ Como se trata de uma aplicação de console interativa, o uso do terminal (-it) é o modo correto de execução.

## Executando sem Docker

### Requer .NET 8 SDK instalado:
```bash
dotnet restore
dotnet run
```
---

## 📝 Observações

- O projeto foi pensado para estudo e prática de POO, não como produto final.
- A interface é propositalmente simples (console).
- O uso de Docker evita problemas com políticas de segurança do Windows.