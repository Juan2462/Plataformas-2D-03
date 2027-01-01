# Strategy de uso de objetos

## Archivos
- IUsoObjeto2D.cs — interfaz
- UsoCuracion2D.cs — curar vida
- UsoResonancia2D.cs — ganar resonancia
- UsoMensaje2D.cs — mostrar descripción
- UsoDesbloquearHabilidad2D.cs — desbloquear dash/descarga/etc.
- RegistroUsosObjeto2D.cs — resolución id → strategy
- ServicioUsoObjetos2D.cs — MonoBehaviour en Sira

## Instalación
1. Copia la carpeta Uso/ a Assets/Scripts/Inventario/Uso/
2. Actualiza InventarioJugador2D.cs (IntentarUsarObjeto delega en el servicio)
3. En Sira: Add Component → Servicio Uso Objetos 2D
4. Asigna CatalogoObjetos2D si no lo toma del inventario

## Uso
```csharp
inventario.IntentarUsarObjeto("pocion_eco");
```

## Registrar strategies extra (Awake del servicio o tu bootstrap)
```csharp
var reg = ServicioUsoObjetos2D.Instancia.Registro;
reg.Registrar("mapa_zona", new UsoMensaje2D());
reg.RegistrarResonancia("fragmento_eco", 30);
reg.Registrar("relicario_dash",
    new UsoDesbloquearHabilidad2D(HabilidadExploracion2D.Dash));
```

## Resolución automática
1. Id registrado en el Registro
2. Si CuracionAlUsar > 0 → UsoCuracion2D
3. Fallback mensaje (si está activado en el servicio)
EOF
