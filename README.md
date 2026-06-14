# CameraOnvifApp

Aplicativo Windows para exibir streams RTSP de câmeras ONVIF.

## Requisitos

- .NET 8 SDK
- Windows x64

## Como executar em modo de desenvolvimento

1. Abra um terminal no diretório do projeto:

```powershell
cd "c:\Users\Douglas\Documents\C#\Camera-Onvif\CameraOnvifApp"
```

2. Execute o aplicativo:

```powershell
dotnet run
```

3. O app carregará automaticamente as câmeras de `cameras.json` se o arquivo existir.

## Como publicar um executável para Windows

1. No terminal do projeto, execute:

```powershell
dotnet publish -c Release -r win-x64 -o publish /p:PublishSingleFile=false /p:PublishTrimmed=false
```

2. O executável gerado estará em:

```text
c:\Users\Douglas\Documents\C#\Camera-Onvif\CameraOnvifApp\publish\CameraOnvifApp.exe
```

## Arquivo de configuração de câmeras

O arquivo `cameras.json` deve estar no mesmo diretório do executável e possuir o formato:

```json
[
  {
    "Name": "Entrada",
    "Url": "rtsp://admin:Doug10301030@192.168.1.134:554/onvif1"
  }
]
```

- Use `Câmeras > Adicionar...` para inserir uma nova câmera.
- Use `Câmeras > Gerenciar...` para remover câmeras.
- O arquivo será atualizado automaticamente quando câmeras forem adicionadas ou removidas.

## Observações

- Se o vídeo não aparecer, verifique se a câmera está acessível na rede e se o URL RTSP está correto.
- O ícone do app é carregado automaticamente a partir de `appicon.png`, caso exista no diretório do executável.
