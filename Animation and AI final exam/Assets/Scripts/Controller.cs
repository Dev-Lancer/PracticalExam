using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class Controller : MonoBehaviour
{
    public GameObject target, player;
    private NavMeshAgent agent;
    private Animator animator, zombieAnimator;
    public float RotateSpeed;
    private Camera cam;
    public GameObject sword, axe, bow;
    public int weaponCount = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        cam = Camera.main;
        if (sword != null)
            sword.SetActive(false);
        if (axe != null)
            axe.SetActive(false);
        if (bow != null)
            bow.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            animator.SetBool("Walk", true);
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log(hit.point);
                target.transform.position = hit.point;//point is a position x,y,z  e.g. this.transform.position = hit.point
                
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            animator.SetBool("WalkTrigger", true);
        }
        else
        {
            animator.SetBool("WalkTrigger", false);
        }

        if(weaponCount > 2)
        {
            QuitGame();
        }

        agent.destination = target.transform.position;
        if(transform.position == target.transform.position)
            animator.SetBool("Walk", false);
        //rotateTowardsTarget();

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            animator.SetTrigger("sword");
            sword.SetActive(true);
            axe.SetActive(false);
            bow.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            animator.SetTrigger("axe");
            sword.SetActive(false);
            axe.SetActive(true);
            bow.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            animator.SetTrigger("bow");
            sword.SetActive(false);
            axe.SetActive(false);
            bow.SetActive(true);
        }
    }
    void rotateTowardsTarget()
    {
        float stepSize = Time.deltaTime * RotateSpeed;
        Vector3 targetDir = player.transform.position - transform.position;
        Vector3 newDir = Vector3.RotateTowards(transform.forward, targetDir, stepSize, 0.0f);
        transform.rotation = Quaternion.LookRotation(newDir);


    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("StealthKill"))
        {
            zombieAnimator = other.gameObject.GetComponent<Animator>();
            animator.SetTrigger("StealthKill");
        }
        if (other.CompareTag("PlayerTarget"))
        {
            animator.SetBool("Attack", true);
            animator.SetBool("Walk", false);
        }

        if(other.CompareTag("Sword"))
        {
            weaponCount++;
            Destroy(other.gameObject);
            sword.SetActive(true);
            axe.SetActive(false);
            bow.SetActive(false);
        }
        if(other.CompareTag("Axe"))
        {
            weaponCount++;
            Destroy(other.gameObject);
            sword.SetActive(false);
            axe.SetActive(true);
            bow.SetActive(false);
        }

        if(other.CompareTag("Bow"))
        {
            weaponCount++;
            Destroy(other.gameObject);
            sword.SetActive(false);
            axe.SetActive(false);
            bow.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        animator.SetBool("Attack", false);
        animator.SetBool("Walk", true);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
    }
}
