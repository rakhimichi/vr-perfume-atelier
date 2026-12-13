using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Casters;
#endif

public class FragranceBook : MonoBehaviour
{
    [SerializeField] private GameObject cover;
    [SerializeField] private GameObject pages;
    [SerializeField] private TMP_Text leftPage;
    [SerializeField] private TMP_Text rightPage;
    [SerializeField] private Button back;
    [SerializeField] private Button next;
    [SerializeField] private TMP_Text spreadNumber;

    private int spread;
    private int SpreadCount => (PerfumeDay.Guide.Length + 1) / 2;

#if UNITY_EDITOR
    // Keep the simulator ray on the cursor when clicking small buttons.
    private void Start()
    {
        var simulator = FindAnyObjectByType<XRInteractionSimulator>();
        if (simulator == null || !simulator.usePointAndClick)
            return;

        foreach (var ray in FindObjectsByType<CurveInteractionCaster>(FindObjectsInactive.Include))
            ray.enableStabilization = false;
    }
#endif

    public void Open()
    {
        cover.SetActive(false);
        pages.SetActive(true);
        ShowSpread();
    }

    public void Close()
    {
        pages.SetActive(false);
        cover.SetActive(true);
    }

    public void PreviousPage()
    {
        if (spread == 0) return;
        spread--;
        ShowSpread();
    }

    public void NextPage()
    {
        if (spread + 1 >= SpreadCount) return;
        spread++;
        ShowSpread();
    }

    private void ShowSpread()
    {
        leftPage.text = Entry(spread * 2);
        rightPage.text = Entry(spread * 2 + 1);
        spreadNumber.text = $"{spread + 1} / {SpreadCount}";
        back.interactable = spread > 0;
        next.interactable = spread + 1 < SpreadCount;
    }

    private static string Entry(int index)
    {
        if (index >= PerfumeDay.Guide.Length) return "";
        var note = PerfumeDay.Guide[index];
        return $"<color=#8A572D><size=83%>{index + 1:00}    /    {note.Family}</size></color>\n"
            + $"<b><size=146%>{note.Name}</size></b>\n<size=40%> </size>\n{note.Description}";
    }
}
