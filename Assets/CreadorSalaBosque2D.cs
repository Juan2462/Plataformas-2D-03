#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class CreadorSalaBosque2D
{
    [MenuItem("Bosque de Ceniza/Crear Estructura de Sala Base")]
    public static void CrearEstructuraSalaBase()
    {
        GameObject raizSala = new GameObject("Sala_BosqueDeCeniza");
        Undo.RegisterCreatedObjectUndo(raizSala, "Crear Estructura de Sala");

        // 1. Grid principal (1 unidad = 16 px a 16 PPU)
        GameObject gridObj = new GameObject("Grid_Escenario");
        gridObj.transform.SetParent(raizSala.transform, false);
        Grid grid = gridObj.AddComponent<Grid>();
        grid.cellSize = new Vector3(1f, 1f, 0f);

        // Capas visuales sin colisión
        CrearTilemapVisual(gridObj.transform, "Tilemap_FondoLejano", "FondoLejano", -20);
        CrearTilemapVisual(gridObj.transform, "Tilemap_FondoMedio", "FondoMedio", -10);

        // Capas jugables con colisión compuesta estática
        CrearTilemapColision(gridObj.transform, "Tilemap_SueloSolido", "Jugable", 0, "Ground");
        CrearTilemapColision(gridObj.transform, "Tilemap_Paredes", "Jugable", 1, "Ground");

        // Plataforma unidireccional opcional
        GameObject platObj = CrearTilemapColision(gridObj.transform, "Tilemap_PlataformasUnidireccionales", "Jugable", 2, "Ground");
        CompositeCollider2D compPlat = platObj.GetComponent<CompositeCollider2D>();
        if (compPlat != null)
            compPlat.usedByEffector = true;
        PlatformEffector2D effector = platObj.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.surfaceArc = 160f;

        // Primer plano decorativo
        CrearTilemapVisual(gridObj.transform, "Tilemap_PrimerPlano", "PrimerPlano", 20);

        // 2. Contenedores de elementos de gameplay
        GameObject elementos = new GameObject("Escena_Elementos");
        elementos.transform.SetParent(raizSala.transform, false);

        CrearContenedor(elementos.transform, "PuntosSpawn");
        CrearContenedor(elementos.transform, "Santuarios_Interactuables");
        CrearContenedor(elementos.transform, "Recolectables");
        CrearContenedor(elementos.transform, "Enemigos");
        CrearContenedor(elementos.transform, "Obstaculos_Pogo_Sellos");
        CrearContenedor(elementos.transform, "Transiciones");

        // Punto de aparición por defecto
        GameObject spawnDefault = new GameObject("Spawn_EntradaDefault");
        spawnDefault.transform.SetParent(elementos.transform.Find("PuntosSpawn"), false);

        Selection.activeGameObject = raizSala;
        Debug.Log("Estructura de sala de Bosque de Ceniza creada. Asigna las Sorting Layers si aún no existen en Tags & Layers.");
    }

    private static GameObject CrearTilemapVisual(Transform padre, string nombre, string sortingLayer, int orderInLayer)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.AddComponent<Tilemap>();
        TilemapRenderer renderer = go.AddComponent<TilemapRenderer>();
        renderer.sortingLayerName = sortingLayer;
        renderer.sortingOrder = orderInLayer;
        return go;
    }

    private static GameObject CrearTilemapColision(Transform padre, string nombre, string sortingLayer, int orderInLayer, string nombreCapa)
    {
        GameObject go = CrearTilemapVisual(padre, nombre, sortingLayer, orderInLayer);

        int layer = LayerMask.NameToLayer(nombreCapa);
        if (layer >= 0)
            go.layer = layer;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        TilemapCollider2D tileCol = go.AddComponent<TilemapCollider2D>();
        tileCol.compositeOperation = Collider2D.CompositeOperation.Merge;

        go.AddComponent<CompositeCollider2D>();
        return go;
    }

    private static void CrearContenedor(Transform padre, string nombre)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
    }
}
#endif
