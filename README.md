# App
Repositorio de la aplicación del trabajo integrador

-Nombre del proyecto: Proyecto Desarrollo de Software 2025: "Plataforma de Búsqueda y Seguimiento de Destinos Turísticos".

-Breve descripción: Aplicación web donde los usuarios pueden registrarse para la busqueda y gestión de destinos turisticos.

-Integrantes del equipo: Corazzini Matías, Hanza Matías, Retamar Jeremías, Rojas Tobías. 

# Configuración de APIs externas y envío de emails

TravelBuddy utiliza servicios externos para obtener información geográfica y consultar eventos. Además, utiliza un servidor SMTP para enviar notificaciones por correo electrónico mediante los workers de la aplicación.

Esta sección explica cómo configurar las credenciales y los parámetros necesarios para utilizar estos servicios.

## 1. Configuración de las APIs externas

Las credenciales de las APIs externas se almacenan en archivos `appsettings.secrets.json`, evitando incluir claves privadas directamente en el código fuente o en los archivos de configuración versionados.

### 1.1. GeoDB Cities API

TravelBuddy utiliza **GeoDB Cities**, disponible a través de RapidAPI, para obtener información de ciudades y ubicaciones geográficas.

Documentación:
- [GeoDB Cities API - RapidAPI Playground](https://rapidapi.com/wirefreethought/api/geodb-cities/playground)
- [GeoDB Cities - Documentación oficial](https://geodb-cities-api.wirefreethought.com/docs/api)

**Pasos para obtener la API Key:**

1. Crear una cuenta en [RapidAPI](https://rapidapi.com/).
2. Acceder a [GeoDB Cities](https://rapidapi.com/wirefreethought/api/geodb-cities/playground).
3. Suscribirse a uno de los planes disponibles.
4. Obtener la clave de autenticación (`X-RapidAPI-Key`) desde la cuenta de RapidAPI.

Las solicitudes autenticadas utilizan los siguientes encabezados:

- `X-RapidAPI-Key`: clave de autenticación personal.
- `X-RapidAPI-Host`: `wft-geo-db.p.rapidapi.com`.

**Configuración en TravelBuddy:**

Abrir el archivo:

`App/TravelBuddy/src/TravelBuddy.HttpApi.Host/appsettings.secrets.json`

Completar la propiedad `GeoDB.ApiKey`:

```json
{
  "ExternalApis": {
    "GeoDB": {
      "ApiKey": "YOUR_GEODB_API_KEY"
    }
  }
}
```

### 1.2. Ticketmaster Events API

TravelBuddy utiliza **Ticketmaster Events API**, disponible a través de RapidAPI, para consultar eventos y obtener información relacionada con ellos.

Documentación:
- [Ticketmaster Events API - RapidAPI Playground](https://rapidapi.com/raphvil/api/ticketmaster-events-api/playground/events_get)

**Pasos para obtener la API Key:**

1. Crear una cuenta en [RapidAPI](https://rapidapi.com/).
2. Acceder a [Ticketmaster Events API](https://rapidapi.com/raphvil/api/ticketmaster-events-api/playground/events_get).
3. Suscribirse a uno de los planes disponibles.
4. Obtener la clave de autenticación (`X-RapidAPI-Key`) desde la cuenta de RapidAPI.

Las solicitudes realizadas mediante RapidAPI utilizan autenticación a través de encabezados. El valor de `X-RapidAPI-Host` debe coincidir con el que aparece en el apartado de código de ejemplo del endpoint seleccionado en el Playground.

**Configuración en TravelBuddy:**

En el mismo archivo:

`App/TravelBuddy/src/TravelBuddy.HttpApi.Host/appsettings.secrets.json`

Completar la propiedad `TicketMaster.ApiKey`:

```json
{
  "ExternalApis": {
    "TicketMaster": {
      "ApiKey": "YOUR_TICKETMASTER_API_KEY"
    }
  }
}
```

### 1.3. Configuración para pruebas

El proyecto de pruebas también necesita una clave de GeoDB para ejecutar las pruebas que dependan de este servicio externo.

Abrir:

`App/TravelBuddy/test/TravelBuddy.TestBase/appsettings.secrets.json`

Completar:

```json
{
  "ExternalApis": {
    "GeoDB": {
      "ApiKey": "YOUR_GEODB_API_KEY"
    }
  }
}
```

En este archivo solamente es necesario configurar GeoDB, ya que es la única API externa contemplada en esta configuración de pruebas.

---

## 2. Configuración del correo empresarial (SMTP)

TravelBuddy utiliza el sistema de envío de correos de ABP Framework para enviar notificaciones a los usuarios.

El envío se realiza mediante los workers de la aplicación, por lo que es necesario configurar una cuenta de correo empresarial que permita enviar mensajes mediante SMTP.

Se puede utilizar una cuenta de correo de un dominio empresarial o un proveedor de correo que ofrezca acceso SMTP.

### 2.1. Obtener los datos SMTP

Para configurar el servicio es necesario obtener los siguientes datos del proveedor de correo:

| Parámetro | Descripción |
|---|---|
| SMTP Host | Dirección del servidor SMTP. |
| SMTP Port | Puerto utilizado para enviar correos. |
| Username | Usuario o dirección de correo de autenticación. |
| Password | Contraseña o credencial SMTP. |
| EnableSsl | Indica si la conexión utiliza cifrado SSL/TLS. |
| DefaultFromAddress | Dirección que aparecerá como remitente. |
| DefaultFromDisplayName | Nombre que aparecerá como remitente. |

Los valores de `Host`, `Port` y `EnableSsl` dependen del proveedor de correo utilizado. Por ejemplo, muchos proveedores utilizan el puerto `587` con STARTTLS.

### 2.2. Configuración de parámetros SMTP

Los parámetros generales del servidor SMTP deben configurarse en la sección `Settings` del archivo `appsettings.json` del proyecto `TravelBuddy.HttpApi.Host`.

Ejemplo:

```json
{
  "Settings": {
    "Abp.Mailing.Smtp.Host": "smtp.your-company.com",
    "Abp.Mailing.Smtp.Port": "587",
    "Abp.Mailing.Smtp.EnableSsl": "true",
    "Abp.Mailing.Smtp.UseDefaultCredentials": "false",
    "Abp.Mailing.DefaultFromAddress": "notifications@your-company.com",
    "Abp.Mailing.DefaultFromDisplayName": "TravelBuddy"
  }
}
```

Los valores del ejemplo deben reemplazarse por los proporcionados por el servicio de correo empresarial.

### 2.3. Configuración de credenciales SMTP

Las credenciales de autenticación deben almacenarse en:

`App/TravelBuddy/src/TravelBuddy.HttpApi.Host/appsettings.secrets.json`

Completar las siguientes propiedades dentro de `Settings`:

```json
{
  "Settings": {
    "Abp.Mailing.Smtp.UserName": "notifications@your-company.com",
    "Abp.Mailing.Smtp.Password": "YOUR_SMTP_PASSWORD"
  }
}
```

## 4. Archivos de configuración utilizados

A continuación se resumen los archivos que deben configurarse para ejecutar TravelBuddy con todas las integraciones habilitadas.

| Archivo | Configuración |
|---|---|
| `src/TravelBuddy.HttpApi.Host/appsettings.json` | Parámetros generales SMTP. |
| `src/TravelBuddy.HttpApi.Host/appsettings.secrets.json` | Claves de GeoDB y Ticketmaster, y credenciales SMTP. |
| `test/TravelBuddy.TestBase/appsettings.secrets.json` | Clave de GeoDB para las pruebas. |

### 4.1. Ejemplo de configuración completa de secretos del backend

El archivo `src/TravelBuddy.HttpApi.Host/appsettings.secrets.json` debe tener la siguiente estructura:

```json
{
  "ExternalApis": {
    "TicketMaster": {
      "ApiKey": "YOUR_TICKETMASTER_API_KEY"
    },
    "GeoDB": {
      "ApiKey": "YOUR_GEODB_API_KEY"
    }
  },
  "Settings": {
    "Abp.Mailing.Smtp.UserName": "notifications@your-company.com",
    "Abp.Mailing.Smtp.Password": "YOUR_ENCRYPTED_SMTP_PASSWORD"
  }
}
```
- [RapidAPI - Authentication](https://docs.rapidapi.com/v2/docs/configuring-api-authentication)
- [ABP Framework - Email Sending](https://abp.io/docs/9.3/framework/infrastructure/emailing)
