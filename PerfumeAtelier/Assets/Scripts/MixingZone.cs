using UnityEngine;
using System.Collections.Generic;

public class MixingZone : MonoBehaviour
{
    private List<string> selectedNotes = new List<string>();

    private const int MaxNotes = 3;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody bottle = other.attachedRigidbody;

        if (bottle == null)
            return;

        if (!bottle.name.EndsWith("Bottle"))
            return;

        string fragranceName = bottle.name.Replace("Bottle", "");

        AddNote(fragranceName);
    }

    private void AddNote(string note)
    {
        if (selectedNotes.Contains(note))
        {
            Debug.Log("This fragrance has already been added!");
            return;
        }

        if (selectedNotes.Count >= MaxNotes)
        {
            Debug.Log("Your perfume is already complete!");
            return;
        }

        selectedNotes.Add(note);

        Debug.Log("Added: " + note);

        Debug.Log("Current composition: "
            + string.Join(", ", selectedNotes));

        Debug.Log("Notes: " + selectedNotes.Count + "/" + MaxNotes);

        if (selectedNotes.Count == MaxNotes)
        {
            Debug.Log("Your perfume is ready!");
        }
    }
}
