using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallGenerator : MonoBehaviour
{
    [Tooltip("Supply your brick prefabs here. Bricks should be 2 x 1 x 1 m3.")]
    public GameObject[] Bricks;
    [Tooltip("Wall length (m). Must be an even integer.")]
    public int Length = 10;
    [Tooltip("How many bricks to stack. Stacking too high will result in an unstable wall.")]
    public int WallHeight = 10;
    [Tooltip("If false, walls will be generated immediately.")]
    public bool Animated = false;

    // Start is called before the first frame update
    void Start()
    {
        if (Animated)
            StartCoroutine("BuildWall");
        else
            BuildWallInstantly();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire3"))
        {
            // Hapus dulu semua wall
            var bricks = GameObject.FindGameObjectsWithTag("Brick");
            foreach (var brick in bricks)
            {
                Destroy(brick);
            }
            // Generate ulang
            Start();
        }
    }

    private void BuildWallInstantly()
    {
        // Generate sisi depan, dengan titik pusat adalah transform ini
        Vector3 center = transform.position;
        Vector3 brickSize = Bricks[0].GetComponent<MeshRenderer>().bounds.size;
        // Asumsi sisi depan/belakang berada di sumbu Z
        int variant = 0, baris, kolom;
        float kiri, bawah, depan;
        // Bangun per baris
        for (baris = 0; baris < WallHeight; baris++)
        {
            kiri = center.x - Length / 2f;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            // Sisi depan
            float offset;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                offset = baris % 2 == 0 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri + kolom * brickSize.x + offset,
                    bawah,
                    center.z + Length / 2f * brickSize.z + brickSize.z / 2f
                ), Quaternion.identity);
            }

            // Sisi kiri
            kiri = center.x + Length / 2f - brickSize.z / 2f;
            depan = center.z + Length / 2f * brickSize.z;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                offset = baris % 2 == 0 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri,
                    bawah,
                    depan - (kolom * brickSize.x + offset)
                ), Quaternion.Euler(0, 90, 0));
            }

            // Sisi belakang
            kiri = center.x + Length / 2f;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                offset = baris % 2 == 1 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri - (kolom + 1) * brickSize.x + offset,
                    bawah,
                    center.z - Length / 2f * brickSize.z + brickSize.z / 2f
                ), Quaternion.identity);
            }

            // Sisi kanan
            kiri = center.x - Length / 2f - brickSize.z / 2f;
            depan = center.z - Length / 2f * brickSize.z;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                offset = baris % 2 == 1 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri,
                    bawah,
                    depan + (kolom + 1) * brickSize.x - offset
                ), Quaternion.Euler(0, 90, 0));
            }
        }
    }

    IEnumerator BuildWall()
    {
        // Generate sisi depan, dengan titik pusat adalah transform ini
        Vector3 center = transform.position;
        Vector3 brickSize = Bricks[0].GetComponent<MeshRenderer>().bounds.size;
        // Asumsi sisi depan/belakang berada di sumbu Z
        int variant = 0, baris, kolom;
        float kiri, bawah, depan, offset = 0;
        // Bangun per baris
        for (baris = 0; baris < WallHeight; baris++)
        {
            kiri = center.x - Length / 2f;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            // Sisi depan
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                yield return null;
                offset = baris % 2 == 0 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri + kolom * brickSize.x + offset,
                    bawah,
                    center.z + Length / 2f * brickSize.z + brickSize.z / 2f
                    ), Quaternion.identity);
            }
            // Sisi kiri
            kiri = center.x + Length / 2f - brickSize.z / 2f;
            depan = center.z + Length / 2f * brickSize.z;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                yield return null;
                offset = baris % 2 == 0 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri,
                    bawah,
                    depan - (kolom * brickSize.x + offset)
                ), Quaternion.Euler(0, 90, 0));
            }
            // Sisi belakang
            kiri = center.x + Length / 2f;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                yield return null;
                offset = baris % 2 == 1 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri - (kolom + 1) * brickSize.x + offset,
                    bawah,
                    center.z - Length / 2f * brickSize.z + brickSize.z / 2f
                ), Quaternion.identity);
            }
            // Sisi kanan
            kiri = center.x - Length / 2f - brickSize.z / 2f;
            depan = center.z - Length / 2f * brickSize.z;
            bawah = center.y + baris * brickSize.y + brickSize.y / 2f;
            for (kolom = 0; kolom < Length / brickSize.x; kolom++)
            {
                yield return null;
                offset = baris % 2 == 1 ? 0f : brickSize.x / 2f;
                Instantiate(Bricks[variant++ % 2], new Vector3(
                    kiri,
                    bawah,
                    depan + (kolom + 1) * brickSize.x - offset
                ), Quaternion.Euler(0, 90, 0));
            }
        }
    }
}
