# Controles Avanzados -- Inscripción en FitZona

## Datos del estudiante

-   **Nombre:** María Pilar Vessania Silvence Yedi
-   **Matrícula:** 2025-3481
-   **Asignatura:** Programación Básica
-   **Docente:** Gamalier Reyes del Carmen

## Descripción del proyecto

Este proyecto consiste en una aplicación de Windows Forms desarrollada
en C# para registrar clientes en el gimnasio FitZona.

El programa permite introducir los datos del cliente, seleccionar un
plan, agregar servicios adicionales y elegir un método de pago. También
realiza los cálculos correspondientes para mostrar el monto total que
debe pagar el cliente.

## Datos que se solicitan

-   Nombre del cliente.
-   Número de teléfono.
-   Edad.
-   Plan de inscripción.
-   Servicios adicionales.
-   Método de pago.

## Planes disponibles

  Plan            Precio
  ---------- -----------
  Básico       RD\$1,200
  Estándar     RD\$1,800
  Premium      RD\$2,500

## Servicios adicionales

  Servicio                   Precio
  --------------------- -----------
  Entrenador personal     RD\$1,000
  Casillero                 RD\$300
  Clases de spinning        RD\$500

## Métodos de pago

-   **Efectivo:** aplica un descuento del 5%.
-   **Tarjeta:** aplica un recargo del 3%.
-   **Transferencia:** no aplica descuento ni recargo.

## Funcionamiento del programa

1.  Se introducen los datos personales del cliente.
2.  Se selecciona uno de los planes disponibles.
3.  Se habilitan los servicios adicionales.
4.  Se selecciona el método de pago.
5.  Se presiona el botón Calcular para obtener el subtotal, descuento,
    recargo y total.
6.  El botón Limpiar permite borrar los datos introducidos.
7.  El botón Salir permite cerrar la aplicación después de confirmar.

## Proceso de cálculo

El programa suma el precio del plan y los servicios seleccionados para
obtener el subtotal.

Luego aplica el descuento o recargo correspondiente al método de pago
elegido.

**Total = Subtotal - Descuento + Recargo**

## Validaciones

-   El nombre y el teléfono no pueden quedar vacíos.
-   Se debe seleccionar un plan.
-   Se debe seleccionar un método de pago.
-   La edad permitida está entre 14 y 80 años.
-   Los servicios adicionales permanecen deshabilitados hasta
    seleccionar un plan.

## Tecnologías utilizadas

-   C#
-   Windows Forms
-   Visual Studio
-   Git y GitHub

## Capturas de pantalla

### 1. Cálculo de inscripción

### 2. Validación del nombre del cliente

### 3. Validación del teléfono

## Conclusión

Con esta actividad pude practicar el uso de paneles, GroupBox y
controles en Windows Forms. También aprendí a trabajar con eventos,
realizar operaciones matemáticas y validar los datos introducidos por el
usuario.
