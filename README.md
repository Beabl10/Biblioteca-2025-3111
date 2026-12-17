# Biblioteca-2025-3111
# Préstamos de Biblioteca

**Nombre:** Britney Blanco  
**Matrícula:** 2025-3111  

## Descripción del programa

Aplicación hecha en C# con Windows Forms en un solo formulario (`frmPrestamos`) para registrar el préstamo de un libro en una biblioteca y calcular la mora cuando se entrega tarde. Utilice `DateTimePicker`, `ErrorProvider` y `MessageBox` para validar los datos y mostrar los avisos correspondientes.

## Datos de entrada, proceso y salida

### Datos de entrada
- **Estudiante:** Nombre completo.
- **Código:** Código del libro de exactamente 4 dígitos.
- **Título:** Nombre del libro.
- **Fecha de préstamo:** Fecha en que se presta el libro.
- **Días:** Cantidad de días del préstamo (entero entre 1 y 15).
- **Fecha de devolución :** Fecha en que se devuelve el libro (no anterior a la fecha del préstamo).

### Proceso
1. Al presionar **Prestar**, se validan los campos . Si son válidos, se calcula la fecha límite sumando los días a la fecha del préstamo y se bloquean los datos del préstamo.
2. Al presionar **Devolver**, se verifica que haya un préstamo activo, se valida la fecha de devolución y se pide confirmación.
3. Se calculan los días de retraso y la mora multiplicando los días de retraso por 25.00 pesos.
4. La mora se suma a un acumulador y se desbloquean los campos para registrar un nuevo préstamo.

### Datos de salida
- Fecha límite de entrega.
- Días de retraso.
- Mora a pagar .
- Mora acumulada total.
- Mensajes de error, advertencia, pregunta e información.

## Capturas de pantalla

<img width="1218" height="581" alt="Screenshot (260)" src="https://github.com/user-attachments/assets/ef61e745-ef13-4468-b400-b5044352572a" />



<img width="1168" height="515" alt="Screenshot (261)" src="https://github.com/user-attachments/assets/846ec56a-d2fd-45cd-8f9b-fa538c15a9d0" />

<img width="890" height="564" alt="Screenshot (262)" src="https://github.com/user-attachments/assets/d817380f-df1b-4148-8c12-a86f14f8b101" />

<img width="1145" height="480" alt="Screenshot (263)" src="https://github.com/user-attachments/assets/dd969287-d339-4aaf-b5dc-3c0adc96afa3" />



