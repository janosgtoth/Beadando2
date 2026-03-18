using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Session;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.Extensions;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks.Dataflow;

namespace TestProject1
{
    public class Tests
    {
        string websiteUrl = "https://uni-milton.hu/hik/";
        string customName = "MyCustomName";
        string myemail = "myvaludemail@emal.com";
        string mymessage = "A kedvenc egyetemem a Milton";


        [SetUp]
        public void Setup()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl(websiteUrl);

            IWebElement name = driver.FindElement(By.Id("et_pb_contact_name_0"));
            IWebElement email = driver.FindElement(By.Id("et_pb_contact_email_0"));
            IWebElement message = driver.FindElement(By.Id("et_pb_contact_message_0"));
            IWebElement checkbox = driver.FindElement(By.CssSelector(".et_pb_contact_field_checkbox > label:nth-child(2)"));
            IWebElement captcha = driver.FindElement(By.CssSelector("#et_pb_contact_form_0 > div.et_pb_contact > form > div > div > p > span"));

            name.SendKeys(customName);
            email.SendKeys(myemail);
            message.SendKeys(mymessage);
            checkbox.Click();
            string captchaText = captcha.Text;
            captchaText = captchaText.Replace(" ", "");
            int result = ResolveCaptcha(captchaText[1], captchaText[0], captchaText[2]);
            Assert.Warn(captchaText[0] + " " + captchaText[1] + captchaText[2]);

            IWebElement res = driver.FindElement(By.CssSelector("#et_pb_contact_form_0 > div.et_pb_contact > form > div > div > p > input"));
            captcha.Clear();

            res.SendKeys(result.ToString());

            // és határozottan nem küldjük el

        }

        public static int ResolveCaptcha(char op, int a, int b)
        {
            switch (op)
            {
                case '+':
                    return a + b;
                case '-':
                    return a - b;
                case '*':
                    return a * b;
                case '/':
                    return a / b;
                default:
                    return 0;
            }
        }
        // felvihetnénk több tesztesetet is automatizálni, hogy a captcha-t jól megoldotta-e, errort ír e ki a weboldal ha nincs név, emailcím, stb...
        [Test]
        public void ShouldNotFailOnCorrectSetup()
        {
            Assert.Pass();
        }


    }
}
