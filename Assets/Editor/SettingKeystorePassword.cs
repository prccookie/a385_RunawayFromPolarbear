using UnityEngine;
using UnityEditor;
 
[InitializeOnLoad]
public class StartUp {
    #if UNITY_EDITOR
    static StartUp() {
        PlayerSettings.keystorePass = "%G4!KZNmvQKV";
        PlayerSettings.keyaliasPass = "%G4!KZNmvQKV";
    }
    #endif
}