using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject selectIcon;
    public List<GameObject> menuList;
    int menuIndex = 0;
    public string menuName = "Menu-StartGame";

    public static string previousScene;

    // ❌ Xóa dòng này đi, vì nó gây lỗi
    // public object SceneController { get; private set; }

    void selectNextMenu()
    {
        menuIndex++;
        if (menuIndex >= menuList.Count) menuIndex = 0;
        GameObject selectingMenu = menuList[menuIndex];
        selectIcon.transform.position = new Vector2(selectIcon.transform.position.x, selectingMenu.transform.position.y);
        menuName = selectingMenu.name;
    }

    void selectPreviousMenu()
    {
        menuIndex--;
        if (menuIndex < 0) menuIndex = menuList.Count - 1;
        GameObject selectingMenu = menuList[menuIndex];
        selectIcon.transform.position = new Vector2(selectIcon.transform.position.x, selectingMenu.transform.position.y);
        menuName = selectingMenu.name;
    }

    public static void LoadScene(string sceneName)
    {
        previousScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
    }

    public static void LoadPreviousScene()
    {
        if (!string.IsNullOrEmpty(previousScene))
        {
            SceneManager.LoadScene(previousScene);
        }
        else
        {
            Debug.LogWarning("Không có scene trước để quay lại!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log("Up Arrow Pressed");
            selectPreviousMenu();
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Debug.Log("Down Arrow Pressed");
            selectNextMenu();
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Debug.Log("Enter Pressed on " + menuName);

            if (menuName == "Menu-StartGame")
            {
                LoadScene("Level1"); // ✅ Gọi chính hàm trong class này
            }
            else if (menuName == "Menu-Instruction")
            {
                LoadScene("Instruction"); // ✅
            }
            else if (menuName == "Menu-ExitGame")
            {
                Application.Quit();
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace))    
        {
            LoadPreviousScene();
        }
    }
}
