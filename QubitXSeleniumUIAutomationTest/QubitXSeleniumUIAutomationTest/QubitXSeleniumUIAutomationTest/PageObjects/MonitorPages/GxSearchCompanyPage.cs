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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using RazorEngine.Templating;

using SharpCompress.Common;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class GxSearchCompanyPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxSearchCompanyPage(IWebDriver driver) => this.driver = driver;

        private By switchCompanyDropdown = By.XPath("//div[@class='active-entity-switcher-pop-up']");

        private By searchCompany = By.Id("undefined");

        public By trashIcon = By.XPath("(//span[@class='trashIcon'])[1]");

        public By checkbox1 = By.XPath("(//span[@class='mat-checkbox-inner-container'])[1]");

        public By checkbox2 = By.XPath("(//span[@class='mat-checkbox-inner-container'])[2]");


        // custom methods
        public void clickSwitchCompanyDropdown()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Switch company dropdown started");

            commonMethod.clickElementByExplicitWait(driver, switchCompanyDropdown, 40, "Clicked switchCompanyDropdown");
        }

        public void clickSearchCompany(String companyName)
        {
            commonMethod.enterKeys(driver, searchCompany, companyName, "Enter " + companyName +" in searchCompany");

            Thread.Sleep(2000);

        }

    }
}
