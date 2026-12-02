#Titulo
Prueba de migracion .NET Framework 4.7 → .NET 8 - Sean Mateluna

#Introduccion
La Migracion Se realizo Generando un Nuevo Proyecto en NET 8 Con las mismas caracteristicas que el NET Framework, Realizando un modelo vista controlador para desplegar la pantalla 
de manera que se vea Igual al proyecto original, esto se realizo asi para poder ir corroborando los cambios con la version original y sea mas sencillo verificar que todo este funcionando
de manera parecida al Original.

#Cambios realizados
Para esta migracion se tomo como base el codigo original donde se mantuevieron los modelos y las vistas como se presentan en el original,
pero al ser un proyecto nuevo se realizaron los siguientes cambios:

-El Archivo config que tenia los campos MaxOrderAmountUSD y DefaultCurrency y la llamada a base de datos vacia de dejaron de lado, debido a que estos campos no son utilizados en el codigo, al menos en la pruba, se agregarian de ser necesarios.

-La incoporacion del archivo program donde se incoporan los servicios y infraestructura que se utilizaran en las vistas y tambien el uso de sesion se incorporo aqui, junto a al manejo de la vista inicial.

-Para la lectura del tiempo que demora cada compra/venta en el archivo de trace se cambio la clase ComplianceTraceModule por ComplianceTraceMiddleware en el cual se quitaron las variables que hacen uso
de HttpContext.Current.Items y maneja las variables por context.

- La generacion del archivo 'compliance_audit.log' se sigue realizando ComplianceAuditLogger cuando se confirma las ordenes en cusro y actualmente genera el archivo en la ruta '\App_Data'.

-Para la pantalla de catalogo no fue mucho cambio el realizado, solo se cambiaron los using por los que se usan en net 8(esta es una constante entre todos los controllers por lo que se entiende que se realizo en todos)

-Para la pantalla de las ordenes en curso, se cambio la forma en la cual se manejaba la sesion y los datos en memoria con los campos agregados al archivo Program, 
ademas de mantener la logica original de agregar, sumar valores, confirmar Orden por sesion de manera local.

-Para la pantalla de solicitar deposito se cambio el formato de archivo archivo recibido por el servicio sin que esto afecte a su funcionalidad, ademas se incorporaron nuevas validaciones que no solo estaban escritas en
la aplicacion original, ahora no permite el ingreso de formatos no validos, y tampoco que el tamaño supere los 5mb con su respectivo mensaje en pantalla.
De momento como es una aplicacion Local y sin conexiones se mantuvo el id origina que siempre parte en uno al momento de de reiniciar la aplicacion, lo mejor seria dejar un guid para el identificador, con la fecha incluida 
y los datos del usuario, pero se opto por dejar el nombre original.
Los archivos adjuntados quedaran guardados en la carpeta '\Content\uploads\deposits'

#Como Ejecutar aplicativo

Opcion Visual Studio Code:
-Abrir carpeta "PortfolioOrderApp-prueba-tecnica" con aplicacion VisualStudio Code.
-En la consola colocar el comando "cd PortfolioOrderApp-test"
-En la consola colocar el comando "dotnet run" y esperar a que compile.
-Ingresar al sitio ingresando la ruta entregada en la compilacion.

Opcion Visual Studio(2026):
-Abrir la Solucion desde la carpeta "PortfolioOrderApp-prueba-tecnica" con el archivo #PortfolioOrderApp.sln"
-Depurar aplicativo con el explorador con el que desee abrirlo y deberia abrirlo automaticamente.


#Herramientas adicionales
Se realizo uso de IA para el desarrollo de este aplicativo para tomar algunas decisiones y consultas del desarrollo, Adjunto link de conversación
https://chat.chatbotapp.ai/share/26bb7725-c788-4f8a-9af5-50f0ed453264?model=gpt-6.2-sol
