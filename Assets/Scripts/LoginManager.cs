using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoginManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject LoginPanel;
    [SerializeField] private GameObject CreateAccountPanel;

    [Header("Register")]
    [SerializeField] private TMP_InputField Reg_Email;
    [SerializeField] private TMP_InputField Reg_Password;
    [SerializeField] private TMP_InputField Reg_Username;
    [SerializeField] private TMP_Text RegisterMessageText;

    [Header("Login")]
    [SerializeField] private TMP_InputField Login_Email;
    [SerializeField] private TMP_InputField Login_Password;
    [SerializeField] private TMP_Text LoginMessageText;

    [Header("Scene Transition")]
    [SerializeField] private float loginSuccessDelay = 1.5f;
    [SerializeField] private int nextSceneIndex = 2;

    [Header("Message Colors")]
    [SerializeField] private Color successColor = new Color32(0, 120, 0, 255);
    [SerializeField] private Color errorColor = new Color32(180, 0, 0, 255);

    private void Start()
    {
        ClearMessages();
        ShowLoginPanel();
    }

    public void ShowLoginPanel()
    {
        if (LoginPanel != null) LoginPanel.SetActive(true);
        if (CreateAccountPanel != null) CreateAccountPanel.SetActive(false);
        ClearMessages();
    }

    public void ShowCreateAccountPanel()
    {
        if (LoginPanel != null) LoginPanel.SetActive(false);
        if (CreateAccountPanel != null) CreateAccountPanel.SetActive(true);
        ClearMessages();
    }

    public async void OnRegisterPressed()
    {
        ClearMessages();

        string email = Reg_Email.text.Trim();
        string password = Reg_Password.text.Trim();
        string username = Reg_Username.text.Trim();

        if (!ValidateRegister(email, password, username))
            return;

        bool success = await MySqlManager.RegisterUser(email, password, username);

        if (!success)
        {
            SetRegisterMessage("Registration failed.", errorColor);
            return;
        }

        SetRegisterMessage("Registration successful!", successColor);

        if (Login_Email != null) Login_Email.text = email;
        if (Login_Password != null) Login_Password.text = password;

        if (Reg_Email != null) Reg_Email.text = "";
        if (Reg_Password != null) Reg_Password.text = "";
        if (Reg_Username != null) Reg_Username.text = "";
    }

    public async void OnLoginPressed()
    {
        ClearMessages();

        string email = Login_Email.text.Trim();
        string password = Login_Password.text.Trim();

        if (!ValidateLogin(email, password))
            return;

        bool success = await MySqlManager.LoginUser(email, password);

        if (success)
        {
            SetLoginMessage("Login successful!", successColor);
            HandleLoginSuccess(email, "");
            StartCoroutine(LoadSceneAfterDelay(loginSuccessDelay));
        }
        else
        {
            SetLoginMessage("Failed to log in.", errorColor);
        }
    }

    private IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(nextSceneIndex);
    }

    private bool ValidateRegister(string email, string password, string username)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            SetRegisterMessage("Enter valid email.", errorColor);
            return false;
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 5)
        {
            SetRegisterMessage("Password must be at least 5 characters.", errorColor);
            return false;
        }

        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
        {
            SetRegisterMessage("Username must be at least 3 characters.", errorColor);
            return false;
        }

        return true;
    }

    private bool ValidateLogin(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            SetLoginMessage("Enter valid email.", errorColor);
            return false;
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 5)
        {
            SetLoginMessage("Enter valid password.", errorColor);
            return false;
        }

        return true;
    }

    private void SetLoginMessage(string message, Color color)
    {
        if (LoginMessageText != null)
        {
            LoginMessageText.text = message;
            LoginMessageText.color = color;
        }
    }

    private void SetRegisterMessage(string message, Color color)
    {
        if (RegisterMessageText != null)
        {
            RegisterMessageText.text = message;
            RegisterMessageText.color = color;
        }
    }

    private void ClearMessages()
    {
        if (LoginMessageText != null) LoginMessageText.text = "";
        if (RegisterMessageText != null) RegisterMessageText.text = "";
    }

    private void HandleLoginSuccess(string email, string username)
    {
        PlayerPrefs.SetInt("IsLoggedIn", 1);
        PlayerPrefs.SetString("LoggedInEmail", email);

        if (!string.IsNullOrEmpty(username))
            PlayerPrefs.SetString("LoggedInUsername", username);

        PlayerPrefs.Save();
    }
}