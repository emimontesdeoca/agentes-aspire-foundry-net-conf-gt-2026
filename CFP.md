# Propuesta — .NET Conf GT 2026

Sessionize: https://sessionize.com/net-conf-gt-2026
Evento online el **sábado 5 de diciembre de 2026**. Meetup: meetup.com/techcommunitygt/events/317026280/
Organiza Tech Community GT, dentro de .NET Conf 2026 Local Events. Temática: .NET 11 y su ecosistema (C#, ASP.NET Core, Blazor, IA, cloud-native, Aspire, Azure…). Sesiones **en español**. La página **no dice** formatos, duración ni si las preguntas van incluidas.
El CFP cierra el **lunes 16 de noviembre a las 23:59 (UTC-6, hora de Centroamérica)** = **martes 17 de noviembre a las 05:59 en Canarias**. En la práctica: envíalo el domingo 15 o, como muy tarde, el lunes 16.

> **Horario.** El evento va en hora de Guatemala (UTC-6). Canarias va 6 horas por delante: una sesión a las 19:00 de allí es la **01:00 del domingo** aquí. Es una suposición; pregunta la hora del slot.
>
> **Mismo cierre que .NET Conf en Español.** Los dos CFP cierran a la misma hora (martes 17, 05:59 en Canarias). Envíalos juntos.
>
> **Duración.** La sesión está preparada para 30 minutos (25 + 5 de preguntas).

---

## Título

**Arquitectando apps de IA con Aspire y Microsoft Foundry**

Alternativa: Una API, un modelo, un AppHost y cero claves

## Formato y nivel

Sesión técnica con demo en vivo, 30 minutos (25 + 5 de preguntas). Nivel: introductorio-intermedio. Basta con conocer C# y ASP.NET Core; no hace falta conocer Aspire ni Foundry.

## Descripción

Montar una app con IA en .NET suele empezar igual: alguien crea recursos en el portal, copia endpoints y claves a la configuración y el resto del equipo intenta repetir los pasos. Funciona en una máquina y en ninguna más.

Parto de una solución .slnx con una Minimal API: le envías una idea y un deployment de gpt-6-luna en Microsoft Foundry devuelve un cuento. El AppHost de Aspire describe Foundry, el modelo y la API. Enseño los problemas habituales al conectar y configurar una app, qué hace Aspire y cómo ejecutar la demo en local con identidad, sin claves.

Poco slide, mucha demo y un repositorio para llevarte.

## Qué se lleva la gente

- Qué es Aspire: el AppHost, `aspire run` y el dashboard.
- Cómo conectar una Minimal API con un deployment de Foundry desde el AppHost.
- Cómo ejecutar en local con `DefaultAzureCredential`, sin claves en el código.
- Cómo llevar el mismo modelo de aplicación a Azure con `aspire deploy`.

## Bio

Emiliano Montesdeoca es Cloud Solutions Team Lead en Intelequia, un partner de Microsoft en Canarias (España), y Microsoft MVP en Developer Technologies desde 2022. Empezó como desarrollador .NET; hoy lidera un equipo que lleva soluciones cloud y de IA a producción, con personas y con agentes. Habla con frecuencia en la comunidad .NET y Azure, entre otros en NetCoreConf Madrid 2026, y ha sido Most Active Speaker de Sessionize en 2023, 2024 y 2025.

LinkedIn: linkedin.com/in/emimontesdeoca · X: @emimontesdeocaa

## Notas para la organización

Estoy en Canarias (España), 6 horas por delante de Guatemala. Puedo dar la sesión a cualquier hora; si hay un hueco temprano en la agenda, lo prefiero. La sesión está preparada para 30 minutos (25 + 5 de preguntas). Demo en vivo en .NET 11 con Aspire y Microsoft Foundry; llevaré un vídeo de respaldo. El repositorio será público después de la charla.
