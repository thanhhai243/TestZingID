using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Interactions;

namespace SeleniumTest
{
    [TestClass]
    public class TestZingMe
    {
        private IWebDriver driver = null!;
        private IJavaScriptExecutor js = null!;

        public IDictionary<string, object> vars { get; private set; } = null!;

        [TestInitialize]
        public void SetUp()
        {
            driver = new FirefoxDriver();
            js = (IJavaScriptExecutor)driver;
            vars = new Dictionary<string, object>();
        }

        [TestCleanup]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        [TestMethod]
        public void TCDN01()
        {
            driver.Navigate().GoToUrl("https://id.zing.vn/");
            Thread.Sleep(5000);
        }
        [TestMethod]
        public void TCDN08()
        {
            driver.Navigate().GoToUrl("https://id.zing.vn/");
            driver.Manage().Window.Size = new System.Drawing.Size(1247, 700);
            driver.FindElement(By.CssSelector(".finput:nth-child(8)")).Click();
            Thread.Sleep(5000);
            driver.Close();
        }
        [TestMethod]
        public void TCDN09()
        {
            driver.Navigate().GoToUrl("https://id.zing.vn/");
            driver.Manage().Window.Size = new System.Drawing.Size(1247, 700);
            driver.FindElement(By.CssSelector(".finput:nth-child(8)")).Click();
            driver.FindElement(By.Id("login_pwd")).Click();
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            Thread.Sleep(5000);
            driver.Close();
        }
        [TestMethod]
        public void TCDN10()
        {
            driver.Navigate().GoToUrl("https://id.zing.vn/");
            driver.Manage().Window.Size = new System.Drawing.Size(1247, 700);
            driver.FindElement(By.Id("login_account")).Click();
            driver.FindElement(By.Id("login_account")).SendKeys("142537");
            driver.FindElement(By.CssSelector("body")).Click();
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            Thread.Sleep(5000);
            driver.Close();
        }
        [TestMethod]
        public void TCDN11()
        {
            driver.Navigate().GoToUrl("https://id.zing.vn/");
            driver.Manage().Window.Size = new System.Drawing.Size(1247, 701);
            driver.FindElement(By.Id("login_account")).Click();
            driver.FindElement(By.Id("login_account")).SendKeys("tendangnhap");
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            Thread.Sleep(5000);
            driver.Close();
        }

    }
}