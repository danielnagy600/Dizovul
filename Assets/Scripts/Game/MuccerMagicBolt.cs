using UnityEngine;

// Muccer varázslövedéke: egy világító gömb, amely egyenesen repül arra, ahol Dizovul a kilövéskor volt.
// Ha Dizovul közelébe ér, sebez; ha falnak ütközik vagy lejár az ideje, eltűnik. Oldalra lépéssel kikerülhető.
public class MuccerMagicBolt : MonoBehaviour
{
    public float speed = 9f;
    public int damage = 1;
    public float hitRadius = 0.9f;
    public float lifetime = 3f;

    Vector3 direction;
    DizovulMovement target;
    float dieAt;
    Material material;   // a lövedék saját anyagpéldánya: megsemmisüléskor fel kell szabadítani

    public static MuccerMagicBolt Spawn(Vector3 origin, Vector3 aimPoint, float speed, int damage, Color color, DizovulMovement target)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "MuccerMagicBolt";
        go.transform.position = origin;
        go.transform.localScale = Vector3.one * 0.6f;
        Destroy(go.GetComponent<Collider>()); // a találatot távolság alapján számolja

        Renderer r = go.GetComponent<Renderer>();
        Material m = r.material;
        m.color = color;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 4f);
        }
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Light light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = 5f;
        light.intensity = 3f;

        MuccerMagicBolt bolt = go.AddComponent<MuccerMagicBolt>();
        bolt.speed = speed;
        bolt.damage = damage;
        bolt.target = target;
        bolt.direction = (aimPoint - origin).normalized;
        bolt.dieAt = Time.time + bolt.lifetime;
        bolt.material = m;
        return bolt;
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
    }

    void Update()
    {
        if (Time.time >= dieAt) { Destroy(gameObject); return; }

        Vector3 step = direction * speed * Time.deltaTime;
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, step.magnitude, ~0, QueryTriggerInteraction.Ignore)
            && (target == null || !hit.transform.IsChildOf(target.transform))
            && hit.transform.GetComponentInParent<MuccerAI>() == null)
        {
            Destroy(gameObject); // falba / talajba csapódott
            return;
        }
        transform.position += step;

        if (target != null && !target.IsDead)
        {
            Vector3 body = target.transform.position + Vector3.up * 1.0f;
            if ((body - transform.position).sqrMagnitude <= hitRadius * hitRadius)
            {
                target.LifeHandler = -damage;
                Destroy(gameObject);
            }
        }
    }
}
