# EjercicoBecas_20253446

Formulario de registro de aspirantes a becas hecho en Windows Forms con C# y SQL Server.

## Como ejecutar

1. Abre SQL Server Management Studio.
2. Ejecuta `SQL_BECAS.sql` para crear la base de datos `BECAS`, las tablas y los tipos de beca.
3. Abre `EjercicoBecas_20253446.slnx` en Visual Studio.
4. Revisa `EjercicoBecas_20253446/App.config` y cambia el servidor si tu SQL Server no se llama `SAM\SQLEXPRESS`.
5. Ejecuta el proyecto.

## Que hace

- Carga los tipos de beca activos desde SQL Server.
- Valida DUI, telefono, correo, edad, promedio e ingreso familiar.
- Guarda aspirantes con consultas parametrizadas.
- Permite buscar por DUI.
- Limpia el formulario para ingresar otro registro.

## Evidencia

Guarda aqui capturas en la carpeta `capturas` mientras creas o pruebas el formulario.
