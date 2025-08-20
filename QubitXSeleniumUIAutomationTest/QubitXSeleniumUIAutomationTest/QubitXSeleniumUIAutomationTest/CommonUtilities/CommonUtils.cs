using AventStack.ExtentReports;
using QubitXSeleniumUIAutomationTest.Tests;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using System.Security.Policy;
using OfficeOpenXml;



namespace QubitXSeleniumUIAutomationTest
{
    public class CommonUtils : BaseClass
    {
        static int clickCount = 0;
        bool bElementDisplayed = false;
        string elementValue = null;
        string elementText = null;

        /// <summary>
        /// Click the Web Element
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="element"></param>
        /// <param name="stepDescription"></param>
        public void clickElement(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Click();
                clickCount++;
                _test.Pass("Passed : " + stepDescription + ' ' + clickCount); Thread.Sleep(100);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at clickElement : " + e.Message);
                throw new InvalidOperationException("Error in click Element object." + Environment.NewLine + e.ToString());
            }

        }

        /// <summary>
        /// click on Web Elements
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="element"></param>
        /// <param name="stepDescription"></param>
        public void clickElements(IWebDriver driver, By element, String stepDescription)
        {

            try
            {
                IList<IWebElement> elements = driver.FindElements(element);
                for (int i = 0; i < elements.Count; i++)
                    elements[i].Click();
                _test.Pass("Passed : " + stepDescription); Thread.Sleep(100);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at clickElements : " + e.Message);
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());

            }
        }

        /// <summary>
        /// Click on Web Element By Text
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="element"></param>
        /// <param name="waitSeconds"></param>
        /// <param name="stepDescription"></param>
        /// @Added By Nagabhushan
        public void clickElementByExplicitWait(IWebDriver driver, By element, int seconds, String stepDescription)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
                wait.Until(driver => driver.FindElement(element).Displayed);
                driver.FindElement(element).Click();
                _test.Pass("Passed : " + stepDescription);

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Element object." + Environment.NewLine + e.ToString());
            }

        }

        /// <summary>
        /// Click on Web Element By Text
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="element"></param>
        /// <param name="expected"></param>
        /// <param name="stepDescription"></param>
        /// @Added By Bhushan

        public void clickElementsByMatchingText(IWebDriver driver, By element, String expected, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);

                foreach (IWebElement ele in elements)
                {
                    String Actual = ele.Text;
                    if (ele.Text.Equals(expected))
                    {
                        ele.Click();
                        _test.Pass("Passed : " + stepDescription);
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                _test.Fail("Failed: " + stepDescription + " " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }

        /// <summary>
        /// click on Web Element By Index
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="element"></param>
        /// <param name="indexValue"></param>
        /// <param name="stepDescription"></param>
        /// @Added By Bhushan
        public void clickElementsByIndex(IWebDriver driver, By element, int indexValue, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);

                elements[indexValue].Click();
                _test.Pass("Passed : " + stepDescription); Thread.Sleep(100);

            }
            catch (Exception e)
            {
                _test.Fail("Failed: " + stepDescription + " " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }
        public void enterKeysByIndex(IWebDriver driver, By element, int indexValue, String text, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);

                elements[indexValue].SendKeys(text);
                _test.Pass("Passed : " + stepDescription);

            }
            catch (Exception e)
            {
                _test.Fail("Failed: " + stepDescription + " " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }

        /// <summary>
        /// Check Element Displayed
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="element"></param>
        /// <param name="stepDescription"></param>
        /// <returns></returns>
        public bool checkElementDisplayed(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                bElementDisplayed = driver.FindElement(element).Displayed;
                _test.Pass("Passed : " + stepDescription);

            }
            catch (Exception e)
            {
                bElementDisplayed = false;
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at checkElementDisplayed : " + e.Message);
                throw new InvalidOperationException("Error in click Element Displayed object." + Environment.NewLine + e.ToString());

            }
            return bElementDisplayed;

        }

        public bool checkElementPresent(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                if (driver.FindElements(element).Count > 0)
                {
                    _test.Info("Info : " + stepDescription);
                    return true;
                }
                else
                {
                    _test.Info("Info : " + stepDescription);
                    return false;
                }


            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                return false;
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at checkElementPresent : " + e.Message);
                throw new InvalidOperationException("Error in click Element Present object." + Environment.NewLine + e.ToString());
            }
        }

        public String getElementValue(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                elementValue = driver.FindElement(element).GetAttribute("value");
                _test.Pass("Passed : " + stepDescription);

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementValue : " + e.Message);
                throw new InvalidOperationException("Error in click Element value object." + Environment.NewLine + e.ToString());
            }
            return elementValue;
        }


        public void enterKeys(IWebDriver driver, By element, string keys, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Clear();
                driver.FindElement(element).SendKeys(keys);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys : " + e.Message);
                throw new InvalidOperationException("Error in enter Keys object." + Environment.NewLine + e.ToString());

            }
        }

        public void fileUpload(IWebDriver driver, By element, string keys, String stepDescription)
        {
            try
            {
                // driver.FindElement(element).Clear();
                driver.FindElement(element).SendKeys(keys);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys : " + e.Message);
                throw new InvalidOperationException("Error in enter Keys object." + Environment.NewLine + e.ToString());

            }
        }

        public void enterKeys2(IWebDriver driver, By element, string keys, String stepDescription)
        {
            try
            {
                //driver.FindElement(element).Click();
                driver.FindElement(element).SendKeys(keys);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys2 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys2 object." + Environment.NewLine + e.ToString());

            }
        }
        public void enterKeys3(IWebDriver driver, By element, string keys, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Click();
                driver.FindElement(element).SendKeys(Keys.Control + "a");

                driver.FindElement(element).SendKeys(keys);

                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys3 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys3 object." + Environment.NewLine + e.ToString());
            }
        }


        public void clearText(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Click();
                driver.FindElement(element).SendKeys(Keys.Control + "a");
                driver.FindElement(element).SendKeys(Keys.Backspace);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at clearText : " + e.Message);
                throw new InvalidOperationException("Error in clear text object." + Environment.NewLine + e.ToString());
            }
        }

        public void selectListItem(IWebDriver driver, By element, string value, String stepDescription)
        {
            try
            {
                SelectElement selectElement = new SelectElement(driver.FindElement(element));
                selectElement.SelectByText(value);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at selectListItem : " + e.Message);
                throw new InvalidOperationException("Error in select Liste item object." + Environment.NewLine + e.ToString());
            }
        }

        public void setElementValue(IWebDriver driver, By element, string val, String stepDescription)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                IWebElement elem = driver.FindElement(element);
                js.ExecuteScript("arguments[0].value = arguments[1];", elem, val);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at setElementValue : " + e.Message);
                throw new InvalidOperationException("Error in select Element value object." + Environment.NewLine + e.ToString());
            }

        }

        public void scrollToBottom(IWebDriver driver, String stepDescription)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight)");
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at scrollToBottom : " + e.Message);
                throw new InvalidOperationException("Error in scroll to bottom object." + Environment.NewLine + e.ToString());
            }

        }


        public void scrollToElement(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                IWebElement elem = driver.FindElement(element);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", elem);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at scrollToElement : " + e.Message);
                throw new InvalidOperationException("Error in scroll to element object." + Environment.NewLine + e.ToString());
            }

        }

        public string getElementText(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                elementText = driver.FindElement(element).Text;
                _test.Pass("Passed : " + stepDescription);

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementText : " + e.Message);
                throw new InvalidOperationException("Error in get element object." + Environment.NewLine + e.ToString());

            }
            return elementText;
        }

        public void logStep(IWebDriver driver, String stepDescription)
        {
            _test.Info("Info : " + stepDescription);

        }

        /// <summary>
        /// log Report 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="boolean"></param>

        public void commonMethodToReport(String stepDescription, bool bValue)
        {
            if (bValue == true)
            {
                _test.Pass("Passed : " + stepDescription);
            }
            else
            {
                _test.Fail("Failed : " + stepDescription, captureScreenshot(driver, filename));
            }
        }

        public void explicitWaitByVisibility(IWebDriver driver, By element)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(45));
                IWebElement ele = wait.Until(driver => driver.FindElement(element));

            }
            catch (Exception e)
            {
                _test.Fail("Failed : Explicit wait" + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Element object." + Environment.NewLine + e.ToString());
            }

        }
        public void fluentWaitByVisibility(IWebDriver driver, By element)
        {
            try
            {
                DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver);
                fluentWait.Timeout = TimeSpan.FromSeconds(60);
                fluentWait.PollingInterval = TimeSpan.FromMilliseconds(20);
                fluentWait.Until(driver => driver.FindElement(element));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : Fluent wait" + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Element object." + Environment.NewLine + e.ToString());
            }

        }
        public List<String> getListElements(IWebDriver driver, By lst, String stepDescription)
        {
            try
            {
                IList<IWebElement> list = driver.FindElements(lst);
                List<String> categoriesList = new List<string>();
                foreach (IWebElement e in list)
                {
                    categoriesList.Add(e.Text);
                }
                return categoriesList;
            }
            catch (Exception e)
            {
                _test.Fail("Failed : getListElements" + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Element object." + Environment.NewLine + e.ToString());
            }
        }
        public List<String> viewCheckedOptions(IWebDriver driver, By lstOptions, By lstCheckbox, String stepDescription)
        {
            List<String> checkedElements = new List<String>();
            try
            {
                IList<IWebElement> element = driver.FindElements(lstOptions);
                IList<IWebElement> checkbox = driver.FindElements(lstCheckbox);

                for (int i = 0; i < element.Count; i++)
                {
                    if (checkbox[i].GetAttribute("class").Contains("checked"))
                    {
                        checkedElements.Add(element[i].Text);

                    }
                }
                return checkedElements;

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementText : " + e.Message);
                throw new InvalidOperationException("Error in get element object." + Environment.NewLine + e.ToString());

            }
            return checkedElements;
        }
        public void clickOnViewUnCheckedOptions(IWebDriver driver, By lstCheckbox, String stepDescription)
        {
            try
            {
                IList<IWebElement> checkbox = driver.FindElements(lstCheckbox);

                for (int i = 0; i < checkbox.Count; i++)
                {
                    if (!(checkbox[i].GetAttribute("class").Contains("checked")))
                    {
                        checkbox[i].Click();
                        break;
                    }
                }


            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementText : " + e.Message);
                throw new InvalidOperationException("Error in get element object." + Environment.NewLine + e.ToString());

            }

        }
        public void clickOnViewCheckedOptions(IWebDriver driver, By lstCheckbox, String stepDescription)
        {
            try
            {
                IList<IWebElement> checkbox = driver.FindElements(lstCheckbox);

                for (int i = 0; i < checkbox.Count; i++)
                {
                    if ((checkbox[i].GetAttribute("class").Contains("checked")))
                    {
                        checkbox[i].Click();
                        break;
                    }
                }


            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementText : " + e.Message);
                throw new InvalidOperationException("Error in get element object." + Environment.NewLine + e.ToString());

            }

        }
        public List<String> getListElementsText(IWebDriver driver, By lst, String stepDescription)
        {
            List<String> elementsText = new List<String>();
            try
            {
                IList<IWebElement> element = driver.FindElements(lst);
                for (int i = 0; i < element.Count; i++)
                {

                    elementsText.Add(element[i].Text);


                }
                return elementsText;

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementText : " + e.Message);
                throw new InvalidOperationException("Error in get element object." + Environment.NewLine + e.ToString());

            }

        }
        public void clickElementsByMatchingAnotherListText(IWebDriver driver, By element, String expected, By list, String stepDescription)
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
                        lists[i].Click();
                        _test.Pass("Passed : " + stepDescription);
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                _test.Fail("Failed: " + stepDescription + " " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }
        public void mouseHover(IWebDriver driver, By element)
        {
            try
            {
                IWebElement ele = driver.FindElement(element);
                Actions actions = new Actions(driver);
                actions.MoveToElement(ele);
                actions.Build().Perform();
                // actions.moveToElement(element).perform();

            }
            catch (Exception e)
            {
                _test.Fail("Failed: Action " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }
        public void mouseHoverAndClick(IWebDriver driver, By element)
        {
            try
            {
                IWebElement ele = driver.FindElement(element);
                Actions actions = new Actions(driver);
                actions.MoveToElement(ele);
                actions.Click(ele);
                actions.Build().Perform();
                // actions.moveToElement(element).perform();

            }
            catch (Exception e)
            {
                _test.Fail("Failed: Action " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }
        public void clickOnElement(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                IWebElement elem = driver.FindElement(element);
                js.ExecuteScript("arguments[0].click();", elem);
                _test.Pass("Passed : " + stepDescription); Thread.Sleep(100);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at setElementValue : " + e.Message);
                throw new InvalidOperationException("Error in select Element value object." + Environment.NewLine + e.ToString());
            }

        }
        public Boolean checkSelectListItem(IWebDriver driver, By element, string value, String stepDescription)
        {
            try
            {
                SelectElement selectElement = new SelectElement(driver.FindElement(element));
                for (int i = 0; i < selectElement.Options.Count(); i++)
                    if (selectElement.Options[i].Text.Equals(value))
                        return true;
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at selectListItem : " + e.Message);
                throw new InvalidOperationException("Error in select Liste item object." + Environment.NewLine + e.ToString());
            }
            return false;
        }
        public void clickOnSelectListItem(IWebDriver driver, By element, string value, String stepDescription)
        {
            try
            {
                SelectElement selectElement = new SelectElement(driver.FindElement(element));
                selectElement.SelectByText(value);

                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at selectListItem : " + e.Message);
                throw new InvalidOperationException("Error in select Liste item object." + Environment.NewLine + e.ToString());
            }

        }
        public Boolean checkElementsByMatchingText(IWebDriver driver, By element, String expected, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);

                foreach (IWebElement ele in elements)
                {
                    String Actual = ele.Text;
                    if (ele.Text.Equals(expected))
                    {

                        _test.Pass("Passed : " + stepDescription);
                        return true;
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                _test.Fail("Failed: " + stepDescription + " " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
            return false;
        }
        public void rightClickElement(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                IWebElement webElement = driver.FindElement(element);

                new Actions(driver).MoveToElement(webElement).ContextClick().Build().Perform();


                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at rightClickElement : " + e.Message);
                throw new InvalidOperationException("Error in rightClick Element object." + Environment.NewLine + e.ToString());
            }

        }

        public By getDivLocatorByText(string text)
        {
            return By.XPath($"//div[contains(text(),'{text}')]");
        }

        public By getSpanLocatorByText(string text)
        {
            return By.XPath($"//span[contains(text(),'{text}')]");
        }

        public By getButtonLocatorByText(string text)
        {
            return By.XPath($"//button[contains(text(),'{text}')]");
        }

        public By getParagraphLocatorByText(string text)
        {
            return By.XPath($"//p[contains(text(),'{text}')]");
        }
        public void enterKeys3(IWebDriver driver, By element, string keys, int seconds, String stepDescription)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
                wait.Until(driver => driver.FindElement(element).Displayed);

                driver.FindElement(element).Click();
                driver.FindElement(element).SendKeys(Keys.Control + "a");
                driver.FindElement(element).SendKeys(keys);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys3 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys3 object." + Environment.NewLine + e.ToString());
            }
        }
        public void elementDragAndDrop(IWebDriver driver, By element)
        {
            try
            {
                IList<IWebElement> ele = driver.FindElements(element);
                Actions actions = new Actions(driver);
                actions.ClickAndHold(ele[0]);
                actions.MoveToElement(ele[1]);
                actions.Release(ele[0]);
                actions.Build().Perform();
                // actions.moveToElement(element).perform();

            }
            catch (Exception e)
            {
                _test.Fail("Failed: Action " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }
        public void enterKeys4(IWebDriver driver, By element, string keys, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Click();
                driver.FindElement(element).SendKeys(keys);
                driver.FindElement(element).SendKeys(Keys.Enter);
                _test.Pass("Passed : " + stepDescription);
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys2 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys2 object." + Environment.NewLine + e.ToString());

            }
        }
        public void addCompanyNameinExcel(String path, String companyName)
        {
            // Specify the path where the Excel file will be saved

            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                worksheet.Cells[2, 1].Value = companyName;

                // Save the changes
                package.Save();
            }

        }


        public void addCompanyNameinExtendedGDExcel(String path, String companyName)
        {
            // Specify the path where the Excel file will be saved

            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                for (int i = 2; i <= 5; i++)
                    worksheet.Cells[i, 1].Value = companyName;


                // Save the changes
                package.Save();
            }

        }
        public bool checkElementEnabled(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                bElementDisplayed = driver.FindElement(element).Enabled;
                _test.Pass("Passed : " + stepDescription);

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at checkElementDisplayed : " + e.Message);
                throw new InvalidOperationException("Error in click Element Displayed object." + Environment.NewLine + e.ToString());

            }
            return bElementDisplayed;
        }
        public void dragAndDropElement(IWebDriver driver, By sourceElement, By targetElement, String stepDescription)
        {
            try
            {

                // Create an Actions instance to perform drag and drop
                Actions actions = new Actions(driver);

                Thread.Sleep(3000);

                // Perform the drag and drop action
                actions.DragAndDrop(driver.FindElement(sourceElement), driver.FindElement(targetElement)).Build().Perform();


                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys3 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys3 object." + Environment.NewLine + e.ToString());
            }
        }


        public void doubleClickElementsByIndex(IWebDriver driver, By element, int indexValue, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);

                Actions actions = new Actions(driver);
                actions.DoubleClick(elements[indexValue]).Perform();
                Thread.Sleep(2000);

                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));

            }
            catch (Exception e)
            {
                _test.Fail("Failed: " + stepDescription + " " + e.Message, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in click Elements objects." + Environment.NewLine + e.ToString());
            }
        }

        public void doubleClickElement(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                IWebElement webElement = driver.FindElement(element);
                Actions actions = new Actions(driver);
                actions.DoubleClick(webElement).Perform();
                Thread.Sleep(2000);
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at doubleClickElement : " + e.Message);
                throw new InvalidOperationException("Error in double click Element object." + Environment.NewLine + e.ToString());
            }
        }


        public void pasteIntoElement(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Click();
                driver.FindElement(element).SendKeys(Keys.Control + "a");
                driver.FindElement(element).SendKeys(Keys.Control + "v");
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at pasteIntoElement : " + e.Message);
                throw new InvalidOperationException("Error in paste into element." + Environment.NewLine + e.ToString());
            }
        }

        public void enterKeysFormula(IWebDriver driver, By element, string keys, String stepDescription)
        {
            try
            {

                IWebElement webElement = driver.FindElement(element);

                Actions actions = new Actions(driver);

                actions.MoveToElement(webElement).Click().Click().Click().Build().Perform();

                Thread.Sleep(2000);

                driver.FindElement(element).SendKeys(Keys.ArrowRight);

                driver.FindElement(element).SendKeys(keys);
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys2 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys2 object." + Environment.NewLine + e.ToString());

            }
        }

        public void enterKeys4(IWebDriver driver, By element, int indexValue, string keys, String stepDescription)
        {
            try
            {

                IList<IWebElement> elements = driver.FindElements(element);

                elements[indexValue].Click();
                elements[indexValue].SendKeys(Keys.Control + "a");
                elements[indexValue].SendKeys(keys);
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at enterKeys3 : " + e.Message);
                throw new InvalidOperationException("Error in enter keys3 object." + Environment.NewLine + e.ToString());
            }
        }

        public string getElementsText(IWebDriver driver, By element)
        {
            try
            {
                elementText = driver.FindElement(element).Text;
                _test.Pass("Passed : ", captureScreenshot(driver, filename));

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at getElementText : " + e.Message);
                throw new InvalidOperationException("Error in get element object." + Environment.NewLine + e.ToString());

            }
            return elementText;
        }

        public void clearText2(IWebDriver driver, By element, String stepDescription)
        {
            try
            {
                driver.FindElement(element).Click();
                Thread.Sleep(500);
                driver.FindElement(element).SendKeys(Keys.Control + "a");
                driver.FindElement(element).SendKeys(Keys.Delete);
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: at clearText : " + e.Message);
                throw new InvalidOperationException("Error in clear text object." + Environment.NewLine + e.ToString());
            }
        }

        public void ScrollIntoView(IWebDriver driver, By element)
        {

            IJavaScriptExecutor jsExec = (IJavaScriptExecutor)driver;
            jsExec.ExecuteScript("arguments[0].scrollIntoView(true);", element);


        }
        public void WaitUntilElementClickable(IWebDriver driver, By element, int timeoutInSeconds = 60)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                wait.Until(ExpectedConditions.ElementToBeClickable(element));
            }
            catch (Exception e)
            {
                throw new Exception($"Element with locator {element.ToString()} was not clickable after {timeoutInSeconds} seconds.");
            }
        }
    }

}

#region Revision History

/*  ----------------------------------------------------------------------------
*Author:    Nagabhushana A
            Introduction To Archieve
*Created Date: 04-06-2024
*
*  ----------------------------------------------------------------------------
*/

#endregion Revision History

