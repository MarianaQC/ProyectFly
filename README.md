ENTRAR A LA BASE DE DATOS
mysql -u skyuser -p
Contraseña: SkyPasword123!

ROOT LOCALHOST
ALTER USER 'root'@'localhost' IDENTIFIED BY 'Init_abc123!';

# SkyTravel - Sistema de Gestión de Vuelos

# Requisitos previos para ejecutar el proyecto!
- .NET 8 SDK
- MySQL (base: SkyTravelDB, usuario: skyuser, Contraseña: SkyPasword123!)

- ENTRAR A LA BASE DE DATOS
  mysql -u skyuser -p
  Contraseña: SkyPasword123!

## Ejecutar
1. dotnet restore
2. dotnet ef database update
3. dotnet run

## Autor
- Nombre: Mariana Quintero Cardona
- Documento: 1020110313
- Correo: quinteromc.098@gmail.com
- Clan: Hopper

### Capturas de pantalla - ejemplos de salida




### Diagrama de Clases



### Diagrama de Uso



*Diagrama de Clases*

Flight ◄─── Reservation ───► Passenger
Reservation ───► TicketHistory


*Casos de Uso*
- Administrador: Registrar/Editar/Listar vuelos
- Usuario: Registrar pasajero, reservar, cancelar, generar ticket
