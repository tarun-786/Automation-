#region File Header
/*  ----------------------------------------------------------------------------
 *  QubitXSeleniumUIAutomation Automation : 73STrings
 *  ----------------------------------------------------------------------------
 *  ----------------------------------------------------------------------------
 *  File:
 *  Author:    Nagabhushana A
 *  Reworker: 
 *  Description : 
 *  Creation Date: 04-06-2024
 *  Modified Date: 
 *  ----------------------------------------------------------------------------
 */
#endregion

using OpenQA.Selenium;
using System;
using System.Threading;

namespace QubitXSeleniumUIAutomationTest.PageObjects
{
    public class LoginPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        By ADLoginButton = By.Id("EurazeoExchange");
        By enterDomainName = By.Id("mat-input-0");
        By loginButton = By.XPath("//span[contains(text(),  ' Login ')]");

        By loginUserName = By.Id("signInName");
        By loginPassword = By.Id("password");
        By signIn = By.Id("next");

        

        public void AdLogin()
        {
            commonMethod.clickElement(driver, ADLoginButton, "Click button to AD Login Button");
        }
        //public void loginuser(string email)
        //{
        //    commonMethod.logStep(driver, "Login with given credentials");
        //    commonMethod.enterKeys(driver, enterDomainName, email, "Enter Email as: " + email);            
        //    Thread.Sleep(3000);
        //    commonMethod.clickElement(driver, loginButton, "Click button to Sign In");
        //    Thread.Sleep(10000);
        //}

        public void loginWithCredentials(string email, string password)
        {
            //commonMethod.logStep(driver, "Login with given credentials");
            commonMethod.enterKeys(driver, loginUserName, email, "Enter Email as: " + email);
            Thread.Sleep(3000);
            commonMethod.enterKeys(driver, loginPassword, password, "Enter Email as: " + email);
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, signIn, "Click button to Sign In");
            Thread.Sleep(10000);
        }



        
    }
}
