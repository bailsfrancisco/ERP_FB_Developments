1- Modificar los ConnectionStrings en el appsettings.json
2- Abrir la consola de package manager
	En la consola seleccionar el project de infrastructure
	Luego en la consola ejecutar los siguiente comandos:
		update-database -context IdentityContext
		update-database -context ApplicationDbContext
