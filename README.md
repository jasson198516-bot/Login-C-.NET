# Login3Capas - Sistema de Autenticación + Mini Juego de Carrito

Aplicación de escritorio en **C# / .NET Framework 4.8** desarrollada bajo una **arquitectura en 3 capas** (Presentación, Negocio y Datos), que combina un sistema de **Login/Registro de usuarios** con un **mini juego arcade** de esquivar autos, incluyendo un **ranking de puntajes** persistido en base de datos.

---

## Tabla de contenidos

- [Características](#-características)
- [Arquitectura](#-arquitectura)
- [Tecnologías utilizadas](#-tecnologías-utilizadas)
- [Requisitos previos](#-requisitos-previos)
- [Instalación](#-instalación)
- [Estructura del proyecto](#-estructura-del-proyecto)
- [Cómo jugar](#-cómo-jugar)
- [Seguridad](#-seguridad)
- [Mejoras futuras](#-mejoras-futuras)
- [Licencia](#-licencia)

---

## Características

- **Registro de usuarios** con validación de datos y confirmación de contraseña.
- **Inicio de sesión** con contraseñas hasheadas (no se almacenan en texto plano).
- **Registro de intentos de acceso** (exitosos y fallidos) con IP, para auditoría.
- **Eliminación de cuenta** del usuario autenticado.
- **Mini juego arcade**: esquiva los autos enemigos que bajan por la pista, la velocidad aumenta progresivamente con el puntaje.
- **Sistema de puntajes**: guarda cada partida jugada y el mejor puntaje histórico por usuario.
- **Tabla de posiciones (Top 5)** con estilo visual para los primeros 3 puestos (oro, plata, bronce).

---

## Arquitectura

El proyecto sigue el patrón de **3 Capas**, separando responsabilidades:

```
Login3Capas
│
├── Presentación (Login3Capas.Presentacion)
│   ├── Form1            → Login
│   ├── FormRegistro      → Registro de nuevos usuarios
│   ├── FormJuego         → Lógica del mini juego
│   └── FormRanking       → Tabla de posiciones (Top 5)
│
├── Negocio (Login3Capas.Negocio)
│   └── UsuarioService     → Reglas de negocio, validaciones, orquestación
│
├── Datos (Login3Capas.Datos)
│   └── UsuarioDAO         → Acceso a datos vía Dapper + Stored Procedures
│                            (encapsula DAOException para errores de BD)
│
└── Entidades (Login3Capas.Entidades)
    ├── Usuario
    └── RankingEntry
```

**Flujo de dependencias:** `Presentación → Negocio → Datos`
La capa de Presentación nunca instancia `UsuarioDAO` directamente; siempre pasa por `UsuarioService`, que se inyecta en los formularios vía constructor.

---

## Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| **.NET Framework 4.8** | Plataforma base |
| **Windows Forms** | Interfaz gráfica |
| **MySQL** | Motor de base de datos |
| **MySqlConnector** | Driver de conexión a MySQL |
| **Dapper** | Micro-ORM para ejecución de Stored Procedures |
| **BCrypt.Net-Next** | Hashing seguro de contraseñas |

---

## Requisitos previos

- Visual Studio 2019 o superior (con soporte para .NET Framework 4.8)
- Servidor MySQL en ejecución (local o remoto)
- NuGet restaurará automáticamente los paquetes listados en `packages.config`

---

## Instalación

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/tu-usuario/Login3Capas.git
   ```

2. **Configurar la base de datos**

   Crea la base `LoginDB` en MySQL y los siguientes Stored Procedures (los nombres deben coincidir exactamente, ya que son invocados desde `UsuarioDAO`):

   | Stored Procedure | Parámetros | Descripción |
   |---|---|---|
   | `sp_ObtenerUsuarioPorNombre` | `pUsuarioName` | Devuelve el usuario por nombre |
   | `sp_RegistrarUsuario` | `pUsuarioName`, `pClaveHash` | Inserta un nuevo usuario |
   | `sp_RegistrarIntento` | `pUsuarioName`, `pExitoso`, `pIpAddress` | Registra intento de login |
   | `sp_RegistrarPartida` | `pUsuarioName`, `pPuntaje`, `pVelocidadMaxima` | Guarda una partida jugada |
   | `sp_ObtenerTop5` | — | Devuelve los 5 mejores puntajes |
   | `sp_ObtenerMejorPuntaje` | `pUsuarioName` | Devuelve el mejor puntaje del usuario |
   | `sp_ActualizarMejorPuntaje` | `pUsuarioName`, `pPuntaje` | Actualiza el récord del usuario |
   | `sp_EliminarUsuario` | `pUsuarioName` | Elimina la cuenta |

3. **Configurar la cadena de conexión**

   Edita `App.config` (o crea el tuyo a partir de `App.config.example`) con tus credenciales:
   ```xml
   <connectionStrings>
     <add name="LoginDB"
          connectionString="Server=localhost;Database=LoginDB;Uid=root;Pwd=TU_PASSWORD;SslMode=None;AllowUserVariables=true;AllowPublicKeyRetrieval=True;" />
   </connectionStrings>
   ```

   > **Nunca subas tu `App.config` real con credenciales a un repositorio público.** Agrégalo a `.gitignore`.

4. **Restaurar paquetes NuGet y compilar** el proyecto desde Visual Studio (`Build → Rebuild Solution`).

5. **Ejecutar** el proyecto (F5). Se abrirá la ventana de Login.

---

## Estructura del proyecto

```
├── Datos/
│   └── UsuarioDAO.cs
├── Entidades/
│   └── Usuario.cs
├── Negocio/
│   └── UsuarioService.cs
├── Presentacion/
│   ├── Form1.cs / Form1.Designer.cs         (Login)
│   ├── FormRegistro.cs                       (Registro)
│   ├── FormJuego.cs / FormJuego.Designer.cs  (Juego)
│   └── FormRanking.cs / FormRanking.Designer.cs (Ranking)
├── App.config
└── packages.config
```

---

## Cómo jugar

1. Regístrate o inicia sesión con tu usuario y contraseña.
2. Usa las flechas **← →** para esquivar los autos que bajan por la pista.
3. Cada auto esquivado suma un punto; la velocidad aumenta cada 5 puntos.
4. Al colisionar, termina la partida y se muestra tu puntaje junto al Top 5 histórico.
5. Presiona **Repetir** para volver a jugar.

---

## Seguridad

- Las contraseñas **nunca se almacenan en texto plano**: se hashean con `BCrypt.Net.BCrypt.HashPassword()` antes de guardarse, y se verifican con `BCrypt.Net.BCrypt.Verify()`.
- Los intentos de login (exitosos y fallidos) quedan registrados junto a la IP de origen para trazabilidad.
- Las excepciones de base de datos se encapsulan en `DAOException` en la capa de Datos, evitando que detalles internos (SQL, stack trace) lleguen sin control a la interfaz.

---

## Mejoras futuras

- [ ] Mover la cadena de conexión a variables de entorno o un `secrets.json` fuera del control de versiones.
- [ ] Agregar logging estructurado (ej. Serilog) en lugar de solo `MessageBox` en la capa de Presentación.
- [ ] Tests unitarios para `UsuarioService`.
- [ ] Paginación / historial de partidas por usuario, no solo el mejor puntaje.

---

## Licencia

Este proyecto es de uso educativo/personal. Puedes adaptarlo libremente citando la fuente.