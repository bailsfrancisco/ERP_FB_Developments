Proyecto base ERP .NET 8 con arquitectura limpia (Clean Architecture) y DDD (Domain-Driven Design).

1. Modificar los ConnectionStrings en el appsettings.json
2. Abrir la consola de package manager
	- En la consola seleccionar el project de Infrastructure
	- Luego en la consola ejecutar los siguiente comandos:
		Update-Database -Context IdentityContext
		Update-Database -Context ApplicationDbContext
