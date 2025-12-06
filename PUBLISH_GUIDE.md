# 📦 Guia de Publicação - TaskBar Toggle

## 🚀 Gerando Versões para Produção

### 1. Build Release (com dependência do .NET)

```batch
.\build_release.bat
```

**Resultado:** `bin\Release\net8.0-windows\TaskBarToggle.exe`  
**Tamanho:** ~10 KB  
**Requisito:** Usuário precisa ter .NET 8 Runtime instalado

---

### 2. Build Standalone (arquivo único, sem dependências)

```batch
.\publish.bat
```

**Resultado:** `dist\TaskBarToggle\TaskBarToggle.exe`  
**Tamanho:** ~15-20 MB  
**Requisito:** Nenhum! Funciona em qualquer Windows 11

**O script também cria uma pasta `dist\TaskBarToggle` com:**
- `TaskBarToggle.exe`
- `icon_show.ico`
- `icon_hide.ico`
- `README.md`

---

### 3. Criar ZIP para Distribuição

Após executar `publish.bat`:

```powershell
powershell Compress-Archive -Path dist\TaskBarToggle\* -DestinationPath dist\TaskBarToggle-v1.0.zip -Force
```

Ou manualmente: clique direito em `dist\TaskBarToggle` → "Enviar para" → "Pasta compactada"

---

## 🏪 Publicar na Microsoft Store

### Pré-requisitos

1. **Conta de Desenvolvedor Microsoft**
   - Acesse: https://partner.microsoft.com/dashboard
   - Custo: $19 USD (pagamento único, válido para sempre)
   - Processo de registro leva 2-3 dias úteis

2. **Certificado de Assinatura de Código** (opcional mas recomendado)
   - Para aplicativos fora da Store
   - Não obrigatório para publicação na Store

---

### Passo 1: Preparar o Projeto para MSIX

A Microsoft Store requer pacotes MSIX/APPX. Vamos converter o projeto:

#### 1.1. Instalar ferramentas necessárias

```powershell
# Instalar MSIX Packaging Tool (via Store) ou usar linha de comando
winget install Microsoft.MSIXPackagingTool
```

#### 1.2. Criar projeto de empacotamento

No Visual Studio 2022:
1. File → Add → New Project
2. Procure por "Windows Application Packaging Project"
3. Nome: `TaskBarToggle.Package`
4. Adicione referência ao projeto `TaskBarToggle`

**OU** use o template manual (veja seção "Estrutura MSIX" abaixo)

---

### Passo 2: Configurar o Manifesto

Edite `Package.appxmanifest`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
         xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
         xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities">
  
  <Identity Name="YourPublisherName.TaskBarToggle"
            Publisher="CN=YourPublisherName"
            Version="1.0.0.0" />
  
  <Properties>
    <DisplayName>TaskBar Toggle</DisplayName>
    <PublisherDisplayName>Seu Nome</PublisherDisplayName>
    <Logo>Assets\StoreLogo.png</Logo>
    <Description>Alterne rapidamente o auto-hide da barra de tarefas do Windows 11</Description>
  </Properties>
  
  <Dependencies>
    <TargetDeviceFamily Name="Windows.Desktop" MinVersion="10.0.22000.0" MaxVersionTested="10.0.22621.0" />
  </Dependencies>
  
  <Resources>
    <Resource Language="pt-BR" />
    <Resource Language="en-US" />
  </Resources>
  
  <Applications>
    <Application Id="TaskBarToggle" Executable="TaskBarToggle.exe" EntryPoint="Windows.FullTrustApplication">
      <uap:VisualElements DisplayName="TaskBar Toggle"
                          Description="Alterne o auto-hide da taskbar"
                          BackgroundColor="transparent"
                          Square150x150Logo="Assets\Square150x150Logo.png"
                          Square44x44Logo="Assets\Square44x44Logo.png">
        <uap:DefaultTile Wide310x150Logo="Assets\Wide310x150Logo.png" />
      </uap:VisualElements>
    </Application>
  </Applications>
  
  <Capabilities>
    <rescap:Capability Name="runFullTrust" />
  </Capabilities>
</Package>
```

---

### Passo 3: Criar Assets (Ícones da Store)

A Microsoft Store requer vários tamanhos de ícones:

**Ícones necessários:**
- `Square44x44Logo.png` - 44x44 px
- `Square150x150Logo.png` - 150x150 px
- `Wide310x150Logo.png` - 310x150 px
- `StoreLogo.png` - 50x50 px
- `SplashScreen.png` - 620x300 px (opcional)

**Ferramenta para gerar:**
- Use: https://appicon.co/#image-sets
- Ou: Photoshop/GIMP/Figma

**Dica:** Baseie-se nos seus `icon_show.ico` e `icon_hide.ico`

---

### Passo 4: Criar o Pacote MSIX

#### Opção A: Visual Studio

1. Clique direito no projeto de empacotamento
2. **Publish** → **Create App Packages**
3. Selecione "Microsoft Store" ou "Sideloading"
4. Configure certificado (auto-gerado para teste)
5. Selecione arquitetura: x64 (ou x64 + ARM64)
6. Build

#### Opção B: Linha de Comando

```powershell
# Gerar pacote MSIX
msbuild /t:Publish /p:Configuration=Release /p:Platform=x64 /p:AppxBundle=Always
```

**Resultado:** Arquivo `.msix` ou `.msixbundle` em `AppPackages\`

---

### Passo 5: Testar o Pacote Localmente

Antes de enviar para a Store:

```powershell
# Instalar o certificado (primeira vez)
Add-AppxPackage -Path "AppPackages\TaskBarToggle_1.0.0.0_x64.msix"

# Testar o app
# Ele aparecerá no Menu Iniciar
```

**Desinstalar para teste:**
```powershell
Get-AppxPackage *TaskBarToggle* | Remove-AppxPackage
```

---

### Passo 6: Submeter para Microsoft Store

#### 6.1. Acessar Partner Center
- URL: https://partner.microsoft.com/dashboard/apps-and-games/overview
- Login com sua conta de desenvolvedor

#### 6.2. Criar Nova Submissão
1. Click em **"New product"** → **"MSIX or PWA app"**
2. Reserve o nome: **"TaskBar Toggle"**
3. Preencha informações básicas

#### 6.3. Preencher Detalhes da Store

**Properties:**
- Categoria: Utilities & tools
- Subcategoria: System tools
- Idade mínima: 3+

**Pricing:**
- Gratuito (ou defina preço)
- Disponibilidade: Todos os mercados ou selecione países

**Store Listing (pt-BR):**
- **Nome:** TaskBar Toggle
- **Descrição curta:** Alterne rapidamente o auto-hide da barra de tarefas
- **Descrição completa:**
```
Cansado de entrar nas configurações do Windows toda vez que quer ocultar ou mostrar a barra de tarefas?

TaskBar Toggle é um utilitário leve e eficiente que fica na bandeja do sistema (system tray) e permite alternar o auto-hide da taskbar com apenas um duplo clique!

✨ Características:
• Interface minimalista na system tray
• Duplo clique para alternar rapidamente
• Ícones que indicam o estado atual
• Notificações discretas
• Sem consumo de recursos
• 100% gratuito e sem anúncios

🎯 Perfeito para:
• Maximizar área de trabalho
• Apresentações e demos
• Quem usa vários monitores
• Gamers que querem tela cheia
```

**Screenshots (necessário 1-10):**
- 1920x1080 ou 1366x768
- Mostre: ícone na bandeja, menu, taskbar oculta/visível

**Keywords:**
taskbar, barra de tarefas, auto-hide, ocultar, system tray, Windows 11, produtividade

#### 6.4. Upload do Pacote
1. Em **"Packages"** → Upload `.msix` ou `.msixbundle`
2. Sistema valida automaticamente
3. Corrige erros se houver

#### 6.5. Certificação de Idade
- IARC (gratuito e rápido)
- Responda questionário simples

#### 6.6. Submeter para Revisão
- Click em **"Submit to the Store"**
- Processo de certificação: 1-3 dias úteis
- Você receberá email com resultado

---

## 📋 Checklist Antes de Publicar

- [ ] Testou em Windows 11 limpo
- [ ] Aplicativo funciona sem .NET instalado (se standalone)
- [ ] Todos os ícones estão incluídos
- [ ] Versão compilada em Release
- [ ] README atualizado
- [ ] Screenshots de qualidade preparados
- [ ] Descrição clara e sem erros
- [ ] Testou instalação do pacote MSIX
- [ ] Definiu política de privacidade (se coletar dados)

---

## 🔄 Alternativas à Microsoft Store

### 1. GitHub Releases
```powershell
# Após criar tag no GitHub
gh release create v1.0.0 dist/TaskBarToggle-v1.0.zip --title "TaskBar Toggle v1.0" --notes "Primeira versão estável"
```

### 2. Winget (Windows Package Manager)
- Submeta PR em: https://github.com/microsoft/winget-pkgs
- Usuários instalam com: `winget install TaskBarToggle`

### 3. Chocolatey
- Crie pacote .nupkg
- Publique em: https://community.chocolatey.org

### 4. Distribuição Direta
- Hospede o ZIP no seu site
- Assine com certificado (opcional mas recomendado)

---

## 🔐 Assinatura de Código (Opcional)

Para distribuição fora da Store, assine o executável:

### Obter Certificado:
- **Comercial:** Sectigo, DigiCert (~$200/ano)
- **Gratuito:** SignPath.io (para open source)

### Assinar:
```powershell
signtool sign /f "certificado.pfx" /p "senha" /t http://timestamp.digicert.com /v TaskBarToggle.exe
```

---

## 📊 Versionamento

Edite `TaskBarToggle.csproj`:

```xml
<PropertyGroup>
  <Version>1.0.0</Version>
  <AssemblyVersion>1.0.0.0</AssemblyVersion>
  <FileVersion>1.0.0.0</FileVersion>
  <Company>Seu Nome</Company>
  <Product>TaskBar Toggle</Product>
  <Copyright>Copyright © 2025</Copyright>
</PropertyGroup>
```

---

## 🆘 Suporte e Recursos

- **Microsoft Partner Center:** https://partner.microsoft.com/support
- **Documentação MSIX:** https://docs.microsoft.com/windows/msix/
- **Store Policies:** https://docs.microsoft.com/windows/apps/publish/store-policies
- **Fórum:** https://learn.microsoft.com/answers/topics/windows-dev-apps.html

---

**Boa sorte com a publicação! 🚀**
