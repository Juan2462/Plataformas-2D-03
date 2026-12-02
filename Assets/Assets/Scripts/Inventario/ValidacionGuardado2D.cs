using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Resultado de validar un JSON de progreso / inventario.
/// </summary>
public sealed class InformeIntegridadGuardado2D
{
    public bool EsValido { get; set; } = true;
    public bool ChecksumOk { get; set; } = true;
    public bool SobreOk { get; set; } = true;
    public bool EsquemaOk { get; set; } = true;
    public int VersionDatos { get; set; }
    public string Tipo { get; set; }
    public readonly List<string> Errores = new List<string>();
    public readonly List<string> Advertencias = new List<string>();

    public void Error(string mensaje)
    {
        EsValido = false;
        Errores.Add(mensaje);
    }

    public void Advertencia(string mensaje)
    {
        Advertencias.Add(mensaje);
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append(EsValido ? "INTEGRIDAD OK" : "INTEGRIDAD FALLIDA");
        sb.Append(" | tipo=").Append(Tipo ?? "?");
        sb.Append(" | ver=").Append(VersionDatos);
        sb.Append(" | checksum=").Append(ChecksumOk ? "ok" : "MAL");
        sb.AppendLine();
        for (int i = 0; i < Errores.Count; i++)
            sb.Append("  [E] ").AppendLine(Errores[i]);
        for (int i = 0; i < Advertencias.Count; i++)
            sb.Append("  [W] ").AppendLine(Advertencias[i]);
        return sb.ToString();
    }
}

/// <summary>
/// Valida integridad del guardado JSON (sobre, checksum, rangos, ids).
/// </summary>
public static class ValidacionGuardado2D
{
    public const string TipoProgreso = "ProgresoPartida2D";
    private const int VersionMin = 1;
    private const int VersionMax = 2;
    private const int MaxEntradasLista = 512;
    private const int MaxMonedas = 999_999_999;
    private const int MaxCantidadStack = 9999;

    [Serializable]
    private sealed class DatosPartidaValidacion
    {
        public int version = 1;
        public List<string> habilidades;
        public List<string> estaciones;
        public List<string> zonasDescubiertas;
        public List<CeldaValidacion> celdasExploradas;
        public DatosInventarioPersistente2D inventario;
    }

    [Serializable]
    private sealed class CeldaValidacion
    {
        public string idZona;
        public int x;
        public int y;
    }

    /// <summary>
    /// Valida el JSON de progreso (formato sobre v2 o plano v1).
    /// </summary>
    public static InformeIntegridadGuardado2D ValidarProgresoJson(string json)
    {
        var informe = new InformeIntegridadGuardado2D();

        if (string.IsNullOrWhiteSpace(json))
        {
            informe.Error("JSON vacío.");
            return informe;
        }

        // Intento 1: sobre robusto
        if (SerializacionJson2D.IntentarDesdeJson(json, out SerializacionJson2D.SobreJson2D sobre) &&
            sobre != null &&
            !string.IsNullOrEmpty(sobre.payload))
        {
            return ValidarSobreProgreso(sobre, informe);
        }

        // Intento 2: JSON plano legado
        if (SerializacionJson2D.IntentarDesdeJson(json, out DatosPartidaValidacion plano) && plano != null)
        {
            informe.Tipo = TipoProgreso + "_plano";
            informe.VersionDatos = plano.version;
            informe.SobreOk = false;
            informe.Advertencia("Formato plano (v1); conviene migrar a sobre v2.");
            ValidarDatosPartida(plano, informe);
            return informe;
        }

        informe.Error("No se pudo interpretar el JSON como sobre ni como progreso plano.");
        return informe;
    }

    /// <summary>Lee la clave de PlayerPrefs v2 (y v1 si hace falta) y valida.</summary>
    public static InformeIntegridadGuardado2D ValidarProgresoEnPlayerPrefs()
    {
        if (SerializacionJson2D.IntentarLeerPlayerPrefs("LasRuinasDelEco_ProgresoPartida_v2", out string jsonV2))
            return ValidarProgresoJson(jsonV2);

        if (SerializacionJson2D.IntentarLeerPlayerPrefs("LasRuinasDelEco_ProgresoPartida_v1", out string jsonV1))
        {
            var informe = ValidarProgresoJson(jsonV1);
            informe.Advertencia("Solo existe guardado v1 en PlayerPrefs.");
            return informe;
        }

        var vacio = new InformeIntegridadGuardado2D();
        vacio.Advertencia("No hay guardado de progreso en PlayerPrefs.");
        vacio.EsValido = true; // ausencia no es corrupción
        return vacio;
    }

    public static InformeIntegridadGuardado2D ValidarInventario(DatosInventarioPersistente2D inv)
    {
        var informe = new InformeIntegridadGuardado2D { Tipo = "Inventario" };
        ValidarInventarioInterno(inv, informe, prefijo: "inventario");
        return informe;
    }

    private static InformeIntegridadGuardado2D ValidarSobreProgreso(
        SerializacionJson2D.SobreJson2D sobre,
        InformeIntegridadGuardado2D informe)
    {
        informe.Tipo = sobre.tipo;
        informe.VersionDatos = sobre.versionDatos;
        informe.SobreOk = true;

        if (sobre.versionSobre != SerializacionJson2D.VersionSobreActual)
        {
            informe.SobreOk = false;
            informe.Error("versionSobre no soportada: " + sobre.versionSobre);
        }

        if (!string.Equals(sobre.tipo, TipoProgreso, StringComparison.Ordinal))
            informe.Error("tipo de sobre inesperado: '" + sobre.tipo + "'.");

        if (sobre.versionDatos < VersionMin || sobre.versionDatos > VersionMax)
            informe.Error("versionDatos fuera de rango: " + sobre.versionDatos);

        // Checksum
        if (string.IsNullOrEmpty(sobre.checksum))
        {
            informe.ChecksumOk = false;
            informe.Advertencia("Sin checksum.");
        }
        else
        {
            string calc = SerializacionJson2D.CalcularChecksum(sobre.payload ?? string.Empty);
            informe.ChecksumOk = string.Equals(calc, sobre.checksum, StringComparison.Ordinal);
            if (!informe.ChecksumOk)
                informe.Error("Checksum inválido (esperado " + calc + ", guardado " + sobre.checksum + ").");
        }

        if (!SerializacionJson2D.IntentarDesdeJson(sobre.payload, out DatosPartidaValidacion datos) || datos == null)
        {
            informe.EsquemaOk = false;
            informe.Error("Payload no deserializa a DatosPartida.");
            return informe;
        }

        ValidarDatosPartida(datos, informe);
        return informe;
    }

    private static void ValidarDatosPartida(DatosPartidaValidacion datos, InformeIntegridadGuardado2D informe)
    {
        if (datos.version < VersionMin || datos.version > VersionMax)
            informe.Advertencia("Campo version interno: " + datos.version);

        ValidarListaStrings(datos.habilidades, "habilidades", informe, permitirVacios: false);
        ValidarListaStrings(datos.estaciones, "estaciones", informe, permitirVacios: false);
        ValidarListaStrings(datos.zonasDescubiertas, "zonasDescubiertas", informe, permitirVacios: false);

        if (datos.celdasExploradas != null)
        {
            if (datos.celdasExploradas.Count > MaxEntradasLista)
                informe.Error("celdasExploradas excede el máximo (" + MaxEntradasLista + ").");

            for (int i = 0; i < datos.celdasExploradas.Count; i++)
            {
                CeldaValidacion c = datos.celdasExploradas[i];
                if (c == null)
                {
                    informe.Advertencia("celda[" + i + "] null.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(c.idZona))
                    informe.Error("celda[" + i + "] sin idZona.");
                if (Mathf.Abs(c.x) > 100000 || Mathf.Abs(c.y) > 100000)
                    informe.Error("celda[" + i + "] coordenadas fuera de rango.");
            }
        }

        ValidarInventarioInterno(datos.inventario, informe, prefijo: "inventario");
        informe.EsquemaOk = informe.EsquemaOk && informe.Errores.Count == 0;
    }

    private static void ValidarInventarioInterno(
        DatosInventarioPersistente2D inv,
        InformeIntegridadGuardado2D informe,
        string prefijo)
    {
        if (inv == null)
        {
            informe.Advertencia(prefijo + " ausente (partida sin inventario guardado).");
            return;
        }

        if (inv.monedas < 0 || inv.monedas > MaxMonedas)
            informe.Error(prefijo + ".monedas fuera de rango: " + inv.monedas);

        ValidarEntradas(inv.llaves, prefijo + ".llaves", informe);
        ValidarEntradas(inv.armas, prefijo + ".armas", informe);
        ValidarEntradas(inv.objetos, prefijo + ".objetos", informe);
    }

    private static void ValidarEntradas(
        List<EntradaInventarioPersistente2D> lista,
        string nombre,
        InformeIntegridadGuardado2D informe)
    {
        if (lista == null)
        {
            informe.Advertencia(nombre + " es null (se tratará como vacía).");
            return;
        }

        if (lista.Count > MaxEntradasLista)
            informe.Error(nombre + " excede el máximo de entradas.");

        var vistos = new HashSet<string>();
        for (int i = 0; i < lista.Count; i++)
        {
            EntradaInventarioPersistente2D e = lista[i];
            if (e == null)
            {
                informe.Advertencia(nombre + "[" + i + "] null.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(e.id))
                informe.Error(nombre + "[" + i + "] id vacío.");
            else if (!vistos.Add(e.id))
                informe.Advertencia(nombre + " id duplicado: " + e.id);

            if (e.cantidad <= 0 || e.cantidad > MaxCantidadStack)
                informe.Error(nombre + "[" + i + "] cantidad inválida: " + e.cantidad);
        }
    }

    private static void ValidarListaStrings(
        List<string> lista,
        string nombre,
        InformeIntegridadGuardado2D informe,
        bool permitirVacios)
    {
        if (lista == null)
        {
            informe.Advertencia(nombre + " es null.");
            return;
        }

        if (lista.Count > MaxEntradasLista)
            informe.Error(nombre + " demasiado grande.");

        for (int i = 0; i < lista.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(lista[i]) && !permitirVacios)
                informe.Error(nombre + "[" + i + "] vacío.");
        }
    }
}
