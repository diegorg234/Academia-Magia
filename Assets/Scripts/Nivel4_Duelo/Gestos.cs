using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using HandForge.HandTracking;
using Mediapipe.Tasks.Vision.GestureRecognizer;

public class Gestos : MonoBehaviour
{
    public HandTrackingManager tracker;
    public Animator animatorMago;
    public Animator animatorEsqueleto;
    public float confianzaMinima = 0.7f;

    public string gestoActual = "Ninguno";

    private FieldInfo campo;

    void Start()
    {
        campo = typeof(MediaPipeHandProvider).GetField(
            "_result", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    void Update()
    {
        // 1. Detectar el gesto (primero probamos teclado, si no, la cámara)
        if (!ComprobarTeclado())
        {
            ComprobarCamara();
        }
    }

    bool ComprobarTeclado()
    {
        if (Keyboard.current == null)
            return false;

        if (Keyboard.current.digit1Key.isPressed)
        {
            gestoActual = "ManoAbierta";
            return true;
        }
        if (Keyboard.current.digit2Key.isPressed)
        {
            gestoActual = "PunoCerrado";
            return true;
        }
        if (Keyboard.current.digit3Key.isPressed)
        {
            gestoActual = "PulgarArriba";
            return true;
        }

        return false;
    }

    void ComprobarCamara()
    {
        gestoActual = "Ninguno";

        var detector = tracker.Subsystem.Provider as MediaPipeHandProvider;
        if (detector == null || campo == null)
            return;

        var resultado = (GestureRecognizerResult)campo.GetValue(detector);

        if (resultado.gestures == null)
            return;

        foreach (var mano in resultado.gestures)
        {
            if (mano.categories == null)
                continue;

            foreach (var categoria in mano.categories)
            {
                if (categoria.score < confianzaMinima)
                    continue;

                if (categoria.categoryName == "Open_Palm")
                {
                    gestoActual = "ManoAbierta";
                    return;
                }
                else if (categoria.categoryName == "Closed_Fist")
                {
                    gestoActual = "PunoCerrado";
                    return;
                }
                else if (categoria.categoryName == "Thumb_Up")
                {
                    gestoActual = "PulgarArriba";
                    return;
                }
            }
        }
    }
}