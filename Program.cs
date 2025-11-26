using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace CloudQATask
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Setup Driver
            IWebDriver driver = new ChromeDriver();
            
            // Wait up to 10 seconds for elements to appear (Robustness)
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            try
            {
                // 2. Navigate to the Page
                Console.WriteLine("Navigating to CloudQA Practice Form...");
                driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
                driver.Manage().Window.Maximize();

                // 3. Define the Robust Function
                // This finds inputs relative to their Label text, not by ID.
                void FillByLabel(string labelText, string valueToType)
                {
                    // This XPath finds a Label containing the text, 
                    // then looks for the very first <input> tag that appears after it in the HTML.
                    string robustXpath = $"//label[contains(text(), '{labelText}')]/following::input[1]";

                    try 
                    {
                        IWebElement inputField = driver.FindElement(By.XPath(robustXpath));
                        inputField.Clear();
                        inputField.SendKeys(valueToType);
                        Console.WriteLine($"[Success] Found label '{labelText}' and typed: '{valueToType}'");
                    }
                    catch (NoSuchElementException)
                    {
                        // Fallback: Sometimes fields are textareas (like "Address")
                        string textAreaXpath = $"//label[contains(text(), '{labelText}')]/following::textarea[1]";
                        IWebElement textArea = driver.FindElement(By.XPath(textAreaXpath));
                        textArea.Clear();
                        textArea.SendKeys(valueToType);
                        Console.WriteLine($"[Success] Found label '{labelText}' (textarea) and typed: '{valueToType}'");
                    }
                }

                // 4. Run the Tests on 3 Fields
                // NOTE: I chose these 3 common fields. 
                
                // Test 1: First Name
                FillByLabel("First Name", "Mudassir");

                // Test 2: Last Name
                FillByLabel("Last Name", "K");

                // Test 3: Email (looks for "Email" or "Email Address" depending on the UI)
                FillByLabel("Email", "mudassir@example.com");

                Console.WriteLine("\n--- TEST PASSED: All fields filled successfully ---");
                
                // Optional: Wait 5 seconds so you can see the result before closing
                Thread.Sleep(5000); 
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n[Error]: " + ex.Message);
            }
            finally
            {
                // 5. Close the browser
                driver.Quit();
            }
        }
    }
}