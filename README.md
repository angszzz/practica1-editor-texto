# Mi Compilador

Compilador de un subconjunto de C hecho en C# con Windows Forms (.NET Framework 4.7.2). Se construye por etapas: cada práctica de la materia Lenguajes y Autómatas I agrega una fase nueva sobre la anterior.

## Prácticas

Cada práctica vive en su propia rama. La práctica más reciente aparece primero.

| Práctica | Rama | Qué agrega |
|---|---|---|
| Traductor | `traductor` | Agrega la opción Traducir, que convierte el código C a pseudocódigo en español y lo guarda en un archivo `.trad`. |
| Proyecto final | `practica11-final` | Integra todas las fases y analiza el código de ejemplo completo. Agrega la lista de variables globales separadas por coma y el análisis de las declaraciones de función. |
| 10. Análisis sintáctico: ciclo `for` | `practica10` | Verificación del ciclo `for` con sus tres partes: inicio, condición e incremento. |
| 9. Análisis sintáctico: ciclos `while` y `do-while` | `practica9` | Verificación de los ciclos `while` y `do-while` y del tipo `bool` en las declaraciones. |
| 8. Análisis sintáctico: selección múltiple `switch` | `practica8` | Verificación de `switch` con sus etiquetas `case` y `default` y las sentencias de cada caso. |
| 7. Análisis sintáctico: condicional `if-else` | `practica7` | Verificación de `if`, `if-else`, `return` y `break` dentro de los bloques. |
| 6. Análisis sintáctico: función principal | `practica6` | Verificación de `main`, su bloque de sentencias, las declaraciones locales y las asignaciones. |
| 5. Análisis sintáctico: declaraciones globales | `practica5` | Verificación de la declaración de variables globales y de arreglos. |
| 4. Análisis sintáctico: `#include` | `practica4` | Verificación de la cabecera del programa y de la directiva de procesador `#include`. |
| 2. Análisis léxico | `practica2` | Lectura del archivo fuente carácter por carácter, reconocimiento de tokens y reporte de errores léxicos. |
| 1. Editor de texto | `main` | Editor tipo Bloc de notas con el menú Archivo. |

---

## Traductor

Rama: `traductor`, basada en `practica11-final`.

Agrega la opción **Compilar > Traducir**. El programa recorre el código y reemplaza las palabras de C por su equivalente en español. Muestra el resultado en la ventana de mensajes y lo guarda en un archivo `.trad` junto al `.c`.

| C | Traducción |
| --- | --- |
| `int` | ENTERO |
| `float`, `double` | DECIMAL |
| `char` | CARACTER |
| `bool` | LOGICO |
| `void` | VACIO |
| `if` / `else` | SI / SINO |
| `while` / `do` | MIENTRAS / HACER |
| `for` | PARA |
| `switch` / `case` / `default` | SEGUN / CASO / OTRO |
| `break` / `return` | ROMPER / RETORNAR |
| `printf` / `scanf` | IMPRIMIR / LEER |
| `main` | PRINCIPAL |
| `#include` / `#define` | INCLUIR / DEFINIR |
| `{` / `}` | INICIO / FIN |

Reglas:

- Los comentarios, las cadenas y los caracteres se copian sin cambios.
- El `;` se quita al final de cada instrucción, pero se conserva dentro de los paréntesis del `for`.
- Las llaves de la inicialización de un arreglo (`= {{1,2},{3,4}}`) se conservan.

Ejemplo:

```c
int main()
{
int edad = 20;
if (edad >= 18)
{
printf("Es mayor de edad");
}
return 0;
}
```

```
ENTERO PRINCIPAL()
INICIO
ENTERO edad = 20
SI (edad >= 18)
INICIO
IMPRIMIR("Es mayor de edad")
FIN
RETORNAR 0
FIN
```

## Proyecto final

Rama de evaluación final. Reúne todas las fases del compilador (análisis léxico y sintáctico) para analizar un programa completo en C con todas las estructuras vistas en el semestre: directivas `#include`, declaraciones globales, arreglos, declaraciones de función, la función `main` y, dentro de ella, condicionales `if-else`, `switch`, y los ciclos `while`, `do-while` y `for`, incluso anidados.

### Qué se agregó sobre la práctica 10

Partiendo de `practica10`, se completaron dos puntos para que el código de ejemplo se analice sin errores:

| Función | Antes | Ahora |
|---|---|---|
| `Dec_VGlobal` | Aceptaba una sola variable global por línea | Acepta varias separadas por coma, como `int a,b,c=5;`, cada una con su valor opcional o como arreglo |
| `Dec_Funcion` | Solo saltaba la línea del prototipo | Analiza la declaración de función: el `(`, cada parámetro (`tipo identificador`) separado por comas, el `)` y el `;` |

### Comportamiento

- El código de ejemplo completo se analiza con **0 errores léxicos y 0 errores sintácticos**.
- Al introducir un error en una estructura (una directiva, una declaración, un parámetro, una condición, una etiqueta `case`, un ciclo), el analizador lo reporta en su línea con el token encontrado y el esperado, y continúa revisando el resto gracias a la recuperación de errores.
- Los comentarios (`//` y `/* */`) se identifican como tokens `comentario` en el archivo `.back`, y cada salto de línea como `LF`, para que los errores se reporten en la línea correcta.

---

## Práctica 10: Estructura cíclica FOR

Continúa el analizador sintáctico. Los bloques de sentencias ahora aceptan el ciclo `for`.

### Qué verifica

`for ( inicio ; condición ; incremento ) { ... }`

| Parte | Estructura | Ejemplos |
|---|---|---|
| Inicio | variable, `=` o `==`, valor | `i=0`, `j==2` |
| Condición | valor, operador relacional, valor | `j<10`, `i>=n`, `i!=0` |
| Incremento | variable seguida de `++` o `--` | `j++`, `i--` |

Los operadores relacionales aceptados son `<`, `>`, `<=`, `>=`, `==` y `!=`. Un valor puede ser un número, un carácter o una variable, con signo `-` opcional. El cuerpo se revisa igual que el bloque de `main`, así que los ciclos `for` se pueden anidar entre sí y con las demás estructuras.

El inicio acepta `==` porque así viene en el ejemplo de la práctica (`for(j==2;...)`); en C compila, aunque lo usual es `=`.

### Cómo funciona

| Función | Qué revisa |
|---|---|
| `Sentencia` | Ahora también reconoce `for` |
| `Sentencia_For` | `(`, las tres partes con sus dos `;`, el `)` y el bloque |
| `Inicio_For` | La parte de inicio |
| `Condicion_For` | La condición |
| `Incremento_For` | El incremento |
| `Valor` | Que el token actual sea un número, carácter o variable |

El analizador léxico escribe cada símbolo por separado, así que operadores como `<=`, `==` y `++` llegan como dos tokens; las funciones del `for` revisan el primero y después el segundo. Si el encabezado tiene un error, el analizador avanza hasta la llave del bloque y lo revisa de todos modos.

### Ejemplo

Para este archivo, al que le falta el `;` después de la condición en la línea 5:

```c
#include <stdio.h>
int main()
{ int i,j;

    for(j==2;j<10 j++)
    {
        for(i==1;i<10;i++)
          {
          }
    }
 return 0;
}
```

La caja de mensajes muestra:

```
Analizando sintaxis...
Línea 5: error de sintaxis 'identificador', se esperaba ;
Errores sintácticos: 1
```

---

## Práctica 9: Estructuras cíclicas WHILE y DO-WHILE

Continúa el analizador sintáctico. Los bloques de sentencias ahora aceptan los ciclos `while` y `do-while`.

### Qué verifica

| Sentencia | Estructura |
|---|---|
| `while` | `while ( condición ) { ... }` |
| `do-while` | `do { ... } while ( condición ) ;` |

La condición es un valor, como `while(condicion)`. El cuerpo de los dos ciclos se revisa igual que el bloque de `main`, así que puede contener cualquier sentencia, incluso otro ciclo. En el `do-while`, el `while` puede ir pegado a la llave de cierre o en la línea siguiente, y la estructura termina con `;`.

También se agregó `bool` como tipo de dato, para aceptar declaraciones como `bool condicion = true;`. El valor `true` se lee como identificador.

### Cómo funciona

| Función | Qué revisa |
|---|---|
| `Sentencia` | Ahora también reconoce `while` y `do` |
| `Sentencia_While` | `while`, la condición entre paréntesis y el bloque |
| `Sentencia_Do` | `do`, el bloque y después `while`, la condición entre paréntesis y el `;` |

Si el encabezado del `while` tiene un error, el analizador avanza hasta la llave del bloque y lo revisa de todos modos. Si el error está en la parte final del `do-while`, salta al final de esa línea.

### Ejemplo

Para este archivo, al que le falta el `;` del `do-while` en la línea 12:

```c
#include <stdio.h>
int main()
{
    bool condicion = true;

    while(condicion)
    {
    }

    do{

    }while(condicion)
 return 0;
}
```

La caja de mensajes muestra:

```
Analizando sintaxis...
Línea 12: error de sintaxis 'salto de línea', se esperaba ;
Errores sintácticos: 1
```

---

## Práctica 8: Estructura de selección múltiple SWITCH

Continúa el analizador sintáctico. Los bloques de sentencias ahora aceptan la estructura `switch`.

### Qué verifica

| Parte | Estructura |
|---|---|
| Encabezado | `switch ( expresión ) {` |
| Caso | `case valor :` seguido de cero o más sentencias |
| Caso por omisión | `default :` seguido de cero o más sentencias |
| Cierre | `}` |

La expresión es un valor, como `switch(opcion)`. El valor de cada `case` puede ser un número o un carácter, como `case 1:` o `case 'a':`. Un caso puede estar vacío y el `break` no es obligatorio, igual que en C.

### Cómo funciona

| Función | Qué revisa |
|---|---|
| `Sentencia` | Ahora también reconoce `switch` |
| `Sentencia_Switch` | La expresión entre paréntesis, la llave de apertura, cada etiqueta `case` o `default` con sus `:` y la llave de cierre |
| `Sentencias_Caso` | Las sentencias de un caso, hasta la siguiente etiqueta o la llave de cierre |

Las sentencias de cada caso se revisan con la misma función `Sentencia`, así que dentro de un caso puede ir cualquier sentencia ya reconocida. Igual que el `if`, si el encabezado del `switch` tiene un error, el analizador avanza hasta su llave para no generar errores falsos.

### Ejemplo

Para este archivo, al que le faltan los `:` del caso `'a'` en la línea 10:

```c
#include <stdio.h>
int main()
{
    int opcion;

    switch(opcion)
    {
        case 1:
               break;
        case 'a'
               break;
        case 2:
               break;
        default:
    }

}
```

La caja de mensajes muestra:

```
Analizando sintaxis...
Línea 10: error de sintaxis 'salto de línea', se esperaba :
Errores sintácticos: 1
```

---

## Práctica 7: Estructura condicional IF-ELSE

Continúa el analizador sintáctico. Además de declaraciones locales y asignaciones, los bloques de sentencias ahora aceptan la estructura condicional y las sentencias `return` y `break`.

### Qué verifica

| Sentencia | Estructura |
|---|---|
| Condicional simple | `if ( condición ) { ... }` |
| Condicional compuesta | `if ( condición ) { ... } else { ... }` |
| `return` | `return ;` o `return valor ;` |
| `break` | `break ;` |

La condición es un valor: un identificador o un número, como `if(altura)`. Los bloques del `if` y del `else` se revisan igual que el bloque de `main`, así que pueden contener cualquier sentencia, incluso otro `if`.

### Cómo funciona

| Función | Qué revisa |
|---|---|
| `Sentencia` | Ahora también reconoce `if`, `return` y `break` |
| `Sentencia_If` | `if`, la condición entre paréntesis, el bloque verdadero y, si hay `else`, el bloque falso |
| `Sentencia_Return` | `return` con valor opcional y `;` |
| `Sentencia_Break` | `break ;` |

Si el encabezado del `if` tiene un error, el analizador avanza hasta la llave del bloque y lo revisa de todos modos, para no generar errores falsos en el resto de la función.

### Ejemplo

Para este archivo, al que le falta el `)` de la condición en la línea 8:

```c
#include <stdio.h>
int main()
{
    float Area,base,altura;
    int b[2][3]={{1,2},{3,4}};
    b[1][1]=5;

    if(altura
        {
          base=155.0;
        }
    else
        {
        }

}
```

La caja de mensajes muestra:

```
Analizando sintaxis...
Línea 8: error de sintaxis 'salto de línea', se esperaba )
Errores sintácticos: 1
```

---

## Práctica 6: Función principal

Continúa el analizador sintáctico. Hasta la práctica 5, el análisis terminaba al encontrar `main`; ahora revisa también la función principal completa.

### Qué verifica

- **Encabezado:** `main` seguido de `(` y `)`.
- **Bloque de sentencias:** que abra con `{` y cierre con `}`.
- **Declaraciones locales:** una o varias variables del mismo tipo separadas por comas, cada una con valor inicial opcional, o un arreglo, como `float Area,base,altura=10.0;`.
- **Asignaciones:** a una variable o a un elemento de un arreglo, como `base=155.0;` o `b[1][1]=5;`.

Los comentarios y las líneas vacías dentro del bloque se ignoran. Después de un error, el analizador salta al final de la sentencia y continúa con la siguiente, para mostrar un solo mensaje por error.

### Cómo funciona

| Función | Qué revisa |
|---|---|
| `F_Main` | `main ( )` y luego el bloque |
| `Bloque_Sentencias` | `{`, cada sentencia hasta `}` |
| `Sentencia` | Si empieza con un tipo es una declaración; si empieza con un nombre, una asignación |
| `Declaracion_Local` | Variables separadas por comas con valor opcional, o un arreglo, hasta `;` |
| `Asignacion` | `nombre [índices] = constante ;` |
| `Saltar_Sentencia` | Recuperación después de un error |
| `Saltar_Vacios` | Ignora saltos de línea y comentarios |

### Ejemplo

Para este archivo, al que le falta el `;` en la línea 6:

```c
#include <stdio.h>
int main()
{
    float Area,base,altura=10.0;
    int b[2][3]={{1,2},{3,4}};
    base=155.0
    b[1][1]=5;

}
```

La caja de mensajes muestra:

```
Analizando sintaxis...
Línea 6: error de sintaxis 'salto de línea', se esperaba ;
Errores sintácticos: 1
```

---

## Práctica 5: Declaración de variables globales y arreglos

Continúa el analizador sintáctico de la práctica 4. Además de las directivas `#include`, ahora revisa la estructura de cada declaración global que aparece antes de `main`.

### Qué verifica

| Declaración | Ejemplo |
|---|---|
| Variable sin valor inicial | `int a;` |
| Variable con valor inicial, incluso negativo | `float b = -3.1415;` |
| Arreglo de una o varias dimensiones | `int A[3][3];` |
| Arreglo con valores iniciales | `int A[3][3] = {{1,2,3},{4,5,6},{7,8,9}};` |

Los valores iniciales pueden ser números enteros, números reales, caracteres o identificadores. Las declaraciones de funciones se aceptan sin revisar; su estructura queda para una práctica posterior.

### Cómo funciona

| Función | Qué revisa |
|---|---|
| `Declaracion` | Si después del tipo viene una variable o una función |
| `Dec_VGlobal` | Lo que sigue al nombre: `;`, `= constante ;` o `[` |
| `Constante` | Que el valor sea una constante válida |
| `D_Arreglos` | Las dimensiones `[n]` y los valores iniciales |
| `Lista_Valores` | Los valores entre llaves; se llama a sí misma para cada fila de una matriz |

### Ejemplo

Para este archivo:

```c
int a
float b = ;
int A[3 = {1};
int B[2] = {1, 2;
int = 5;
int C[2] = {1, , 3};
int main
```

La caja de mensajes muestra:

```
Analizando sintaxis...
Línea 1: error de sintaxis 'salto de línea', se esperaba ;
Línea 2: error de sintaxis ';', se esperaba inicialización global válida
Línea 3: error de sintaxis '=', se esperaba ]
Línea 4: error de sintaxis ';', se esperaba }
Línea 5: error de sintaxis '=', se esperaba declaración global válida
Línea 6: error de sintaxis ',', se esperaba valor constante
Errores sintácticos: 6
```

---

## Práctica 4: Análisis sintáctico de la directiva #include

Segunda fase del compilador. Si el análisis léxico termina sin errores, el analizador sintáctico lee el archivo `.back` token por token y verifica que la cabecera del programa, todo lo que va antes de `main`, tenga una estructura válida.

### Qué verifica

- **Directivas de procesador:** después de `#` debe venir `include`, `define` o `if`.
- **`#include`:** solo acepta `<libreria>` o `"archivo"` entre comillas.
- **Declaraciones globales:** una variable declarada antes de `main` debe terminar en `;`.
- **Función `main`:** el programa debe tenerla.

`#define` e `#if` se aceptan sin revisar su contenido. La estructura de `main` y de las demás funciones queda para las siguientes prácticas.

### Cómo funciona

Cada diagrama de sintaxis se programó como una función (análisis descendente recursivo):

| Función | Diagrama que implementa |
|---|---|
| `A_Sintactico` | Programa en C: cabecera, función `main` y definición de funciones |
| `Cabecera` | Directivas de procesador y declaraciones globales hasta encontrar `main` |
| `Directriz` | Directiva de procesador: `#` seguido de `include`, `define` o `if` |
| `Include` | `#include` con `<libreria>` o cadena |
| `Declaracion` | Declaración global terminada en `;` |
| `ErrorS` | Reporta la línea, el token encontrado y lo que se esperaba |

### Ejemplo

Para este archivo:

```c
#include <stdio.h
#includ<stdlib.h>
#include stdio.h
#include<"x">
int main
```

La caja de mensajes muestra:

```
Analizando...
Errores léxicos: 0

Analizando sintaxis...
Línea 1: error de sintaxis 'salto de línea', se esperaba >
Línea 2: error de sintaxis 'identificador', se esperaba directriz de procesador
Línea 3: error de sintaxis 'libreria', se esperaba inclusión válida
Línea 4: error de sintaxis 'cadena', se esperaba nombre de archivo librería
Errores sintácticos: 4
```

### Ajustes al analizador léxico

- `main` se escribe como token propio en el `.back`, para que el sintáctico sepa dónde termina la cabecera.
- Los saltos de línea dentro de comentarios `/* */` escriben un `LF`, para que el sintáctico reporte los errores en la línea correcta.

---

## Práctica 2: Análisis léxico

Primera fase del compilador. Lee un archivo fuente `.c`, reconoce cada elemento del código y genera un archivo auxiliar `.back` con la lista de tokens. Los caracteres que no pertenecen al lenguaje se reportan como errores léxicos con su número de línea.

### Interfaz

- Menú **Compilar → Analizar**, deshabilitado hasta que se abre, guarda o modifica un archivo.
- Segunda caja de texto en la parte inferior para los mensajes de compilación.
- El título de la ventana muestra la ruta del archivo abierto.

### Cómo funciona

1. **Analizar** guarda el archivo y lo lee carácter por carácter con `StreamReader.Read()`.
2. `Tipo_caracter` clasifica cada carácter por su código ASCII: letra, dígito, símbolo, comilla, diagonal, salto de línea o espacio.
3. Según el tipo, una función especializada lee el elemento completo y escribe su token en el `.back`.
4. Al terminar, la caja de mensajes muestra los errores encontrados y el total.

### Tokens

| Token en el `.back` | Qué reconoce | Ejemplo |
|---|---|---|
| La palabra misma | Palabra reservada de C | `int`, `return` |
| `identificador` | Nombre de variable | `x`, `contador` |
| `funcion` | Nombre seguido de paréntesis | `main(`, `printf(` |
| `libreria` | Nombre con extensión `.h` | `stdio.h` |
| `numero_entero` | Dígitos sin punto | `10` |
| `numero_real` | Dígitos con punto decimal | `3.14` |
| `cadena` | Texto entre comillas dobles | `"hola mundo"` |
| `caracter` | Carácter entre comillas simples | `'a'`, `'\n'` |
| `comentario` | Comentario de línea o de bloque | `// ...`, `/* ... */` |
| El símbolo mismo | Símbolo válido | `;`, `{`, `=` |
| `LF` | Salto de línea | |
| `error` | Carácter que no pertenece a C | `@` |

### Ejemplo

Para este archivo `prueba.c`:

```c
#include <stdio.h>
int main() {
	int x = 10;
	x = x @ 2;
	return 0;
}
```

La caja de mensajes muestra:

```
Analizando...
Error léxico '@', línea 4
Errores léxicos: 1
```

Y `prueba.back` contiene los tokens en orden, uno por línea:

```
#
include
<
libreria
>
LF
int
funcion
(
)
{
LF
...
Fin
```

### Cambios al menú Archivo

- **Abrir** y **Guardar como** filtran solo archivos `.c`.
- **Nuevo** pregunta si se desea guardar antes de limpiar el editor.
- La lógica de guardado se separó en las funciones `guardar()` y `guardarComo()` para reutilizarla en Nuevo y Analizar.

---

## Práctica 1: Editor de texto

Base del proyecto: un editor de texto tipo Bloc de notas.

### Funciones

Menú **Archivo**:

| Opción | Qué hace |
|---|---|
| Nuevo | Limpia el editor y olvida el archivo actual. |
| Abrir | Abre un archivo con `OpenFileDialog` y lo carga con `StreamReader`. |
| Guardar | Sobrescribe el archivo actual. Si es un documento nuevo, actúa como "Guardar como". |
| Guardar como | Elige una ruta con `SaveFileDialog` y escribe con `StreamWriter`. |
| Salir | Cierra la aplicación. |

---

## Cómo abrirlo

1. Clona el repositorio o descárgalo como ZIP.
2. Cámbiate a la rama de la práctica que quieras ver, por ejemplo `git checkout practica2`.
3. Abre `practica1.sln` en Visual Studio. Necesitas la carga de trabajo **Desarrollo de escritorio de .NET**.
4. Presiona **Iniciar** (F5).

## Estructura

```
practica1.sln
practica1/
├── Form1.cs            Lógica del menú Archivo y de los analizadores léxico y sintáctico
├── Form1.Designer.cs   Diseño: menús Archivo y Compilar, caja de código y caja de mensajes
├── Form1.resx
├── Program.cs          Punto de entrada
├── App.config
└── Properties/AssemblyInfo.cs
```
