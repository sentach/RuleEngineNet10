# RuleEngineNet10

Motor de reglas en **.NET 10** que:

- Lee reglas desde un JSON.
- Recibe variables de entrada en otro JSON.
- Evalúa condiciones del tipo `Edad > 18 and Edad < 65`.
- Ejecuta acciones `Then` o `Else`.
- Devuelve un JSON final con las variables de entrada más los resultados.

## Estructura esperada de reglas

```json
{
  "reglas": [
    {
      "Nombre": "r1",
      "Condición": "Edad > 18 and Edad < 65",
      "Then": "resultado=apto",
      "Else": "resultado=no apto"
    }
  ]
}
```

## JSON de entrada

```json
{
  "Edad": 19
}
```

## Salida esperada

```json
{
  "Edad": 19,
  "resultado": "apto"
}
```

## Ejecución

```bash
dotnet run -- rules.json input.json
```

## Reglas soportadas

### Condiciones
- Comparadores: `>`, `>=`, `<`, `<=`, `==`, `!=`
- Operadores lógicos: `and`, `or`, `not`
- Paréntesis: `( ... )`
- Variables del JSON de entrada por nombre, por ejemplo `Edad`
- Literales numéricos, booleanos y strings (`"texto"` o `'texto'`)

### Acciones
Formato:

```txt
variable=valor
```

También permite varias asignaciones separadas por `;`:

```txt
resultado=apto; score=10; vigente=true
```

## Notas
- Las reglas se ejecutan en orden.
- El resultado de una regla puede ser usado por reglas posteriores.
- Si una condición referencia una variable que no existe en el JSON de entrada o en el contexto generado hasta ese momento, esa regla se omite y el motor continúa con la siguiente.
- Si en `Then` o `Else` asignas un nombre sin comillas, por ejemplo `resultado=apto`, se guardará como string `"apto"` si no existe una variable con ese nombre en el contexto.
- Si asignas `resultado="apto"`, también se guarda como string.

## Ejemplo extendido

```json
{
  "reglas": [
    {
      "Nombre": "edad_laboral",
      "Condición": "Edad >= 18 and Edad <= 65",
      "Then": "resultado=apto; categoria=adulto",
      "Else": "resultado=no apto"
    },
    {
      "Nombre": "valida_adulto",
      "Condición": "resultado == 'apto' and Edad >= 21",
      "Then": "puede_firmar=true",
      "Else": "puede_firmar=false"
    }
  ]
}
```

## Ejemplo con variable faltante

Reglas:

```json
{
  "reglas": [
    {
      "Nombre": "r1",
      "Condición": "Edad > 18 and Ingresos > 1000",
      "Then": "resultado=apto",
      "Else": "resultado=no apto"
    },
    {
      "Nombre": "r2",
      "Condición": "Edad >= 18",
      "Then": "mayor=true"
    }
  ]
}
```

Entrada:

```json
{
  "Edad": 19
}
```

Salida:

```json
{
  "Edad": 19,
  "mayor": true
}
```

En este caso, `r1` se ignora porque `Ingresos` no existe, y `r2` sí se ejecuta.
