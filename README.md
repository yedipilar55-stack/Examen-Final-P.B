Biblioteca - Sistema de Préstamos

Información del proyecto
- Nombre: María Pilar Vessania Silvence Yedi
- Matrícula: 2025-3481
- Asignatura: Programación Básica
- Docente: Gamalier Reyes del Carmen
- 
Descripción
Biblioteca es una aplicación de escritorio desarrollada en C# con
Windows Forms. Su objetivo es registrar préstamos de libros, calcular la
fecha límite de devolución y determinar si existe retraso y cuánto debe
pagarse de mora.

Funcionalidades
- Registrar el nombre del estudiante.
- Registrar el título y el código del libro.
- Seleccionar la fecha en que se realiza el préstamo.
- Indicar la cantidad de días del préstamo.
- Calcular automáticamente la fecha límite de devolución.
- Registrar la fecha en que se devuelve el libro.
- Calcular los días de retraso, si los hay.
- Calcular la mora a razón de RD$25.00 por cada día de retraso.
- Validar que los campos de texto estén completos.
- Evitar que se registre una devolución anterior a la fecha del
  préstamo.
- Mostrar mensajes de confirmación y advertencia.
- Permitir salir del formulario mediante una confirmación.
- 
Tecnologías utilizadas
- Lenguaje de programación: C#.
- Entorno de desarrollo: Visual Studio.
- Interfaz gráfica: Windows Forms.
- Controles utilizados: TextBox, DateTimePicker, NumericUpDown, Label,
  Button y ErrorProvider.
- Ventanas de mensajes: MessageBox.
- 
Cómo utilizar el sistema
1. Ejecutar el proyecto en Visual Studio.
2. Escribir el nombre del estudiante.
3. Escribir el título del libro.
4. Introducir el código del libro.
5. Seleccionar la fecha del préstamo.
6. Indicar la cantidad de días que durará el préstamo.
7. Presionar el botón Prestar para registrar la operación y mostrar
   la fecha límite.
8. Cuando se devuelva el libro, seleccionar la fecha en el campo
   Devuelto el.
9. Presionar Devolver para calcular los días de retraso y la mora
   correspondiente.
10. Presionar Salir para cerrar el formulario.
Regla para calcular la mora
El sistema cobra RD$25.00 por cada día de retraso.

Fórmula:

Mora = Días de retraso × RD$25.00

Si el libro se devuelve en la fecha límite o antes, la mora es RD$0.00.
Evidencias del funcionamiento
Agrega las tres capturas de pantalla en una carpeta llamada imagenes
dentro del proyecto y utiliza estos nombres para que se muestren en este

## Capturas de pantalla

### Cálculo de inscripción
![Cálculo de inscripción](Imagenes/calculo-inscripcion.png)

### Validación del nombre
![Validación del nombre](Imagenes/validacion-nombre.png)

### Validación del teléfono
![Validación del teléfono](Imagenes/validacion-telefono.png)

Ejemplo de funcionamiento
Con los datos de prueba mostrados en las capturas:

  Dato                  Resultado
  Estudiante            Marta López
Libro                 Lógica
Código                1001
Fecha del préstamo    01/12/2026
Duración              3 días
Fecha límite          04/12/2026
Fecha de devolución   08/12/2026
Días de retraso       4
Mora                  RD$100.00

Validaciones
- El nombre del estudiante no puede quedar vacío.
- El título del libro no puede quedar vacío.
- El código del libro no puede quedar vacío.
- Primero debe registrarse el préstamo antes de procesar la
  devolución.
- La fecha de devolución no puede ser anterior a la fecha del
  préstamo.
