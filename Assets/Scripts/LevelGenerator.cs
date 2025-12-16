using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject platformPrefab;

    [Header("Configuración del Nivel")]
    public int numberOfPlatforms = 20;
    public float minYSpacing = 1.5f;
    public float maxYSpacing = 3f;

    // *** CAMBIO CLAVE: AUMENTAR ESTOS VALORES PARA MAYOR DISTANCIA ***
    // (Sugiero probar 5.0f o 7.0f, depende de la escala de tu pelota y plataformas)
    public float minXZ = -5f; // Aumentado (antes era -3f)
    public float maxXZ = 5f;  // Aumentado (antes era 3f)

    public float finalPlatformOffset = 4f;

    private Vector3 currentPlatformPosition;

    void Start()
    {
        currentPlatformPosition = Vector3.zero;
        GenerateLevel();
    }

    void GenerateLevel()
    {
        // ... (Generación de la plataforma inicial)
        GameObject startPlatform = Instantiate(platformPrefab, currentPlatformPosition, Quaternion.identity, this.transform);
        startPlatform.tag = "StartPlatform";

        // --- Cuerpo del Nivel ---
        for (int i = 1; i < numberOfPlatforms; i++)
        {
            float yOffset = Random.Range(minYSpacing, maxYSpacing);

            // La posición horizontal (X y Z) ahora se elige en el rango más amplio
            float xPos = Random.Range(minXZ, maxXZ);
            float zPos = Random.Range(minXZ, maxXZ);

            currentPlatformPosition.y += yOffset;
            currentPlatformPosition.x = xPos;
            currentPlatformPosition.z = zPos;

            Instantiate(platformPrefab, currentPlatformPosition, Quaternion.identity, transform);
        }

       
    }

    // ... (El resto de GenerateFinalPlatform)
}

