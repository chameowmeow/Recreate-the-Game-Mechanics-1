using UnityEngine;
using UnityEngine.SceneManagement;

public class GenderSelectionManager : MonoBehaviour
{
    // This will save the selected gender the player choses
    public static string selectedGender = "";
    
    /// <summary>
    /// Call this when the Liam (Male) button is clicked
    /// </summary>
    public void SelectMale()
    {
        selectedGender = "Male";
        Debug.Log("Male character selected. Loading Liam scene...");
        
        // Load the Liam (male) customization scene
        //loads liams scene (the package already has ui and buttons so i will reuse tgem)

        SceneManager.LoadScene("LiamScene");
    }
    
    /// <summary>
    /// Call this when the Female (Kira) button is clicked
    /// </summary>
    public void SelectFemale()
    {
        selectedGender = "Female";
        Debug.Log("Female character selected. Loading Kira scene...");
        
        // Load the Kira (female) customization scene
        // Loads kiras scene
        SceneManager.LoadScene("KiraScene");
    }
    
    /// <summary>
    /// Optional: Return to gender selection
    /// </summary>
    public void ReturnToGenderSelection()
    {
        selectedGender = "";
        SceneManager.LoadScene("GenderSelection");
    }
}