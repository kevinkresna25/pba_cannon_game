using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Cannon : MonoBehaviour
{
    // Kecepatan putar dan jalan bisa diatur di Inspector
    public float RotationSpeed = 30f;
    public float Speed = 5f;
    public GameObject[] cannonBalls; // Array untuk menyimpan 4 jenis bola
    public Transform spawnPoint;
    public TMP_Text textType;
    public TMP_Text textMass;
    private int currentBallIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        // ROTASI (Tombol A/D)
        float horizontal = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * horizontal * RotationSpeed * Time.deltaTime);

        // MAJU MUNDUR (Tombol W/S)
        float vertical = Input.GetAxis("Vertical");
        transform.position += transform.forward * vertical * Speed * Time.deltaTime;

        // GANTI SENJATA (Klik Kanan / Fire2)
        if (Input.GetButtonDown("Fire2"))
        {
            // Ganti ke index berikutnya. Jika sudah di akhir, balik ke 0.
            currentBallIndex++;
            if (currentBallIndex >= cannonBalls.Length)
            {
                currentBallIndex = 0;
            }
            UpdateUI(); // Update teks setelah ganti
        }

        // MENEMBAK (Klik Kiri / Fire1)
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Tembakkan bola sesuai index yang aktif sekarang
        Instantiate(cannonBalls[currentBallIndex], spawnPoint.position, spawnPoint.rotation);
    }

    void UpdateUI()
    {
        // Cek agar tidak error jika lupa pasang UI
        if (cannonBalls.Length > 0)
        {
            float mass = cannonBalls[currentBallIndex].GetComponent<Rigidbody>().mass;

            // Update teks terpisah (pastikan variable sudah di-assign di Inspector nanti)
            if (textType != null)
                textType.text = "Ball Type: " + (currentBallIndex + 1);

            if (textMass != null)
                textMass.text = "Mass: " + mass + " kg";
        }
    }
}
