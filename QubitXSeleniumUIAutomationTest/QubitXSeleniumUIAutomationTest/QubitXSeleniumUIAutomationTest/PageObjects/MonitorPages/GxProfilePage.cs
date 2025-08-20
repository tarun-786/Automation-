using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    internal class GxProfilePage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxProfilePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By lblCreatedAtt = By.XPath("(//label[@class='attribute-name-label'])[last()]");
        private By txtEnterAttrName = By.XPath("//label[text()=' Attribute Name ']/following::input");
        private By txtCreatedAttrText = By.XPath("(//input[contains(@class,'mat-input-element mat-form-field-autofill-control ng-tns')])[last()]");
        private By btnSave = By.XPath("//div[@class='col-2 save-button-width']//button[text()='Save']");
        private By btnPin = By.XPath("//span[@class='pin-span ng-star-inserted']");
        private By lblAtt = By.XPath("//label[@class='attribute-name-label font-bold']");
        private By lblPinnedAtt = By.XPath("//div[@class='title']");
        private By lblEditViewAttribute = By.XPath("//div[@class='p-element column ng-star-inserted']//span");
        private By lstTableHeaders = By.XPath("//div[@class='sortArea ng-star-inserted']/div");

        public void enterDuplicateAttributeName(String strAttributeName)
        {
            commonMethod.explicitWaitByVisibility(driver, txtEnterAttrName);
            commonMethod.enterKeys(driver, txtEnterAttrName, strAttributeName, "Enter Duplicate  Attribute name");

        }     
        public String getEditViewAttributeText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEditViewAttribute);
            return commonMethod.getElementText(driver, lblEditViewAttribute, "Get label Edit View Attribute Text");

        }    
        public Boolean checkTableHeader(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, lstTableHeaders);
            List<String> headers = commonMethod.getListElementsText(driver, lstTableHeaders, "Get Table Headers Text");
            foreach (String ele in headers)
            {
                if (ele.Equals(text))
                {
                    return true;
                }
            }
            return false;
        }
        public String enterAttributeName()
        {
            commonMethod.explicitWaitByVisibility(driver, txtEnterAttrName);
            Random rm=new Random();
            String name = "TestAttribute" + rm.Next(1,100000);
            commonMethod.enterKeys(driver, txtEnterAttrName, name, "Entered Attribute name");
            return name;
        }
        
        public String enterAttributeText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtCreatedAttrText);
            String name = text + DateTime.Now.Millisecond;
            commonMethod.enterKeys(driver, txtCreatedAttrText, name, "Entered Attribute name");
            return name;
        }
       
        public void clickOnSaveButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "Clicked Save button");
        }
        public void clickOnPinButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnPin);
            driver.FindElement(btnPin).Click();
            //commonMethod.clickOnElement(driver, btnPin, "Clicked btnPin button");
        }
        public String getPinnedAttributeName()
        {
            commonMethod.fluentWaitByVisibility(driver, lblAtt);
            return commonMethod.getElementText(driver, lblAtt, "Get lblAtt");
        }
        public String getPinnedAttributeInGDName()
        {
            commonMethod.fluentWaitByVisibility(driver, lblPinnedAtt);
            return commonMethod.getElementText(driver, lblPinnedAtt, "Get lblAtt");
        }

    }
}
