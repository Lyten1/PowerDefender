using UnityEngine;

public class TowerPlacement : MonoBehaviour
{
    // [SerializeField] private LayerMask PlacementCheckMask;
    // [SerializeField] private LayerMask PlacementCollideMask;
    [SerializeField] private Camera PlayerCamera;
    private GameObject CurrentPlacingTower;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (CurrentPlacingTower != null)
        {
            // Тимчасово вимикаємо колайдер
            CurrentPlacingTower.GetComponent<Collider>().enabled = false;

            Ray camray = PlayerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(camray, out hitInfo, 100f))
            {
                CurrentPlacingTower.transform.position = hitInfo.point;
            }

            if (Input.GetMouseButtonDown(1))
            {
                Destroy(CurrentPlacingTower);
                CurrentPlacingTower = null;
                return;
            }

            CurrentPlacingTower.GetComponent<Collider>().enabled = true;
            if (Input.GetMouseButtonDown(0) && hitInfo.collider.gameObject != null)
            {
                if (hitInfo.collider.gameObject.CompareTag("CanPlace") && !hitInfo.collider.gameObject.CompareTag("CantPlace")
                    && GameLoopManager.getMoney() >= CurrentPlacingTower.GetComponent<TowerBehaviour>().Cost)
                {
                    GameLoopManager.TowersInGame.Add(CurrentPlacingTower.GetComponent<TowerBehaviour>());
                    GameLoopManager.MoneyTransact(-CurrentPlacingTower.GetComponent<TowerBehaviour>().Cost);

                    Vector3 surfaceCenter = hitInfo.collider.bounds.center;
                    CurrentPlacingTower.transform.position = new Vector3(surfaceCenter.x, CurrentPlacingTower.transform.position.y, surfaceCenter.z);


                    CurrentPlacingTower.GetComponent<Collider>().enabled = true;
                    CurrentPlacingTower = null;
                }
            }

        }
    }


    public void SetTowerToPlace(GameObject Tower)
    {
        CurrentPlacingTower = Instantiate(Tower, Vector3.zero, Quaternion.identity);


    }
}
