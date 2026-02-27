using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Peces : MonoBehaviour
{
    [Header("Tiempo")]

    public float dayDuration = 1f;
    private float timer;
    private float day;

    [Header("Prefads")]

    public GameObject PecePrefad;
    private List<pecesData> peces = new List<pecesData>();
    private List<GameObject> pecesObject = new List<GameObject>();


    void Start()
    {
        Initialize();
        DrawView();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= dayDuration)
        {
            timer = 0;
            simulate();
            DrawView();
        }
    }

    void Initialize()
    {
        for (int i = 0; i < 30; i++)
        {
            peces.Add(new pecesData());
        }
    }


    void simulate()
    {
        day++;

        int vivos = 0;
        int muertos = 0;

        for (int i = 0; i < peces.Count; i++)
        {
            if (!peces[i].isDead)
            {
                peces[i].age++;

                if (peces[i].age >= 1)
                    peces[i].isAdult = true;

                vivos++;
            }
        }

        int nuevosPez = Mathf.FloorToInt(vivos * 0.10f);

        for (int i = 0; i < nuevosPez; i++)
            peces.Add(new pecesData());

        int pescados = 0;

        for (int i = 0; i < peces.Count && pescados < 2; i++)
        {
            if (!peces[i].isDead)
            {
                peces[i].isDead = true;
                pescados++;

                if (i < pecesObject.Count)
                {
                    SpriteRenderer sr = pecesObject[i].GetComponent<SpriteRenderer>();
                    if (sr != null)
                        sr.color = Color.red;
                }
            }
        }

        muertos = peces.Count - vivos;

        Debug.Log("Día " + day +" | Nacieron: " + nuevosPez +" | Vivos Por dia: " + vivos +" | Muertos: " + muertos +" | Pescados hoy: " + pescados + " | numero de peces Total " + peces.Count);

    }

    void DrawView()
    {
        while (pecesObject.Count < peces.Count)
        {
            Vector2 Pos = new Vector2(

                Random.Range(-8f, 8f),

                Random.Range(-8f, 8f)
                );

            GameObject newPez = Instantiate(PecePrefad, Pos, Quaternion.identity);
            pecesObject.Add(newPez);
        }
        while (pecesObject.Count > peces.Count)
        {
            GameObject last = pecesObject[pecesObject.Count - 1];
            pecesObject.RemoveAt(pecesObject.Count - 1);

            Destroy(last);
        }


    }


    public class pecesData
    {
        public int age = 0;
        public bool isAdult = false;
        public bool isDead = false;
    }
}
