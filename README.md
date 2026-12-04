# Arquitectando apps de IA con Aspire y Microsoft Foundry

> **Una API, un modelo, un AppHost y cero claves.**  
> .NET Conf GT 2026 · online · 5 de diciembre de 2026 · 30 min (25 + 5 de preguntas)  
> Emiliano Montesdeoca del Puerto · Cloud Solutions Team Lead @ Intelequia

Este repositorio contiene una API mínima que genera cuentos con un modelo de Microsoft Foundry, un
AppHost de Aspire que describe y conecta los recursos, y las slides de la charla.

```text
├── slides/
│   ├── deck.md                 # Deck MARP: 9 slides, 25 min de contenido + 5 de preguntas
│   └── assets/                 # Foto/badges de speaker y MVP
└── src/
    ├── CuentosConIA.slnx
    ├── Directory.Build.props
    ├── AppHost/                # Foundry, deployment del modelo y API
    ├── ServiceDefaults/        # OpenTelemetry y health checks
    └── Web/                    # Minimal API: POST /api/stories
```

## La demo

La solución declara tres recursos principales y un entorno para desplegar:

| Recurso | Qué hace |
|---|---|
| `foundry` | Cuenta de Microsoft Foundry, con autenticación local desactivada |
| `story` | Deployment de `gpt-6-luna` |
| `web` | API ASP.NET Core que recibe una idea y devuelve un cuento |
| `env` | Entorno de Azure Container Apps, usado por `aspire deploy` |

`POST /api/stories` acepta una idea de hasta 500 caracteres y devuelve el cuento como JSON. No se
guarda nada. El AppHost referencia el deployment y Aspire inyecta `STORY_URI` y `STORY_MODELNAME`
en la API. La API usa `DefaultAzureCredential`: `az login` en local e identidad administrada en Azure.
No se necesitan claves en `appsettings`, el código o el entorno.

La demo principal es `aspire run`: mostrar los recursos, enviar una petición y revisar la traza en
el dashboard. `aspire deploy` lleva el mismo modelo a Azure Container Apps; no hace falta desplegar
desde cero durante la sesión.

## Requisitos

- **.NET 11 SDK**
- **Aspire CLI 17.0** o posterior (`aspire --version`)
- **Azure CLI** con sesión iniciada (`az login`)
- Una suscripción y permisos para crear recursos y asignar roles
- **Docker** (o Podman) si vas a ejecutar `aspire deploy`
- Una región con disponibilidad y cuota para `gpt-6-luna` (el AppHost usa `swedencentral`)

## Configurar Azure

La región y el grupo de recursos están en `src/AppHost/appsettings.json`. Define la suscripción con
user secrets:

```powershell
cd src\AppHost
dotnet user-secrets set "Azure:SubscriptionId" "<tu-suscripción>"
```

Inicia sesión con `az login` en el tenant correcto. Tu usuario debe poder crear recursos y asignar
roles (por ejemplo, Owner o Contributor + User Access Administrator).

## Ejecutar en local

Desde la carpeta `src`:

```powershell
aspire run
```

La primera ejecución crea en Azure la cuenta de Foundry y el deployment del modelo; puede tardar
varios minutos. Para una demo en vivo, aprovisiónalos y ejecuta una petición de prueba antes del
evento.

En el dashboard:

1. **Resources:** comprueba `foundry`, `story` y `web`.
2. **web → Environment:** muestra `STORY_URI` y `STORY_MODELNAME`; no hay una API key.
3. Envía `src/Web/Web.http` desde VS Code, o usa el endpoint:

   ```http
   POST http://localhost:8080/api/stories
   Content-Type: application/json

   {
     "idea": "Un cuento breve sobre un quetzal de Guatemala que quiere explorar el espacio."
   }
   ```

4. Revisa la respuesta y la traza del modelo. El OpenAPI JSON está disponible en
   `http://localhost:8080/openapi/v1.json` en Development.

Para compilar sin arrancar recursos de Azure:

```powershell
dotnet build src\CuentosConIA.slnx
```

## Desplegar en Azure

Desde `src`:

```powershell
aspire deploy
```

Aspire publica la API en Azure Container Apps y aprovisiona los recursos declarados en el AppHost.
Para inspeccionar el Bicep generado sin desplegar:

```powershell
aspire publish -o infra
```

Elimina el grupo de recursos `rg-net-conf-gt-2026` al terminar para limpiar los recursos y detener
los costos de inferencia.

## Slides

El deck está en `slides/deck.md`, usa MARP y conserva la paleta morada de .NET Conf GT. El guion está
recortado a 30 minutos: 25 de contenido y 5 de preguntas.

**Presentación:** [Abrir las slides en GitHub Pages](https://emimontesdeoca.github.io/agentes-aspire-foundry-net-conf-gt-2026/).

| Tiempo | Sección |
|---|---|
| 0:00–3:00 | Portada, bio y las piezas de una app |
| 3:00–6:00 | Problemas de configuración y reproducibilidad |
| 6:00–11:00 | Qué es Aspire |
| 11:00–13:00 | Arquitectura de la demo |
| 13:00–24:00 | Demo: `aspire run`, endpoint y trazas |
| 24:00–25:00 | Resumen |
| 25:00–30:00 | Preguntas |

Para generar la presentación desde `slides`:

```powershell
npx @marp-team/marp-cli deck.md -o deck.html --allow-local-files
npx @marp-team/marp-cli deck.md --pdf -o deck.pdf --allow-local-files
npx @marp-team/marp-cli -s .
```

## Problemas típicos

| Síntoma | Qué revisar |
|---|---|
| `aspire` no se reconoce | Instala o actualiza Aspire CLI y abre una terminal nueva |
| Falta `STORY_URI` o `STORY_MODELNAME` | Arranca la solución desde `src` con `aspire run`, no la API aislada |
| 401 / `AuthenticationFailed` | `az login` en el tenant correcto; en Azure, revisa la identidad y sus roles |
| 404 `DeploymentNotFound` | `STORY_MODELNAME` debe ser el nombre del deployment (`story`), no el nombre del modelo |
| 400 al enviar la idea | El campo `idea` debe contener texto y no superar los 500 caracteres |
| No aparecen trazas del modelo | Comprueba `OpenAI.Experimental.EnableOpenTelemetry` en `Program.cs` y la fuente `OpenAI.*` en `ServiceDefaults` |
| Falla el deployment del modelo | Revisa disponibilidad regional y cuota de `gpt-6-luna` |
| `aspire deploy` no publica la imagen | Comprueba que Docker o Podman esté ejecutándose |

## Referencias

- [Aspire: integración de hosting de Foundry](https://aspire.dev/integrations/ai/foundry/foundry-host/)
- [Aspire: conectar una app a Foundry](https://aspire.dev/integrations/ai/foundry/foundry-connect/)
- [Aspire: Azure Container Apps](https://aspire.dev/deployment/azure/container-apps/)
- [Microsoft Foundry: endpoints de modelos](https://learn.microsoft.com/azure/foundry/foundry-models/concepts/endpoints)
- [Disponibilidad de modelos de Foundry por región](https://learn.microsoft.com/azure/foundry/foundry-models/concepts/models-sold-directly-by-azure-region-availability)
- [Catálogo de `gpt-6-luna`](https://ai.azure.com/catalog/models/gpt-6-luna)
