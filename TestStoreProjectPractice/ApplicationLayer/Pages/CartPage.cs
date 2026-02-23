using OpenQA.Selenium;
using TestStoreProjectPractice.FrameworkLayer.TestBase;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    public class CartPage:BasePage
    {
        IWebElement checkoutBtn => LocateElement("//a[starts-with(@id,'cart_checkout')]"); //there are two checkouts on cart page, is the xpath correct

        IWebElement continueShoppingBtn => LocateElement("//a[contains(., 'Continue Shopping')]");

        IWebElement updateCartBtn => LocateElement("//button[@id = 'cart_update']");

        IWebElement applyCouponBtn => LocateElement("//button[@id = 'apply_coupon_btn']");


        public CheckoutPage GoToCheckout()
        {
            ClickOnElement(checkoutBtn);
            return new CheckoutPage();
        }

        public void UpdateProductCart()
        {
            ClickOnElement(updateCartBtn);
           
        }
        public UserHomepage ContinueShopping()
        {
            ClickOnElement(continueShoppingBtn);
            return new UserHomepage();
        }

        public void EnterCoupon(string Coupon)
        {
                var inputField = LocateElement("//input[contains(@id, 'coupon')]");
                EnterTextToInputField(inputField, Coupon);
        }
        public void ApplyCouponToCart()
        {
            ClickOnElement(applyCouponBtn);
        }
    }
}