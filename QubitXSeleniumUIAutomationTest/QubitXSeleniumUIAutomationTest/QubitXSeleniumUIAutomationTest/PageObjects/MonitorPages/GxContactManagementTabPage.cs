using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxContactManagementTabPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();
        BaseClass baseClass = new BaseClass();
        public GxContactManagementTabPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public By btnAddContact = By.XPath("//button[@class='addcontact-btn ng-star-inserted']");
        public By lstContactTableHeaders = By.XPath("//th[contains(@class,'e-fltr-icon e-mousepointer')]//span[@class='e-headertext']");
        public By lstContactsEditDelete = By.XPath("//th[contains(@class,'e-centeralign e-defaultcursor')]//span");
        public By lstFilters = By.XPath("//div[@class='e-filtermenudiv e-icons e-icon-filter']");
        public By drpNameFilter = By.XPath("(//div[@class='e-filtermenudiv e-icons e-icon-filter'])[1]");
        public String lblAddContact = "//h6[contains(text(),'${text}')]";
        public String lblFillDetails = "//p[contains(text(),'${text}')]";
        public By lstAddContactLabels = By.XPath("//div[@class='d-flex flex-row align-items-center']//label[contains(@class,'col')]");
        public By txtName = By.XPath("//input[@placeholder='Enter name']");
        public By txtDesignation = By.XPath("//input[@placeholder='Enter Designation']");
        public By txtDepartment = By.XPath("//input[@placeholder='Enter Department']");
        public By txtEmail= By.XPath("//input[@placeholder='Enter Email']");
        public By txtPhoneno = By.XPath("//input[@placeholder='Enter phone no']");
        public By txtLinkedInURL = By.XPath("//input[@placeholder='Enter LinkedIn url']");
        public By txtFilterSearch = By.XPath("//input[@class='e-searchinput e-input']");
        public By lblSearchedContactName = By.XPath("(//tr[@class='e-row']//td)[2]");
        public By lblSearchedDesignationName = By.XPath("(//tr[@class='e-row']//td)[3]");
        public By lblSearchedDepartmentName = By.XPath("(//tr[@class='e-row']//td)[4]");
        public By lblSearchedEmailName = By.XPath("(//tr[@class='e-row']//td)[5]");
        public By lblSearchedPhoneNo = By.XPath("(//tr[@class='e-row']//td)[6]");
        public By lblSearchedLinkedInURL= By.XPath("(//tr[@class='e-row']//td)[7]");
        public By lstFiltersCheckboxes = By.XPath("//span[contains(@class,'e-frame')]");
        public By lstFiltersElements = By.XPath("//span[@class='e-label e-checkboxfiltertext']");
        public By btnDeleteContact = By.XPath("//td[contains(@aria-label,' is template cell column header Delete')]//span");



        public String getAddContactText()
        {

            commonMethod.explicitWaitByVisibility(driver, btnAddContact);
            return commonMethod.getElementText(driver, btnAddContact, "Get Add Contact Text");
        }

        public void clickOnAddContact()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddContact);
            commonMethod.clickElement(driver, btnAddContact, "Click on  Add Contact Button");
        }
        public void clickOnDeleteContact()
        {
            commonMethod.explicitWaitByVisibility(driver, btnDeleteContact);
            commonMethod.clickElement(driver, btnDeleteContact, "Click on  Delete Contact Button");
        }
        public List<String> checkContactTableHeaders()
        {
            commonMethod.explicitWaitByVisibility(driver, lstContactTableHeaders);
            return commonMethod.getListElements(driver, lstContactTableHeaders, "Get Contacts List");
        }

        public List<String> getContactsListEditDelete()
        {
            commonMethod.explicitWaitByVisibility(driver, lstContactsEditDelete);
            return commonMethod.getListElements(driver, lstContactsEditDelete, "Get Contacts List");
        }

        public String getAddContactLabel(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblAddContact.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblAddContact.Replace("${text}", text)), "Get Add Contact Text");
        }


        public String getFillDetailstLabel(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblFillDetails.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblFillDetails.Replace("${text}", text)), "Get Add Contact Text");
        }

        public void SwitchingFrames()
        {
            // Locate the frame element
            IWebElement frameElement = driver.FindElement(By.XPath("//iframe[@id='scroll']"));
            // Switch to the frame using the WebElement
            driver.SwitchTo().Frame(frameElement);
        }

        public List<String> getAddContactLabels()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddContactLabels);
            return commonMethod.getListElements(driver, lstAddContactLabels, "Get Add Contact Label List");
        }

        public String enterContactName()
        {
            commonMethod.explicitWaitByVisibility(driver, txtName);
            Random rm = new Random();
            String contactName = "ContactUser" + rm.Next(1, 100000);
            commonMethod.enterKeys(driver, txtName, contactName, "Entered contact name");
            return contactName;
        }

        public void enterDesignation(String strDesignation)
        {
            commonMethod.explicitWaitByVisibility(driver, txtDesignation);
            commonMethod.enterKeys(driver, txtDesignation, strDesignation, "Enter Designation");
        }

        public void enterDepartment(String strDepartment)
        {
            commonMethod.explicitWaitByVisibility(driver, txtDepartment);
            commonMethod.enterKeys(driver, txtDepartment, strDepartment, "Enter Department");
        }

        public String enterEmail()
        {
            commonMethod.explicitWaitByVisibility(driver, txtEmail);
            Random rm = new Random();
            String email = "ContactUser" + rm.Next(1, 100000)+"@gmail.com";
            commonMethod.scrollToElement(driver,txtEmail,"Scroll to view");
            commonMethod.enterKeys(driver, txtEmail, email, "Enter Email");
            return email;
        }
        public void enterEmail(String email)
        {
            commonMethod.explicitWaitByVisibility(driver, txtEmail);
             commonMethod.scrollToElement(driver, txtEmail, "Scroll to view");
            commonMethod.enterKeys(driver, txtEmail, email, "Enter Email");
            
        }

        public String enterPhone()
        {
            commonMethod.explicitWaitByVisibility(driver, txtPhoneno);
            Random rm = new Random();
            String phoneno = "9"+rm.Next(1, 100000000);
            commonMethod.scrollToElement(driver, txtPhoneno, "Scroll to view");
            commonMethod.enterKeys(driver, txtPhoneno, phoneno, "Enter Email");
            return phoneno;
        }

        public void enterLinkedInURL(String strLinkedInURL)
        {
            commonMethod.explicitWaitByVisibility(driver, txtLinkedInURL);  
            commonMethod.enterKeys(driver, txtLinkedInURL, strLinkedInURL, "Enter Email");
         
        }

        public void clickOnFilterOption(String name)
        {
            commonMethod.explicitWaitByVisibility(driver, lstContactTableHeaders);
            IList<IWebElement> element = driver.FindElements(lstContactTableHeaders);
            foreach (IWebElement ele in element)
            {
                if (ele.Text.Equals(name))
                {

                    Actions actions = new Actions(driver);
                    actions.MoveToElement(ele);
                    actions.Build().Perform();
                }
            }
            //commonMethod.clickElement(driver, icnFilter, "click filter");
            clickFilterByMatchingHeaderListText(driver, lstContactTableHeaders, name, lstFilters, "Click on filter options");
        }

        public void clickFilterByMatchingHeaderListText(IWebDriver driver, By element, String expected, By list, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);
                IList<IWebElement> lists = driver.FindElements(list);
                for (int i = 0; i < elements.Count(); i++)
                {
                    String Actual = elements[i].Text;
                    if (Actual.Equals(expected))
                    {
                        //clickOnElement(driver, lists[i], "click on element");
                        /*if (i > 0)
                            lists[i + 1].Click();
                        else*/
                        lists[i].Click();
                        break;
                    }
                }
            }
            catch (Exception e)
            {

            }
        }

        public void enterSearchNameInFilter(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFilterSearch);
            commonMethod.enterKeys(driver, txtFilterSearch, text, "Entered search name");
        }

        public String getSearchedContactName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSearchedContactName);
            return commonMethod.getElementText(driver, lblSearchedContactName, "Check search name");
        }

        public String getSearchedDesignationName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSearchedDesignationName);
            return commonMethod.getElementText(driver, lblSearchedDesignationName, "Check search name");
        }

        public String getSearchedDepartmentName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSearchedDepartmentName);
            return commonMethod.getElementText(driver, lblSearchedDepartmentName, "Check search name");
        }

        public String getSearchedEmailName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSearchedEmailName);
            return commonMethod.getElementText(driver, lblSearchedEmailName, "Check search name");
        }

        public String getSearchedPhoneNoName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSearchedPhoneNo);
            return commonMethod.getElementText(driver, lblSearchedPhoneNo, "Check search name");
        }

        public String getSearchedLinkedInURLName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSearchedLinkedInURL);
            return commonMethod.getElementText(driver, lblSearchedLinkedInURL, "Check search name");
        }

        public int getFilterCheckedOptions()
        {
            try
            {
                Thread.Sleep(2000);
                commonMethod.explicitWaitByVisibility(driver, lstFiltersCheckboxes);
                IList<IWebElement> list = driver.FindElements(lstFiltersCheckboxes);
                return list.Count();

            }

            catch (Exception e)
            {
                return 0;
            }

        }

        public void clickOnSelectAllOption()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFiltersElements);
            IList<IWebElement> list = driver.FindElements(lstFiltersElements);
            list[0].Click();
        }

        public String clickOnSelectedFilterOption()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFiltersElements);
            IList<IWebElement> list = driver.FindElements(lstFiltersElements);
            IList<IWebElement> ele = driver.FindElements(lstFiltersElements);
            String option = ele[1].Text;
            list[1].Click();
            //commonMethod.clickElementsByMatchingAnotherListText(driver, "Click on filter options");
            return option;
        }

        public void clickOnNameFilter()
        {
            /*commonMethod.explicitWaitByVisibility(driver, drpNameFilter);
            commonMethod.clickElement(driver, drpNameFilter, "Click on Name Filter");*/

           
            IWebElement parentElement = driver.FindElement(By.CssSelector("th:nth-child(2) div:nth-child(3)"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", parentElement);
        }

        public void clickOnDesignationFilter()
        {
          
            IWebElement parentElement = driver.FindElement(By.CssSelector("th:nth-child(3) div:nth-child(3)"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", parentElement);
        }

        public void clickOnDepartmentFilter()
        {

            IWebElement parentElement = driver.FindElement(By.CssSelector("th:nth-child(4) div:nth-child(3)"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", parentElement);
        }

        public void clickOnEmailFilter()
        {

            IWebElement parentElement = driver.FindElement(By.CssSelector("th:nth-child(5) div:nth-child(3)"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", parentElement);
        }

        public void clickOnPhoneFilter()
        {

            IWebElement parentElement = driver.FindElement(By.CssSelector("th:nth-child(6) div:nth-child(3)"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", parentElement);
        }

        public void clickOnLinkedInURLFilter()
        {

            IWebElement parentElement = driver.FindElement(By.CssSelector("th:nth-child(7) div:nth-child(3)"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", parentElement);
        }



    }
}
