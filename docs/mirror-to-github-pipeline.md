# Pipeline de réplica Azure Repos → GitHub (mirror-to-github)

Guía de creación y configuración del pipeline `.azure-pipelines/mirror-to-github.yml` del repositorio **MoviesStoreApi**: tokens de GitHub y Azure DevOps, alta del pipeline en Azure DevOps e instalación del agente self-hosted de Windows que lo ejecuta.

| Dato | Valor |
|---|---|
| Repositorio origen | Azure Repos: `https://dev.azure.com/MoviesStore/MoviesStoreApi/_git/MoviesStoreApi` |
| Repositorio destino | GitHub: `https://github.com/RandhHaven/MoviesStoreApi` |
| Rama replicada | `main` |
| Archivo del pipeline | `.azure-pipelines/mirror-to-github.yml` |
| Pool / agente | `Default` / `RAND-DESK-HP` (Windows, self-hosted) |
| Fecha de puesta en marcha | 17/12/2026 |
| Otros repositorios con doble push | MoviesStoreWeb y MoviesStoreMobile (fuente en GitHub, copia en Azure Repos; ver sección 3) |

## 1. Objetivo y funcionamiento

El código de MoviesStoreApi vive en Azure Repos y debe estar también en GitHub. La conexión de Azure Boards con GitHub (*Project Settings → GitHub connections*) **no sincroniza código**: solo vincula work items con commits y pull requests que ya están en GitHub (por ejemplo, un commit con `AB#123` en el mensaje). Por eso la réplica se resuelve con dos mecanismos complementarios:

1. **Doble push local.** El remoto `origin` tiene dos URLs de push (Azure y GitHub), de modo que cada `git push` desde el equipo de desarrollo actualiza ambos repositorios.
2. **Pipeline de réplica en Azure DevOps.** Con cada push a `main` en Azure Repos, el pipeline comprueba si GitHub ya tiene ese commit; si no lo tiene, lo sube. Cubre los pushes que lleguen a Azure por otra vía (otro equipo, un merge de pull request en Azure, etc.).

Flujo del pipeline:

1. Un push a `main` llega a Azure Repos y dispara el pipeline (trigger CI).
2. El agente `RAND-DESK-HP` toma el job, clona el repositorio con historia completa.
3. Hace `git fetch` de `main` en GitHub usando el token `GITHUB_PAT`.
4. Si el commit ya está contenido en `main` de GitHub, termina con *"GitHub ya contiene … Nada que replicar."*
5. Si no, hace `git push` del commit a `refs/heads/main` de GitHub. Nunca usa push forzado: si GitHub tuviera commits que Azure no tiene, el paso falla en lugar de sobrescribirlos.

## 2. Requisitos previos

- Cuenta de GitHub con permisos de administración sobre `RandhHaven/MoviesStoreApi`.
- Usuario de Azure DevOps con permisos para crear pipelines en el proyecto MoviesStoreApi y para administrar el pool de agentes `Default`.
- Equipo Windows para el agente, con **Git para Windows** instalado y su carpeta `C:\Program Files\Git\cmd` en el `PATH` del sistema.
- Windows PowerShell 5.1 (incluido en Windows 10/11).

## 3. Doble push en el repositorio local

Se agregan explícitamente las dos URLs de push al remoto `origin`. Deben ir las dos: en cuanto existe una URL de push explícita, Git deja de usar la URL de fetch para hacer push.

```powershell
git -C C:\Projects\MoviesStore\MoviesStoreApi remote set-url --add --push origin https://dev.azure.com/MoviesStore/MoviesStoreApi/_git/MoviesStoreApi
git -C C:\Projects\MoviesStore\MoviesStoreApi remote set-url --add --push origin https://github.com/RandhHaven/MoviesStoreApi.git
```

Resultado esperado de `git remote -v`:

```text
origin  https://dev.azure.com/MoviesStore/MoviesStoreApi/_git/MoviesStoreApi (fetch)
origin  https://dev.azure.com/MoviesStore/MoviesStoreApi/_git/MoviesStoreApi (push)
origin  https://github.com/RandhHaven/MoviesStoreApi.git (push)
```

El fetch sigue viniendo solo de Azure. Los pushes locales usan las credenciales guardadas en el Administrador de credenciales de Windows (Git Credential Manager), no el token del pipeline.

### Sincronización inicial

Antes del primer push, la rama `main` de GitHub tenía un commit antiguo que no estaba en Azure, por lo que el primer push se rechazaba como *non-fast-forward*. Se reemplazó una única vez con un push forzado:

```powershell
git -C C:\Projects\MoviesStore\MoviesStoreApi push --force origin main
```

Además, la protección de secretos de GitHub (*push protection*) bloqueó el push porque `src/StoreMovie.Api.WebUI/appsettings.json` contenía una clave de SendGrid desde el primer commit. Como la clave no se podía revocar, se reescribió la historia de `main` con `git filter-branch` para vaciar ese valor en todos los commits, y se hizo push forzado a Azure y a GitHub. Consecuencia: cambiaron los hash de todos los commits y cualquier clon anterior del repositorio debe volver a clonarse (o hacer `git fetch` + `git reset --hard origin/main`).

### Doble push en MoviesStoreWeb y MoviesStoreMobile

Los otros dos repositorios del producto usan el mismo mecanismo, pero en sentido inverso: su fuente principal es GitHub y Azure Repos guarda la copia. El fetch sigue viniendo de GitHub y el push va primero a GitHub y después a Azure.

| Repositorio | Fuente (fetch) | Copia |
|---|---|---|
| MoviesStoreWeb | GitHub: RandhHaven/MoviesStoreWeb | Azure Repos: proyecto y repositorio MoviesStoreWeb |
| MoviesStoreMobile | GitHub: RandhHaven/MoviesStoreMobile | Azure Repos: proyecto y repositorio MoviesStoreMobile |

Configuración de MoviesStoreWeb:

```powershell
git -C C:\Projects\MoviesStore\MoviesStoreWeb remote set-url --add --push origin https://github.com/RandhHaven/MoviesStoreWeb.git
git -C C:\Projects\MoviesStore\MoviesStoreWeb remote set-url --add --push origin https://dev.azure.com/MoviesStore/MoviesStoreWeb/_git/MoviesStoreWeb
```

Configuración de MoviesStoreMobile:

```powershell
git -C C:\Projects\MoviesStore\MoviesStoreMobile remote set-url --add --push origin https://github.com/RandhHaven/MoviesStoreMobile.git
git -C C:\Projects\MoviesStore\MoviesStoreMobile remote set-url --add --push origin https://dev.azure.com/MoviesStore/MoviesStoreMobile/_git/MoviesStoreMobile
```

Resultado esperado de `git remote -v` (ejemplo de MoviesStoreWeb):

```text
origin    https://github.com/RandhHaven/MoviesStoreWeb.git (fetch)
origin    https://github.com/RandhHaven/MoviesStoreWeb.git (push)
origin    https://dev.azure.com/MoviesStore/MoviesStoreWeb/_git/MoviesStoreWeb (push)
upstream  https://github.com/RandhHaven/MoviesStoreWeb.git (fetch/push)
```

MoviesStoreWeb tiene además un remoto `upstream` que apunta al mismo repositorio de GitHub; no se modificó.

Sincronización inicial: en los dos casos, la rama `main` de Azure tenía una versión antigua del proyecto (de 2022) con commits que no estaban en GitHub, por lo que el primer push a Azure se rechazaba como *non-fast-forward*. Se reemplazó una única vez con un push forzado solo hacia Azure:

```powershell
git -C C:\Projects\MoviesStore\MoviesStoreWeb push --force https://dev.azure.com/MoviesStore/MoviesStoreWeb/_git/MoviesStoreWeb main
git -C C:\Projects\MoviesStore\MoviesStoreMobile push --force https://dev.azure.com/MoviesStore/MoviesStoreMobile/_git/MoviesStoreMobile main
```

Antes del push forzado se revisó la historia de ambos repositorios en busca de secretos. MoviesStoreWeb no tiene ninguno. MoviesStoreMobile versiona un keystore de Android (`pluspetrol-top.jks`), archivos `google-services-*.json` con claves de API de Firebase y cadenas de conexión de Azure Notification Hub con permiso de escucha en `src/environments/*.ts`. Esos archivos ya estaban publicados en GitHub y en la versión antigua de Azure, por lo que el push no agregó exposición; queda pendiente evaluar si el keystore se usa para firmar alguna aplicación real y, en ese caso, quitarlo del repositorio y de su historia.

Estado después de la sincronización (17/12/2026):

| Repositorio | `main` en GitHub | `main` en Azure |
|---|---|---|
| MoviesStoreApi | `2af2c14` | `2af2c14` |
| MoviesStoreWeb | `20784c1` | `20784c1` |
| MoviesStoreMobile | `ffa3def` | `ffa3def` |

Desde entonces basta con `git -C <carpeta del repositorio> push` para actualizar GitHub y Azure. El comando debe ejecutarse dentro del repositorio o con `-C`; desde `C:\Projects` falla con *not a git repository*. Web y Mobile no tienen pipeline de réplica: como su fuente es GitHub, uno equivalente tendría que ir en sentido GitHub → Azure (por ejemplo, con GitHub Actions).

## 4. Archivo del pipeline

Ruta en el repositorio: `.azure-pipelines/mirror-to-github.yml`.

```yaml
# Replica la rama main de Azure Repos en GitHub (RandhHaven/MoviesStoreApi).
# Se ejecuta con cada push a main en Azure Repos.
#
# Corre en un agente self-hosted de Windows del pool "Default" (requiere Git en el PATH del sistema).
# Requiere una variable secreta GITHUB_PAT definida en el pipeline
# (token de GitHub con permisos "Contents" y "Workflows" en "Read and write" sobre el repositorio).

trigger:
  branches:
    include:
      - main

pr: none

pool:
  name: Default

variables:
  GitHubRepository: 'github.com/RandhHaven/MoviesStoreApi.git'
  TargetBranch: 'main'

steps:
  - checkout: self
    fetchDepth: 0          # GitHub rechaza pushes desde clones superficiales
    persistCredentials: false
    clean: true

  - powershell: |
      $ErrorActionPreference = 'Continue'

      if ([string]::IsNullOrEmpty($env:GITHUB_PAT)) {
        Write-Host "##vso[task.logissue type=error]Falta la variable secreta GITHUB_PAT en el pipeline."
        exit 1
      }

      $credentials = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("x-access-token:$($env:GITHUB_PAT)"))
      $authConfig = "http.https://github.com/.extraheader=AUTHORIZATION: basic $credentials"
      $githubUrl = 'https://$(GitHubRepository)'
      $targetBranch = '$(TargetBranch)'
      $sourceCommit = '$(Build.SourceVersion)'

      # Si GitHub ya tiene este commit (por ejemplo, porque el push local fue a ambos remotos), no hay nada que hacer.
      git -c $authConfig fetch --quiet $githubUrl $targetBranch
      if ($LASTEXITCODE -eq 0) {
        git merge-base --is-ancestor $sourceCommit FETCH_HEAD
        if ($LASTEXITCODE -eq 0) {
          Write-Host "GitHub ya contiene $sourceCommit. Nada que replicar."
          exit 0
        }
      }

      Write-Host "Replicando $sourceCommit en $githubUrl ($targetBranch)"
      git -c $authConfig push $githubUrl "$($sourceCommit):refs/heads/$targetBranch"
      if ($LASTEXITCODE -ne 0) {
        Write-Host "##vso[task.logissue type=error]No se pudo hacer push a GitHub."
        exit $LASTEXITCODE
      }
      exit 0
    displayName: 'Push a GitHub'
    env:
      GITHUB_PAT: $(GITHUB_PAT)
```

Decisiones de diseño:

| Elemento | Motivo |
|---|---|
| `trigger: main`, `pr: none` | Solo replica la rama principal; los pull requests no disparan el pipeline. |
| `pool: name: Default` | La organización no tiene agentes hospedados por Microsoft; se usa el agente propio del pool `Default`. |
| `fetchDepth: 0` | GitHub rechaza pushes desde clones superficiales (*shallow update not allowed*). |
| `persistCredentials: false` | El token de Azure no queda guardado en el clon del agente. |
| Paso en PowerShell | En el equipo del agente, el comando `bash` apunta al de WSL (`C:\Windows\system32\bash.exe`), no al de Git, por lo que un paso `bash:` fallaría. |
| Token por cabecera `extraheader` | El token no se escribe en la URL ni en la configuración del repositorio. Azure enmascara la variable secreta en los logs. |
| Comprobación previa con `merge-base --is-ancestor` | Evita un push innecesario cuando el doble push local ya subió el commit, y evita fallar si el pipeline procesa un commit anterior al que ya está en GitHub. |
| Sin `--force` | Si GitHub divergiera de Azure, el pipeline falla y avisa en lugar de borrar commits. |

## 5. Token de GitHub (GITHUB_PAT)

Token *fine-grained* que el pipeline usa para hacer push a GitHub.

1. En GitHub: foto de perfil → **Settings** → **Developer settings** → **Personal access tokens** → **Fine-grained tokens** → **Generate new token**.
2. Completar el formulario:

| Campo | Valor |
|---|---|
| Token name | `azure-mirror-MoviesStoreApi` |
| Description | Pipeline de Azure DevOps que replica main (opcional) |
| Resource owner | `RandhHaven` |
| Expiration | La más larga aceptable (por ejemplo, 1 año); anotar la fecha de vencimiento |
| Repository access | **Only select repositories** → `RandhHaven/MoviesStoreApi` |

3. En **Permissions**, pestaña **Repositories**, pulsar **+ Add permissions** y agregar:

| Permiso | Acceso | Motivo |
|---|---|---|
| Contents | Read and write | Permite hacer push. |
| Workflows | Read and write | Necesario cuando un commit modifica archivos de `.github/workflows/`; sin él GitHub rechaza el push. |
| Metadata | Read-only | Obligatorio; lo agrega GitHub automáticamente. |

La pestaña **Account** queda sin permisos.

4. Pulsar **Generate token** y copiar el valor (`github_pat_...`) en ese momento: GitHub no lo vuelve a mostrar. No guardarlo en archivos ni en el repositorio; solo se pega en la variable secreta del pipeline.

Repos como MoviesStoreWeb y MoviesStoreMobile, que ya tienen GitHub como `origin`, no necesitan este token.

## 6. Alta del pipeline en Azure DevOps

1. **Pipelines** → **New pipeline**.
2. **Where is your code?** → **Azure Repos Git** → repositorio **MoviesStoreApi**.
3. **Configure your pipeline** → **Existing Azure Pipelines YAML file**.
4. Branch: `main`. Path: `/.azure-pipelines/mirror-to-github.yml` → **Continue**.
5. En la revisión del YAML, antes de ejecutar: **Variables** → **New variable**:

| Campo | Valor |
|---|---|
| Name | `GITHUB_PAT` |
| Value | Token de GitHub del punto 5 |
| Keep this value secret | Marcado |
| Let users override this value when running this pipeline | Desmarcado |

6. **OK** → **Save** → **Run**.

El pipeline quedó registrado con el nombre **MoviesStoreApi** (definitionId 1). Se puede renombrar a `mirror-to-github` desde **⋯ → Rename/move** para distinguirlo de futuros pipelines de build.

## 7. Token de Azure DevOps para registrar el agente

Token temporal que solo se usa durante la configuración del agente; después el agente trabaja con sus propias credenciales.

1. En Azure DevOps: **User settings** (icono de usuario) → **Personal access tokens** → **+ New Token**.
2. Completar:

| Campo | Valor |
|---|---|
| Name | `agent-registration` |
| Organization | `MoviesStore` (no usar *All accessible organizations*: los tokens globales dejan de admitirse en enero de 2027) |
| Expiration | 30 días |
| Scopes | **Custom defined** → **Show all scopes** → **Agent Pools: Read & manage** (nada más) |

3. **Create** y copiar el token.

En la misma pantalla aparecen tokens llamados *"Git: https://dev.azure.com/MoviesStore on RAND-DESK-HP"* con *Code (Read & write)*. Los crea Git Credential Manager para los pushes locales: no deben revocarse y no sirven para registrar el agente.

## 8. Instalación y configuración del agente

### 8.1 Descarga

**Project Settings** → **Agent pools** → **Default** → **New agent** → pestaña **Windows** → **x64** → **Download**. Se descarga `vsts-agent-win-x64-<versión>.zip` (versión instalada: 5.282.0).

### 8.2 Instalación

En **PowerShell como administrador** (necesario para instalarlo como servicio):

```powershell
New-Item -ItemType Directory -Force C:\agents\moviesstore
Expand-Archive "C:\Users\<usuario>\Downloads\vsts-agent-win-x64-5.282.0.zip" C:\agents\moviesstore
cd C:\agents\moviesstore
.\config.cmd
```

### 8.3 Respuestas del configurador

| Pregunta | Respuesta |
|---|---|
| Enter server URL | `https://dev.azure.com/MoviesStore` |
| Enter authentication type | Enter (PAT) |
| Enter personal access token | Token `agent-registration` (no se ve al pegarlo) |
| Enter agent pool | Enter (`Default`) |
| Enter agent name | Enter (nombre del equipo, `RAND-DESK-HP`) |
| Enter work folder | Enter (`_work`) |
| Enter run agent as service? | **Y** |
| Enter enable SERVICE_SID_TYPE_UNRESTRICTED? | Enter (N) |
| Enter User account to use for the service | Enter (`NT AUTHORITY\NETWORK SERVICE`) |
| Enter whether to prevent service starting immediately? | Enter (N) |

Al terminar debe mostrar *"Successfully added the agent"* y *"Service vstsagent.MoviesStore.Default.RAND-DESK-HP started successfully"*.

### 8.4 Verificación

- En el equipo: `Get-Service vstsagent*` → estado **Running**, inicio **Automatic**.
- En Azure DevOps: **Agent pools** → **Default** → **Agents** → `RAND-DESK-HP` en estado **Online**.
- En el log `C:\agents\moviesstore\_diag\Agent_*.log` debe aparecer *"Listening for Jobs"*.

Durante los primeros segundos el agente puede figurar como *Offline* y el log mostrar `Authentication failed with status code 401`: es parte del arranque (obtiene su propio token en el segundo intento) y no indica un error.

## 9. Primera ejecución y autorización del pool

1. Publicar el YAML en `main` (commit + push). El push dispara el pipeline automáticamente (*Individual CI*).
2. La primera ejecución queda en **Waiting – Permission needed** con el aviso *"This pipeline needs permission to access a resource before this run can continue"*.
3. Pulsar **View** → recurso **Default** (agent pool) → **Permit** → confirmar **Permit**. La autorización es única; las ejecuciones siguientes no la vuelven a pedir.

Resultado de la ejecución #20261217.2 (commit `7a60fa4`):

| Paso | Resultado |
|---|---|
| Initialize job | Succeeded |
| Checkout MoviesStoreApi@main | Succeeded |
| Push a GitHub | Succeeded |
| Finalize Job | Succeeded |

Log del paso *Push a GitHub*:

```text
GitHub ya contiene 7a60fa4bd2e7c482a8d2e303afd62ef1222870c8. Nada que replicar.
```

Es el resultado esperado cuando el doble push local ya subió el commit. El camino en que el pipeline sube un commit con `GITHUB_PAT` se ejercitará la primera vez que llegue a Azure un commit que GitHub no tenga.

## 10. Mantenimiento

### Renovar el token de GitHub

El token sirve para todos los pushes hasta su vencimiento; GitHub avisa por correo unos días antes. Para renovarlo sin tocar el YAML:

1. GitHub → **Fine-grained tokens** → abrir `azure-mirror-MoviesStoreApi` → **Regenerate token** → copiar el nuevo valor.
2. Azure DevOps → **Pipelines** → el pipeline → **Edit** → **Variables** → reemplazar el valor de `GITHUB_PAT` → **Save**.

### Token de registro del agente

`agent-registration` ya no es necesario después de configurar el agente. Puede dejarse vencer o revocarse en **Personal access tokens**.

### Administración del agente

Comandos en PowerShell como administrador:

```powershell
Get-Service vstsagent*                                   # estado del servicio
Restart-Service vstsagent.MoviesStore.Default.RAND-DESK-HP
cd C:\agents\moviesstore; .\config.cmd remove            # desregistrar y desinstalar el servicio (pide un PAT con Agent Pools: Read & manage)
```

- El pipeline solo se ejecuta cuando el equipo está encendido; si está apagado, la ejecución queda en cola hasta que el agente vuelva a estar en línea.
- Las actualizaciones del agente se lanzan desde **Agent pools → Default → Update all agents**.

## 11. Problemas encontrados y solución

| Síntoma | Causa | Solución |
|---|---|---|
| El código no aparece en GitHub aunque existe la *GitHub connection* | La conexión de Azure Boards solo vincula work items; no replica código | Doble push local y pipeline de réplica |
| `! [remote rejected] main -> main (non-fast-forward)` al hacer push a GitHub | `main` de GitHub tenía un commit que Azure no tenía | Push forzado único a GitHub |
| `GH013: Repository rule violations … Push cannot contain secrets` | Clave de SendGrid en `appsettings.json` en la historia | Reescritura de la historia para vaciar la clave y push forzado a Azure y GitHub |
| `No hosted parallelism has been purchased or granted` | La organización no tiene agentes hospedados por Microsoft | Agente self-hosted en el pool `Default` (alternativa: solicitar el grant gratuito en https://aka.ms/azpipelines-parallelism-request) |
| Agente *Offline* recién instalado, log con `401` | Arranque normal del agente | Esperar unos segundos y recargar la página |
| Ejecución en *Waiting – Permission needed* | Primera vez que el pipeline usa el pool `Default` | **View → Permit** |
| `Falta la variable secreta GITHUB_PAT en el pipeline` | Variable no definida o vacía | Definir `GITHUB_PAT` como secreta en el pipeline |
| `No se pudo hacer push a GitHub` | Token vencido o sin permisos, o GitHub divergió de Azure | Renovar el token; si GitHub tiene commits propios, revisar e integrar antes de volver a ejecutar |
