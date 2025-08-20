using NUnit.Framework;
using System;
using OpenQA.Selenium;
using System.Threading;
using System.Text.RegularExpressions;
using QubitXSeleniumUIAutomationTest.Tests;
using OpenQA.Selenium.Support.UI;
using System.Security.Policy;

namespace QubitXSeleniumUIAutomationTest
{
    [TestFixture]
    public class Verification : BaseClass
    {
        public void validatePageTitle(IWebDriver driver, String titleText, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(driver.Title, titleText);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validatePageTitle." + Environment.NewLine + e.ToString());
            }
        }

        //Validate element text property with the given text
        public void validateText(IWebDriver driver, By element, String elemText, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(driver.FindElement(element).Text, elemText);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }

        //Validate element innerText attribute with the given text
        public void validateText2(IWebDriver driver, By element, String elemText, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(driver.FindElement(element).GetAttribute("innerText"), elemText);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }

        //Validate element text property with the given text
        //Added By Bhushan
        public void validateTextByExplicitWait(IWebDriver driver, By element, int seconds, String elemText, string stepDescription)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
                wait.Until(driver => driver.FindElement(element).Displayed);

                //wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.UrlContains(URL));

                Assert.AreEqual(driver.FindElement(element).Text, elemText);
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateTextContains(IWebDriver driver, By element, String elemText, string stepDescription = "")
        {
            try
            {
                Assert.IsTrue(driver.FindElement(element).Text.Contains(elemText));
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateTextContains." + Environment.NewLine + e.ToString());
            }

        }


        public void validateElementCount(IWebDriver driver, By element, int count, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(driver.FindElements(element).Count, count);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementCount." + Environment.NewLine + e.ToString());
            }

        }

        public void validateIsDate(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                var expr = new Regex("^(([0-9])|([0-2][0-9])|([3][0-1]))-(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)-[0-9]{4}$");
                Assert.IsTrue(expr.IsMatch(driver.FindElement(element).Text));
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateIsDate." + Environment.NewLine + e.ToString());
            }
        }


        public void validateIsDate2(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                var expr = new Regex("^(([0-9])|([0-2][0-9])|([3][0-1])) (Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec) [0-9]{4}$");
                Assert.IsTrue(expr.IsMatch(driver.FindElement(element).Text));
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateIsDate2." + Environment.NewLine + e.ToString());
            }
        }

        public void validateIsDate3(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                var expr = new Regex("^(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec) (([0-9])|([0-2][0-9])|([3][0-1])) [0-9]{4}$");
                Assert.IsTrue(expr.IsMatch(driver.FindElement(element).Text));
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateIsDate3." + Environment.NewLine + e.ToString());
            }
        }

        public void validateIsDate4(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                var expr = new Regex("^(([0][0-9])|([1][1-2]))/(([0-9])|([0-2][0-9])|([3][0-1]))/[0-9]{4}$");
                Assert.IsTrue(expr.IsMatch(driver.FindElement(element).Text));
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                Console.WriteLine("Validation Failed !!! - " + e.StackTrace);
                throw;
            }
        }

        public void validateElementValue(IWebDriver driver, By element, string val, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(driver.FindElement(element).GetAttribute("value"), val);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementValue." + Environment.NewLine + e.ToString());
            }

        }

        public void validateElementAttribute(IWebDriver driver, By element, string stepDescription, string attr, string val, int opt = 1)
        {
            try
            {
                if (opt == 1)
                    Assert.IsTrue(driver.FindElement(element).GetAttribute(attr).Contains(val));
                else
                    Assert.AreEqual(driver.FindElement(element).GetAttribute(attr), val);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));

            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementAttribute." + Environment.NewLine + e.ToString());
            }

        }

        public void validateTitle(IWebDriver driver, By element, String elemTitle, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(driver.FindElement(element).GetAttribute("title"), elemTitle);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateTitle." + Environment.NewLine + e.ToString());
            }

        }


        public void validateCurrentUrl(IWebDriver driver, String pageUrl, string stepDescription = "")
        {
            try
            {
                String url = driver.Url;
                Assert.IsTrue(url.Contains(pageUrl));
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateCurrentUrl." + Environment.NewLine + e.ToString());
            }

        }

        public void validateElementExists(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);

                Assert.IsTrue(driver.FindElement(element) != null);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementExists." + Environment.NewLine + e.ToString());
            }

        }


        public void validateElementMasked(IWebDriver driver, By element, bool masked = true, string stepDescription = "")
        {
            try
            {
                if (masked)
                    Assert.IsTrue(driver.FindElement(element).GetAttribute("type") == "password");
                else
                    Assert.IsTrue(driver.FindElement(element).GetAttribute("type") == "text");
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementMasked." + Environment.NewLine + e.ToString());
            }

        }
        public void validateElementEnabled(IWebDriver driver, By element, string stepDescription = "", bool status = true)
        {
            try
            {
                Assert.Equals(driver.FindElement(element).Enabled, status);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementEnabled." + Environment.NewLine + e.ToString());
            }

        }
        public void validateElementSelected(IWebDriver driver, By element, string stepDescription = "", bool status = true)
        {
            try
            {
                Assert.AreEqual(driver.FindElement(element).Selected, status);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementSelected." + Environment.NewLine + e.ToString());
            }

        }


        public void validatePageUrl(IWebDriver driver, String url, string stepDescription = "")
        {

            try
            {
                Assert.AreEqual(driver.Url, url);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validatePageUrl." + Environment.NewLine + e.ToString());
            }
        }

        public void validateTextEquals(IWebDriver driver, String actual, String expected, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(actual, expected);
                _test.Pass("Passed : " + actual + "is equals" + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is not equals" + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateTextNotEquals(IWebDriver driver, String actual, String expected, string stepDescription = "")
        {
            try
            {
                Assert.AreNotEqual(actual, expected);
                _test.Pass("Passed : " + actual + "is not equals" + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is equals" + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateListEquals(IWebDriver driver, List<String> actual, List<String> expected, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(actual, expected);
                _test.Pass("Passed : " + actual + "is equals" + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is not equals" + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateTrue(IWebDriver driver, Boolean actual, string stepDescription = "")
        {
            try
            {
                Assert.True(actual);
                _test.Pass("Passed : " + actual + "is true", captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is not true" + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateFalse(IWebDriver driver, Boolean actual, string stepDescription = "")
        {
            try
            {
                Assert.False(actual);
                _test.Pass("Passed : " + actual + "is false", captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is not false" + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateValueEquals(IWebDriver driver, int actual, int expected, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(actual, expected);
                _test.Pass("Passed : " + actual + "is equals" + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is not equals" + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void validateElementNotPresent(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

                Assert.IsTrue(driver.FindElements(element).Count <= 0);
                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementNotPresent." + Environment.NewLine + e.ToString());
            }

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(50);

        }
        public void isCellHighlighted(IWebDriver driver, By element, string cellText, string stepDescription = "")
        {
            try
            {
                Assert.IsTrue(driver.FindElement(element).GetAttribute("class").Contains(cellText));
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in isCellHighlighted." + Environment.NewLine + e.ToString());
            }

        }

        public void areNoCellsHighlighted(IWebDriver driver, By element, string stepDescription = "")
        {
            try
            {
                var cells = driver.FindElements(element);

                foreach (var cell in cells)
                {
                    string cellClass = cell.GetAttribute("class");

                    if (cellClass.Contains("hasComment") || cellClass.Contains("cellUnitChange") || cellClass.Contains("currencyChange") || cellClass.Contains("cellHistory"))
                    {
                        // If any cell contains any of the highlight classes

                        _test.Fail("Failed : " + stepDescription + " -----> There are highlighted cells", captureScreenshot(driver, filename));

                    }
                }

                // If no cell contains any of the highlight classes
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));


            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in isCellHighlighted." + Environment.NewLine + e.ToString());
            }
        }
        public void validateTextEquals(IWebDriver driver, List<String> actual, List<String> expected)
        {
            try
            {
                Assert.AreEqual(actual, expected);
                _test.Pass("Passed : " + actual + "is equals" + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + actual + "is not equals" + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }


        public void validateElementContains(IWebDriver driver, List<String> elementsToCheck, List<String> versionList, string stepDescription = "")
        {
            try
            {
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);

                bool allElementsExist = elementsToCheck.All(e => versionList.Contains(e));

                Assert.IsTrue(allElementsExist);

                if (stepDescription != "")
                    _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateElementContains." + Environment.NewLine + e.ToString());
            }

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(50);

        }
        public void validateDoubleValueEquals(IWebDriver driver, double actual, double expected, string stepDescription = "")
        {
            try
            {
                Assert.AreEqual(actual, expected);
                _test.Pass("Passed : " + actual + "is equals" + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + actual + "is not equals" + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }
        public void isClassContainsText(IWebDriver driver, By element, string cellText, string stepDescription = "")
        {
            try
            {
                Assert.IsTrue(driver.FindElement(element).GetAttribute("class").Contains(cellText));
                _test.Pass("Passed : " + stepDescription, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + stepDescription + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in isCellHighlighted." + Environment.NewLine + e.ToString());
            }

        }
        public void validateFalse2(IWebDriver driver, Boolean actual)
        {
            try
            {
                Assert.False(actual);
                _test.Pass("Passed : " + actual + " is false", captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + actual + " is not false" + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }

        public void validateValueDoubleEquals(IWebDriver driver, double actual, double expected)
        {
            try
            {
                Assert.AreEqual(actual, expected);
                _test.Pass("Passed : " + actual + " is equals " + expected, captureScreenshot(driver, filename));
            }
            catch (Exception e)
            {
                _test.Fail("Failed : " + actual + " is not equals " + expected + e.Message + e.StackTrace, captureScreenshot(driver, filename));
                throw new InvalidOperationException("Error in validateText." + Environment.NewLine + e.ToString());
            }

        }


    }
}
#region Revision History

/*  ----------------------------------------------------------------------------
*Author:    Nagabhushana
            Introduction To Archieve
*Created Date: 04-06-2024
*
*  ----------------------------------------------------------------------------
*/

#endregion Revision History