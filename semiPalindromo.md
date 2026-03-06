Para explicar este algoritmo completo, imagina que eres un organizador de eventos que tiene una cinta de papel muy larga con letras y debe cortarla en exactamente $k$ pedazos, pero con una condición: cada pedazo debe ser lo más parecido posible a un "semi-palíndromo".
Aquí tienes la explicación paso a paso de cómo funciona la maquinaria completa del código que construimos.

🧩 Parte 1: El "Catálogo de Precios" (Pre-cálculo)
Antes de decidir dónde cortar, el algoritmo analiza todas las combinaciones posibles de pedazos. Es como si el organizador probara cada fragmento de la cinta y anotara en una libreta: "Si corto de la letra 2 a la 10, me cuesta 3 cambios hacerlo semi-palíndromo".
¿Qué hace?: Recorre el string con dos punteros ($i$ y $j$) para definir cada substring posible.
La clave: Guarda estos resultados en una tabla llamada cost[i, j]. Esto evita que, más adelante, tengamos que repetir el mismo cálculo miles de veces.

🎡 Parte 2: El Motor del Semi-palíndromo (GetMinChanges)
Para cada pedazo que analizamos en la Parte 1, debemos encontrar el divisor $d$ que dé menos errores.
Búsqueda de Divisores ($\sqrt{n}$): En lugar de probar todos los números, solo probamos hasta la raíz cuadrada. Si el pedazo mide 12, probamos el 1, 2, 3... y automáticamente obtenemos sus parejas (12, 6, 4).
Los Saltos del Grillo: Para un divisor elegido (ej. $d=3$), dividimos el pedazo en grupos.
Simetría por Grupos: En cada grupo, usamos la técnica de los Dos Punteros. Comparamos la primera letra del grupo con la última, la segunda con la penúltima, etc. Si no coinciden, sumamos +1 al costo de ese divisor.
El Ganador: De todos los divisores posibles, nos quedamos con el que pidió menos cambios.

✂️ Parte 3: La Decisión de los Cortes (Programación Dinámica)
Ya tenemos nuestra libreta con los "precios" de cada pedazo. Ahora debemos decidir dónde poner los $k-1$ cortes para que la suma total de cambios sea la mínima.
Aquí usamos la Programación Dinámica (DP) con una tabla llamada dp[letras, grupos]:
Pensar en reversa: Para saber cuál es la mejor forma de cortar el string completo en $k$ grupos, el algoritmo piensa: "¿Qué pasa si el último grupo empieza en la posición X? Entonces el costo sería: (Lo que me costó resolver lo anterior en $k-1$ grupos) + (El costo del nuevo pedazo desde X hasta el final)".
Probar todas las posiciones: El código prueba poner ese "último corte" en todas las posiciones posibles.
Elegir el mínimo: Se queda con la opción que de la suma más pequeña y la guarda en la tabla dp.

📈 Resumen del Flujo Completo
Entrada: Un string "abcac" y $k=2$.
Preparación: Se calcula cuánto cuesta convertir en semi-palíndromo a "a", "ab", "abc", "bc", "ca", etc.
Estrategia: La DP empieza a probar:
Corte en la posición 1: costo("a") + costo("bcac")
Corte en la posición 2: costo("ab") + costo("cac")
Corte en la posición 3: costo("abc") + costo("ac")
Resultado: La DP descubre que "ab" $\to$ "aa" (1 cambio) y "cac" (0 cambios) es la mejor opción. Total: 1.

