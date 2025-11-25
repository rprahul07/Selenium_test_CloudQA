using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CloudQATests
{
    [NonParallelizable]
    public class Tests : IDisposable
    {
        private IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
        }

        [TearDown]
        public void TearDown()
        {
        }

        public void Dispose()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        [Test]
        public void FirstNameTest()
        {
            var firstName = driver!.FindElement(By.XPath("//label[text()='First Name']/following::input[1]"));
            firstName.SendKeys("Rahul");
        }

        [Test]
        public void LastNameTest()
        {
            var lastName = driver!.FindElement(By.XPath("//label[text()='Last Name']/following::input[1]"));
            lastName.SendKeys("R P");
        }

        [Test]
        public void GenderTest()
        {
            var male = driver!.FindElement(By.XPath("//label[text()='male']"));
            male.Click();
        }
    }
}
