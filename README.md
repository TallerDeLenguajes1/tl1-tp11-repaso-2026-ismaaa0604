# Parcial NRO2 

## Completar con sus datos
Apellido y Nombre: Orellana Cesar Lautaro
Carrera: Programador Uniersitario
DNI: 44375118

## Importante Leer antes de comenzar (terminos y condiciones)
El no cumplimiento de estos puntos puede afectar la nota: 

- Prohibido el uso de IA de cualquier tipo o un sistema de mensajería y/o chat. La evaluación debe realizarse sin ayuda automática para valorar su aprendizaje real.
- Apague la placa de red luego de clonar el repositorio.
- No generar interfaces de usuario para el ingreso de datos, utilizar los valore que se dan como parámetro en el parcial. 

- DEBE realizar un commit cada 30 min o menos.
- DEBE entregar el enunciado del parcial al finalizar el mismo
- DEBE Completar los campos del archivo readme.md con sus datos
- DEBE Generar un archivo .gitignore que excluya los archivos inecesarios de la entrega final

- Se valora el uso funciones para la resolución de los problemas presentados.
- Se valora el correcto uso de nombre para las variables y funciones. 
- Puede usar sus apuntes, clases y archivos personales.

## 📝 Cómo deshabilitar copilot u otro asistente en vscode.  
Antes de comenzar el parcial, deben deshabilitar cualquier sistema de asistencia por inteligencia artificial, como GitHub Copilot, CodeWhisperer, etc. 

### ✅ Pasos para deshabilitar GitHub Copilot en VS Code:
Abrir VS Code.
- Ir a la barra superior: View → Command Palette... o presionar Ctrl+Shift+P.
- Escribir: Copilot: Disable y seleccionar Copilot: Disable Copilot.
Alternativamente, también pueden ir a: File → Preferences → Settings Buscar “Copilot” y desactivar todas las opciones que encuentren.

### ✅ Desinstalar la extensión copilot o cualquier extensión de IA:
- Ir a la pestaña de extensiones (icono de los 4 cuadraditos o Ctrl+Shift+X).
- Buscar “GitHub Copilot”.
- Si se encuentra instalada hacer clic en el engranaje ⚙ y seleccionar Uninstall.

### ⚠️ Importante
Durante la clase se podrán hacer verificaciones al azar. Si se detecta el uso de herramientas de IA, se considerará falta grave con anulación del examen.

## Instrucciones para comenzar el parcial
- Cree una nueva apliación de consola: > dotnet new console 
- Crear la clase carga para leer el archivo Json:

``` c#
public class Carga
{
    public int Id { get; set; }
    public double Peso { get; set; }
    public int Valor { get; set; }
    public int Distancia { get; set; }
    public string Descripcion { get; set; }
}
```


