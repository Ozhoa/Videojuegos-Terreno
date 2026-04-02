using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovimientoCubo : MonoBehaviour
{
    public float velocidad = 5f;

    private Rigidbody rb;
    private Vector3 movimiento;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float movimientoHorizontal = Input.GetAxis("Horizontal");
        float movimientoVertical = Input.GetAxis("Vertical");

        movimiento = new Vector3(movimientoHorizontal, 0f, movimientoVertical);
    }

    void FixedUpdate()
    {
        Vector3 nuevaPosicion = rb.position + movimiento * velocidad * Time.fixedDeltaTime;
        rb.MovePosition(nuevaPosicion);
    }
}
