grammar PochitaScript;

// =========================
// REGLAS SINTÁCTICAS
// =========================

programa
    : POCHITA LLAVE_ABRE listaInstrucciones LLAVE_CIERRA EOF
    ;

listaInstrucciones
    : instruccion*
    ;

instruccion
    : declaracion
    | declaracionConstante
    | asignacion
    | salida
    | entrada
    | condicional
    | cicloMientras
    | cicloPara
    | funcion
    | retorno
    ;

declaracion
    : tipoDato ID ASIGNACION expresion PUNTO_COMA
    ;

tipoDato
    : DENJI
    | MAKIMA
    | NAYUTA
    ;

declaracionConstante
    : DEVIL ID ASIGNACION expresion PUNTO_COMA
    ;

asignacion
    : ID ASIGNACION expresion PUNTO_COMA
    ;

salida
    : AKI expresion PUNTO_COMA
    ;

entrada
    : HIMENO ID PUNTO_COMA
    ;

condicional
    : POWER condicion LLAVE_ABRE listaInstrucciones LLAVE_CIERRA
      (KOBENI LLAVE_ABRE listaInstrucciones LLAVE_CIERRA)?
    ;

cicloMientras
    : BEAM condicion LLAVE_ABRE listaInstrucciones LLAVE_CIERRA
    ;

cicloPara
    : ANGEL asignacionFor PUNTO_COMA condicion PUNTO_COMA asignacionFor
      LLAVE_ABRE listaInstrucciones LLAVE_CIERRA
    ;

asignacionFor
    : ID ASIGNACION expresion
    ;

funcion
    : REZE ID PAREN_ABRE parametros? PAREN_CIERRA
      LLAVE_ABRE listaInstrucciones LLAVE_CIERRA
    ;

parametros
    : ID (COMA ID)*
    ;

retorno
    : QUANXI expresion PUNTO_COMA
    ;

// =========================
// CONDICIONES
// =========================

condicion
    : expresionComparativa (operadorLogico expresionComparativa)*
    ;

expresionComparativa
    : NOT? expresion operadorComparacion expresion
    | NOT? expresion
    ;

operadorComparacion
    : IGUAL
    | DIFERENTE
    | MAYOR_IGUAL
    | MENOR_IGUAL
    | MAYOR
    | MENOR
    ;

operadorLogico
    : AND
    | OR
    ;

// =========================
// EXPRESIONES
// =========================

expresion
    : termino ((SUMA | RESTA | MULTIPLICACION | DIVISION) termino)*
    ;

termino
    : NUMERO
    | CADENA
    | ID
    | POCHISAW
    | KATANA
    | PAREN_ABRE expresion PAREN_CIERRA
    ;

// =========================
// REGLAS LÉXICAS / TOKENS
// =========================

POCHITA : 'pochita' ;
DENJI   : 'denji' ;
MAKIMA  : 'makima' ;
NAYUTA  : 'nayuta' ;
DEVIL   : 'devil' ;
POWER   : 'power' ;
KOBENI  : 'kobeni' ;
AKI     : 'aki' ;
HIMENO  : 'himeno' ;
BEAM    : 'beam' ;
ANGEL   : 'angel' ;
REZE    : 'reze' ;
QUANXI  : 'quanxi' ;

POCHISAW : 'pochisaw' ;
KATANA   : 'katana' ;

// Operadores de dos caracteres primero
IGUAL       : '==' ;
DIFERENTE   : '!=' ;
MAYOR_IGUAL : '>=' ;
MENOR_IGUAL : '<=' ;
AND         : '&&' ;
OR          : '||' ;

// Operadores de un carácter
ASIGNACION      : '=' ;
MAYOR           : '>' ;
MENOR           : '<' ;
SUMA            : '+' ;
RESTA           : '-' ;
MULTIPLICACION  : '*' ;
DIVISION        : '/' ;
NOT             : '!' ;

// Símbolos
LLAVE_ABRE   : '{' ;
LLAVE_CIERRA : '}' ;
PAREN_ABRE   : '(' ;
PAREN_CIERRA : ')' ;
PUNTO_COMA   : ';' ;
COMA         : ',' ;

// Valores
NUMERO
    : [0-9]+ ('.' [0-9]+)?
    ;

CADENA
    : '"' ~["\r\n]* '"'
    ;

ID
    : [a-zA-Z_][a-zA-Z0-9_]*
    ;

// Comentarios y espacios
COMENTARIO
    : 'chainsaw' ~[\r\n]* -> skip
    ;

WS
    : [ \t\r\n]+ -> skip
    ;

// Cualquier carácter no reconocido
ERROR
    : .
    ;