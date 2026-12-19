# Redungeon para Windows · Guia do código

Este diretório reúne o código C# do porte para Windows e os scripts de compilação. A lógica original do jogo continua em `KnighterAndroid.dll`. Os scripts usam Mono.Cecil para adaptar essa biblioteca em etapas, a partir da versão 4.65.

**Abra a pasta que contém `work` no VS Code.** Os comandos deste guia usam essa pasta como diretório de trabalho. A pasta `work` sozinha não contém todos os recursos necessários para compilar.

## Onde editar

| Objetivo | Arquivo ou ponto de entrada |
| --- | --- |
| Alterar teclas, janela e tela cheia | [KeyboardRelease.cs](KeyboardRelease.cs) · `Host.OnKeyDown` e `Host.OnPaint` |
| Adaptar eventos de entrada | [Input.cs](Input.cs) |
| Ajustar renderização | [Render.cs](Render.cs) |
| Alterar áudio e persistência do perfil | [Desktop.cs](Desktop.cs) · `Desktop.Load` e `Desktop.Save` |
| Adaptar a biblioteca original ao Windows | [Patch.cs](Patch.cs) |
| Alterar a seleção de controles | [KeyboardPatch.cs](KeyboardPatch.cs) |
| Ocultar botões por tela | [LocalMenus.cs](LocalMenus.cs) · dicionário `Removed` |
| Ajustar menus e o aviso de moedas insuficientes | [OfflinePatch.cs](OfflinePatch.cs) |

Para mudar textos em português, edite `OfflinePC/Content/Locales/Redungeon_pt_PT.json` em UTF-8. Preserve as chaves, os marcadores como `{0}` e os separadores `|`. Reinicie o jogo para conferir. O texto de uma melhoria e o custo cobrado pelo jogo são coisas diferentes.

## Ambiente de compilação

Use Windows, PowerShell e o compilador C# do Visual Studio com suporte ao .NET Framework. Confira a variável `$compiler` em [build.ps1](build.ps1), [keys.ps1](keys.ps1) e [offline.ps1](offline.ps1). Ajuste os três caminhos se a instalação do Visual Studio estiver em outro diretório.

O processo pressupõe que estes arquivos já estejam disponíveis localmente:

- `redungeon-4-65-extraido/assemblies/KnighterAndroid.dll` da versão original 4.65.
- `work/Mono.Cecil.dll`, `work/game.ico` e os fontes C# referenciados pelos scripts.
- `PC/MonoGame.Framework.dll` e os recursos do jogo em `PC/Content`.
- Pastas `KeyboardPC` e `OfflinePC` com uma cópia de `Content` e de `MonoGame.Framework.dll` em cada uma. Os testes usam essas cópias.
- `work/screen.txt` com o nome da tela para o teste offline, por exemplo `shop`.

## Compilar e executar

Feche o jogo. Na raiz do projeto, execute o bloco abaixo no PowerShell. Ele interrompe a sequência se o compilador falhar ou se o teste não produzir um resultado novo com `OK`.

```powershell
$ErrorActionPreference = 'Stop'
if (-not (Test-Path .\work\screen.txt)) {
    Set-Content .\work\screen.txt 'shop'
}
& .\work\build.ps1
if ($LASTEXITCODE -ne 0) { throw 'Falha em build.ps1' }

foreach ($pasta in 'KeyboardPC', 'OfflinePC') {
    Copy-Item .\PC\Desktop.dll -Destination $pasta -Force
}
foreach ($etapa in 'keys', 'offline') {
    Set-Content .\work\status.txt 'PENDENTE'
    & ".\work\$etapa.ps1"
    if ($LASTEXITCODE -ne 0 -or (Get-Content .\work\status.txt -Raw).Trim() -ne 'OK') {
        throw "Confira a saída de $etapa e o arquivo work\status.txt"
    }
}
Copy-Item .\KeyboardPC\Redungeon.exe .\OfflinePC\ -Force
& .\OfflinePC\Redungeon.exe
```

### O que cada etapa produz

1. **build.ps1** compila `Desktop.dll`, aplica a adaptação inicial e gera uma versão intermediária em `PC` com [Host.cs](Host.cs).
2. **keys.ps1** lê a DLL de `PC`, aplica as mudanças de controle e gera o executável de uso normal em `KeyboardPC` a partir de `KeyboardRelease.cs`.
3. **offline.ps1** lê a DLL de `KeyboardPC` e grava `KnighterAndroid.dll` e `LocalMenus.dll` em `OfflinePC`. O comando final de cópia leva o executável atualizado para essa pasta.

Os ajustes de [OfflinePatch.cs](OfflinePatch.cs) dependem de posições específicas das instruções da DLL. Se trocar de versão ou alterar uma etapa anterior, confira os métodos afetados antes de reutilizar essas posições.

## Testar e preparar a distribuição

[KeyboardTest.cs](KeyboardTest.cs) e [OfflineTest.cs](OfflineTest.cs) usam perfis separados em `work/testKeyboard` e `work/testOffline`. O resultado da última execução fica em `work/status.txt`. Para repetir um cenário após compilar, execute `& .\work\screen.ps1 'facts'` e confira as capturas `work/framefacts*.png`.

Os testes usam executáveis próprios. Confira também o jogo final em `OfflinePC/Redungeon.exe`, principalmente se editou `KeyboardRelease.cs`. Teste movimento, pausa, áudio e persistência após fechar e reabrir o jogo.

Para atualizar a pasta de distribuição, copie de `OfflinePC` o arquivo `Redungeon.exe`, as bibliotecas `Desktop.dll`, `KnighterAndroid.dll`, `LocalMenus.dll` e `MonoGame.Framework.dll`, além da pasta `Content` completa. A compilação não atualiza `Redungeon-PC-GitHub` automaticamente. Preserve o README dos jogadores e deixe de fora `Test.exe`, perfis, logs e capturas.
