using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MixingZone : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private GameObject summaryPanel;
    [SerializeField] private TMP_Text summaryLeft;
    [SerializeField] private TMP_Text summaryRight;
    [SerializeField] private TMP_Text compositionText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private RectTransform resetButton;
    [SerializeField] private RectTransform nextButton;
    [SerializeField] private TMP_Text nextLabel;

    private PerfumeDay day = new PerfumeDay();
    private readonly Dictionary<Rigidbody, PerfumeDay.Note> bottles = new Dictionary<Rigidbody, PerfumeDay.Note>();
    private readonly Dictionary<Rigidbody, Pose> homes = new Dictionary<Rigidbody, Pose>();

    private void Start()
    {
        foreach (var note in PerfumeDay.Guide)
        {
            var bottle = GameObject.Find(note.Name + "Bottle");
            if (bottle == null || !bottle.TryGetComponent(out Rigidbody body))
            {
                Debug.LogError($"Missing bottle or Rigidbody for {note.Name}.", this);
                continue;
            }
            bottles.Add(body, note);
            homes.Add(body, new Pose(body.position, body.rotation));
        }

        ShowOrder();
    }

    private void ShowOrder()
    {
        titleText.text = "PERFUME ATELIER";
        orderText.text = $"<color=#E8C779><b>{day.Current.Name}</b>    /    Customer {day.Scores.Count + 1} of {PerfumeDay.Orders.Length}</color>\n"
            + day.Current.Request;
        summaryPanel.SetActive(false);
        orderText.rectTransform.anchoredPosition = new Vector2(0, 126);
        compositionText.rectTransform.anchoredPosition = new Vector2(0, -30);
        UpdateBlend();
    }

    private void OnTriggerEnter(Collider other)
    {
        var body = other.attachedRigidbody;
        if (!isActiveAndEnabled || day.Ready || day.Finished || body == null ||
            !bottles.TryGetValue(body, out var note))
            return;

        if (day.Add(note))
            UpdateBlend();
    }

    private void UpdateBlend()
    {
        string notes = day.Blend.Count == 0 ? "Bring three different bottles to the gold platform."
            : string.Join("  +  ", day.Blend.Select(note => note.Name));
        compositionText.text = $"<color=#E8C779>Your composition ({day.Blend.Count}/{PerfumeDay.NotesPerBlend})</color>\n{notes}";

        if (day.Ready)
        {
            int score = day.Matches;
            feedbackText.text = $"<color=#E8C779>Match: {score}/{PerfumeDay.NotesPerBlend}</color>\n{day.Current.Reactions[score]}";
        }
        else
        {
            feedbackText.text = day.Blend.Count switch
            {
                1 => "Choose two more notes.",
                2 => "Choose one last note.",
                _ => "Open the book on the left to explore the scents.\nEach matching note earns one point."
            };
        }

        resetButton.gameObject.SetActive(true);
        resetButton.anchoredPosition = new Vector2(day.Ready ? -200 : 0, resetButton.anchoredPosition.y);
        nextButton.gameObject.SetActive(day.Ready);
        nextButton.anchoredPosition = new Vector2(200, nextButton.anchoredPosition.y);
        nextLabel.text = day.Scores.Count + 1 == PerfumeDay.Orders.Length ? "Day summary" : "Next customer";
    }

    public void ResetComposition()
    {
        if (day.Finished)
            return;

        day.ClearBlend();
        ReturnBottles();
        UpdateBlend();
    }

    public void Advance()
    {
        if (day.Finished)
        {
            day = new PerfumeDay();
        }
        else if (day.Ready)
        {
            day.Serve();
        }
        else
        {
            return;
        }

        ReturnBottles();
        if (day.Finished)
            ShowSummary();
        else
            ShowOrder();
    }

    private void ShowSummary()
    {
        int total = day.Scores.Sum();
        int possible = day.Scores.Count * PerfumeDay.NotesPerBlend;
        int perfect = day.Scores.Count(score => score == PerfumeDay.NotesPerBlend);

        titleText.text = "DAY SUMMARY";
        orderText.text = $"<size=150%><color=#E8C779>{total} / {possible} points</color></size>\n{day.Scores.Count} customers served";
        summaryPanel.SetActive(true);
        orderText.rectTransform.anchoredPosition = new Vector2(0, 171);
        compositionText.rectTransform.anchoredPosition = new Vector2(0, -115);
        string Row(int index) => $"{PerfumeDay.Orders[index].Name}<pos=350>{day.Scores[index]} / {PerfumeDay.NotesPerBlend}";
        summaryLeft.text = string.Join("\n", Enumerable.Range(0, 3).Select(Row));
        summaryRight.text = string.Join("\n", Enumerable.Range(3, day.Scores.Count - 3).Select(Row));
        compositionText.text = $"<color=#E8C779>Perfect blends</color>\n{perfect} / {day.Scores.Count}";
        feedbackText.text = "";
        resetButton.gameObject.SetActive(false);
        nextButton.anchoredPosition = new Vector2(0, nextButton.anchoredPosition.y);
        nextLabel.text = "New day";
    }

    private void ReturnBottles()
    {
        foreach (var pair in homes)
        {
            var body = pair.Key;
            if (body.TryGetComponent(out XRGrabInteractable grab) && grab.isSelected)
                continue;

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            body.position = pair.Value.position;
            body.rotation = pair.Value.rotation;
        }
    }
}
