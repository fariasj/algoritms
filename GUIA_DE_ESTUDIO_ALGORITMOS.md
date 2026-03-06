# Guía de Estudio de Algoritmos

Este documento proporciona explicaciones detalladas de los algoritmos implementados en este repositorio, organizados por categoría técnica.

## Tabla de Contenidos

- [Técnicas Fundamentales](#técnicas-fundamentales)
- [Estructuras de Datos](#estructuras-de-datos)
- [Algoritmos de Arrays](#algoritmos-de-arrays)
- [Técnicas de Ventana Deslizante](#técnicas-de-ventana-deslizante)
- [Algoritmos de Dos Punteros](#algoritmos-de-dos-punteros)
- [Algoritmos Greedy](#algoritmos-greedy)
- [Algoritmos de Matrices](#algoritmos-de-matrices)
- [Búsqueda y Recursión](#búsqueda-y-recursión)

---

## Técnicas Fundamentales

### Programación Dinámica

La programación dinámica es una técnica que resuelve problemas complejos dividiéndolos en subproblemas más simples y almacenando los resultados para evitar cálculos redundantes.

**Características clave:**
- **Solapamiento de subproblemas:** Los mismos subproblemas aparecen múltiples veces
- **Subestructura óptima:** La solución óptima puede construirse desde soluciones óptimas de subproblemas
- **Memoización vs Tabulación:** Top-down con cache vs Bottom-up con tabla

**Ejemplo en este repositorio:** `minimumChangesSemiPalindromes` en EStrings.cs

### Búsqueda Binaria

Algoritmo de búsqueda eficiente que funciona en arrays ordenados, reduciendo el espacio de búsqueda a la mitad en cada iteración.

**Fórmula clave:** `mid = left + (right - left) / 2`

**Complejidad:** O(log n) tiempo, O(1) espacio

**Aplicaciones:**
- Búsqueda en array ordenado
- Encontrar primer/última ocurrencia
- Búsqueda en matriz 2D
- Encontrar punto de inflexión

**Ver implementación:** `binarySearch` en ERecursion.cs:285-317

---

## Estructuras de Datos

### Heap (Montículo)

Estructura de datos basada en árbol binario completa que satisface la propiedad de heap.

**Tipos:**
- **Max-Heap:** El padre es mayor que sus hijos
- **Min-Heap:** El padre es menor que sus hijos

**Operaciones:**
- `Insert`: O(log n)
- `Extract-Max/Min`: O(log n)
- `Peek`: O(1)

**Aplicación en MedianFinder:**

El algoritmo de mediana en flujo de datos usa dos heaps:
- **Mitad Pequeña (Max-Heap):** Almacena la mitad inferior
- **Mitad Grande (Min-Heap):** Almacena la mitad superior

**Por qué funciona:**
- La mediana siempre está en la cima de uno o ambos heaps
- Manteniendo los heaps balanceados, podemos acceder a la mediana en O(1)

**Ver implementación:** `MedianFinder` en EStrings.cs:28-95

### Trie (Árbol de Prefijos)

Estructura de datos tipo árbol para almacenar strings, donde cada nodo representa un prefijo común.

**Ventajas:**
- Búsqueda eficiente de prefijos: O(m) donde m es longitud del prefijo
- Compartimiento de prefijos ahorra espacio
- Orden lexicográfico inherente

**Aplicación en longestCommonPrefix:**

El Trie permite encontrar el prefijo común más largo excluyendo cada palabra temporalmente:
1. Construir Trie con todas las palabras
2. Excluir palabra actual (-1)
3. Buscar profundidad máxima con conteo >= k
4. Restaurar palabra (+1)

**Ver implementación:** `longesCommonPrefix` en EStrings.cs:145-240

---

## Algoritmos de Arrays

### Rotación de Array

**Problema:** Mover elementos k posiciones a la derecha.

**Solución eficiente:**
```csharp
 newPosition = (i + k) % n
```

**Ejemplo:** [1,2,3,4,5], k=2
- 1 → (0+2)%5 = 2
- 2 → (1+2)%5 = 3
- 4 → (3+2)%5 = 0

**Ver implementación:** `rotateArray` en EArray.cs:80-103

### Fusión de Arrays Ordenados

**Problema:** Fusionar dos arrays ordenados in-place.

**Estrategia clave:** Trabajar de atrás hacia adelante

**Por qué:** Evita sobrescribir elementos que aún no hemos procesado

**Punteros:**
- p1: último elemento válido de arrayA
- p2: último elemento de arrayB
- p: última posición del array fusionado

**Ver implementación:** `mergeSortedArray` en EArray.cs:168-210

### Running Sum (Suma Acumulativa)

**Problema:** Para cada posición i, calcular suma de elementos desde 0 hasta i.

**Fórmula recursiva:**
```
sumArray[i] = array[i] + sumArray[i-1]
```

**Aplicaciones:**
- Cálculo de promedios móviles
- Verificación de subarrays
- Pre-procesamiento para queries de rango

**Ver implementación:** `runningSumArray` en EArray.cs:122-143

---

## Técnicas de Ventana Deslizante

La técnica de ventana deslizante es ideal para problemas que involucran subarrays o substrings contiguos.

### Patrón General

1. **Expandir:** Mover puntero derecho para incluir elementos
2. **Procesar:** Realizar cálculos con ventana actual
3. **Contraer:** Mover puntero izquierdo si es necesario
4. **Repetir:** hasta procesar todo el array

### Algoritmo de Kadane (Max Subarray)

**Problema:** Encontrar subarray contiguo con suma máxima.

**Decisión clave en cada paso:**
```
currentSum = max(nums[i], currentSum + nums[i])
```

**Intuición:** Si currentSum es negativo, es mejor empezar un nuevo subarray desde el elemento actual.

**Ver implementación:** `maxSubArray` en ESlidingWindow.cs:108-128

### Mínima Ventana que Contiene Caracteres

**Problema:** Encontrar substring más pequeño que contiene todos los caracteres de t.

**Variables clave:**
- `required`: caracteres únicos necesarios
- `formed`: caracteres únicos con frecuencia correcta

**Algoritmo:**
1. Expandir ventana hasta tener todos los caracteres
2. Contraer ventana intentando minimizar
3. Repetir hasta recorrer todo el string

**Ver implementación:** `minWindowSubstring` en ESlidingWindow.cs:152-223

### Búsqueda de Substring Concatenado

**Problema:** Encontrar índices donde aparece una concatenación de todas las palabras.

**Optimización clave:** Probar múltiples ventanas deslizantes

**Por qué:** Las palabras tienen el mismo largo, probamos wordLen ventanas diferentes para cubrir todos los patrones posibles.

**Ver implementación:** `findSubstring` en ESlidingWindow.cs:247-316

---

## Algoritmos de Dos Punteros

### Trapping Rain Water (Atrapar Agua de Lluvia)

**Problema:** Calcular cuánta agua puede atraparse entre barras.

**Fórmula del agua:**
```
agua en posición i = min(paredIzqMax, paredDerMax) - altura[i]
```

**Intuición:**
- El nivel de agua está limitado por la pared MÁS BAJA
- Si la pared izquierda es más baja, procesamos lado izquierdo
- Si la pared derecha es más baja, procesamos lado derecho

**Ver implementación:** `trapWater` en EPointers.cs:37-98

### Two Sum II (Array Ordenado)

**Problema:** Encontrar dos números que suman al objetivo.

**Estrategia:**
- Puntero izquierdo al inicio, derecho al final
- Si suma < objetivo: mover izquierdo++ (aumentar suma)
- Si suma > objetivo: mover derecho-- (disminuir suma)

**Por qué funciona:** El array está ordenado, así que mover punteros afecta la suma previsiblemente.

**Ver implementación:** `twoSumII` en EPointers.cs:224-257

### Remove Duplicates (Permitir máx 2)

**Problema:** Permitir máximo 2 duplicados consecutivos.

**Regla:** Elemento es válido si es diferente a `array[punteroEscritura - 2]`

**Intuición:** Si es diferente al elemento en pos-2, significa que no tenemos más de 2 duplicados.

**Ver implementación:** `removeDuplicates` en EPointers.cs:165-196

---

## Algoritmos Greedy

Los algoritmos greedy toman la decisión óptima local en cada paso con la esperanza de encontrar la solución óptima global.

### Interval Scheduling (Programación de Intervalos)

**Problema:** Minimizar intervalos a remover para no tener superposiciones.

**Estrategia greedy:** Ordenar por tiempo de finalización

**Por qué terminar temprano es óptimo:**
- Deja máximo espacio para intervalos futuros
- Si un intervalo termina más temprano, permite agregar más intervalos después

**Ver implementación:** `eraseOverlapIntervals` en EGreedy.cs:32-72

### Gas Station Circuit

**Problema:** Encontrar estación de inicio para completar circuito circular.

**Condición de imposibilidad:**
```
Si gasTotal < costoTotal → imposible (retornar -1)
```

**Observación clave:** Si el tanque se vacía en estación i, ninguna estación 0...i funciona como punto de inicio.

**Por qué:** Si no podemos llegar de A a B, ninguna estación entre A y B funcionará.

**Ver implementación:** `canCompleteCircuit` en EGreedy.cs:165-195

### Jump Game II

**Problema:** Mínimo número de saltos para llegar al final.

**Estrategia:**
- Mantener alcance máximo actual
- Cuando llegamos al fin del salto actual, debemos saltar
- Elegir el salto que nos lleva más lejos

**Variables:**
- `alcanceMaximo`: posición más lejana alcanzable
- `finDelSaltoActual`: fin del rango del salto actual

**Ver implementación:** `jumpGame2` en EGreedy.cs:222-258

---

## Algoritmos de Matrices

### Rotación de Matriz 90°

**Problema:** Rotar matriz cuadrada 90° en sentido horario in-place.

**Dos pasos:**
1. **Transposición:** Intercambiar matrix[i][j] con matrix[j][i]
2. **Reflexión:** Invertir cada fila horizontalmente

**Por qué funciona:** Transposición + reflexión = rotación de 90°

**Ver implementación:** `rotateMatrix` en EMatrix.cs:29-67

### BFS en Matrices (Num Islands, Enclaves)

**Problema:** Contar islas o enclaves en matriz binaria.

**Técnica:** Usar BFS para "pintar" o "hundir" islas

**Algoritmo:**
1. Recorrer cada célula
2. Si encontramos tierra no visitada:
   - Incrementar contador de islas
   - BFS para marcar toda la isla como visitada
3. Continuar búsqueda

**Arrays de dirección para 4 vecinos:**
```
dr = [-1, 1, 0, 0]  (Arriba, Abajo)
dc = [0, 0, 1, -1]  (Derecha, Izquierda)
```

**Ver implementación:** `numIslands` en EMatrix.cs:266-322

---

## Búsqueda y Recursión

### Búsqueda en Array Rotado

**Problema:** Buscar en array que fue ordenado y luego rotado.

**Estrategia - Búsqueda binaria modificada:**
1. Identificar qué mitad está ordenada
2. Determinar si objetivo está en mitad ordenada
3. Si no, buscar en otra mitad

**Caso especial con duplicados:**
- Si nums[left] == nums[mid] == nums[right]
- No podemos determinar qué mitad está ordenada
- Solución: mover ambos punteros hacia adentro

**Ver implementación:** `searchInRotatedSortArray` en ERecursion.cs:207-259

### Majority Checker (Randomizado)

**Problema:** Verificar si existe elemento mayoría en rango.

**Estrategia randomizada:**
- Seleccionar candidatos aleatorios
- Verificar usando búsqueda binaria en lista de índices
- Con 40 intentos, probabilidad de éxito > 99.9999999%

**Pre-procesamiento:**
- Guardar índices de cada valor en listas ordenadas
- Permite búsqueda binaria eficiente

**CountInRange con BinarySearch:**
- Buscar primer índice >= l
- Buscar último índice <= r
- Diferencia = cantidad de ocurrencias

**Ver implementación:** `MajorityChecker` en ERecursion.cs:30-132

---

## CodeSignal: Formato de Examen y Problemas

### ¿Qué es CodeSignal?

CodeSignal es una plataforma de evaluación técnica utilizada por empresas para realizar pruebas de programación y entrevistas técnicas. A diferencia de LeetCode, CodeSignal se enfoca más en evaluaciones para procesos de selección de personal.

### Tipos de Evaluaciones en CodeSignal

**1. CodeSignal Arcade (Práctica Individual)**
- Problemas organizados por niveles de dificultad
- Entorno de práctica con feedback inmediato
- Problemas clásicos de algoritmos y estructuras de datos

**2. Company Challenges (Evaluaciones para Empresas)**
- Pruebas de 70 minutos típicas
- Problemas adaptados al nivel del candidato
- Múltiples lenguajes de programación disponibles
- Feedback en tiempo real

**3. General Coding Assessment (GCA)**
- 4 tareas de programación
- 70 minutos de duración
- Cubre: arrays, strings, matrices, recursión, programación dinámica
- Se usa para filtrar candidatos en procesos técnicos

### Formato de Problemas en CodeSignal

Los problemas en CodeSignal se expresan típicamente como:

```csharp
// Firma de función esperada
int solution(int[] arr, int target) {
    // Tu código aquí
}
```

**Características comunes:**
- Nombre de función: `solution()` o nombre descriptivo
- Parámetros claros con tipos definidos
- Retorno de valor específico
- Sin entrada/salida por consola (todo por parámetros y return)

### Patrones de Problemas Frecuentes en CodeSignal

| Categoría | Problemas Típicos | Complejidad |
|-----------|------------------|-------------|
| Arrays | Rotación, fusión ordenada, dos sumas | O(n) - O(n log n) |
| Strings | Anagramas, palíndromos, substring | O(n) - O(n²) |
| Matrices | Rotación 90°, BFS islands, spiral | O(n²) |
| Dos Punteros | Trap water, remove duplicates | O(n) |
| Ventana Deslizante | Max subarray, min window | O(n) |
| Greedy | Interval scheduling, jump game | O(n log n) |
| Búsqueda | Binary search, rotated array | O(log n) |

### Consejos para Exámenes de CodeSignal

1. **Lee cuidadosamente la firma de la función**
   - CodeSignal usa firmas específicas que debes respetar
   - No modifiques el nombre de la función o parámetros

2. **Maneja casos edge**
   - Arrays vacíos: `arr.Length == 0`
   - Valores negativos
   - Elementos duplicados

3. **Optimiza para claridad antes que para micro-optimizaciones**
   - Código legible es mejor que código ultra-optimizado
   - La complejidad correcta es más importante que constante pequeña

4. **Usa las estructuras adecuadas**
   - Dictionary para conteo de frecuencias
   - Queue/Stack para BFS/DFS
   - PriorityQueue para heaps
   - List para arrays dinámicos

### Diferencias con Otras Plataformas

| Plataforma | Enfoque | Formato |
|-----------|---------|---------|
| **CodeSignal** | Evaluación laboral | `solution()` function |
| **LeetCode** | Práctica competitiva | `class Solution { method() }` |
| **HackerRank** | Desafíos variados | Input/Output por consola |

---

## Referencias y Recursos Adicionales

### Conceptos Matemáticos

#### Factoriales y Permutaciones

Para contar anagramas únicos, usamos:
```
n! / (f1! * f2! * ... * fk!)
```
donde f1, f2, ..., fk son frecuencias de letras repetidas.

#### Inverso Modular

Para división en aritmética modular:
```
a^(-1) ≡ a^(p-2) (mod p)  [Teorema de Fermat]
```

#### Exponenciación Binaria

Cálculo eficiente de potencias:
```
Si exponente es par: (base^(n/2))^2
Si exponente es impar: base * base^(n-1)
```

**Complejidad:** O(log exponente)

### Patrones de Algoritmos

| Problema | Patrón | Complejidad |
|----------|--------|-------------|
| Subarray con suma máxima | Kadane | O(n) |
| Búsqueda en array ordenado | Búsqueda Binaria | O(log n) |
| Substring con caracteres | Ventana Deslizante | O(n) |
| Intervalos sin superposición | Greedy | O(n log n) |
| Islas en matriz | BFS/DFS | O(rows × cols) |

### Consejos de Estudio

1. **Entiende la intuición antes del código**
   - ¿Por qué funciona este algoritmo?
   - ¿Cuál es el "insight clave"?

2. **Prueba con ejemplos pequeños**
   - Dibuja el estado paso a paso
   - Verifica que entiendes cada operación

3. **Analiza la complejidad**
   - Tiempo: ¿cuántas operaciones?
   - Espacio: ¿cuánta memoria extra?

4. **Identifica el patrón**
   - ¿Dos punteros? ¿Ventana deslizante? ¿DP?
   - Reconocer patrones acelera la resolución

---

## Fuentes y Referencias

### Documentación de Algoritmos

- **Rotación de Arrays**: Explicación del algoritmo de rotación circular usando aritmética modular
- **MedianFinder**: Documentación de PriorityQueue en .NET y algoritmo de mediana en flujo de datos
- **Trap Rain Water**: Algoritmo de dos punteros para cálculo de agua atrapada
- **Kadane's Algorithm**: Explicación del algoritmo para suma máxima de subarray
- **Binary Search Rotated**: Búsqueda binaria modificada para arrays rotados
- **Greedy Interval Scheduling**: Estrategia greedy para programación de intervalos
- **Matrix BFS Islands**: BFS para conteo de islas en matrices binarias
- **Trie Data Structure**: Estructura de árbol de prefijos para strings
- **Group Anagrams**: Algoritmo de agrupación de anagramas usando hashmap
- **Dynamic Programming**: Técnicas de programación dinámica y memoización

### CodeSignal y Plataformas de Evaluación

- **CodeSignal Arcade**: Modo de práctica con problemas organizados por dificultad
- **CodeSignal GCA**: General Coding Assessment para evaluaciones técnicas
- **CodeSignal Company Challenges**: Problemas personalizados para empresas
- **Formato de funciones CodeSignal**: Firma `solution()` con parámetros tipados
- **70-minute tests**: Formato estándar de evaluaciones técnicas

### Recursos Adicionales

- **Complexity Analysis**: Notación Big O y análisis de complejidad temporal/espacial
- **Data Structures**: Dictionary, PriorityQueue, Queue, List en C#
- **Algorithm Patterns**: Catálogo de patrones de algoritmos comunes
- **C# .NET Documentation**: Documentación oficial de Microsoft para .NET 10.0

---

## Créditos

Esta guía está diseñada para complementar el código fuente con explicaciones detalladas en español. Para entender completamente cada algoritmo, se recomienda:

1. Leer la explicación en esta guía
2. Revisar los comentarios en el código fuente
3. Ejecutar el código con diferentes inputs
4. Modificar el código y observar los cambios

**¡Feliz estudio!**
