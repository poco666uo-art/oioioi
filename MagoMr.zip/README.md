# MagoMR — Unity Android VR BOX Starter

Este pacote é um **projeto-base Unity** para começar o MagoMR com:
- visão VR BOX Side-by-Side (SBS) com duas câmeras;
- orientação da cabeça pelo giroscópio do Android;
- recenter;
- fallback por toque;
- menu flutuante à frente da visão;
- seletor de mundos (cenas);
- pedido explícito de permissão de câmera quando a função de câmera for solicitada;
- workflow GitHub Actions para compilar APK.

## Importante: o que este pacote é (e não é)

Este ZIP não é um VRChat completo e não contém multiplayer, voz espacial, rastreamento óptico das mãos ou avatares com IK completo. Também não é um APK pronto. É uma base Unity organizada e compilável, que precisa ser aberta/compilada com Unity e testada no seu aparelho.

O VR BOX passivo não possui câmeras ou sensores próprios. O giroscópio do celular permite **3DoF** (rotação da cabeça: olhar para cima/baixo, esquerda/direita e inclinar). Ele não rastreia posição real da cabeça nem as mãos. Para mãos reais será necessário um método adicional, como câmera do celular com hand tracking compatível, controle com rastreamento ou hardware externo.

A câmera do Android não é necessária para o giroscópio. A permissão de câmera só é solicitada pelo `CameraPermissionGate` quando você chamar `RequestCameraPermission()`.

## Requisitos

- Unity 2022.3 LTS ou Unity 6 (Android Build Support instalado).
- Android com giroscópio para head tracking.
- GitHub para compilar remotamente pelo Actions, se estiver usando apenas o celular.

## Importar

1. Extraia o ZIP.
2. No Unity Hub, escolha **Add project** e selecione a pasta `MagoMR-Unity-Starter`.
3. Abra com Unity 2022.3 LTS.
4. Em `File > Build Settings`, selecione Android e clique em Switch Platform.
5. Abra `Assets/Scenes/Boot.unity` e pressione Play para testar no Editor.
6. Para Android, configure Package Name em `Project Settings > Player > Android`.
7. Compile em `File > Build Settings > Build`.

## Montagem das cenas

O script `MagoMRBootstrap` cria automaticamente uma configuração mínima em runtime:
- rig de cabeça;
- duas câmeras;
- UI inicial;
- seletor de mundos.

Para começar pelo Editor, abra `Assets/Scenes/Boot.unity`. A cena contém o objeto Bootstrap e a iluminação básica.

## Controles

- Toque/arraste: fallback de olhar quando o giroscópio não está disponível.
- Botão centralizar: recentra yaw.
- Menu: abre/fecha painel flutuante.
- Seletor de mundos: troca entre os mundos de demonstração.
- O SBS divide a tela em duas metades.

## GitHub Actions usando somente o celular

O arquivo `.github/workflows/build-apk.yml` compila o projeto usando GameCI. Para usar:
1. Crie um repositório GitHub.
2. Envie **todo o conteúdo desta pasta** para a raiz do repositório (não envie a pasta ZIP dentro do repositório).
3. Configure os Secrets indicados no workflow (`UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`) conforme a documentação atual do GameCI/Unity.
4. Abra a aba Actions e execute `Build MagoMR APK`.
5. Baixe o artefato `MagoMR-Android-APK` quando a execução terminar com sucesso.

A licença Unity e a configuração de secrets dependem da sua conta. Não compartilhe sua senha/token no chat.

## Estrutura

- `Assets/Scripts/VR`: tracking e SBS.
- `Assets/Scripts/UI`: menu flutuante e seletor de mundos.
- `Assets/Scripts/Android`: permissão da câmera.
- `Assets/Scenes`: cenas iniciais.
- `ProjectSettings`: configurações mínimas do projeto.
- `.github/workflows`: compilação Android.

## Próximas etapas reais

1. Validar orientação do giroscópio no aparelho e calibrar SBS/IPD/FOV.
2. Implementar shader de distorção para a lente específica do VR BOX.
3. Implementar locomotion e gaze interaction completas.
4. Implementar avatares, IK e espelho.
5. Implementar backend, salas, sincronização e voz espacial.
6. Adicionar hand tracking compatível e testar desempenho térmico.

Não prometa 60 FPS ou rastreamento de mãos sem medir no aparelho real.
