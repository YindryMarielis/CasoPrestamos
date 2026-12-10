# Caso 3 - Préstamos de Biblioteca

**Nombre:** Yindri Marielis **Matrícula:** 2024-1103

## Descripción

Aplicación Windows Forms C#,  que registra el préstamo de un libro y calcula la mora (RD$25 por día de retraso) al devolverlo.

## Datos de entrada

Estudiante, código (4 dígitos), título, fecha del préstamo, días (1-15) y fecha de devolución.

## Proceso

* Prestar: valida con ErrorProvider, calcula fecha límite = préstamo + días y bloquea los campos.
* Devolver: calcula días de retraso y mora, la suma al acumulador y desbloquea los campos.
* Salir: confirmación Sí/No.

## Salida

Fecha límite, días de retraso, mora a pagar y mora acumulada.

## Caso de prueba

Préstamo 01/12/2026, 3 días (límite 04/12/2026), devolución 08/12/2026: 4 días de retraso, RD$100.00.

## Capturas



### 1. Registro del préstamo
![Captura 1](capturas/prestamo.png)

### 2. Confirmación y fecha límite
![Captura 2](capturas/prestamo2.png)

### 3. Cálculo de devolución y mora
![Captura 3](capturas/prestamo3.png)

### 4. Resultado final
![Captura 4](capturas/prestamo4.png)




\### 4. Resultado final

!\[Captura 4](capturas/prestamo4.png)



