using System.Collections.Concurrent;
using TestStoreProjectPractice.FrameworkLayer.TestBase;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    public class ProductPage : BasePage
    {
        string productXpathPlaceholder = "//select[contains(@name,'#option')]";
        public void SelectProductColour(string colour) //cannot be identified as a global because we will end up using string interpolation to make it generic
        {
            // LocateElement("//label[contains(translate(., ' ', ' '), 'red')]/child::input"); //ask victor //the app changed from the ticking to dropdown
            //select[contains(@name,'option')]/option[normalize-space()='La Base']//was not for apparel
            //select[contains(@name,'option')]//child::option[.='La Base']//was not working for either apparel or lips
            /*var colourXpath = productXpathPlaceholder.Replace("#option", colour); //if using POM
            LocateElement(colourXpath);*/
            var colourDropdown = LocateElement("//select[contains(@name,'option')]"); //generic across
            SelectItemFromDropdown(colourDropdown, colour);
        }

        public void EnterProductQuantity(string quantity)
        {
            var inputField = LocateElement("//select[contains(@name,'option')]");
            EnterTextToInputField(inputField, quantity);
        }

        public void SelectProductSize(string size) //return type is void because no new page is returned
        {
            var sizeDropdown = LocateElement("//select[contains(@id, 'option')]");
            SelectItemFromDropdown(sizeDropdown, size);
        }

        public CartPage AddProductToCart()
        {
            ClickOnElement(LocateElement("//a[contains(., 'Add to Cart')]"));
            Thread.Sleep(2000);
            return new CartPage();
        }
    }
}