using OpenQA.Selenium;
using TestStoreProjectPractice.FrameworkLayer.TestBase;
using TestStoreProjectPractice.FrameworkLayer.Utility;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    public class ProductsPage:BasePage
    {
        public void FilterProduct(string filterCategory, string filterCriteria)
        {
            //ClickOnElement(LocateElement($"//button[span[.='{filterCategory}']]"));////button//span[.= 'Size'] ask victor why his is diff.
            //MoveToElementAndClick(LocateElement($"//input[@value='{filterCriteria}']")); // because some of the criteria is down,we use move to and click.
            //ScrollActions.BringElementToPageCenter(LocateElement("//button[.='View Items']"));
            //Thread.Sleep(1000);
            //try
            //{
            //    ClickOnElement(LocateElement("//button[.='View Items']"));
            //}
            //catch (ElementNotInteractableException e)
            //{
            //    Console.WriteLine(e.Message);
            //    ClickOnElement(LocateElement("//button[.='View Items']"));
        }

        public void     SortProductBy(string sortCategory) //its void bcos no change of page when sorting
        {
            var sortDropDown = (LocateElement("//select[@id = 'sort']"));
            SelectItemFromDropdown(sortDropDown, sortCategory);
            Thread.Sleep(1000);
        }

        public ProductPage SelectProduct(string productName)
        {
            ScrollActions.BringElementToPageCenter(LocateElement($"//a[.='{productName}']")); //scrollactions is a selenium support class
            ClickOnElement(LocateElement($"//a[.='{productName}']/parent::div")); ///a[. = 'Waterproof Protective Undereye Concealer']/parent::div
            //ClickOnElement(LocateElement($"//a[.='{productName}']"));
            return new ProductPage();
        }

        public List<string> GetAllProductNames()
        {
            return Driver.FindElements(
                    By.XPath("//div[contains(@class, 'fixed')]//a"))
                .Select(p => p.Text.Trim())
                .ToList();
        }

        public List<decimal> GetAllProductPrices()
        {
            return Driver.FindElements(
                    By.XPath("//div[contains(@class,'productcart')]//span[contains(@class,'price')]"))
                .Select(p =>
                {
                    var priceText = p.Text.Replace("$", "").Trim();
                    return decimal.Parse(priceText);
                })
                .ToList();
        }
        public bool IsSortedAscending<T>(List<T> actualList) where T : IComparable
        {
            var expected = actualList.OrderBy(x => x).ToList();
            return actualList.SequenceEqual(expected);
        }

        public bool IsSortedDescending<T>(List<T> actualList) where T : IComparable
        {
            var expected = actualList.OrderByDescending(x => x).ToList();
            return actualList.SequenceEqual(expected);
        }
    }
}