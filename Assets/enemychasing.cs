using UnityEngine;
using UnityEngine.AI;

public class enemychasing : MonoBehaviour
{
    [SerializeField] Transform target;   // Objek yang akan dikejar
    NavMeshAgent agent;                  // Komponen NavMeshAgent

    // Start dipanggil sekali saat awal
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;    // Nonaktifkan rotasi otomatis
        agent.updateUpAxis = false;      // Nonaktifkan update sumbu vertikal
    }

    // Update dipanggil setiap frame
    void Update()
    {
        agent.SetDestination(target.position); // Tentukan posisi target sebagai tujuan
    }
}