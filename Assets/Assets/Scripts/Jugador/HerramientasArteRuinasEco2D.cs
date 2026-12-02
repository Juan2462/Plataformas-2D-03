using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Herramientas de arte para el proyecto (menú <b>Herramientas &gt; Ruinas del Eco</b>).
/// <list type="bullet">
/// <item><b>Paleta de arte</b>: muestra los colores de <see cref="PaletaArteRuinasEco2D"/> y permite copiarlos.</item>
/// <item><b>Preparar jugador de la escena</b>: añade los componentes nuevos (verificador, receptor de daño,
/// espada visual, estela del dash) sin tocar el prefab ni la escena a mano.</item>
/// </list>
/// Todo es reversible: cada acción se registra con Undo.
/// </summary>
public static class HerramientasArteRuinasEco2D
{
    [MenuItem("Herramientas/Ruinas del Eco/Paleta de arte", priority = 10)]
    public static void MostrarPaleta()
    {
        VentanaPaleta.Mostrar();
    }

    [MenuItem("Herramientas/Ruinas del Eco/Preparar jugador de la escena", priority = 20)]
    public static void PrepararJugador()
    {
        Jugador2D jugador = Object.FindFirstObjectByType<Jugador2D>();
        if (jugador == null)
        {
            EditorUtility.DisplayDialog("Ruinas del Eco",
                "No hay ningún Jugador2D en la escena abierta.\nAbre una escena de juego y vuelve a intentarlo.",
                "Entendido");
            return;
        }

        GameObject objeto = jugador.gameObject;
        List<string> anadidos = new List<string>();

        if (objeto.GetComponent<VerificadorJugador2D>() == null)
        {
            Undo.AddComponent<VerificadorJugador2D>(objeto);
            anadidos.Add("VerificadorJugador2D (evita golpes duplicados si conviven los dos sistemas de combate)");
        }

        if (objeto.GetComponent<VidaJugador2D>() != null && objeto.GetComponent<ReceptorDanioJugador2D>() == null)
        {
            Undo.AddComponent<ReceptorDanioJugador2D>(objeto);
            anadidos.Add("ReceptorDanioJugador2D (puente de daño para los enemigos actuales)");
        }

        if (objeto.GetComponent<EspadaVisual2D>() == null)
        {
            Undo.AddComponent<EspadaVisual2D>(objeto);
            anadidos.Add("EspadaVisual2D (golpe visible con barrido)");
        }

        if (objeto.GetComponent<EstelaDash2D>() == null)
        {
            Undo.AddComponent<EstelaDash2D>(objeto);
            anadidos.Add("EstelaDash2D (rastro visual del dash)");
        }

        EditorUtility.SetDirty(objeto);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(objeto.scene);

        string mensaje = anadidos.Count == 0
            ? "El jugador ya tenía todos los componentes nuevos."
            : "Añadidos al jugador:\n\n• " + string.Join("\n• ", anadidos);
        Debug.Log("[Ruinas del Eco] " + mensaje, objeto);
        EditorUtility.DisplayDialog("Ruinas del Eco", mensaje + "\n\nGuarda la escena (Ctrl+S) para conservarlo.", "Vale");
    }

    /// <summary>Ventana de utilidad con la paleta y los valores listos para pegar en el Inspector.</summary>
    private sealed class VentanaPaleta : EditorWindow
    {
        private Vector2 scroll;

        public static void Mostrar()
        {
            VentanaPaleta ventana = GetWindow<VentanaPaleta>(true, "Paleta · Ruinas del Eco");
            ventana.minSize = new Vector2(360f, 420f);
            ventana.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Las Ruinas del Eco · paleta compartida", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Sal, agua, sonido y oficios. Usa estos valores en escenarios, partículas y UI " +
                "para que todas las zonas parezcan del mismo mundo.", MessageType.Info);

            scroll = EditorGUILayout.BeginScrollView(scroll);
            Fila("Sal clara", PaletaArteRuinasEco2D.SalClara);
            Fila("Sal media", PaletaArteRuinasEco2D.SalMedia);
            Fila("Sal sombra", PaletaArteRuinasEco2D.SalSombra);
            Fila("Piedra fría", PaletaArteRuinasEco2D.PiedraFria);
            Fila("Piedra profunda", PaletaArteRuinasEco2D.PiedraProfunda);
            Fila("Agua tranquila", PaletaArteRuinasEco2D.AguaTranquila);
            Fila("Agua profunda", PaletaArteRuinasEco2D.AguaProfunda);
            Fila("Espuma", PaletaArteRuinasEco2D.AguaEspuma);
            Fila("Cerámica", PaletaArteRuinasEco2D.Ceramica);
            Fila("Cerámica quemada", PaletaArteRuinasEco2D.CeramicaQuemada);
            Fila("Cobre", PaletaArteRuinasEco2D.Cobre);
            Fila("Cobre oxidado", PaletaArteRuinasEco2D.CobreOxidado);
            Fila("Madera", PaletaArteRuinasEco2D.Madera);
            Fila("Resonancia", PaletaArteRuinasEco2D.Resonancia);
            Fila("Resonancia profunda", PaletaArteRuinasEco2D.ResonanciaProfunda);
            Fila("Aviso de ataque", PaletaArteRuinasEco2D.AvisoAtaque);
            Fila("Golpe activo", PaletaArteRuinasEco2D.GolpeActivo);
            Fila("Peligro", PaletaArteRuinasEco2D.Peligro);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Color por zona", EditorStyles.boldLabel);
            foreach (KeyValuePair<string, Color> zona in PaletaArteRuinasEco2D.ColorPorZona)
                Fila(zona.Key, zona.Value);

            EditorGUILayout.EndScrollView();
        }

        private static void Fila(string nombre, Color color)
        {
            EditorGUILayout.BeginHorizontal();
            Rect rect = GUILayoutUtility.GetRect(48f, 18f, GUILayout.Width(48f));
            EditorGUI.DrawRect(rect, color);
            EditorGUILayout.LabelField(nombre, GUILayout.Width(150f));
            EditorGUILayout.LabelField($"#{ColorUtility.ToHtmlStringRGB(color)}", GUILayout.Width(80f));
            if (GUILayout.Button("Copiar", GUILayout.Width(60f)))
            {
                EditorGUIUtility.systemCopyBuffer = ColorUtility.ToHtmlStringRGB(color);
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}
