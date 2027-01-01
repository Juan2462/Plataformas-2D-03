#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Añade y conecta de forma idempotente en Player AC.controller los parámetros
/// y estados necesarios para el conjunto completo de movimientos de Sira, sin
/// borrar ni sobrescribir estados, clips ni transiciones existentes.
///
/// Menú: Metroidvania → Configurar Animator de Sira (Player AC)
/// </summary>
public static class ConfigurarAnimatorSira2D
{
    private const string RutaControlador =
        "Assets/Animation/AnimatorControllers/Player/Player AC.controller";

    private sealed class DefinicionParametro
    {
        public readonly string Nombre;
        public readonly AnimatorControllerParameterType Tipo;

        public DefinicionParametro(string nombre, AnimatorControllerParameterType tipo)
        {
            Nombre = nombre;
            Tipo = tipo;
        }
    }

    private sealed class DefinicionEstado
    {
        public readonly string Nombre;
        public readonly Vector3 Posicion;

        public DefinicionEstado(string nombre, float x, float y)
        {
            Nombre = nombre;
            Posicion = new Vector3(x, y, 0f);
        }
    }

    private static readonly DefinicionParametro[] ParametrosRequeridos =
    {
        // Locomoción / movilidad avanzada
        new DefinicionParametro("IsDashing", AnimatorControllerParameterType.Bool),
        new DefinicionParametro("IsGroundPounding", AnimatorControllerParameterType.Bool),
        new DefinicionParametro("GroundPoundLand", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("DoubleJump", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("isClimbing", AnimatorControllerParameterType.Bool),

        // Combate / resonancia (mantiene intacto el bool legado "attack")
        new DefinicionParametro("Attack", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("AttackUp", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("AttackDown", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("CastPulse", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("IsDefending", AnimatorControllerParameterType.Bool),

        // Estados del jugador
        new DefinicionParametro("IsFocusing", AnimatorControllerParameterType.Bool),
        new DefinicionParametro("IsResting", AnimatorControllerParameterType.Bool),
        new DefinicionParametro("Hurt", AnimatorControllerParameterType.Trigger),
        new DefinicionParametro("IsDead", AnimatorControllerParameterType.Bool)
    };

    private static readonly DefinicionEstado[] EstadosRequeridos =
    {
        // Columna central-derecha: estados continuos (Entry -> State -> Exit)
        new DefinicionEstado("Defend", 650f, 430f),
        new DefinicionEstado("Focus", 650f, 500f),
        new DefinicionEstado("LadderClimb", 650f, 570f),
        new DefinicionEstado("Rest", 650f, 640f),

        // Columna derecha: acciones y habilidades (AnyState -> State -> Exit)
        new DefinicionEstado("Dash", 920f, 0f),
        new DefinicionEstado("GroundPound", 920f, 70f),
        new DefinicionEstado("AttackHorizontal", 920f, 150f),
        new DefinicionEstado("AttackUp", 920f, 220f),
        new DefinicionEstado("AttackDown", 920f, 290f),
        new DefinicionEstado("CastPulse", 920f, 360f),
        new DefinicionEstado("DoubleJump", 920f, 430f),

        // Columna extrema derecha: remates y estados críticos
        new DefinicionEstado("GroundPoundLand", 1180f, 70f),
        new DefinicionEstado("Hurt", 1180f, 220f),
        new DefinicionEstado("Death", 1180f, 290f)
    };

    [MenuItem("Metroidvania/Configurar Animator de Sira (Player AC)", priority = 30)]
    public static void Configurar()
    {
        AnimatorController controlador =
            AssetDatabase.LoadAssetAtPath<AnimatorController>(RutaControlador);

        if (controlador == null)
        {
            Debug.LogError("[Animator Sira] No se encontró el controlador en: " + RutaControlador);
            return;
        }

        if (controlador.layers == null || controlador.layers.Length == 0)
        {
            Debug.LogError("[Animator Sira] El controlador no tiene ninguna capa (Base Layer).");
            return;
        }

        Undo.RecordObject(controlador, "Configurar Animator de Sira");

        int parametrosCreados = AsegurarParametros(controlador, out int conflictosParametros);

        AnimatorStateMachine sm = controlador.layers[0].stateMachine;
        Dictionary<string, AnimatorState> estados = AsegurarEstados(sm, out int estadosCreados);

        int transicionesCreadas = 0;

        // 1. Estados continuos por Entry -> State -> Exit (mismo patrón que Player AC)
        transicionesCreadas += ConectarEstadoContinuoEntry(sm, estados["Defend"], "IsDefending");
        transicionesCreadas += ConectarEstadoContinuoEntry(sm, estados["Focus"], "IsFocusing");
        transicionesCreadas += ConectarEstadoContinuoEntry(sm, estados["LadderClimb"], "isClimbing");
        transicionesCreadas += ConectarEstadoContinuoEntry(sm, estados["Rest"], "IsResting");

        // 2. Dash (alta prioridad desde AnyState mientras IsDashing == true)
        transicionesCreadas += AsegurarAnyStateBool(sm, estados["Dash"], "IsDashing", true, exigirVivo: true);
        transicionesCreadas += AsegurarSalidaBool(estados["Dash"], "IsDashing", false);

        // 3. Descarga de presión: caída -> impacto (o cancelación) -> Exit
        AnimatorState estadoGp = estados["GroundPound"];
        AnimatorState estadoGpLand = estados["GroundPoundLand"];
        transicionesCreadas += AsegurarAnyStateBool(sm, estadoGp, "IsGroundPounding", true, exigirVivo: true);
        transicionesCreadas += AsegurarTransicionTrigger(estadoGp, estadoGpLand, "GroundPoundLand");
        transicionesCreadas += AsegurarSalidaBool(estadoGp, "IsGroundPounding", false);
        transicionesCreadas += AsegurarSalidaPorTiempo(estadoGpLand, 0.95f);

        // 4. Acciones por Trigger desde AnyState (solo si Sira no está muerta)
        transicionesCreadas += AsegurarAnyStateTrigger(sm, estados["AttackHorizontal"], "Attack", exigirVivo: true);
        transicionesCreadas += AsegurarSalidaPorTiempo(estados["AttackHorizontal"], 0.95f);

        transicionesCreadas += AsegurarAnyStateTrigger(sm, estados["AttackUp"], "AttackUp", exigirVivo: true);
        transicionesCreadas += AsegurarSalidaPorTiempo(estados["AttackUp"], 0.95f);

        transicionesCreadas += AsegurarAnyStateTrigger(sm, estados["AttackDown"], "AttackDown", exigirVivo: true);
        transicionesCreadas += AsegurarSalidaPorTiempo(estados["AttackDown"], 0.95f);

        transicionesCreadas += AsegurarAnyStateTrigger(sm, estados["CastPulse"], "CastPulse", exigirVivo: true);
        transicionesCreadas += AsegurarSalidaPorTiempo(estados["CastPulse"], 0.95f);

        transicionesCreadas += AsegurarAnyStateTrigger(sm, estados["DoubleJump"], "DoubleJump", exigirVivo: true);
        transicionesCreadas += AsegurarSalidaPorTiempo(estados["DoubleJump"], 0.95f);

        transicionesCreadas += AsegurarAnyStateTrigger(sm, estados["Hurt"], "Hurt", exigirVivo: true);
        transicionesCreadas += AsegurarSalidaPorTiempo(estados["Hurt"], 0.95f);

        // 5. Derrota (prioridad máxima, permanece hasta reaparecer con IsDead = false)
        transicionesCreadas += AsegurarAnyStateBool(sm, estados["Death"], "IsDead", true, exigirVivo: false);
        transicionesCreadas += AsegurarSalidaBool(estados["Death"], "IsDead", false);

        EditorUtility.SetDirty(sm);
        EditorUtility.SetDirty(controlador);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = controlador;

        string resumen =
            $"[Animator Sira] Listo en '{RutaControlador}'. " +
            $"Parámetros nuevos: {parametrosCreados}, " +
            $"estados nuevos: {estadosCreados}, " +
            $"transiciones nuevas: {transicionesCreadas}.";

        if (conflictosParametros > 0)
            Debug.LogWarning(resumen + $" Conflictos de tipo detectados: {conflictosParametros}.");
        else
            Debug.Log(resumen);
    }

    private static int AsegurarParametros(AnimatorController controlador, out int conflictos)
    {
        int creados = 0;
        conflictos = 0;

        foreach (DefinicionParametro req in ParametrosRequeridos)
        {
            AnimatorControllerParameter existente = null;
            foreach (AnimatorControllerParameter p in controlador.parameters)
            {
                if (string.Equals(p.name, req.Nombre, StringComparison.Ordinal))
                {
                    existente = p;
                    break;
                }
            }

            if (existente != null)
            {
                if (existente.type != req.Tipo)
                {
                    conflictos++;
                    Debug.LogWarning(
                        $"[Animator Sira] El parámetro '{req.Nombre}' ya existe con tipo " +
                        $"{existente.type} (se esperaba {req.Tipo}). No se modificó.");
                }
                continue;
            }

            controlador.AddParameter(req.Nombre, req.Tipo);
            creados++;
        }

        return creados;
    }

    private static Dictionary<string, AnimatorState> AsegurarEstados(
        AnimatorStateMachine sm, out int creados)
    {
        creados = 0;
        Dictionary<string, AnimatorState> mapa = new Dictionary<string, AnimatorState>(StringComparer.Ordinal);

        foreach (ChildAnimatorState child in sm.states)
        {
            if (child.state != null && !mapa.ContainsKey(child.state.name))
                mapa.Add(child.state.name, child.state);
        }

        foreach (DefinicionEstado req in EstadosRequeridos)
        {
            if (mapa.ContainsKey(req.Nombre))
                continue;

            AnimatorState nuevo = sm.AddState(req.Nombre, req.Posicion);
            nuevo.writeDefaultValues = true;
            mapa.Add(req.Nombre, nuevo);
            creados++;
        }

        return mapa;
    }

    private static int ConectarEstadoContinuoEntry(
        AnimatorStateMachine sm, AnimatorState estado, string parametroBool)
    {
        int creadas = 0;

        if (!TieneEntryTransition(sm, estado, parametroBool, AnimatorConditionMode.If))
        {
            AnimatorTransition entrada = sm.AddEntryTransition(estado);
            entrada.AddCondition(AnimatorConditionMode.If, 0f, parametroBool);
            creadas++;
        }

        creadas += AsegurarSalidaBool(estado, parametroBool, false);
        return creadas;
    }

    private static int AsegurarAnyStateBool(
        AnimatorStateMachine sm,
        AnimatorState destino,
        string parametroBool,
        bool valorEsperado,
        bool exigirVivo)
    {
        AnimatorConditionMode modo = valorEsperado ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot;
        if (TieneAnyStateTransition(sm, destino, parametroBool, modo))
            return 0;

        AnimatorStateTransition t = sm.AddAnyStateTransition(destino);
        t.hasExitTime = false;
        t.duration = 0f;
        t.hasFixedDuration = true;
        t.canTransitionToSelf = false;
        t.AddCondition(modo, 0f, parametroBool);

        if (exigirVivo)
            t.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsDead");

        return 1;
    }

    private static int AsegurarAnyStateTrigger(
        AnimatorStateMachine sm,
        AnimatorState destino,
        string parametroTrigger,
        bool exigirVivo)
    {
        if (TieneAnyStateTransition(sm, destino, parametroTrigger, AnimatorConditionMode.If))
            return 0;

        AnimatorStateTransition t = sm.AddAnyStateTransition(destino);
        t.hasExitTime = false;
        t.duration = 0f;
        t.hasFixedDuration = true;
        t.canTransitionToSelf = false;
        t.AddCondition(AnimatorConditionMode.If, 0f, parametroTrigger);

        if (exigirVivo)
            t.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsDead");

        return 1;
    }

    private static int AsegurarTransicionTrigger(
        AnimatorState origen,
        AnimatorState destino,
        string parametroTrigger)
    {
        foreach (AnimatorStateTransition t in origen.transitions)
        {
            if (t.destinationState == destino && TieneCondicion(t.conditions, parametroTrigger, AnimatorConditionMode.If))
                return 0;
        }

        AnimatorStateTransition nueva = origen.AddTransition(destino);
        nueva.hasExitTime = false;
        nueva.duration = 0f;
        nueva.hasFixedDuration = true;
        nueva.AddCondition(AnimatorConditionMode.If, 0f, parametroTrigger);
        return 1;
    }

    private static int AsegurarSalidaBool(AnimatorState origen, string parametroBool, bool valorEsperado)
    {
        AnimatorConditionMode modo = valorEsperado ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot;

        foreach (AnimatorStateTransition t in origen.transitions)
        {
            if (t.isExit && TieneCondicion(t.conditions, parametroBool, modo))
                return 0;
        }

        AnimatorStateTransition salida = origen.AddExitTransition();
        salida.hasExitTime = false;
        salida.duration = 0f;
        salida.hasFixedDuration = true;
        salida.AddCondition(modo, 0f, parametroBool);
        return 1;
    }

    private static int AsegurarSalidaPorTiempo(AnimatorState origen, float exitTime)
    {
        foreach (AnimatorStateTransition t in origen.transitions)
        {
            if (t.isExit && t.hasExitTime && (t.conditions == null || t.conditions.Length == 0))
                return 0;
        }

        AnimatorStateTransition salida = origen.AddExitTransition();
        salida.hasExitTime = true;
        salida.exitTime = exitTime;
        salida.duration = 0f;
        salida.hasFixedDuration = true;
        return 1;
    }

    private static bool TieneEntryTransition(
        AnimatorStateMachine sm,
        AnimatorState destino,
        string parametro,
        AnimatorConditionMode modo)
    {
        foreach (AnimatorTransition t in sm.entryTransitions)
        {
            if (t.destinationState == destino && TieneCondicion(t.conditions, parametro, modo))
                return true;
        }
        return false;
    }

    private static bool TieneAnyStateTransition(
        AnimatorStateMachine sm,
        AnimatorState destino,
        string parametro,
        AnimatorConditionMode modo)
    {
        foreach (AnimatorStateTransition t in sm.anyStateTransitions)
        {
            if (t.destinationState == destino && TieneCondicion(t.conditions, parametro, modo))
                return true;
        }
        return false;
    }

    private static bool TieneCondicion(
        AnimatorCondition[] condiciones,
        string parametro,
        AnimatorConditionMode modo)
    {
        if (condiciones == null)
            return false;

        foreach (AnimatorCondition c in condiciones)
        {
            if (c.mode == modo && string.Equals(c.parameter, parametro, StringComparison.Ordinal))
                return true;
        }
        return false;
    }
}
#endif
