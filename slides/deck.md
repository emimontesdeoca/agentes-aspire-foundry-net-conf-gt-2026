---
marp: true
theme: default
paginate: true
transition: fade
size: 16:9
lang: es
title: "Arquitectando apps de IA con Aspire y Microsoft Foundry"
description: "Una API, un modelo, un AppHost y cero claves. .NET Conf GT 2026."
header: "**.NET Conf GT**  \n2026"
footer: "Emiliano Montesdeoca · .NET Conf GT 2026"
style: |
  :root {
    --gt-purple: #72278b;
    --gt-dark: #2a0f3d;
    --gt-surface: #f7f4fa;
    --gt-ink: #242331;
    --gt-muted: #6d6676;
  }
  section {
    font-family: "Segoe UI", "Inter", system-ui, sans-serif;
    font-size: 30px;
    line-height: 1.4;
    padding: 96px 72px 76px;
    background: #fff;
    color: var(--gt-ink);
  }
  section h1 {
    font-size: 1.8em;
    line-height: 1.14;
    color: var(--gt-purple);
    letter-spacing: -0.025em;
  }
  section h2 {
    font-size: 1.42em;
    line-height: 1.2;
    color: var(--gt-purple);
    margin-bottom: 0.6em;
  }
  section strong, section a { color: var(--gt-purple); }
  section li { margin: 0.4em 0; }
  section code {
    font-size: 0.82em;
    background: #f3edf7;
    padding: 0.1em 0.25em;
    border-radius: 4px;
  }
  section pre {
    font-size: 0.68em;
    line-height: 1.35;
    background: var(--gt-surface);
    border-left: 4px solid var(--gt-purple);
    padding: 0.65em 0.85em;
  }
  section pre code { font-size: 1em; background: transparent; padding: 0; }
  section header {
    top: 30px;
    right: 72px;
    left: auto;
    width: 220px;
    text-align: right;
    font-size: 13px;
    line-height: 1.45;
    color: var(--gt-purple);
  }
  section header strong { font-size: 16px; }
  section footer { left: 72px; bottom: 18px; font-size: 14px; color: var(--gt-muted); }
  section::after { right: 72px; bottom: 18px; font-size: 14px; color: var(--gt-muted); }
  section.lead {
    background: linear-gradient(135deg, var(--gt-purple) 0%, var(--gt-dark) 100%);
    color: #fff;
  }
  section.lead h1, section.lead h2, section.lead strong, section.lead a { color: #fff; }
  section.lead p { color: #eee4f6; }
  section.lead header, section.lead header strong { color: #fff; }
  section.lead footer, section.lead::after { color: #e1d4ed; }
  section.bio .bio-layout {
    display: grid;
    grid-template-columns: minmax(0, 1.15fr) minmax(0, 0.85fr);
    align-items: center;
    gap: 1.2em;
  }
  section.bio h2 { margin-top: 0.45em; margin-bottom: 0.25em; }
  section.bio .bio-copy { align-self: start; font-size: 0.82em; line-height: 1.3; }
  section.bio .bio-copy ul { margin: 0.5em 0 0.8em; padding-left: 1.1em; }
  section.bio .bio-copy li { margin: 0.45em 0; line-height: 1.28; }
  section.bio .bio-copy strong { color: var(--gt-purple); }
  section.bio .bio-badges { display: flex; align-items: center; gap: 0.6em; margin-top: 0.6em; }
  section.bio .bio-badges img { display: block; width: auto; height: 96px; object-fit: contain; }
  section.bio .bio-badges img.mvp { height: 50px; }
  section.bio .bio-photo {
    display: block;
    width: 100%;
    height: 420px;
    border-radius: 10px;
    object-fit: cover;
    object-position: center 32%;
  }
  section.components .component-grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 0.55em;
    margin-top: 0.85em;
  }
  section.components .component-card {
    display: flex;
    min-height: 2em;
    align-items: center;
    padding: 0.35em 0.55em;
    border: 1px solid #e3d8e9;
    border-left: 5px solid var(--gt-purple);
    border-radius: 8px;
    background: var(--gt-surface);
    color: var(--gt-dark);
    font-size: 0.86em;
    font-weight: 600;
  }
  section.components .component-transition {
    margin: 1em 0 0;
    color: var(--gt-purple);
    font-size: 1.12em;
    font-weight: 600;
    text-align: center;
  }
  section.resources .component-grid { grid-template-columns: repeat(3, minmax(0, 1fr)); }
  section.resources .component-card { display: block; min-height: 4em; text-align: center; }
  section table { font-size: 0.78em; width: 100%; }
  section th { background: var(--gt-purple); color: #fff; }
  section blockquote { border-left: 5px solid var(--gt-purple); padding-left: 0.7em; color: #51465c; }
  .cols { display: grid; grid-template-columns: 1fr 1fr; gap: 1.3em; }
  .small { font-size: 0.75em; color: var(--gt-muted); }
---

<!-- _class: lead -->
<!-- _paginate: false -->

# Aspire + Microsoft Foundry

## Una app, un AppHost y cero claves

**Emiliano Montesdeoca del Puerto**

.NET Conf GT 2026 · 5 de diciembre

<!--
TIEMPO: 0:00 – 0:30

La charla dura 30 minutos: 25 de contenido y 5 de preguntas.
Una minimal API genera cuentos con un modelo de Microsoft Foundry. Aspire describe y conecta
los recursos; la aplicación usa identidad, no una API key.
-->

---

<!-- _class: bio -->

## Hola, soy Emi

<div class="bio-layout">
  <div class="bio-copy">
    <ul>
      <li>Cloud Solutions Team Lead · Intelequia</li>
      <li>Microsoft MVP en Developer Technologies desde 2022</li>
      <li>Nacido en Uruguay, canario de corazón</li>
      <li>Comunidad .NET y Azure</li>
    </ul>
    <div class="bio-badges">
      <img src="assets/most-active-speaker-2025.svg" alt="Most Active Speaker 2025">
      <img src="assets/most-active-speaker-2024.svg" alt="Most Active Speaker 2024">
      <img src="assets/most-active-speaker-2023.svg" alt="Most Active Speaker 2023">
      <img class="mvp" src="assets/microsoft-mvp.png" alt="Microsoft MVP">
    </div>
  </div>
  <img class="bio-photo" src="https://avatars.githubusercontent.com/u/13499480?v=4" alt="Foto de Emiliano">
</div>

<!--
TIEMPO: 0:30 – 1:15

Presentación breve. Enfatizar que liderar un equipo también significa que el siguiente compañero
pueda clonar el repo y entender cómo ejecutarlo sin perseguir a quien lo creó.
-->

---

<!-- _class: components -->

## Una app es más que código

<div class="component-grid">
  <div class="component-card">Servicios externos y modelos</div>
  <div class="component-card">Configuración y secretos</div>
  <div class="component-card">Entornos y despliegue</div>
  <div class="component-card">Identidad y observabilidad</div>
</div>

<p class="component-transition">La fricción aparece al conectar y repetir estas piezas.</p>

<!--
TIEMPO: 1:15 – 3:00

No todas las aplicaciones necesitan todas las piezas; esta demo no tiene base de datos ni frontend.
Lo común es que el código no sea lo difícil: lo difícil es reconstruir el entorno que necesita.
-->

---

## El problema: cada persona reconstruye el entorno

<div class="cols">
<div>

**Antes**

1. Crear recursos en el portal.
2. Copiar endpoints, nombres y claves.
3. Pasar instrucciones al equipo.
4. Repetirlo para cada entorno.

</div>
<div>

**El resultado**

- Funciona en la máquina de quien lo configuró.
- Los pasos viven en un chat o en la memoria.
- Un secreto acaba donde no debería.

</div>
</div>

> El código se comparte; la arquitectura y la configuración, muchas veces no.

<!--
TIEMPO: 3:00 – 6:00

Pregunta: "¿Quién ha copiado una API key a appsettings para probar algo rápido?"
No convertirlo en una charla de seguridad: la causa raíz es que las dependencias y su configuración
no forman parte del mismo flujo reproducible que el código.
-->

---

## ¿Qué es Aspire?

<div class="cols">
<div>

**Una forma code-first de describir, ejecutar y observar una app distribuida .NET.**

- **AppHost:** recursos y relaciones, en C#.
- **`aspire run`:** arranca y conecta los recursos.
- **Dashboard:** estado, logs y trazas.
- **`aspire deploy`:** publica el mismo modelo.

</div>
<div>

```csharp
var foundry = builder.AddFoundry("foundry");
var story = foundry.AddDeployment(
    "story", "gpt-6-luna", "2026-09-22", "OpenAI");

builder.AddDotnetProject("web", "../Web/Web.csproj")
    .WithReference(story)
    .WaitFor(story);
```

</div>
</div>

<!--
TIEMPO: 6:00 – 11:00

El AppHost no contiene la lógica del cuento. Declara qué existe y quién depende de qué.
WithReference conecta el despliegue con la web y Aspire publica sus datos de conexión como variables.
El dashboard ayuda a entender el sistema en ejecución; no sustituye a la aplicación ni a Azure.
aspire deploy lleva el modelo al entorno de Azure Container Apps.
-->

---

<!-- _class: resources -->

## La demo: Foundry, un modelo y una petición

<div class="component-grid">
  <div class="component-card"><strong>foundry</strong><br>Cuenta en Azure</div>
  <div class="component-card"><strong>story</strong><br>gpt-6-luna</div>
  <div class="component-card"><strong>web</strong><br>ASP.NET Core Minimal API</div>
</div>

`POST /api/stories` recibe una idea y devuelve un cuento.

`STORY_URI` + `STORY_MODELNAME` · identidad (`az login` local, managed identity en Azure) · sin claves

<!--
TIEMPO: 11:00 – 13:00

La web solo tiene un endpoint. El AppHost crea/referencia Foundry y el despliegue story; WithReference
inyecta STORY_URI y STORY_MODELNAME. El cliente OpenAI obtiene un token con DefaultAzureCredential.
En local se usa az login; desplegado, la identidad administrada. No mostramos ni copiamos claves.
-->

---

<!-- _class: lead -->
<!-- _paginate: false -->

# Demo

## De una idea a un cuento

`aspire run` → `POST /api/stories` → dashboard y trazas

<!--
TIEMPO: 13:00 – 24:00

Preparación: az login hecho; recursos ya creados y modelo calentado; arrancar aspire run antes de
empezar la charla. No esperar al primer aprovisionamiento durante una sesión de 30 minutos.

1. En Resources, señalar foundry y story (Azure) y web (local).
2. En web → Environment, mostrar STORY_URI y STORY_MODELNAME; buscar KEY y confirmar que no hay.
3. Enviar src/Web/Web.http: POST /api/stories con una idea de cuento sobre Guatemala.
4. Enseñar el JSON de respuesta.
5. Abrir la traza en el dashboard y señalar la llamada al modelo.
6. Cerrar indicando que `aspire deploy` usa el mismo AppHost para llevar web y Foundry a Azure.

No desplegar desde cero en directo. Si falla la llamada, un solo intento breve y pasar al vídeo
de respaldo; no improvisar cambios de configuración en el escenario.
-->

---

## ¿Qué cambia con Aspire?

- La arquitectura está junto al código, en el **AppHost**.
- El equipo comparte la misma forma de arrancar la solución.
- La app usa identidad y referencias, no secretos copiados.
- El dashboard permite ver recursos, logs y trazas.
- El mismo modelo se puede llevar a Azure con `aspire deploy`.

**La idea para llevarse:** que la arquitectura también se pueda clonar, ejecutar y entender.

<!--
TIEMPO: 24:00 – 25:00

Recapitular en una frase. No añadir nuevos conceptos; dejar claro que Aspire organiza el ciclo
local y el despliegue, mientras la API sigue siendo ASP.NET Core.
-->

---

<!-- _class: lead -->
<!-- _paginate: false -->

# Gracias

## ¿Preguntas?

**Emiliano Montesdeoca**

linkedin.com/in/emimontesdeoca · @emimontesdeocaa

<!--
TIEMPO: 25:00 – 30:00

Cinco minutos de preguntas.

Preguntas previsibles:
- ¿Necesito Visual Studio? No; .NET SDK y Aspire CLI bastan.
- ¿La app conoce Aspire? No; consume URI y nombre de modelo desde configuración.
- ¿Por qué no hay API key? Entra ID con DefaultAzureCredential y roles.
- ¿Qué despliega aspire deploy? La web en Container Apps y los recursos definidos por el AppHost.
- ¿Y el costo? Foundry cobra inferencia; elimina el grupo de recursos cuando termines la demo.
-->
