using UnityEngine;

public class TutorialPopUp : MonoBehaviour
{
    public GameObject panelSalto;
    public GameObject panelDash;
    public GameObject panelEscalar;
    public GameObject panelParry;
    public GameObject panelInteract;
    public GameObject panelBackpack;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("TutorialZone"))
        {
            Debug.Log("TutorialZone");
            ZonaTutorial zona = collision.GetComponent<ZonaTutorial>();
            if (zona == null) return;

            switch (zona.tipoTutorial)
            {
                case TutorialType.TipoTutorial.Jump:
                    panelSalto.SetActive(true);
                    break;

                case TutorialType.TipoTutorial.Dash:
                    panelDash.SetActive(true);
                    break;

                case TutorialType.TipoTutorial.Climb:
                    panelEscalar.SetActive(true);
                    break;

                case TutorialType.TipoTutorial.Parry:
                    panelParry.SetActive(true);
                    break;
                case TutorialType.TipoTutorial.Interact:
                    panelInteract.SetActive(true);
                    break;

                case TutorialType.TipoTutorial.Backpack:
                    panelBackpack.SetActive(true);  
                    break;

                default:
                    break;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("TutorialZone"))
        {
            panelSalto.SetActive(false);
            panelDash.SetActive(false);
            panelEscalar.SetActive(false);
            panelBackpack.SetActive(false);
            panelSalto.SetActive(false);
            panelInteract.SetActive(false);
            panelParry.SetActive(false) ;   

        }
    }
}
