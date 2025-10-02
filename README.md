# SenhaBancoSimulador

Simulador de sistema de senhas para atendimento (Windows Forms, C# / .NET Framework 4.8).

## Visão geral
Aplicação demo que simula emissão de senhas (Normal, Preferencial, Prioritária), filas e atendimento por guichês. Inclui síntese de voz (TTS) para chamar a senha em tempo real.

## Funcionalidades
- Gerar senhas: Normal (Nxxx), Preferencial (Pxxx), Prioritária (Rxxx).
- Filas separadas e visualização dos próximos.
- 2 Balcões para chamar clientes com prioridade (Prioritária → Preferencial → Normal).
- Histórico de chamadas.
- Áudio de chamada via `System.Speech.Synthesis` (TTS) com tentativa de seleção de voz em português (pt-BR / pt-PT).

## Pré-requisitos
- Windows
- Visual Studio 2022 com workload **.NET desktop development**
- .NET Framework 4.8 Developer Pack (Targeting Pack)
- (Opcional) Vozes PT-BR ou PT-PT instaladas no Windows em **Settings → Time & Language → Speech**

## Como abrir e executar
1. Clone o repositório:
   ```bash
   git clone https://github.com/<seu-usuario>/<repo>.git
   cd SenhaBancoSimulator
   ```
2. Abra `SenhaBancoSimulador.sln` no Visual Studio 2022.
3. Verifique se o projeto tem referência a `System.Speech`:
   - Project → Add Reference → Assemblies → Framework → marque **System.Speech**.
4. Build → `Rebuild Solution` (Ctrl+Shift+B).
5. Run → F5 (ou Ctrl+F5).

## Observações sobre TTS (voz)
O projeto tenta automaticamente selecionar uma voz em `pt-BR` e, se não existir, `pt-PT`. Se o Windows não tiver voz em português, o TTS usará a voz padrão do sistema. Para instalar vozes no Windows: **Settings → Time & Language → Speech → Manage voices**.

## Contribuições
Contribuições são bem-vindas. Faça fork do repositório, crie uma branch com a feature/bugfix e abra um pull request.

## Licença
MIT — veja o ficheiro `LICENSE` para detalhes.
