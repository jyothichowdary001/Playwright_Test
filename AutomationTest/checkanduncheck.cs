using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class checkanduncheck
    {
        [Test]
        public async Task check()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            var checklocator = page.Locator("//input[@id=\"sunday\"]");
            /*if (await checklocator.IsVisibleAsync()) //check()
            {
                await checklocator.ScrollIntoViewIfNeededAsync();
                await checklocator.CheckAsync();
                Console.WriteLine("checkbox is visible and clicked");
            }
            else
            {
                Console.WriteLine("checkbox is not visible");
            }
            await page.WaitForTimeoutAsync(3000);
           
        }*/
            await checklocator.CheckAsync();
            await page.WaitForTimeoutAsync(3000);
            if (await checklocator.IsCheckedAsync())
            {
                await checklocator.UncheckAsync();
            }
            else
            {
                Console.WriteLine("checkbox is not checked");
                await checklocator.CheckAsync();
                Console.WriteLine("checkbox is checked");
            }




        }
    }
}
